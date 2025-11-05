using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorSkill : MonoBehaviour
{
    private ProjectileBase projectileBase;
    private void Awake()
    {
        projectileBase = transform.parent.GetComponent<ProjectileBase>();
    }
    public void ApplyDamage()
    {
        projectileBase.PlayerDamage.ApplyDamage();
    }

}
