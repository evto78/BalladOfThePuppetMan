using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtObject : MonoBehaviour
{
    public Transform target;
    GameDataManager gdm;
    private void Start()
    {
        gdm = GameObject.Find("GameDataManager").GetComponent<GameDataManager>();
    }
    void Update()
    {
        if (gdm.settingsMan.paused) { return; }

        transform.LookAt(target, -Vector3.forward);
    }
}
