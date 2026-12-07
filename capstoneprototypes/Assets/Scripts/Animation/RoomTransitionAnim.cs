using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomTransitionAnim : MonoBehaviour
{
    public GameObject perspectiveCam;
    public GameObject backstage;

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
        parralaxBG.forceNormal = true;
        nextParralaxBG.forceNormal = true;

        perspectiveCam.SetActive(true);
        backstage.SetActive(true);

        anim.SetTrigger("Start");

        progress = 2.25f; // <- the length in seconds of the transition animation
        while(progress > 0) 
        {
            progress -= Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        perspectiveCam.SetActive(false);
        backstage.SetActive(true);

        transitionInProgress = false;
        parralaxBG.forceNormal = false;
        nextParralaxBG.forceNormal = false;
        yield return null;
    }
}
