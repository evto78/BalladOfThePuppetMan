using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomSelection : MonoBehaviour
{
    public List<Sprite> roomIcons;
    public List<Sprite> selectedRoomIcons;
    public List<int> roomWeights;
    public Sprite thoughtBubbleSprite;
    public Sprite selectedThoughtBubbleSprite;
    public List<SpriteRenderer> optionSprites;
    public Sprite sunIcon;
    public Sprite moonIcon;
    public List<SpriteRenderer> timeIcons;
    public List<Vector3> paths = new List<Vector3>();
    public int distance;
    public int tutorialDistance;
    GameDataManager gdm;
    public RoomTransitionAnim roomTransitionAnim;
    public int lastSelectedRoom;
    Transform enemySpawnPositions;

    public SpriteRenderer whatHappensNextSR;
    public List<Sprite> whatHappensSprites;
    void Start()
    {
        gdm = GameObject.Find("GameDataManager").GetComponent<GameDataManager>();
        enemySpawnPositions = gdm.enemySpawnMan.transform.GetChild(0);

        distance = 0;
        paths = new List<Vector3>();

        tutorialDistance = 0;
        if (gdm.tutorialMan.CheckTutorial())
        {
            GenerateTutorialPaths();
        }
        else
        {
            GeneratePaths();
        }

        DisplayPaths();
    }
    void GeneratePaths()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector3 newPath; 

            if (paths.Count > 12 + tutorialDistance)
            {
                //Past the boss encounter, just place random event rooms as a placeholder
                newPath = new Vector3(-5.1f, 1.1f, -5.1f);
                if (Random.Range(0, 2) == 0) { newPath = new Vector3(newPath.x, -newPath.y, newPath.z); }
            }
            else if (paths.Count == 12 + tutorialDistance) 
            {
                //Force the boss encounter on the 6th room
                newPath = new Vector3(-0.1f, 0.1f, -0.1f);
            }
            else if (paths.Count == 4 + tutorialDistance || paths.Count == 8 + tutorialDistance)
            {
                //Always place a shop, heal, and random room on the 4th and 8th room
                newPath = new Vector3(2.1f, 1.1f, 4.1f);
                if (Random.Range(0, 2) == 0) { newPath = new Vector3(-newPath.x, newPath.y, newPath.z); }
                if (Random.Range(0, 2) == 0) { newPath = new Vector3(newPath.x, -newPath.y, newPath.z); }
                if (Random.Range(0, 2) == 0) { newPath = new Vector3(newPath.x, newPath.y, -newPath.z); }
            }
            else
            {
                //For all other rooms, pick a random, NONBOSS room
                newPath = new Vector3(ReturnRandomWeightedRoom() + 0.1f, ReturnRandomWeightedRoom() + 0.1f, ReturnRandomWeightedRoom() + 0.1f);
                if (Random.Range(0, 2) == 0) { newPath = new Vector3(-newPath.x, newPath.y, newPath.z); }
                if (Random.Range(0, 2) == 0) { newPath = new Vector3(newPath.x, -newPath.y, newPath.z); }
                if (Random.Range(0, 2) == 0) { newPath = new Vector3(newPath.x, newPath.y, -newPath.z); }
            }

            //newPath = new Vector3(-0.1f, 0.1f, -0.1f);

            paths.Add(newPath);
        }
    }
    void GenerateTutorialPaths()
    {
        //Generate a preset tutorial path, surrounded by "Null" rooms that can't be selected.
        paths = new List<Vector3>();

        paths.Add(new Vector3(-5.1f, 3.1f, -5.1f)); //Combat
        paths.Add(new Vector3(-5.1f, 2.1f, -5.1f)); //Heal
        paths.Add(new Vector3(-5.1f, 4.1f, -5.1f)); //Shop
        paths.Add(new Vector3(-5.1f, 3.1f, -5.1f)); //Combat
        paths.Add(new Vector3(-5.1f, 3.1f, -5.1f)); //Combat
        tutorialDistance = 5;

        //Generate the rest of the rooms normally
        GeneratePaths();

    }
    int ReturnRandomWeightedRoom()
    {
        int selectedRoom = 1;

        int totalWeight = 0;
        foreach (int w in roomWeights) { totalWeight += w; }

        selectedRoom = Random.Range(1, totalWeight+1);
        int accumulatedWeight = 0;
        for (int i = 0; i < roomWeights.Count; i++)
        {
            accumulatedWeight += roomWeights[i];
            if (selectedRoom <= accumulatedWeight) { selectedRoom = i; break; }
        }

        return selectedRoom;
    }
    void DisplayPaths()
    {
        if (paths[distance].x < 0) { timeIcons[0].sprite = moonIcon; } else { timeIcons[0].sprite = sunIcon; }
        if (paths[distance].y < 0) { timeIcons[1].sprite = moonIcon; } else { timeIcons[1].sprite = sunIcon; }
        if (paths[distance].z < 0) { timeIcons[2].sprite = moonIcon; } else { timeIcons[2].sprite = sunIcon; }

        whatHappensNextSR.sprite = whatHappensSprites[0];

        if (IsTouchingMouse(optionSprites[0].gameObject) && !gdm.settingsMan.paused)
        { optionSprites[0].sprite = selectedThoughtBubbleSprite; optionSprites[0].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = selectedRoomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance].x))]; whatHappensNextSR.sprite = whatHappensSprites[1 + Mathf.Abs(Mathf.RoundToInt(paths[distance].x))]; }
        else { optionSprites[0].sprite = thoughtBubbleSprite; optionSprites[0].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance].x))]; }

        if (IsTouchingMouse(optionSprites[1].gameObject) && !gdm.settingsMan.paused)
        { optionSprites[1].sprite = selectedThoughtBubbleSprite; optionSprites[1].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = selectedRoomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance].y))]; whatHappensNextSR.sprite = whatHappensSprites[1 + Mathf.Abs(Mathf.RoundToInt(paths[distance].y))]; }
        else { optionSprites[1].sprite = thoughtBubbleSprite; optionSprites[1].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance].y))]; }

        if (IsTouchingMouse(optionSprites[2].gameObject) && !gdm.settingsMan.paused)
        { optionSprites[2].sprite = selectedThoughtBubbleSprite; optionSprites[2].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = selectedRoomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance].z))]; whatHappensNextSR.sprite = whatHappensSprites[1 + Mathf.Abs(Mathf.RoundToInt(paths[distance].z))]; }
        else { optionSprites[2].sprite = thoughtBubbleSprite; optionSprites[2].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance].z))]; }

        //NEXT display 1
        if (paths[distance + 1].x < 0) { timeIcons[3].sprite = moonIcon; } else { timeIcons[3].sprite = sunIcon; }
        if (paths[distance + 1].y < 0) { timeIcons[4].sprite = moonIcon; } else { timeIcons[4].sprite = sunIcon; }
        if (paths[distance + 1].z < 0) { timeIcons[5].sprite = moonIcon; } else { timeIcons[5].sprite = sunIcon; }

        
        optionSprites[3].sprite = thoughtBubbleSprite; optionSprites[3].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance + 1].x))];
        optionSprites[4].sprite = thoughtBubbleSprite; optionSprites[4].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance + 1].y))];
        optionSprites[5].sprite = thoughtBubbleSprite; optionSprites[5].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance + 1].z))];

        //NEXT display 2
        if (paths[distance + 2].x < 0) { timeIcons[6].sprite = moonIcon; } else { timeIcons[6].sprite = sunIcon; }
        if (paths[distance + 2].y < 0) { timeIcons[7].sprite = moonIcon; } else { timeIcons[7].sprite = sunIcon; }
        if (paths[distance + 2].z < 0) { timeIcons[8].sprite = moonIcon; } else { timeIcons[8].sprite = sunIcon; }


        optionSprites[6].sprite = thoughtBubbleSprite; optionSprites[6].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance + 2].x))];
        optionSprites[7].sprite = thoughtBubbleSprite; optionSprites[7].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance + 2].y))];
        optionSprites[8].sprite = thoughtBubbleSprite; optionSprites[8].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance + 2].z))];

        //NEXT display 3
        if (paths[distance + 3].x < 0) { timeIcons[9].sprite = moonIcon; } else { timeIcons[9].sprite = sunIcon; }
        if (paths[distance + 3].y < 0) { timeIcons[10].sprite = moonIcon; } else { timeIcons[10].sprite = sunIcon; }
        if (paths[distance + 3].z < 0) { timeIcons[11].sprite = moonIcon; } else { timeIcons[11].sprite = sunIcon; }


        optionSprites[9].sprite = thoughtBubbleSprite; optionSprites[9].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance + 3].x))];
        optionSprites[10].sprite = thoughtBubbleSprite; optionSprites[10].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance + 3].y))];
        optionSprites[11].sprite = thoughtBubbleSprite; optionSprites[11].transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = roomIcons[Mathf.Abs(Mathf.RoundToInt(paths[distance + 3].z))];
    }
    public bool IsTouchingMouse(GameObject g)
    {
        if (gdm.settingsMan.paused) { return false; }

        Vector2 point = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        return g.GetComponent<Collider2D>().OverlapPoint(point);
    }
    void Update()
    {
        DisplayPaths();

        if (Input.GetMouseButtonDown(0) && !gdm.settingsMan.paused)
        {
            if (IsTouchingMouse(optionSprites[0].gameObject) && !bufferActive) { SelectRoom(0); }
            else if (IsTouchingMouse(optionSprites[1].gameObject) && !bufferActive) { SelectRoom(1); }
            else if (IsTouchingMouse(optionSprites[2].gameObject) && !bufferActive) { SelectRoom(2); }
        }
    }
    void SelectRoom(int option)
    {
        //Go to the selected room!
        float roomData = paths[distance].x;
        switch (option)
        {
            case 0: roomData = paths[distance].x; break;
            case 1: roomData = paths[distance].y; break;
            case 2: roomData = paths[distance].z; break;
        }
        lastSelectedRoom = Mathf.Abs(Mathf.RoundToInt(roomData));

        if (lastSelectedRoom == 5) { return; } //NULL, Dont allow this room to be selected.
        else if (lastSelectedRoom == 1) //Random event room, see if it rolled to be something else instead...
        {
            // ~70% chance of a random event room, elsewise random chance for another random room.
            int rand = Random.Range(0, 100);
            if (rand > 35)
            {
                //It remains a event room.
            }
            else if (rand > 30) { lastSelectedRoom = 6; } //Elite room instead
            else if (rand > 20) { lastSelectedRoom = 2; } //Heal room instead
            else if (rand > 10) { lastSelectedRoom = 3; } //Combat room instead
            else { lastSelectedRoom = 4; } //Shop room instead
        }

        TransitionBufferStart(roomData, lastSelectedRoom);
    }
    public bool bufferActive = false;
    void TransitionBufferStart (float roomData, int roomType)
    {
        bufferActive = true;

        //Run what should happen for this room BEFORE the transition.
        switch (Mathf.Abs(Mathf.RoundToInt(roomType)))
        {
            case 0: BeforeBossRoom(); break;
            case 1: BeforeEventRoom(); break;
            case 2: BeforeHealRoom(); break;
            case 3: BeforeCombatRoom(); break;
            case 4: BeforeShopRoom(); break;
            case 6: BeforeEliteRoom(); break;
        }

        roomTransitionAnim.StartRoomTransition();
    }
    public void TransitionOver()
    {
        //Run what should happen for this room AFTER the transition.
        switch (Mathf.Abs(Mathf.RoundToInt(lastSelectedRoom)))
        {
            case 0: BossRoom(); break;
            case 1: EventRoom(); break;
            case 2: HealRoom(); break;
            case 3: CombatRoom(); break;
            case 4: ShopRoom(); break;
            case 6: EliteRoom(); break;
        }

        //Play the tutorials for the room, if tutorial is active
        if (tutorialDistance != 0)
        {
            gdm.tutorialMan.PlayTutorial(distance);
        }

        distance++;

        if (distance >= paths.Count - 5)
        {
            GeneratePaths();
        }

        DisplayPaths();

        bufferActive = false;
    }

    public void BeforeBossRoom()
    {
        //Make enemy spawn points move with the next background.
        enemySpawnPositions.SetParent(roomTransitionAnim.nextParralaxBG.transform.GetChild(0));
        enemySpawnPositions.localPosition = new Vector3(0f, enemySpawnPositions.localPosition.y, 0f);

        gdm.enemySpawnMan.SpawnEncounter(6); //Run encounter 6, which is the tonguetwister boss encounter.
    }
    public void BossRoom()
    {
        //Bring enemy spawn points back to their normal position.
        enemySpawnPositions.SetParent(gdm.enemySpawnMan.transform);
        enemySpawnPositions.localPosition = Vector3.zero;

        gdm.ChangeState(GameDataManager.State.StartCombat);
    }

    public void BeforeEventRoom()
    {

    }
    public void EventRoom()
    {
        gdm.ChangeState(GameDataManager.State.Event);
        gdm.eventMan.StartEvent(Random.Range(0, gdm.eventMan.eventObjects.Count));
    }

    public void BeforeHealRoom()
    {
        //Make enemy spawn points move with the next background.
        enemySpawnPositions.SetParent(roomTransitionAnim.nextParralaxBG.transform.GetChild(0));
        enemySpawnPositions.localPosition = new Vector3(0f, enemySpawnPositions.localPosition.y, 0f);

        gdm.enemySpawnMan.SpawnEncounter(10); //Run encounter 10, wich is Gurby.
    }
    public void HealRoom()
    {
        //Bring enemy spawn points back to their normal position.
        enemySpawnPositions.SetParent(gdm.enemySpawnMan.transform);
        enemySpawnPositions.localPosition = Vector3.zero;

        gdm.ChangeState(GameDataManager.State.StartCombat);
    }

    public void BeforeCombatRoom()
    {
        //Make enemy spawn points move with the next background.
        enemySpawnPositions.SetParent(roomTransitionAnim.nextParralaxBG.transform.GetChild(0));
        enemySpawnPositions.localPosition = new Vector3(0f, enemySpawnPositions.localPosition.y, 0f);

        if (tutorialDistance != 0 && distance < 5)
        {
            switch (distance)
            {
                case 0: gdm.enemySpawnMan.SpawnEncounter(11); break; //Tutorial, Single shameling.
                case 3: gdm.enemySpawnMan.SpawnEncounter(2); break; //Tutorial, shameling and shamefool.
                case 4: gdm.enemySpawnMan.SpawnEncounter(1); break; //Tutorial, shameling and new year.
            }
        }
        else
        {
            gdm.enemySpawnMan.SpawnRandomEncounter();
        }
    }
    public void CombatRoom()
    {
        //Bring enemy spawn points back to their normal position.
        enemySpawnPositions.SetParent(gdm.enemySpawnMan.transform);
        enemySpawnPositions.localPosition = Vector3.zero;

        gdm.ChangeState(GameDataManager.State.StartCombat);
    }

    public void BeforeShopRoom()
    {

    }
    public void ShopRoom()
    {
        gdm.ChangeState(GameDataManager.State.Shop);
    }

    public void BeforeEliteRoom()
    {
        //Make enemy spawn points move with the next background.
        enemySpawnPositions.SetParent(roomTransitionAnim.nextParralaxBG.transform.GetChild(0));
        enemySpawnPositions.localPosition = new Vector3(0f, enemySpawnPositions.localPosition.y, 0f);

        //Pick the elite encounter ( !!!needs to be manually updated!!! )
        switch (Random.Range(0, 2))
        {
            case 0: gdm.enemySpawnMan.SpawnEncounter(13); break;
            case 1: gdm.enemySpawnMan.SpawnEncounter(15); break;
        }
    }
    public void EliteRoom()
    {
        //Bring enemy spawn points back to their normal position.
        enemySpawnPositions.SetParent(gdm.enemySpawnMan.transform);
        enemySpawnPositions.localPosition = Vector3.zero;

        gdm.ChangeState(GameDataManager.State.StartCombat);
    }
}
