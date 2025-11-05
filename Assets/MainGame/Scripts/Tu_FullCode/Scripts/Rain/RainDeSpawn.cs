using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainDeSpawn : DeSapwnByDetect<RainDrop>
{
    private RainDrop rainDrop;
    private void Awake() {
        rainDrop = transform.parent.GetComponentInParent<RainDrop>();
    }
    void Start()
    {
        SetParentDespawn(rainDrop);
        spawn = SpawnManager.Instance.RainSpawn;
    }
}
