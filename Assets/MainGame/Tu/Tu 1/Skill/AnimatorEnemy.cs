using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorEnemy : MonoBehaviour
{
    private Enemy enemyCtrl;
    private void Awake()
    {
        enemyCtrl = transform.parent.GetComponent<Enemy>();
    }
    public void ApplyDamage()
    {
        enemyCtrl.EnemyDamage.ApplyDamage();
    }

}
