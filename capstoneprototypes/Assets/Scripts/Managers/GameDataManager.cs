using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameDataManager : MonoBehaviour
{
    [Header("Functional")]
    public List<ItemObject> itemData;
    public List<PlayerSkill> startingSkills;
    public DataList dl;
    public enum State { StartGame, StartCombat, TurnBasedCombat, RealTimeCombat, CombatEnd, RewardSelection, RoomSelection, GameOver, Shop, Tutorial, Event, ThanksForPlaying}
    public State gameState = State.StartGame;
    public int areaID; // The ID number of the current area, since we only have suburbia rn, this should only ever be 0.

    [Header("References")]
    public PlayerActionManager player;
    public TimelineManager timeline;
    public AudioManager audioMan;
    public EnemySpawnManager enemySpawnMan;
    public RoomSelection roomSelection;
    public RewardManager rewardManager;
    public ShopManager shopManager;
    public CameraGlide camGlide;
    public TutorialManager tutorialMan;
    public EventManager eventMan;
    public InventoryManager inventory;
    public SkillSelectionManager skillSelectionMan;
    public GameSettings settingsMan;
    public GameObject thanksForPlayingScreen;

    private void Awake()
    {
        itemData = new List<ItemObject>();
        itemData.AddRange(Resources.LoadAll<ItemObject>("Items"));
    }

    private void Start()
    {
        for (int i = 0; i < startingSkills.Count; i++)
        {
            if (startingSkills[i] == null)
            {
                startingSkills[i] = dl.allPlayerSkills[i];
            }
        }

        if (tutorialMan.CheckTutorial())
        {
            //Start with a tutorial
            ChangeState(State.Tutorial);
        }
        else
        {
            //Start normally
            ChangeState(State.StartGame);
        }
    }

    public void ChangeState(State newState)
    {
        gameState = newState;
        switch (gameState)
        {
            case State.StartGame: 
                player.equippedSkills = startingSkills; //Equip the player
                audioMan.PlayAmbiance(1, 0.5f, 1); // Start playing the ambience
                ChangeState(State.RoomSelection); // Open up room selection
                break;
            case State.StartCombat:
                timeline.StartCombat();
                player.ChangeInventoryOffset(-17);
                player.statusEffectStartPos.gameObject.SetActive(true);
                if (roomSelection.lastSelectedRoom != 1 && roomSelection.lastSelectedRoom != 2 && roomSelection.lastSelectedRoom != 4)
                {
                    if (roomSelection.lastSelectedRoom == 0)
                    {
                        audioMan.StopMusic();
                        audioMan.PlayMusic(6, 0.6f, 1); // Start playing the Music
                    }
                    else
                    {
                        audioMan.StopMusic();
                        audioMan.PlayMusic(5, 0.6f, 1); // Start playing the Music
                    }
                }
                break;
            case State.TurnBasedCombat:
                inventory.ChangeInventoryUI(true);
                break;
            case State.RealTimeCombat:
                inventory.ChangeInventoryUI(false);
                break;
            case State.CombatEnd:
                inventory.ChangeInventoryUI(true);
                ChangeState(State.RewardSelection);
                player.statusEffectStartPos.gameObject.SetActive(false);
                break;
            case State.RewardSelection:
                audioMan.StopMusic();
                audioMan.PlayMusic(2, 0.6f, 1); // Start playing the music
                rewardManager.RandomizeRewards();
                camGlide.isUp = false;
                player.ChangeInventoryOffset(-17);
                break;
            case State.RoomSelection:
                audioMan.StopMusic();
                audioMan.PlayMusic(2, 0.6f, 1); // Start playing the Music
                camGlide.isUp = true;
                player.ChangeInventoryOffset(23);
                break;
            case State.GameOver:
                audioMan.StopMusic();
                audioMan.PlayMusic(3, 0.6f, 1); // Start playing the Music
                player.gameOverAnim.PlayAnim();
                break;
            case State.Shop:
                audioMan.StopMusic();
                audioMan.PlayMusic(4, 0.6f, 1); // Start playing the Music
                shopManager.gameObject.SetActive(true);
                shopManager.StartShop();
                player.ChangeInventoryOffset(-17);
                break;
            case State.Tutorial:
                player.equippedSkills = startingSkills; //Equip the player
                audioMan.PlayAmbiance(0, 0.5f, 1); // Start playing the ambience
                ChangeState(State.RoomSelection); // Open up room selection
                break;
            case State.Event:
                camGlide.isUp = true;
                player.ChangeInventoryOffset(23);
                break;
            case State.ThanksForPlaying:
                camGlide.isUp = true;
                thanksForPlayingScreen.SetActive(true);
                audioMan.StopMusic();
                audioMan.PlayMusic(2, 0.6f, 1); // Start playing the Music
                break;
        }
    }

    private void Update()
    {
        UIUpdate();
    }

    void UIUpdate()
    {
        roomSelection.gameObject.SetActive(gameState == State.RoomSelection && !roomSelection.bufferActive);
        rewardManager.gameObject.SetActive(gameState == State.RewardSelection);
        shopManager.gameObject.SetActive(gameState == State.Shop);
    }

    public void QuitToDesktop()
    {
        Application.Quit();
    }
    public void QuitToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ContinueEndless()
    {
        ChangeState(State.RoomSelection);
        thanksForPlayingScreen.SetActive(false);
    }
}
