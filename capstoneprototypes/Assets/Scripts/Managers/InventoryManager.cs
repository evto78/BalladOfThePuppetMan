using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public GameObject inventory, inventoryButton;
    bool inventoryActive = false;
    public Sprite invOpen, invClose;
    public Image icon;

    public void ToggleInventory()
    {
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
