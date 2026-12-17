using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RealtimeBuffer : MonoBehaviour
{
    GameDataManager gdm;
    TextMeshProUGUI txt;
    float timer;
    AudioManager audioMan;
    public Vector3 startPos;
    public Vector3 screenPos;
    GeneralAnimator gAnim;
    public string text1; //3...
    public string text2; //2..
    public string text3; //1.
    public string text4; //GO!

    public bool holdTimer = false; //if true, stops the timer from going down.
    private void Start()
    {
        gAnim = GetComponent<GeneralAnimator>();
        audioMan = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        transform.position = startPos;
        timer = 0f;
    }
    public void IntroBuffer()
    {
        if (gdm == null) { gdm = GameObject.Find("GameDataManager").GetComponent<GameDataManager>(); }
        if (txt == null) { txt = GetComponentInChildren<TextMeshProUGUI>(); }

        if (timer > 0f || !gdm.timeline.combatActive) { return; }

        StartCoroutine(IntroBufferTiming());
    }

    IEnumerator IntroBufferTiming()
    {
        gdm.timeline.softPause = true;
        timer = 3.5f;
        txt.text = text1;
        gAnim.StartCoroutine(gAnim.GlideToPos(screenPos, 0.5f, false));
        while (holdTimer) { yield return new WaitForEndOfFrame(); }
        //audioMan.PlaySound(4, AudioManager.SFXType.UI, 1f, 1f);
        while (timer > 0)
        {
            if (timer > 2 && txt.text != text1) { txt.text = text1; gAnim.StartCoroutine(gAnim.Shake(new Vector3(0.5f, 0.25f, 0f)/3f, 5f, 5f, -Vector3.one)); }
            else if (timer < 2 && timer > 1 && txt.text != text2) { txt.text = text2; gAnim.StartCoroutine(gAnim.Shake(new Vector3(0.5f, 0.25f, 0f)/3f, 5f, 5f, -Vector3.one)); audioMan.PlaySound(4, AudioManager.SFXType.UI, 1f, 1f); }
            else if (timer < 1 && timer > 0 && txt.text != text3) { txt.text = text3; gAnim.StartCoroutine(gAnim.Shake(new Vector3(0.5f, 0.25f, 0f)/3f, 5f, 5f, -Vector3.one)); }

            if (!holdTimer && !gdm.settingsMan.paused) { timer -= Time.deltaTime * 2f; }
            yield return new WaitForEndOfFrame();
        }
        txt.text = text4;
        gAnim.StartCoroutine(gAnim.Shake(new Vector3(0.5f, 0.25f, 0f)/2f, 5f, 5f, -Vector3.one));
        yield return new WaitForSeconds(0.5f);
        gAnim.ResetAll();
        gdm.timeline.softPause = false;
        timer = 0f;
        yield return null;
    }
}
