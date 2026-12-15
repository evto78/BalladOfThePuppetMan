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
    public enum State { StartGame, StartCombat, TurnBasedCombat, RealTimeCombat, CombatEnd, RewardSelection, RoomSelection, GameOver, Shop, Tutorial, Event}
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
                audioMan.PlayAmbiance(1, 1, 1); // Start playing the ambience
                ChangeState(State.RoomSelection); // Open up room selection
                break;
            case State.StartCombat:
                timeline.StartCombat();
                player.ChangeInventoryOffset(-17);
                player.statusEffectStartPos.gameObject.SetActive(true);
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
                rewardManager.RandomizeRewards();
                camGlide.isUp = false;
                player.ChangeInventoryOffset(-17);
                break;
            case State.RoomSelection:
                camGlide.isUp = true;
                player.ChangeInventoryOffset(23);
                break;
            case State.GameOver:
                player.gameOverAnim.PlayAnim();
                break;
            case State.Shop:
                shopManager.gameObject.SetActive(true);
                shopManager.StartShop();
                player.ChangeInventoryOffset(-17);
                break;
            case State.Tutorial:
                player.equippedSkills = startingSkills; //Equip the player
                audioMan.PlayAmbiance(0, 1, 1); // Start playing the ambience
                ChangeState(State.RoomSelection); // Open up room selection
                break;
            case State.Event:
                camGlide.isUp = true;
                player.ChangeInventoryOffset(23);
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
}
