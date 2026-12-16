using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpriteAnimator : MonoBehaviour
{
    public SpriteRenderer sr;
    PlayerActionManager player;
    TimelineManager timeline;
    public GeneralAnimator spriteGAnim;

    public List<Sprite> spriteList;

    int activeSprite;

    public float parryOverrideTimer = 0f;
    public float hitOverrideTimer = 0f;

    float xSway = 0f;
    float swayTimer = 0f;
    void Start()
    {
        player = GetComponent<PlayerActionManager>();
        timeline = GameObject.Find("Timeline").GetComponent<TimelineManager>();
        activeSprite = 0;
        sr.sprite = spriteList[0]; // set the sprite to idle.
    }
    // Called from player action manager
    public void UpdateVisuals(bool parryActive, bool parryLanded, bool perfectActive, bool perfectLanded)
    {
        activeSprite = 0;

        if (timeline.roomSelection.lastSelectedRoom == 1 || timeline.roomSelection.lastSelectedRoom == 2)
        { activeSprite = 12; }
        if (timeline.roomSelection.lastSelectedRoom == 4) { activeSprite = 13; }

        if (!timeline.combatPause && timeline.combatActive) { CheckTimeline(parryActive, parryLanded, perfectActive, perfectLanded); }
        else { parryOverrideTimer = 0; }

        sr.sprite = spriteList[activeSprite];

        if (player.gdm.gameState == GameDataManager.State.RoomSelection)
        {
            sr.sprite = spriteList[11]; //HangSprite;

            if (!player.gdm.settingsMan.paused)
            {
                //xSway
                swayTimer += Time.deltaTime;
                if (swayTimer > 2 * Mathf.PI) { swayTimer -= 2 * Mathf.PI; }
                xSway = Mathf.Sin(swayTimer) * 0.5f;

                //Vertical Position
                Vector3 flatCursorPos = new Vector3(xSway, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 0);
                spriteGAnim.transform.localPosition = Vector3.Lerp(spriteGAnim.transform.localPosition, flatCursorPos + (Vector3.up * 3.6f), Time.deltaTime * 5f);
                if (spriteGAnim.transform.localPosition.y < 0) { spriteGAnim.transform.localPosition = new Vector3(spriteGAnim.transform.localPosition.x, 0f, 0f); }
                if (spriteGAnim.transform.localPosition.y > 6.5f) { spriteGAnim.transform.localPosition = new Vector3(spriteGAnim.transform.localPosition.x, 6.5f, 0f); }
            }
        }
        else if (spriteGAnim.transform.localPosition != Vector3.zero)
        {
            sr.sprite = spriteList[11]; //HangSprite;
            spriteGAnim.StartCoroutine(spriteGAnim.GlideToPos(Vector3.zero, 0.1f, false));
            if (Vector3.Distance(spriteGAnim.transform.localPosition, Vector3.zero) < 0.05f) { spriteGAnim.ResetAll(); spriteGAnim.transform.localPosition = Vector3.zero; }
        }
    }
    // Am I about to attack, lets check the timeline!!!
    void CheckTimeline(bool parryActive, bool parryLanded, bool perfectActive, bool perfectLanded)
    {
        PlayerSkill nextSkill = null; int nextSkillIndex = 999999;
        PlayerSkill prevSkill = null; int prevSkillIndex = -1;
        foreach (TimelineManager.TimelineEvent tEvent in timeline.eventList)
        {
            if (tEvent.eventType == TimelineManager.EventType.PlayerAtk)
            {
                if ((tEvent.timelineIndex > timeline.eventIndex) && (tEvent.timelineIndex < nextSkillIndex) && tEvent.playerSkill.perfectable) { nextSkill = tEvent.playerSkill; nextSkillIndex = tEvent.timelineIndex; }
                if ((tEvent.timelineIndex < timeline.eventIndex) && (tEvent.timelineIndex > prevSkillIndex) && tEvent.playerSkill.perfectable) { prevSkill = tEvent.playerSkill; prevSkillIndex = tEvent.timelineIndex; }
            }
        }

        if (parryActive) { activeSprite = 2; }
        else if (player.curParryCooldownVisual > 0) { activeSprite = 1; }

        //WIP!! ADD PRIORITIES! ADD GETTING HIT! AND PARRIES!!!
        if (nextSkill != null)
        {
            float nextSkillTime = timeline.TimeFromIndex(nextSkillIndex);
            if (nextSkillTime - timeline.timePassed < nextSkill.prepTime / 4f) { activeSprite = 5; } //Attack Wind Up 2
            if (nextSkillTime - timeline.timePassed < nextSkill.prepTime / 2f) { activeSprite = 4; } //Attack Wind Up 1
        }
        if (prevSkill != null)
        {
            float prevSkillTime = timeline.TimeFromIndex(prevSkillIndex);
            if (timeline.timePassed - prevSkillTime < 0.1f && perfectLanded) { activeSprite = 6; } // Perfect Attack Active
            else if (timeline.timePassed - prevSkillTime < 0.15f) { activeSprite = 7; } // Attack Active
            else if (timeline.timePassed - prevSkillTime < 0.2f) { activeSprite = 8; } // Attack Follow Through 1
            else if (timeline.timePassed - prevSkillTime < 0.25f) { activeSprite = 9; } // Attack Follow Through 2
        }

        if (hitOverrideTimer > 0) { activeSprite = 10; hitOverrideTimer -= Time.deltaTime; }

        if (parryLanded || player.curParryCooldownVisual > player.curParryCooldown) { activeSprite = 3; parryOverrideTimer = 0.1f; }
        else if (parryOverrideTimer > 0) { activeSprite = 3; parryOverrideTimer -= Time.deltaTime; }

        if (timeline.roomSelection.lastSelectedRoom == 2)
        {
            if (activeSprite == 3 || (activeSprite >= 6 && activeSprite <= 9))
            {
                activeSprite = 13; //Hold anim 
            }
            else
            {
                activeSprite = 12; //Lean anim
            }
        }

    }
}
