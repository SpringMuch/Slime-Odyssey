using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamageStrategy
{
    public void ApplyDamage(float damage,HealthComponent health);
}
