using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    [Header("References")]
    public List<GameObject> eventObjects;
    public GameObject perspectiveCam;
    public List<GameObject> BGLayers;
    public List<Sprite> flatBGs;
    public SpriteRenderer flatBGSR;
    GameDataManager gdm;

    private void Awake()
    {
        gdm = GameObject.Find("GameDataManager").GetComponent<GameDataManager>();
    }

    public void StartEvent(int eventID)
    {
        if (!waited) { StartCoroutine(WaitToStart(eventID)); return; }

        switch (eventID)
        {
            case 0: //TakeOneLeaveOne Event
                eventObjects[0].SetActive(true); 
                break;

            case 1: //BackStage Event
                perspectiveCam.SetActive(true);
                eventObjects[1].SetActive(true);
                eventObjects[1].GetComponentInChildren<Animator>().SetBool("IsUp", false);
                foreach (GameObject obj in BGLayers) { obj.SetActive(false); }
                flatBGSR.sprite = flatBGs[gdm.roomSelection.roomTransitionAnim.parralaxBG.activeBG];
                break; 
        }
    }

    bool waited = false;
    IEnumerator WaitToStart(int eventID)
    {
        yield return new WaitForSeconds(1f);
        waited = true;
        StartEvent(eventID);
        waited = false;
    }

    public void EndEvent(int eventID)
    {
        if (gdm.settingsMan.paused) { return; }

        switch (eventID)
        {
            case 0: //TakeOneLeaveOne Event
                eventObjects[0].SetActive(false);
                break;

            case 1: //BackStage Event
                perspectiveCam.SetActive(false);
                eventObjects[1].GetComponentInChildren<Animator>().SetBool("IsUp", true);
                foreach (GameObject obj in BGLayers) { obj.SetActive(true); }
                eventObjects[1].SetActive(false);
                break;
        }

        gdm.ChangeState(GameDataManager.State.RoomSelection);
    }

    // ---Event Spesific---
    public void TAKE()
    {
        if (gdm.settingsMan.paused) { return; }

        List<ItemObject> availableRareItems = new List<ItemObject>();

        for(int i = 0; i < gdm.itemData.Count; i++)
        {
            if (gdm.itemData[i].isRare && !gdm.player.equippedItems.Contains(gdm.itemData[i])) { availableRareItems.Add(gdm.itemData[i]); }
        }

        //if there is an available rare item, give it
        if (availableRareItems.Count > 0) { gdm.player.equippedItems.Add(availableRareItems[Random.Range(0, availableRareItems.Count)]); }
        else
        {
            //Otherwise just give 25 memories
            gdm.player.GainLoseMemory(25);
        }

        gdm.player.UpdateSkillsByItem();
    }
    public void GIVE()
    {
        if (gdm.settingsMan.paused) { return; }

        //If you have positive memories, lose half of them
        if (gdm.player.curMemories > 0)
        {
            gdm.player.GainLoseMemory(-Mathf.CeilToInt((float)gdm.player.curMemories / 2f));
        }
        else
        {
            //Otherwise lose 25 memories
            gdm.player.GainLoseMemory(-25);
        }

        gdm.player.UpdateSkillsByItem();
    }
}
