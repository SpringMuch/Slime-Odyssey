using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainAnimator : MonoBehaviour
{
    private RainDrop rainDrop;
    private void Awake()
    {
        rainDrop = GetComponentInParent<RainDrop>();
    }
    public void ApplyDamage()
    {
        rainDrop.RainDamaged.ApplyDamage();
    }
}
