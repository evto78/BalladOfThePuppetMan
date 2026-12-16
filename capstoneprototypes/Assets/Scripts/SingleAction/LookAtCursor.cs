using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCursor : MonoBehaviour
{
    GameDataManager gdm;
    private void Start()
    {
        gdm = GameObject.Find("GameDataManager").GetComponent<GameDataManager>();
    }
    void Update()
    {
        if (gdm.settingsMan.paused) { return; }

        Vector3 flatCursorPos = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 0);
        transform.LookAt(flatCursorPos, -Vector3.forward);
    }
}
