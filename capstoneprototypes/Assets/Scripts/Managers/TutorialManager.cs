using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    [Header("Functional")]
    public int activeTutorial = -1;
    public int progress = 0;
    public int waitingFor;

    [Header("References")]
    GameDataManager gdm;
    public Button nextRoundBtn;
    public Transform tutorialUI;
    public GameObject tutorialUI_0;
    public GameObject tutorialUI_1;
    public GameObject tutorialUI_2;
    public GameObject tutorialUI_3;
    public GameObject tutorialUI_4;

    void Start()
    {
        gdm = GameObject.Find("GameDataManager").GetComponent<GameDataManager>();

        waitingFor = 0;
        progress = 0;

        tutorialUI.gameObject.SetActive(false);
        tutorialUI_0.SetActive(false);
        tutorialUI_1.SetActive(false);
        tutorialUI_2.SetActive(false);
        tutorialUI_3.SetActive(false);
        tutorialUI_4.SetActive(false);

        CheckTutorial();
    }

    public bool CheckTutorial()
    {
        if (!PlayerPrefs.HasKey("TutorialPlayed") || PlayerPrefs.GetInt("TutorialPlayed") <= 1)
        {
            //Run tutorial!
            PlayerPrefs.SetInt("TutorialPlayed", 1);
        }
        else
        {
            //Skip tutorial
            PlayerPrefs.SetInt("TutorialPlayed", 2);
        }

        return PlayerPrefs.GetInt("TutorialPlayed") <= 1;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !gdm.settingsMan.paused)
        {
            switch (activeTutorial)
            {
                case 0:
                    switch (waitingFor)
                    {
                        case 4: progress++; break;
                        case 5: progress++; break;
                        case 7: progress++; break;
                        case 8: progress++; break;
                    }
                    break;
                case 1:
                    switch (waitingFor)
                    {
                        case 1: progress++; break;
                    }
                    break;
            }
        }
    }

    public void PlayTutorial(int index)
    {
        activeTutorial = index;
        tutorialUI_0.SetActive(false);
        tutorialUI_1.SetActive(false);
        tutorialUI_2.SetActive(false);
        tutorialUI_3.SetActive(false);
        tutorialUI_4.SetActive(false);
        switch (index)
        {
            case 0: StartCoroutine(Tutorial_0()); break;
            case 1: StartCoroutine(Tutorial_1()); break;
            case 2: break;
            case 3: break;
            case 4: break;
        }
    }

    IEnumerator Tutorial_0() //Combat Room
    {
        progress = 0;
        nextRoundBtn.interactable = false;
        nextRoundBtn.transform.GetComponent<SpriteChangeOnMouse>().enabled = false;
        tutorialUI.gameObject.SetActive(true);
        tutorialUI_0.SetActive(true);

        for (int i = 0; i < tutorialUI_0.transform.GetChild(0).childCount; i++) { tutorialUI_0.transform.GetChild(0).GetChild(i).gameObject.SetActive(false); }

        waitingFor = 1;
        while (progress < tutorialUI_0.transform.GetChild(0).childCount)
        {
            for (int i = 0; i < tutorialUI_0.transform.GetChild(0).childCount; i++) { tutorialUI_0.transform.GetChild(0).GetChild(i).gameObject.SetActive(false); }
            tutorialUI_0.transform.GetChild(0).GetChild(progress).gameObject.SetActive(true);

            waitingFor = progress + 1;

            if (progress >= 5) 
            { nextRoundBtn.interactable = true; nextRoundBtn.transform.GetComponent<SpriteChangeOnMouse>().enabled = true; }
            else { nextRoundBtn.interactable = false; nextRoundBtn.transform.GetComponent<SpriteChangeOnMouse>().enabled = false; }

            if (progress == 6 || progress == 7) { gdm.timeline.bufferScript.holdTimer = true; } else if (gdm.timeline.bufferScript.holdTimer == true) { gdm.timeline.bufferScript.holdTimer = false; }

            yield return new WaitForEndOfFrame();
        }
        gdm.timeline.combatSpeed = 1;

        progress = 0;
        waitingFor = 0;
        nextRoundBtn.interactable = true;
        nextRoundBtn.transform.GetComponent<SpriteChangeOnMouse>().enabled = true;
        tutorialUI_0.SetActive(false);
        tutorialUI.gameObject.SetActive(false);

        activeTutorial = -1;
        yield return null;
    }

    IEnumerator Tutorial_1() //Heal Room
    {
        progress = 0;
        tutorialUI.gameObject.SetActive(true);
        tutorialUI_1.SetActive(true);

        for (int i = 0; i < tutorialUI_1.transform.GetChild(0).childCount; i++) { tutorialUI_1.transform.GetChild(0).GetChild(i).gameObject.SetActive(false); }

        waitingFor = 1;
        while (progress < tutorialUI_1.transform.GetChild(0).childCount)
        {
            for (int i = 0; i < tutorialUI_1.transform.GetChild(0).childCount; i++) { tutorialUI_1.transform.GetChild(0).GetChild(i).gameObject.SetActive(false); }
            tutorialUI_1.transform.GetChild(0).GetChild(progress).gameObject.SetActive(true);

            waitingFor = progress + 1;

            if (progress == 0) { gdm.timeline.bufferScript.holdTimer = true; } 
            else { gdm.timeline.bufferScript.holdTimer = false; }

            yield return new WaitForEndOfFrame();
        }
        gdm.timeline.bufferScript.holdTimer = false;
        gdm.timeline.combatSpeed = 1;

        progress = 0;
        waitingFor = 0;
        tutorialUI_1.SetActive(false);
        tutorialUI.gameObject.SetActive(false);

        activeTutorial = -1;
        yield return null;
    }
}
