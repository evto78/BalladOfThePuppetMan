using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameSettings : MonoBehaviour
{
    GameDataManager gdm;
    public Toggle isFullscreen;
    public Toggle isEasyParry;
    public GameObject settingsScreen;
    bool settingsOpen = false;
    public bool paused = false;

    private void Start()
    {
        gdm = GameObject.Find("GameDataManager").GetComponent<GameDataManager>();
        gdm.settingsMan = this;

        isFullscreen.isOn = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        isEasyParry.isOn = PlayerPrefs.GetInt("EasyParry", 0) == 1;
        Screen.fullScreen = isFullscreen.isOn;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            settingsOpen = !settingsOpen;
            settingsScreen.SetActive(settingsOpen);
        }

        paused = settingsOpen;
    }

    public void ChangeScreenState()
    {
        Screen.fullScreen = isFullscreen.isOn;

        PlayerPrefs.SetInt("Fullscreen", isFullscreen.isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ToggleEasyParry()
    {
        if (isEasyParry.isOn)
        {
            PlayerPrefs.SetInt("EasyParry", 1);
        }
        else
        {
            PlayerPrefs.SetInt("EasyParry", 0);
        }
        PlayerPrefs.Save();
    }
}
