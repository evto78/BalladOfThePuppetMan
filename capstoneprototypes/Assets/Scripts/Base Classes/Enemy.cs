using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

//Base class for all enemies
public class Enemy : MonoBehaviour
{
    [System.Serializable]
    public class Action
    {
        public TimelineManager.EventType actionType;
        public bool oneOff; //If true, the enemy will only do this action in the first loop of the action sequence.

        public int damage; //If the action is an attack, how much damage should it do? If the action is speed up / down, how much should the combat time change by?

        //Try to make the delay in 160ths. As a tip, 0.05 is 8/160, and so 0.025 is 4/160. Not strictly needed, but helps make timing make more sense!
        public float delayBeforeAction; //How long should this enemy wait before doing this action?
        public float delayAfterAction; //How long should this enemy wait after doing this action?

        public bool playAnim; //Should this action change the enemies sprite at all.
        public int animOverrideBefore = -1; //What Animation should play before the action. Ignored when the value is -1
        public int animOverrideAfter = -1; //What Animation should play after the action. Ignored when the value is -1
        //Make sure that the wind up and wind down fits within the delay before after the action. 
        //Set both to 0 if you don't want an animaiton change \/
        public float animWindupStart; //The amount of time before the end of the "delayBeforeAction" where the enemy changes their sprite to prepare for an attack.
        public float animWinddownEnd; //The amount of time after the end of the "delayBeforeAction" where the enemy changes their sprite to attack.
    }

    [System.Serializable]
    public class AttackPattern
    {
        public int timelineChangePriority; //This pattern prioritizes its changes to the timeline above all other changes with less priority. Try to never match priority, unless it is the same changes.
        public float timelineCombatTimePref; //What combat time does this pattern prefer?
        public float timelineCombatSpeedPref; //What combat speed does this pattern prefer?
        public List<Action> actionSequence = new List<Action>();
    }

    [Header("Visuals")]
    EnemySpriteLibrary spriteLib; // the database of all sprites
    EnemySpriteAnimator anim;
    public GameObject particles;
    public List<ParticleSystem> deathParticles;
    GameObject damageIndicatorObj;
    float hoverDmgTxtTimer = 0;

    [Header("Stats")]
    public int mhp;
    public int hp;
    public ElementalTypes elementalType;

    [Header("Functional")]
    TimelineManager timeline;
    float curTimePassed; //The amount of time passed according to the timeline. Accurate to all timeline distortions.
    float curTimelineIndex; //The amount of time passed according to the current index of the timeline relative to its resolution. Accurate to all timeline distortions.
    PlayerActionManager player;
    GeneralAnimator gAnim;
    AudioManager audioMan;
    public EnemyData myData;
    public List<AttackPattern> attackPatterns;
    int curRound;
    int curLoop; //Number of times that the action sequence has looped this round.
    public List<int> patternByRound;
    public bool isTargeted; //Is this enemy currently targeted by the player.

    [Header("Enemy Spesific")]
    public bool recluseGaurd = false;

    [Header("References")]
    public GameObject damageIndicatorPrefab;
    ReadoutOnHover readout;
    public SpriteRenderer targetingBoxSR;
    public TextMeshProUGUI dmgHoverTxt;

    private void Awake()
    {
        spriteLib = GameObject.Find("EnemySpriteLibrary").GetComponent<EnemySpriteLibrary>();

        if (myData != null) { SetEnemyData(-1, myData); } //If data is set in editor, use that data

        hp = mhp;

        anim = GetComponent<EnemySpriteAnimator>();
        gAnim = GetComponent<GeneralAnimator>();
        timeline = GameObject.Find("Timeline").GetComponent<TimelineManager>();
        player = GameObject.Find("Player").GetComponent<PlayerActionManager>();
        audioMan = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        readout = GetComponentInChildren<ReadoutOnHover>();

        timeline.activeEnemies.Add(this);
    }

    void Start()
    {
        hoverDmgTxtTimer = 0;

        curTimePassed = 0;

        SetUpAnims();
    }

    void SetUpAnims()
    {
        gAnim.UpdateStartPos();
        gAnim.ResetAll();
        switch (myData.id)
        {
            // If this is the recluse or fauxmoon, begin the bobbing...
            case 5: gAnim.StartCoroutine(gAnim.ContinuousBobbing(Vector3.up * 0.2f, 1f, -Vector3.one)); break;
            case 9: gAnim.StartCoroutine(gAnim.ContinuousBobbing(Vector3.up * 0.2f, 1f, -Vector3.one)); break;
            case 10: gAnim.StartCoroutine(gAnim.ContinuousBobbing(Vector3.up * 0.2f, 1f, -Vector3.one)); break;
            case 11: gAnim.StartCoroutine(gAnim.ContinuousBobbing(Vector3.up * 0.2f, 1f, -Vector3.one)); break;
            case 12: gAnim.StartCoroutine(gAnim.ContinuousBobbing(Vector3.up * 0.2f, 1f, -Vector3.one)); break;
            case 13: gAnim.StartCoroutine(gAnim.ContinuousBobbing(Vector3.up * 0.2f, 1f, -Vector3.one)); break;
        }
    }

    //Data is optional, but if it is given, it is prefered.
    public void SetEnemyData(int id, EnemyData data)
    {
        if (data == null && id >= 0) { myData = Resources.Load <EnemyData> ("Enemies/" + id.ToString()); }
        else { myData = data; }

        if (myData == null) { Debug.LogError("ENEMY DATA NOT FOUND!"); }

        readout = GetComponentInChildren<ReadoutOnHover>();
        readout.readoutText = myData.enemyDescription;

        mhp = myData.maxHP;
        hp = mhp;
        elementalType = myData.type;

        if (myData.id == 5) { recluseGaurd = true; } else { recluseGaurd = false; }

        attackPatterns = new List<AttackPattern>();
        AttackPattern newPattern = new AttackPattern();
        foreach (AttackPattern aPattern in myData.attackPatterns)
        {
            newPattern = new AttackPattern();

            newPattern.timelineChangePriority = aPattern.timelineChangePriority;
            newPattern.timelineCombatSpeedPref = aPattern.timelineCombatSpeedPref;
            newPattern.timelineCombatTimePref = aPattern.timelineCombatTimePref;

            foreach (Action a in aPattern.actionSequence)
            {
                newPattern.actionSequence.Add(a);
            }

            attackPatterns.Add(newPattern);
        }

        patternByRound = myData.patternByRound;


        if (spriteLib == null) { spriteLib = GameObject.Find("EnemySpriteLibrary").GetComponent<EnemySpriteLibrary>(); }

        //Set up anim sheets
        anim = GetComponent<EnemySpriteAnimator>();
        anim.idleAnim = spriteLib.globalSpriteList[myData.id].anims[0].animFrames;
        anim.preAttackAnim = spriteLib.globalSpriteList[myData.id].anims[1].animFrames;
        anim.postAttackAnim = spriteLib.globalSpriteList[myData.id].anims[2].animFrames;
        anim.hurtAnim = spriteLib.globalSpriteList[myData.id].anims[3].animFrames;
        anim.additonalAnims = new List<List<Sprite>>();
        if (spriteLib.globalSpriteList[myData.id].anims.Count > 4)
        {
            for (int i = 4; i < spriteLib.globalSpriteList[myData.id].anims.Count; i++)
            {
                anim.additonalAnims.Add(spriteLib.globalSpriteList[myData.id].anims[i].animFrames);
            }
        }
    }

    private void OnDisable()
    {
        if (timeline != null && timeline.activeEnemies.Contains(this))
        {
            timeline.EnemyDied(this); 
            timeline.activeEnemies.Remove(this);
        }
    }

    private void OnDestroy()
    {
        if (timeline != null && timeline.activeEnemies.Contains(this))
        {
            timeline.EnemyDied(this);
            timeline.activeEnemies.Remove(this);
        }
    }

    public void SetupMarkers()
    {
        curTimePassed = timeline.timePassed;
        curTimelineIndex = timeline.eventIndex;
        curRound = timeline.roundNumber;

        AttackPattern curPattern = GetPatternFromRound(curRound);

        float accumulatedDelay = 0;
        curLoop = 0;
        while (accumulatedDelay <= timeline.combatTime)
        {
            foreach (Action action in curPattern.actionSequence)
            {
                if (curLoop == 0 || (curLoop > 0 && !action.oneOff)) // Only counts one offs in the first loop.
                {
                    accumulatedDelay += action.delayBeforeAction;
                    if (accumulatedDelay > timeline.combatTime) { break; }
                    int indexOfDelay = Mathf.FloorToInt((accumulatedDelay / timeline.combatTime) * timeline.resolution);
                    timeline.AddMarker(indexOfDelay, action.actionType, this, action, null, null);
                    accumulatedDelay += action.delayAfterAction;
                }
            }
            curLoop++;
        }
    }
    public AttackPattern GetPatternFromRound(int round)
    {
        int relitiveRound = round % patternByRound.Count;

        AttackPattern curPattern = attackPatterns[patternByRound[relitiveRound]];

        return curPattern;
    }
    //Update as normal, but sent from the timeline. This is to make sure that timing is accurate.
    public void TimelineUpdate()
    {
        curTimePassed = timeline.timePassed;
        curTimelineIndex = timeline.eventIndex;
        curRound = timeline.roundNumber;

        FindCurState();

        UpdateVisuals();
    }

    private void LateUpdate()
    {
        UpdateVisuals();
    }

    void FindCurState()
    {
        AttackPattern curPattern = GetPatternFromRound(curRound);

        float accumulatedDelay = 0;
        bool actionFound = false;
        int loopLimit = 1000;
        curLoop = 0;
        while (!actionFound)
        {
            foreach (Action action in curPattern.actionSequence)
            {
                if (curLoop == 0 || (curLoop > 0 && !action.oneOff)) // Only counts one offs in the first loop.
                {
                    if (curTimePassed >= accumulatedDelay && curTimePassed < accumulatedDelay + action.delayBeforeAction + action.delayAfterAction)
                    {
                        actionFound = true;
                        RunCurAction(action, curTimePassed - accumulatedDelay, timeline.prevTimePassed - accumulatedDelay); break;
                    }
                    else
                    {
                        accumulatedDelay += action.delayBeforeAction + action.delayAfterAction;
                    }
                }
            }
            loopLimit--; curLoop++;
            if (loopLimit < 1) { Debug.LogError("ENEMY: " + gameObject.name + ", NO ACTION COULD BE FOUND!"); break; }
        }
    }

    void RunCurAction(Action action, float relitiveTime, float prevRelativeTime)
    {
        if (action.playAnim) { anim.UpdateAnimationByTime(relitiveTime, action); UpdateVisuals(); }
    }

    public void AddInitialOffset(float time)
    {
        //Adds offset to each step of the pattern
        List<int> checkedPatterns = new List<int>();
        for(int i = 0; i < patternByRound.Count; i++)
        {
            if (!checkedPatterns.Contains(patternByRound[i]))
            {
                checkedPatterns.Add(patternByRound[i]);

                AttackPattern pattern = GetPatternFromRound(i);
                Action offsetAction = new Action();

                offsetAction.actionType = TimelineManager.EventType.None;
                offsetAction.oneOff = true;
                offsetAction.damage = 0;
                offsetAction.delayBeforeAction = time;
                offsetAction.delayAfterAction = 0;
                offsetAction.playAnim = false;
                offsetAction.animWindupStart = 0;
                offsetAction.animWinddownEnd = 0;

                pattern.actionSequence.Insert(0, offsetAction);
            }
        }
    }

    void UpdateVisuals()
    {
        anim.AnimUpdate();

        if (player.gdm.skillSelectionMan.targetingSkill != -1)
        {
            targetingBoxSR.enabled = true;
            if (isTargeted)
            {
                targetingBoxSR.color = new Color(1, 1, 1, 1);
            }
            else
            {
                targetingBoxSR.color = new Color(1, 1, 1, 0.3f);
            }
        }
        else
        {
            targetingBoxSR.enabled = false;
        }

        
        if (hoverDmgTxtTimer > 0) { hoverDmgTxtTimer -= Time.deltaTime; dmgHoverTxt.transform.parent.gameObject.SetActive(true); }
        else if (hoverDmgTxtTimer <= 0) { hoverDmgTxtTimer = 0; dmgHoverTxt.transform.parent.gameObject.SetActive(false); }
    }

    public void Attack(TimelineManager.TimelineEvent attackEvent)
    {
        if (player == null || !player.isActiveAndEnabled) { return; }
        player.StartCoroutine(player.ReactableEvent(attackEvent));

        if (myData.id == 5) { recluseGaurd = !recluseGaurd; } // if Recluse, toggle gaurd.
    }

    public void PrepareForNextRound()
    {
        UpdateVisuals();
    }

    public void TakeDamage(int damage)
    {
        anim.HurtAnim();

        //   ---Enemy spesific---
        // Recluse gaurd
        if (myData.id == 5 && recluseGaurd) { damage /= 4; if (damage < 1) { damage = 1; } }

        switch (damage)
        {
            case < 3: gAnim.StartCoroutine(gAnim.Shake(Vector3.right * 0.2f, 8f, 3f, -Vector3.one)); break;
            case < 5: gAnim.StartCoroutine(gAnim.Shake(Vector3.right * 0.4f, 8f, 3f, -Vector3.one)); break;
            case < 7: gAnim.StartCoroutine(gAnim.Shake(Vector3.right * 0.6f, 8f, 3f, -Vector3.one)); break;
            case < 10: gAnim.StartCoroutine(gAnim.Shake(Vector3.right * 1f, 8f, 3f, -Vector3.one)); break;
            case >= 10: gAnim.StartCoroutine(gAnim.Shake(Vector3.right * 1.2f, 8f, 3f, -Vector3.one)); break;
        }

        hp -= damage;

        if (damageIndicatorObj == null)
        {
            damageIndicatorObj = Instantiate(damageIndicatorPrefab, new Vector3(transform.position.x - 0.5f, transform.position.y, transform.position.z), Quaternion.identity);
            DamageIndicator damageIndicator = damageIndicatorObj.GetComponent<DamageIndicator>();
            damageIndicator.UpdateDamageIndicator(damage);
        }
        else
        {
            DamageIndicator damageIndicator = damageIndicatorObj.GetComponent<DamageIndicator>();
            damageIndicator.UpdateDamageIndicator(damage);
        }

        if (hp <= 0) { Die(); }
    }
    public void Die()
    {
        foreach(ParticleSystem ps in deathParticles) { ps.Play(); }
        particles.transform.parent = null;
        Destroy(particles, 8f);
        audioMan.PlaySound(6, AudioManager.SFXType.Effect, 1f, 1f);
        Destroy(gameObject, 0.01f);

        switch (myData.id)
        {
            case 9: FauxMoonSummon(10); break;
            case 10: FauxMoonSummon(11); break;
            case 11: FauxMoonSummon(12); break;
            case 12: FauxMoonSummon(13); break;
        }
    }

    public void UpdateHoverTxt(PlayerSkill skill)
    {
        hoverDmgTxtTimer = 0.01f;

        int actingDmg = skill.intensity;

        actingDmg = Mathf.CeilToInt((float)actingDmg * player.CalcBonusDmg(skill, this));
        float elementalMult = 1;
        elementalMult = ElementalMods.Modifier(skill.elementalType, this.elementalType);

        dmgHoverTxt.transform.parent.GetChild(1).gameObject.SetActive(false);
        dmgHoverTxt.transform.parent.GetChild(2).gameObject.SetActive(false);
        if (elementalMult > 1)
        {
            dmgHoverTxt.transform.parent.GetChild(1).gameObject.SetActive(true);
        }
        else if (elementalMult < 1)
        {
            dmgHoverTxt.transform.parent.GetChild(2).gameObject.SetActive(true);
        }

        foreach (ItemObject i in player.equippedItems)
        {
            switch (i.id)
            {
                case 1:
                    if (elementalMult > 1f)
                    {
                        elementalMult = ((elementalMult - 1) * 1.5f) + 1;
                    }
                    break;
            }
        }
        actingDmg = Mathf.CeilToInt((float)actingDmg * elementalMult);

        //   ---Enemy spesific---
        // Recluse gaurd
        if (myData.id == 5 && recluseGaurd) { actingDmg /= 4; if (actingDmg < 1) { actingDmg = 1; } }

        dmgHoverTxt.text = actingDmg.ToString();
    }

    // ---Enemy Spesific---
    public void ShamelessSummon()
    {
        player.gdm.enemySpawnMan.SpawnEnemyMidCombat(7);
    }
    public void FauxMoonSummon(int nextID)
    {
        player.gdm.enemySpawnMan.SpawnEnemyMidCombat(nextID);
    }
}
