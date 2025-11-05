using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAnimator : MonoBehaviour
{
    private Boss boss;
    private void Awake()
    {
        boss = transform.parent.GetComponent<Boss>();

    }
    public void ApplyDamage()
    {
        boss.BossDamage.ApplyDamage();
    }
}
