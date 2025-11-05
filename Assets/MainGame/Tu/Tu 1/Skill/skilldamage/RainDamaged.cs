using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainDamaged : PlayerDamage
{
    private RainDrop rainDrop;
    private void Awake()
    {
        rainDrop = GetComponentInParent<RainDrop>();
    }
    private void Start()
    {
        damage = rainDrop.RainData.damage;
    }
}
