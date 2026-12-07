using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomTransitionAnim : MonoBehaviour
{
    public BGParralax parralaxBG;
    public BGParralax nextParralaxBG;
    Animator anim;

    public bool transitionInProgress = false;
    float progress;

    private void Start()
    {
        anim = GetComponent<Animator>();
        transitionInProgress = false;
    }
    public void StartRoomTransition()
    {
        if (transitionInProgress) { return; }
        transitionInProgress = true;
        progress = 0f;

        StartCoroutine(TransitionAnim());
    }
    IEnumerator TransitionAnim()
    {
        parralaxBG.enabled = false;
        nextParralaxBG.enabled = false;

        transitionInProgress = false;
        yield return null;
    }
}
