using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomTransitionAnim : MonoBehaviour
{
    public RoomSelection roomSelection;

    public GameObject perspectiveCam;
    public GameObject backstage;
    AudioManager audioMan;
    public BGParralax parralaxBG;
    public BGParralax nextParralaxBG;
    Animator anim;

    public bool transitionInProgress = false;
    float progress;

    private void Start()
    {
        anim = GetComponent<Animator>();
        audioMan = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        transitionInProgress = false;
    }
    public void StartRoomTransition()
    {
        transitionInProgress = true;
        progress = 0f;

        StartCoroutine(TransitionAnim(Random.Range(0,2)));
    }
    IEnumerator TransitionAnim(int nextBG)
    {
        parralaxBG.forceNormal = true;
        nextParralaxBG.enabled = true;
        nextParralaxBG.forceNormal = true;
        audioMan.PlaySound(8, AudioManager.SFXType.Effect, 1f, 1f);
        perspectiveCam.SetActive(true);
        //backstage.SetActive(true);

        anim.speed = 1f;
        anim.SetTrigger("Start");

        nextParralaxBG.ChangeActiveBG(nextBG);

        progress = 2.24f / anim.speed; // <- the length in seconds of the transition animation (-0.01 seconds for buffer)
        while(progress > 0) 
        {
            progress -= Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        parralaxBG.ChangeActiveBG(nextBG);

        perspectiveCam.SetActive(false);
        //backstage.SetActive(false);

        transitionInProgress = false;
        parralaxBG.forceNormal = false;
        nextParralaxBG.forceNormal = false;
        nextParralaxBG.enabled = false;
        roomSelection.TransitionOver();
        yield return null;
    }
}
