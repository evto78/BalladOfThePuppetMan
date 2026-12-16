using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    GameDataManager gdm;

    public GameObject inventory, inventoryButton;
    bool inventoryActive = false;
    public Sprite invOpen, invClose;
    public Image icon;

    private void Start()
    {
        gdm = GameObject.Find("GameDataManager").GetComponent<GameDataManager>();
    }

    public void ToggleInventory()
    {
        if (gdm.settingsMan.paused) { return; }

        inventoryActive = !inventoryActive;
        inventory.SetActive(inventoryActive);

        if (inventoryActive)
        {
            icon.sprite = invClose;
        }
        else
        {
            icon.sprite = invOpen;
        }
    }

    public void ChangeInventoryUI(bool enabled)
    {
        inventoryActive = false;
        inventory.SetActive(inventoryActive);
        icon.sprite = invOpen;
        inventoryButton.SetActive(enabled);
    }
}
