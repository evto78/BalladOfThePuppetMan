using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundOnHoverClick : MonoBehaviour
{
    [Header("On Hover")]
    public int soundIDHover;
    public AudioManager.SFXType soundTypeHover;
    public float soundVolHover;
    public float soundPitchHover;

    [Header("On Click")]
    public int soundIDClick;
    public AudioManager.SFXType soundTypeClick;
    public float soundVolClick;
    public float soundPitchClick;

    AudioManager audioMan;
    ReadoutOnHover readout;
    bool prevReadoutState;
    void Start()
    {
        audioMan = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        TryGetComponent<ReadoutOnHover>(out readout);
        prevReadoutState = false;
    }

    private void Update()
    {
        //If readout object is found, use its detection.
        if (readout != null)
        {
            if (readout.isHoveredOver && !prevReadoutState)
            {
                PlayHover();
            }
            if (readout.isHoveredOver && Input.GetMouseButtonDown(0))
            {
                PlayClick();
            }

            prevReadoutState = readout.isHoveredOver;
        }
    }

    //Methods are public for event trigger to reach them, if this is attached to a button, also add an event trigger with "On pointer enter" and "On pointer exit"
    public void PlayHover()
    {
        Debug.Log("Hover: " + gameObject.name);
        audioMan.PlaySound(soundIDHover, soundTypeHover, soundVolHover, soundPitchHover);
    }
    public void PlayClick()
    {
        Debug.Log("Click: " + gameObject.name);
        audioMan.PlaySound(soundIDClick, soundTypeClick, soundVolClick, soundPitchClick);
    }
}
