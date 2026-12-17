using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillSelectionManager : MonoBehaviour
{
    [Header("References")]
    public List<SkillButton> skillButtons;
    public TextMeshProUGUI readout;
    public TextMeshProUGUI inventoryReadout;
    public TextMeshProUGUI energyText;
    PlayerActionManager player;
    TargetingArrow tarArrow;
    AudioManager audioMan;
    public List<Sprite> skillSprites;
    public List<Sprite> skillSpritesHover;
    public List<Sprite> skillElements;
    public GameObject enemyHealthbar;
    public SpriteRenderer enemyType;
    public Sprite[] typeSprites;
    public Slider enemyHealth;
    public TextMeshProUGUI enemyHPText, enemyMHPText;
    Enemy previousEnemy;
    bool enemyHPBarChanged = false;
    GameDataManager gdm;

    [Header("Functional")]
    public float hoverXOffset; // how much should the skill buttons shift when selected?
    List<float> hoverProgress; // individual timers for each skill button to track how much it has been hovered over.
    List<Vector3> initialPos; // all of the skill buttons initial pos
    public List<ReadoutOnHover> readoutObjects;
    public int targetingSkill = -1;

    private void Awake()
    {
        gdm = GameObject.Find("GameDataManager").GetComponent<GameDataManager>();
        gdm.skillSelectionMan = this;
        player = GameObject.Find("Player").GetComponent<PlayerActionManager>();
        tarArrow = GetComponentInChildren<TargetingArrow>();
        audioMan = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        hoverProgress = new List<float>();
        initialPos = new List<Vector3>();
        foreach(SkillButton button in skillButtons)
        {
            hoverProgress.Add(0f);
            initialPos.Add(button.transform.localPosition);
        }
    }

    void Update()
    {
        // If it isn't currently time to be selecting skills, make sure that no skill is currently trying to find a target.
        if (gdm.gameState != GameDataManager.State.TurnBasedCombat) { targetingSkill = -1; }

        // Make sure that player doesn't target an enemy without the conditionals below.
        if (player.targetedEnemy != null) { player.targetedEnemy.isTargeted = false; }
        player.targetedEnemy = null;

        bool hovering = false;
        player.timeline.StopPreviewSkillBlock();
        for (int i = 0; i < skillButtons.Count; i++)
        {
            if (targetingSkill == -1)
            {
                if (IsTouchingMouse(skillButtons[i].gameObject))
                {
                    hovering = true;
                    hoverProgress[i] += Time.deltaTime * 12;
                    readout.text = player.equippedSkills[i].skillDescription;
                    player.PreviewSkill(i);

                    if (player.equippedSkills[i].target == PlayerSkill.TargetType.AllEnemies)
                    {
                        foreach (Enemy enemyScript in player.timeline.activeEnemies)
                        {
                            enemyScript.UpdateHoverTxt(player.equippedSkills[i]);
                        }
                    }
                }
                else
                {
                    hoverProgress[i] -= Time.deltaTime * 24;
                }
            }
            else
            {
                if (targetingSkill == i) { player.PreviewSkill(i); }
                hoverProgress[i] -= Time.deltaTime * 24;
            }
            hoverProgress[i] = Mathf.Clamp(hoverProgress[i], 0f, 1f);
        }
        bool targetHovering = false;
        if (!hovering)
        {
            foreach (ReadoutOnHover readoutObj in readoutObjects)
            {
                readoutObj.isHoveredOver = false;
                if (IsTouchingMouse(readoutObj.gameObject))
                {
                    readoutObj.isHoveredOver = true;
                    hovering = true;

                    //Debug.Log(readoutObj.transform.gameObject.name);
                    if (readoutObj.transform.gameObject.name == "InventoryItem(Clone)" && player.timeline.camGlide.isUp)
                    {
                        inventoryReadout.transform.parent.parent.gameObject.SetActive(true);
                        inventoryReadout.text = readoutObj.readoutText;
                    }
                    else
                    {
                        inventoryReadout.transform.parent.parent.gameObject.SetActive(false);
                        readout.text = readoutObj.readoutText;
                    }

                    if (readoutObj.transform.parent.TryGetComponent<Enemy>(out Enemy hoveredEnemy) && (!enemyHPBarChanged || hoveredEnemy != previousEnemy) && gdm.gameState == GameDataManager.State.TurnBasedCombat)
                    {
                        enemyHealthbar.SetActive(true);

                        enemyHealth.maxValue = hoveredEnemy.mhp;
                        enemyHealth.value = hoveredEnemy.hp;
                        enemyMHPText.text = hoveredEnemy.mhp.ToString();
                        enemyHPText.text = hoveredEnemy.hp.ToString();

                        switch (hoveredEnemy.elementalType)
                        {
                            case ElementalTypes.Power:
                                enemyType.sprite = typeSprites[0];
                                break;
                            case ElementalTypes.Money:
                                enemyType.sprite = typeSprites[1];
                                break;
                            case ElementalTypes.Fame:
                                enemyType.sprite = typeSprites[2];
                                break;
                            case ElementalTypes.Corruption:
                                enemyType.sprite = typeSprites[3];
                                break;
                            case ElementalTypes.Purity:
                                enemyType.sprite = typeSprites[4];
                                break;
                        }

                        enemyHPBarChanged = true;
                        previousEnemy = hoveredEnemy;
                    }

                    if (targetingSkill != -1 && readoutObj.transform.parent.TryGetComponent<Enemy>(out Enemy enemyScript) && player.timeline.activeEnemies.Contains(enemyScript))
                    {
                        if (player.targetedEnemy != null) { player.targetedEnemy.isTargeted = false; }
                        player.targetedEnemy = enemyScript;
                        enemyScript.isTargeted = true;
                        targetHovering = true;

                        if (player.equippedSkills[targetingSkill].target == PlayerSkill.TargetType.SingleEnemy)
                        {
                            enemyScript.UpdateHoverTxt(player.equippedSkills[targetingSkill]);
                        }

                        if (Input.GetMouseButtonDown(0))
                        {
                            player.AttemptUseSkill(targetingSkill);
                            StartTargetingSkill(-1);

                            //Tutorial checking stuff
                            if (player.gdm.tutorialMan.activeTutorial == 0 && gdm.tutorialMan.waitingFor == 2) { gdm.tutorialMan.progress++; }

                            break;
                        }
                    }
                }
            }

            if (!targetHovering && Input.GetMouseButtonDown(0) && !gdm.settingsMan.paused) { StartTargetingSkill(-1); }

            if (!hovering && enemyHPBarChanged)
            {
                enemyHealthbar.SetActive(false);
                enemyHPBarChanged = false;
            }

        }
        if (!hovering) { readout.text = "..."; inventoryReadout.text = "..."; }

        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        tarArrow.gameObject.SetActive(targetingSkill > -1);

        for (int i = 0; i < skillButtons.Count; i++)
        {
            SkillButton btn = skillButtons[i];

            btn.skillText.text = player.equippedSkills[i].skillName;
            btn.energyCost.text = player.equippedSkills[i].cost.ToString();

            int element = player.equippedSkills[i].elementalType.GetHashCode();
            btn.elementIcon.sprite = skillElements[element];
            btn.img.sprite = skillSprites[element];

            if (gdm.gameState != GameDataManager.State.RewardSelection)
            {
                if (player.equippedSkills[i].cost > player.energy || player.equippedSkills[i].prepTime > (player.timeline.combatTime - player.timeSpent))
                { btn.GetComponentInChildren<Button>().interactable = false; btn.energyIcon.SetActive(false); }
                else
                { btn.GetComponentInChildren<Button>().interactable = true; btn.energyIcon.SetActive(true); }
            }

            if (targetingSkill == i) 
            { 
                hoverProgress[i] = 1;
                tarArrow.transform.position = btn.elementIcon.transform.position;
            }

            btn.transform.localPosition = initialPos[i] + Vector3.right * (hoverXOffset * hoverProgress[i]);
        }

        energyText.text = player.energy.ToString();
    }

    public void StartTargetingSkill(int skillSlot)
    {
        targetingSkill = -1; player.targetedEnemy = null;
        audioMan.PlaySound(1, AudioManager.SFXType.UI, 1f, 1f);
        if (skillSlot == -1) { return; }

        if (!player.isSkillUseable(skillSlot)) 
        {
            audioMan.PlaySound(2, AudioManager.SFXType.UI, 0.5f, 1f);
            return; 
        }

        switch (player.equippedSkills[skillSlot].target)
        {
            case PlayerSkill.TargetType.Self: player.AttemptUseSkill(skillSlot); break;
            case PlayerSkill.TargetType.AllEnemies: player.AttemptUseSkill(skillSlot); break;
            case PlayerSkill.TargetType.SingleEnemy: targetingSkill = skillSlot; break;
        }

        //Tutorial checking stuff
        if (player.gdm.tutorialMan.activeTutorial == 0 && gdm.tutorialMan.waitingFor == 1) { gdm.tutorialMan.progress++; }
    }

    public bool IsTouchingMouse(GameObject g)
    {
        if (gdm.settingsMan.paused) { return false; }

        Vector2 point = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        return g.GetComponent<Collider2D>().OverlapPoint(point);
    }
}
