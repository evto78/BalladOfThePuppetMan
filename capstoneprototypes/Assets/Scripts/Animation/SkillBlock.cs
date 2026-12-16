using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillBlock : MonoBehaviour
{
    public Transform leftBorder;
    public Transform rightBorder;
    public Transform middleSegment;

    List<SpriteRenderer> srs;
    PlayerActionManager player;
    TimelineManager.TimelineEvent representedEvent;
    GeneralAnimator gAnim;

    bool isHoveredOver;
    float hoverTime;
    public Color idleColor;
    public Color hoverColor;
    public Color invalidColor;
    public bool invalidPlacement;

    private void Awake()
    {
        gAnim = GetComponent<GeneralAnimator>();
        player = GameObject.Find("Player").GetComponent<PlayerActionManager>();
        srs = new List<SpriteRenderer>();
        srs.AddRange(GetComponentsInChildren<SpriteRenderer>());
        hoverTime = 0f;
    }

    public void SetUpBlock(Vector3 initialPos, Vector3 endPos, TimelineManager.TimelineEvent tEvent, bool isInvalid)
    {
        invalidPlacement = isInvalid;
        foreach (SpriteRenderer sr in srs)
        {
            if (invalidPlacement)
            {
                sr.color = invalidColor;
            }
            else
            {
                sr.color = Color.Lerp(idleColor, hoverColor, hoverTime);
            }
        }

        representedEvent = tEvent;

        transform.localPosition = initialPos;
        float relEnd = endPos.x - initialPos.x;
        rightBorder.transform.localPosition = new Vector3(relEnd, rightBorder.transform.localPosition.y, 0);
        middleSegment.transform.localPosition = new Vector3(relEnd / 2f, middleSegment.transform.localPosition.y, 0);
        middleSegment.transform.localScale = new Vector3((relEnd * 10f)-40f, middleSegment.transform.localScale.y, middleSegment.transform.localScale.z);
    }

    private void Update()
    {
        if (invalidPlacement && Input.GetMouseButtonDown(0) && !player.gdm.settingsMan.paused) { gAnim.StartCoroutine(gAnim.Shake(Vector3.up/4f,6f,6f,-Vector3.one)); }

        isHoveredOver = IsTouchingMouse(gameObject);

        if (isHoveredOver) { hoverTime += Time.deltaTime * 10f; }
        else { hoverTime -= Time.deltaTime * 10f; }
        hoverTime = Mathf.Clamp(hoverTime, 0f, 1f);

        foreach (SpriteRenderer sr in srs)
        {
            if (invalidPlacement)
            {
                sr.color = invalidColor;
            }
            else
            {
                sr.color = Color.Lerp(idleColor, hoverColor, hoverTime);
            }
        }

        if (isHoveredOver && Input.GetMouseButtonUp(0) && representedEvent != null && !player.gdm.settingsMan.paused) 
        { 
            player.AttemptRemoveSkill(representedEvent);

            //Tutorial checking stuff
            if (player.gdm.tutorialMan.activeTutorial == 0 && player.gdm.tutorialMan.waitingFor == 3) { player.gdm.tutorialMan.progress++; }
        }
    }

    public bool IsTouchingMouse(GameObject g)
    {
        if (player.gdm.settingsMan.paused) { return false; }

        Vector2 point = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        return g.GetComponentInChildren<Collider2D>().OverlapPoint(point);
    }
}
