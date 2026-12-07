using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CentipedeBodySegmentAnimator : MonoBehaviour
{
    RoomTransitionAnim roomTransitionAnim;
    public Transform bg;
    public Transform nextbg;

    public Transform frontHead;
    public Transform backHead;
    public Transform segmentHolder;
    List<Transform> segments = new List<Transform>();
    private void Start()
    {
        roomTransitionAnim = GetComponentInParent<RoomTransitionAnim>();
        segments = new List<Transform>();
        for (int i = 0; i < segmentHolder.childCount; i++)
        {
            segments.Add(segmentHolder.GetChild(i));
        }

        frontHead.gameObject.SetActive(false);
        backHead.gameObject.SetActive(false);
        segmentHolder.gameObject.SetActive(false);
    }
    void Update()
    {
        if (roomTransitionAnim.transitionInProgress)
        {
            frontHead.gameObject.SetActive(true);
            backHead.gameObject.SetActive(true);
            segmentHolder.gameObject.SetActive(true);

            frontHead.position = bg.position + new Vector3(9.7f, -2f, 0);
            backHead.position = nextbg.position + new Vector3(-9.7f, -2f, 0);

            Vector3 newPos;
            for (int i = 0; i < segments.Count; i++)
            {
                float yOffset = 0f;
                if (i % 4f == 0) { yOffset = -0.1f; }
                else if (i % 2f == 0) { yOffset = 0.1f; }

                newPos = new Vector3(
                    Mathf.Lerp(frontHead.position.x, backHead.position.x, (float)i / segments.Count),
                    frontHead.position.y + yOffset,
                    0);

                segments[i].position = newPos;
            }
        }
        else
        {
            frontHead.gameObject.SetActive(false);
            backHead.gameObject.SetActive(false);
            segmentHolder.gameObject.SetActive(false);
        }
    }
}
