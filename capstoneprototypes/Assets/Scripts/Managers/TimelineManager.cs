using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Timeline;
using UnityEngine.UI;
using static TimelineManager;

public class TimelineManager : MonoBehaviour
{
    [System.Serializable]
    public class TimelineEvent
    {
        public EventType eventType;
        public int timelineIndex;
        public RectTransform markerTrans;
        public bool removed = false;

        //Enemy event
        public Enemy enemyOwner;
        public Enemy.Action enemyAction;

        //Player skill
        public PlayerSkill playerSkill;
        public Enemy enemyTargeted;
        public GameObject skillBlock;
    }
    public enum EventType { EnemyAtk, PlayerAtk, SpeedUp, SpeedDown, None, HealLeft, HealRight, ReverseStart, ReverseEnd, PortalStart, PortalEnd }

    [Header("Timekeeping")]
    public float combatTime;
    public bool softPause;
    public float timePassed;
    public float prevTimePassed;
    int prevEventIndex;
    public int eventIndex;
    public int roundNumber;
    public float combatSpeed;
    public bool combatActive; //is there currently a combat happening
    public bool combatPause; //is the real-time paused or active
    float metronomeTimer = 1f;

    [Header("Visuals")]
    public Vector2 minMaxPos;
    public bool fillPixelByPixel;
    public float resolution;
    public Sprite beatMarker;
    public Sprite halfBeatMarker;
    List<MarkerObject> beatMarkers = new List<MarkerObject>();
    public List<ParticleSystem> hitParticles;

    [Header("Functional")]
    public List<TimelineEvent> eventList;
    public List<TimelineEvent> sortedEventList;
    public List<float> sortedTimeUntil;
    public List<Enemy> activeEnemies;
    float endBufferTimer;

    [Header("References")]
    public CameraGlide camGlide;
    public GameObject spotlight;
    public Image fillBar;
    public GameObject markerPrefab;
    public GameObject skillBlockPrefab;
    PlayerActionManager player;
    public Transform thresholdBar;
    AudioManager audioMan;
    public RoomSelection roomSelection;
    GameDataManager gdm;
    public GeneralAnimator liveTimelineGAnim;
    Transform liveTimeline;
    public GameObject liveTimelineMarker;
    List<MarkerObject> liveMarkers;
    public UnityEvent onRoundEnd;
    public RealtimeBuffer bufferScript;

    private void Awake()
    {
        gdm = GameObject.Find("GameDataManager").GetComponent<GameDataManager>();
        player = GameObject.Find("Player").GetComponent<PlayerActionManager>();
        audioMan = GameObject.Find("AudioManager").GetComponent<AudioManager>();
    }

    private void Start()
    {
        combatActive = false;
        softPause = false;
        roomSelection.gameObject.SetActive(false);
        combatPause = true;
        markerPrefab.SetActive(false);
        camGlide.isUp = true;

        liveTimelineGAnim.StartCoroutine(liveTimelineGAnim.ContinuousBobbing(Vector3.up/16f, 0.5f, -Vector3.one));
        liveTimeline = liveTimelineGAnim.gameObject.transform;

        liveMarkers = new List<MarkerObject>();

        //StartCombat();
    }
    private void Update()
    {
        if (combatActive && !combatPause) { UpdateCombat(); UpdateMetronome(); }
        else if (combatPause) { foreach (Enemy enemy in activeEnemies) { enemy.TimelineUpdate(); } UpdateVisuals(); }
        else { UpdateVisuals(); }
        UpdateLiveTimeline();
    }
    void UpdateVisuals()
    {
        if (combatActive)
        {
            transform.GetChild(0).gameObject.SetActive(combatPause);
            liveTimelineGAnim.transform.GetChild(0).gameObject.SetActive(!combatPause);
        }

        if (combatActive) { spotlight.SetActive(combatPause); } else { spotlight.SetActive(false); }

        if (fillPixelByPixel)
        {
            fillBar.fillAmount = eventIndex / resolution;
        }
        else
        {
            fillBar.fillAmount = timePassed / combatTime;
        }

        thresholdBar.transform.localPosition = new Vector3(Mathf.Lerp(minMaxPos.x, minMaxPos.y, fillBar.fillAmount), 0, 0);

        //Update marker bobbing
        MarkerObject marker = null;
        int relIndex;
        float bobProgress;
        foreach (TimelineEvent tEvent in eventList)
        {
            if (!tEvent.removed && tEvent.markerTrans != null && (tEvent.eventType == EventType.EnemyAtk || tEvent.eventType == EventType.PlayerAtk || tEvent.eventType == EventType.HealLeft || tEvent.eventType == EventType.HealRight))
            {
                if (combatActive)
                {
                    if (!combatPause)
                    {
                        marker = tEvent.markerTrans.gameObject.GetComponent<MarkerObject>();

                        relIndex = tEvent.timelineIndex - eventIndex;
                        bobProgress = (float)relIndex / 12f;

                        marker.UpdateBobbing(bobProgress);
                    }
                    else
                    {

                    }
                }
                else
                {
                    marker.UpdateBobbing(0f);
                }
            }
        }
    }
    public void HitParticles()
    {
        foreach(ParticleSystem ps in hitParticles)
        {
            ps.Play();
        }
    }
    //Probably the most frame expensive method in this whole game... sorting a list every frame? are you crazy?    <- me talking to myself btw
    //If we ever need to optimize, START HERE!
    void UpdateSortedEventList()
    {
        sortedEventList = new List<TimelineEvent>();
        sortedTimeUntil = new List<float>();

        List<TimelineEvent> tempEventList = new List<TimelineEvent>();
        List<float> tempTimeUntilList = new List<float>();

        foreach (TimelineEvent e in eventList)
        {
            if (!e.removed)
            {
                tempEventList.Add(e);
                tempTimeUntilList.Add(TimeFromIndex(e.timelineIndex) - timePassed);
            }
        }

        float currentSmallest; int currentSmallestIndex;
        while (tempEventList.Count > 0)
        {
            currentSmallestIndex = -1;
            currentSmallest = float.MaxValue;
            for (int i = 0; i < tempEventList.Count; i++)
            {
                if (tempTimeUntilList[i] < currentSmallest) { currentSmallest = tempTimeUntilList[i]; currentSmallestIndex = i; }
            }
            if (currentSmallestIndex == -1) { Debug.LogError("SORT EVENT LIST FAILED!"); break; }
            sortedEventList.Add(tempEventList[currentSmallestIndex]);
            sortedTimeUntil.Add(tempTimeUntilList[currentSmallestIndex]);
            tempEventList.RemoveAt(currentSmallestIndex);
            tempTimeUntilList.RemoveAt(currentSmallestIndex);
        }
    }
    void UpdateLiveTimeline()
    {
        if (!combatActive)
        {
            transform.GetChild(0).gameObject.SetActive(false);
            liveTimelineGAnim.transform.GetChild(0).gameObject.SetActive(false);
        }

        UpdateSortedEventList();

        while (liveMarkers.Count > sortedEventList.Count) { if (liveMarkers[0].gameObject != null) { Destroy(liveMarkers[0].gameObject); } liveMarkers.RemoveAt(0); }
        while (liveMarkers.Count < sortedEventList.Count) { MarkerObject newMarker = Instantiate(liveTimelineMarker, liveTimelineMarker.transform.parent).GetComponent<MarkerObject>(); newMarker.gameObject.SetActive(false); liveMarkers.Add(newMarker); }

        Vector2 minMaxTimeUntil = new Vector2(-0.5f,2f);
        float zeroPos = -37;
        for (int i = 0; i < sortedEventList.Count; i++)
        {
            liveMarkers[i].gameObject.SetActive(sortedTimeUntil[i] > minMaxTimeUntil.x && sortedTimeUntil[i] < minMaxTimeUntil.y);
            liveMarkers[i].SetType(sortedEventList[i].eventType);
            if (sortedEventList[i].eventType == EventType.PlayerAtk && !sortedEventList[i].playerSkill.perfectable) { liveMarkers[i].gameObject.SetActive(false); }
            liveMarkers[i].transform.localPosition = new Vector3(zeroPos + (35f * sortedTimeUntil[i]), liveMarkers[i].transform.localPosition.y, 0);

            float relIndex = sortedEventList[i].timelineIndex - eventIndex;
            float bobProgress = (float)relIndex / 12f;

            liveMarkers[i].UpdateBobbing(bobProgress);

            if (sortedTimeUntil[i] < 0) { liveMarkers[i].sr.color = Color.Lerp(Color.white, new Color(1, 1, 1, 0), sortedTimeUntil[i] * -2f); }
            else if (sortedTimeUntil[i] > 1) { liveMarkers[i].sr.color = Color.Lerp(Color.white, new Color(1, 1, 1, 0), sortedTimeUntil[i] - 1); }
            else { liveMarkers[i].sr.color = Color.white; }
            liveMarkers[i].bgSr.color = liveMarkers[i].sr.color;
        }
    }
    public void StartCombat()
    {
        if (combatActive) { return; }
        combatActive = true;
        combatPause = true;

        gdm.ChangeState(GameDataManager.State.TurnBasedCombat);

        roundNumber = 0;

        eventList = new List<TimelineEvent>();
        timePassed = 0;
        prevEventIndex = -1;

        PrepareNextRound();
        foreach (Enemy enemy in activeEnemies) { enemy.SetupMarkers(); }

        player.firstRoundofCombat = true;
        player.energy = player.maxEnergy;
        player.SkillSelectStart();

        //If enemy is gurby, dont glide back down, instead start instantly
        if (activeEnemies[0].myData.id != 6) { camGlide.isUp = false; }
        else { StartRound(); bufferScript.IntroBuffer(); }
    }
    public void StartRound()
    {
        if (!combatPause) { return; }
        if (!combatActive) { return; }
        combatPause = false;

        gdm.ChangeState(GameDataManager.State.RealTimeCombat);
        metronomeTimer = 0; halfTick = false;

        foreach (TimelineEvent e in eventList)
        {
            if (e.skillBlock != null) { Destroy(e.skillBlock); }
        }

        camGlide.isUp = true;

        //Tutorial checking stuff
        if (player.gdm.tutorialMan.activeTutorial == 0 && player.gdm.tutorialMan.waitingFor == 6) { player.gdm.tutorialMan.progress++; }
    }
    void EndRound()
    {
        combatPause = true;

        gdm.ChangeState(GameDataManager.State.TurnBasedCombat);

        timePassed = 0;
        prevTimePassed = 0;
        prevEventIndex = -1;
        roundNumber++;

        foreach (TimelineEvent e in eventList)
        {
            if (e.markerTrans != null) { Destroy(e.markerTrans.gameObject); }
            if (e.skillBlock != null) { Destroy(e.skillBlock); }
            e.removed = true;
        }

        eventList = new List<TimelineEvent>();

        foreach (ItemObject i in player.equippedItems)
        {
            switch (i.id)
            {
                case 9:
                    player.GainLoseMemory(player.memoryGain);
                    break;
            }
        }

        //Check if all enemies are dead. If they are, then end the combat.
        bool combatOver = true;
        foreach (Enemy e in activeEnemies)
        {
            if (e.myData.id == 6) { e.hp = 0; e.Die(); }
            if (e.hp > 0) { combatOver = false; break; }
        }
        if (combatOver) { EndCombat(); return; }

        PrepareNextRound();
        foreach (Enemy enemy in activeEnemies) { enemy.SetupMarkers();  }
        player.SkillSelectStart();

        onRoundEnd?.Invoke();

        //If enemy is gurby, dont glide back down, instead start instantly
        if (activeEnemies[0].myData.id != 6) { camGlide.isUp = false; }
        else { StartRound(); }
    }
    void PrepareNextRound()
    {
        //Debug.Log("SPEED 1: " + combatSpeed);

        int highestPriority = -1;
        Enemy.AttackPattern priorityEnemyPattern = null;
        foreach (Enemy enemy in activeEnemies)
        {
            if (enemy.hp > 0)
            {
                Enemy.AttackPattern tempPattern = new Enemy.AttackPattern();
                tempPattern = enemy.GetPatternFromRound(roundNumber);

                if (tempPattern.timelineChangePriority > highestPriority) 
                { 
                    highestPriority = tempPattern.timelineChangePriority;
                    priorityEnemyPattern = tempPattern;
                }

                enemy.PrepareForNextRound();
            }
        }
        if (priorityEnemyPattern != null)
        {
            combatTime = priorityEnemyPattern.timelineCombatTimePref;
            combatSpeed = priorityEnemyPattern.timelineCombatSpeedPref;
        }
        else
        {
            combatTime = 6f;
            combatSpeed = 1f;
        }

        //Debug.Log("SPEED 2: " + combatSpeed);

        //Prepare beat markers
        foreach (MarkerObject marker in beatMarkers) { Destroy(marker.gameObject); }
        beatMarkers = new List<MarkerObject>();

        for (int i = 0; i <= combatTime; i++)
        {
            if (i == combatTime)
            {
                AddBeatMarker(IndexFromTime((float)i - 0.5f), false);
            }
            else if (i > 0)
            {
                AddBeatMarker(IndexFromTime(i), true);
                AddBeatMarker(IndexFromTime((float)i - 0.5f), false);
            }
        }
    }
    public void EndCombat()
    {
        //Clean up the rest of the events
        foreach (TimelineEvent e in eventList)
        {
            Destroy(e.markerTrans.gameObject);
            if (e.skillBlock != null) { Destroy(e.skillBlock); }
            e.removed = true;
        }
        for (int i = 0; i < eventList.Count; i++)
        {
            eventList.RemoveAt(0);
        }

        combatActive = false;
        combatPause = true;
        timePassed = 0;
        roundNumber = 0;
        prevEventIndex = -1;
        combatSpeed = 0;

        camGlide.isUp = true;

        
        if (roomSelection.lastSelectedRoom == 0)
        {
            //REWARD memory for winning the boss fight! (10x normal payout)
            player.GainLoseMemory((10 + Mathf.Clamp(gdm.roomSelection.distance - gdm.roomSelection.tutorialDistance, 0, int.MaxValue)) * 10);
            gdm.ChangeState(GameDataManager.State.ThanksForPlaying);
        }
        else if (roomSelection.lastSelectedRoom == 2) 
        {
            //If this combat was entered via a heal room, dont give reward selection.
            gdm.ChangeState(GameDataManager.State.RoomSelection); 
        }
        else if (roomSelection.lastSelectedRoom == 6)
        {
            //REWARD memory for winning a elite fight! (3x normal payout)
            player.GainLoseMemory((10 + Mathf.Clamp(gdm.roomSelection.distance - gdm.roomSelection.tutorialDistance, 0, int.MaxValue)) * 3);
            gdm.ChangeState(GameDataManager.State.CombatEnd);
        }
        else
        {
            //REWARD memory for winning a fight!
            player.GainLoseMemory(10 + Mathf.Clamp(gdm.roomSelection.distance - gdm.roomSelection.tutorialDistance, 0, int.MaxValue));
            gdm.ChangeState(GameDataManager.State.CombatEnd);
        }

        //Tutorial checking stuff
        if (player.gdm.tutorialMan.activeTutorial == 0 && player.gdm.tutorialMan.waitingFor == 9) { player.gdm.tutorialMan.progress++; }
        onRoundEnd?.Invoke();
    }
    void UpdateCombat()
    {
        //Run the events of the timeline, and progress it forward.
        eventIndex = Mathf.FloorToInt((timePassed / combatTime) * resolution);
        int previewIndex = eventIndex + IndexFromTime(player.parryWindow / 2f);

        //Don't run the same event index multiple times but run all events that still need to be run
        int catchUp = eventIndex - prevEventIndex;
        if (eventIndex != prevEventIndex)
        {
            foreach (TimelineEvent e in eventList)
            {
                if (e.eventType == EventType.EnemyAtk || e.eventType == EventType.PlayerAtk || e.eventType == EventType.HealLeft || e.eventType == EventType.HealRight)
                {
                    if (!e.removed && (e.timelineIndex == previewIndex || (e.timelineIndex < previewIndex && e.timelineIndex > previewIndex - catchUp)))
                    {
                        RunEvent(e);
                    }
                }
                else
                {
                    if (!e.removed && (e.timelineIndex == eventIndex || (e.timelineIndex < eventIndex && e.timelineIndex > eventIndex - catchUp)))
                    {
                        RunEvent(e);
                    }
                }

                // ---Enemy Spesific---
                if (e.enemyOwner != null && e.eventType == EventType.None)
                {
                    switch (e.enemyOwner.myData.id)
                    {
                        case 8: //Shameless Summon
                            if (e.enemyAction.playAnim == true && e.enemyAction.animOverrideBefore == 0)
                            {
                                if (!e.removed && (e.timelineIndex == eventIndex || (e.timelineIndex < eventIndex && e.timelineIndex > eventIndex - catchUp)))
                                {
                                    RunEvent(e);
                                    e.enemyOwner.ShamelessSummon();
                                }
                            }
                            break;
                    }
                }
            }
        }

        foreach (Enemy enemy in activeEnemies) { enemy.TimelineUpdate(); }

        UpdateVisuals();
        prevTimePassed = timePassed;
        if (!softPause && !gdm.settingsMan.paused) { timePassed += Time.deltaTime * combatSpeed; }
        prevEventIndex = eventIndex;

        //If no enemies are left, rapidly speed up the combat speed. OR speed up if the only enemy left is an old year
        if (activeEnemies.Count == 0) 
        { 
            //Remove player events so they dont show up.
            foreach (TimelineEvent e in eventList)
            {
                if (e.eventType == EventType.PlayerAtk) { RemoveEventAndMarker(e, false); }
            }
            combatSpeed = Mathf.Clamp(combatSpeed, 1f, 100f); combatSpeed += Time.deltaTime * 5; 
        }

        //If the round would end, set a timer for 0.5s, then end the round.
        if (endBufferTimer > 0)
        {
            endBufferTimer -= Time.deltaTime;
            if (endBufferTimer <= 0) { EndRound(); }
        }
        else if (eventIndex > resolution) { endBufferTimer = 0.5f; }
    }
    public void AddBeatMarker(int index, bool full)
    {
        MarkerObject newMarker;
        newMarker = Instantiate(markerPrefab, transform.GetChild(0)).GetComponent<MarkerObject>();
        newMarker.transform.localPosition = new Vector3(Mathf.Lerp(minMaxPos.x, minMaxPos.y, index / resolution), 0, 0);
        newMarker.gameObject.SetActive(true);
        float alphaVal;
        if (full) { newMarker.sr.sprite = beatMarker; alphaVal = 0.2f; } else {  newMarker.sr.sprite = halfBeatMarker; alphaVal = 0.1f; }
        newMarker.sr.color = new Color(1, 1, 1, alphaVal);
        newMarker.myReadout.gameObject.SetActive(false);
        newMarker.bgSr.enabled = false;

        beatMarkers.Add(newMarker);
    }
    TimelineEvent mostRecentAddedEvent = null;
    public void AddMarker(int index, EventType eventType, Enemy enemyOwner, Enemy.Action enemyAction, PlayerSkill playerSkill, Enemy enemyTargeted)
    {
        TimelineEvent newEvent = new TimelineEvent();
        newEvent.eventType = eventType;
        newEvent.timelineIndex = index;
        newEvent.enemyOwner = enemyOwner;
        newEvent.enemyAction = enemyAction;
        newEvent.playerSkill = playerSkill;
        newEvent.enemyTargeted = enemyTargeted;
        newEvent.skillBlock = null;

        RectTransform newMarker = null;
        if ((playerSkill != null && playerSkill.perfectable) || playerSkill == null)
        {
            newMarker = Instantiate(markerPrefab, transform.GetChild(0)).GetComponent<RectTransform>();
            MarkerObject markObj = newMarker.GetComponent<MarkerObject>();
            newMarker.transform.localPosition = new Vector3(Mathf.Lerp(minMaxPos.x, minMaxPos.y, index / resolution), 0, 0);
            newMarker.gameObject.SetActive(true);
            markObj.SetType(eventType);
        }

        newEvent.markerTrans = newMarker;
        
        eventList.Add(newEvent);

        mostRecentAddedEvent = newEvent;
    }
    public void MoveEvent(TimelineEvent tEvent, int newIndex)
    {
        tEvent.timelineIndex = newIndex;

        Vector3 newPos = new Vector3(Mathf.Lerp(minMaxPos.x, minMaxPos.y, newIndex / resolution), 0, 0);
        if (tEvent.markerTrans != null)
        {
            tEvent.markerTrans.transform.localPosition = newPos;
        }
        if (tEvent.skillBlock != null)
        {
            Vector3 newInitialPos = new Vector3(newPos.x - IndexFromTime(tEvent.playerSkill.prepTime), newPos.y, newPos.z);
            tEvent.skillBlock.transform.localPosition = newInitialPos;
        }
    }
    public void CondensePlayerSkillEvents()
    {
        //Get all player events
        List<TimelineEvent> playerEvents = new List<TimelineEvent>();
        List<int> eventStarts = new List<int>();

        foreach (TimelineEvent tEvent in eventList)
        {
            if (tEvent.eventType == EventType.PlayerAtk && !tEvent.removed) 
            {
                eventStarts.Add(tEvent.timelineIndex - IndexFromTime(tEvent.playerSkill.prepTime));
                playerEvents.Add(tEvent);
            }
        }

        //Sort the player events
        for (int y = 0; y < playerEvents.Count; y++)
        {
            int earliestEventIndex = -1;
            int earliestEventTime = 999999;
            for (int i = y; i < playerEvents.Count; i++)
            {
                if (eventStarts[i] < earliestEventTime) { earliestEventIndex = i; earliestEventTime = eventStarts[i]; }
            }
            if (earliestEventIndex != -1)
            {
                int oldIndex = earliestEventIndex;
                //Rearrange player events to put the earliest at the start
                playerEvents.Add(null);
                playerEvents[playerEvents.Count - 1] = playerEvents[y];
                playerEvents[y] = playerEvents[oldIndex];
                playerEvents[oldIndex] = playerEvents[playerEvents.Count - 1];
                playerEvents.RemoveAt(playerEvents.Count - 1);

                //Rearrange event starts to put the earliest at the start
                eventStarts.Add(-1);
                eventStarts[eventStarts.Count - 1] = eventStarts[y];
                eventStarts[y] = eventStarts[oldIndex];
                eventStarts[oldIndex] = eventStarts[eventStarts.Count - 1];
                eventStarts.RemoveAt(eventStarts.Count - 1);
            }
            else { break; } //If nothing earlier was found, list is sorted.
        }

        //Move the player events into place
        for (int i = 0; i < playerEvents.Count; i++)
        {
            if (i == 0) 
            {
                MoveEvent(playerEvents[i], playerEvents[i].timelineIndex - eventStarts[i]);
            }
            else
            {
                int dist = eventStarts[i] - playerEvents[i - 1].timelineIndex;
                MoveEvent(playerEvents[i], playerEvents[i].timelineIndex - dist);
            }
        }
    }
    public void AddSkillBlock(int index, int timePassedIndex)
    {
        SkillBlock newBlock = Instantiate(skillBlockPrefab, transform.GetChild(0)).GetComponent<SkillBlock>();
        Vector3 initialPos = new Vector3(Mathf.Lerp(minMaxPos.x, minMaxPos.y, timePassedIndex / resolution), 0, 0);
        Vector3 endPos = new Vector3(Mathf.Lerp(minMaxPos.x, minMaxPos.y, index / resolution), 0, 0);
        newBlock.SetUpBlock(initialPos, endPos, mostRecentAddedEvent, false);
        newBlock.gameObject.SetActive(true);

        mostRecentAddedEvent.skillBlock = newBlock.gameObject;
    }
    public void PreviewSkill(int index, int timePassedIndex, PlayerSkill skill, bool skillIsPlaceable)
    {
        skillBlockPrefab.SetActive(true);
        SkillBlock previewBlock = skillBlockPrefab.GetComponent<SkillBlock>();
        Vector3 initialPos = new Vector3(Mathf.Lerp(minMaxPos.x, minMaxPos.y, timePassedIndex / resolution), 0, 0);
        Vector3 endPos = new Vector3(Mathf.LerpUnclamped(minMaxPos.x, minMaxPos.y, index / resolution), 0, 0);

        //Not enough time!
        if (index > resolution) { previewBlock.SetUpBlock(initialPos, endPos, null, true); }
        else if (!skillIsPlaceable) { previewBlock.SetUpBlock(initialPos, endPos, null, true); }
        else { previewBlock.SetUpBlock(initialPos, endPos, null, false); }

        if (skill.perfectable)
        {
            markerPrefab.SetActive(true);
            MarkerObject markObj = markerPrefab.GetComponent<MarkerObject>();
            markObj.SetType(EventType.PlayerAtk);
            markerPrefab.transform.localPosition = new Vector3(Mathf.LerpUnclamped(minMaxPos.x, minMaxPos.y, index / resolution), 0, 0);
        }
    }
    public void StopPreviewSkillBlock()
    {
        skillBlockPrefab.SetActive(false);
        markerPrefab.SetActive(false);
    }
    void RunEvent(TimelineEvent tEvent)
    {
        switch (tEvent.eventType)
        {
            case EventType.EnemyAtk: tEvent.enemyOwner.Attack(tEvent); break;
            case EventType.PlayerAtk: player.StartCoroutine(player.ReactableEvent(tEvent)); break;
            case EventType.SpeedUp: combatSpeed += tEvent.enemyAction.damage; audioMan.PlaySound(3, AudioManager.SFXType.Effect, 0.5f, 1f); break;
            case EventType.SpeedDown: combatSpeed /= 1f+tEvent.enemyAction.damage; audioMan.PlaySound(4, AudioManager.SFXType.Effect, 0.5f, 1f); break;
            case EventType.None: break;
            case EventType.HealLeft: player.StartCoroutine(player.ReactableEvent(tEvent)); break;
            case EventType.HealRight: player.StartCoroutine(player.ReactableEvent(tEvent)); break;
            case EventType.ReverseStart: break;
            case EventType.ReverseEnd: break;
            case EventType.PortalStart: break;
            case EventType.PortalEnd: break;
        }

        //Min speed is 1/2x and max speed is 4x 
        combatSpeed = Mathf.Clamp(combatSpeed, 0.5f, 4f);
    }
    public void EnemyDied(Enemy enemy)
    {
        foreach (TimelineEvent tEvent in eventList)
        {
            if (tEvent.enemyOwner == enemy) { RemoveEventAndMarker(tEvent, false); }
        }
    }
    public void RemoveEventAndMarker(TimelineEvent tEvent, bool playerRemoved)
    {
        //Doesn't REMOVE the event and marker so that everything can run smoothly.
        //Instead, disable that event, and hide the markers for it.
        //It will be cleaned up when the round ends anyways.
        tEvent.removed = true;
        if (tEvent.markerTrans != null) { tEvent.markerTrans.gameObject.SetActive(false); }
        if (tEvent.skillBlock != null) { tEvent.skillBlock.SetActive(false); }
        if (playerRemoved) { player.SkillRemoved(tEvent); CondensePlayerSkillEvents(); }
    }
    public float TimeFromIndex(int index)
    {
        float result = 0;
        result = (index / resolution) * combatTime;
        return result;
    }
    public int IndexFromTime(float time)
    {
        int result = 0;
        result = Mathf.FloorToInt((time / combatTime) * resolution);
        return result;
    }
    AudioManager.SFXSource metronomeSFX;
    bool halfTick = false;
    void UpdateMetronome()
    {
        metronomeTimer -= Time.deltaTime * 2f * combatSpeed;
        if (metronomeTimer <= 0) 
        { 
            metronomeTimer += 1;

            if (halfTick)
            {
                metronomeSFX = audioMan.PlaySound(0, AudioManager.SFXType.Effect, 0.5f, combatSpeed);
            }
            else
            {
                metronomeSFX = audioMan.PlaySound(0, AudioManager.SFXType.Effect, 0.5f, combatSpeed);
            }
            halfTick = !halfTick;
        }
    }
}
