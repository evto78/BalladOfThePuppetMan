using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    AudioManager audioMan;
    public GameObject tutorialPopUp;
    public GameObject buttonsHolder;
    public GameObject socialsUI;

    private void Start()
    {
        audioMan = GameObject.Find("AudioManager").GetComponent<AudioManager>();
        audioMan.PlayAmbiance(1, 1, 1); // Start playing the ambience
        audioMan.PlayMusic(3, 0.5f, 1); // Start playing the music

        PlayerPrefs.SetInt("TutorialPlayed", 0);

        buttonsHolder.SetActive(true);
        tutorialPopUp.SetActive(false);
    }

    public void StartGame()
    {
        if (!PlayerPrefs.HasKey("TutorialPlayed") || PlayerPrefs.GetInt("TutorialPlayed") == 0)
        {
            //Ask for tutorial
            tutorialPopUp.SetActive(true);
            buttonsHolder.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("TutorialPlayed") == 2)
        {
            //Run without tutorial
            SceneManager.LoadScene("Combat");
        }
        else
        {
            //I honestly don't know how they would get here, but rul without tutorial
            SceneManager.LoadScene("Combat");
        }
    }
    public void TutorialSet(int set)
    {
        PlayerPrefs.SetInt("TutorialPlayed", set);
    }
    public void QuitGame()
    {
        Application.Quit();
    }

    //Display the Socials for the game
    public void SocialsUI()
    {
        socialsUI.SetActive(true);
    }

    //Allows for buttons to work with links and take people there
    public void OpenLinkURL(string link)
    {
        Application.OpenURL(link);
    }
}
