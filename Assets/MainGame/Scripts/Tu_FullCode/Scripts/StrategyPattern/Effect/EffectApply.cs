using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectApply
{
    private IEffectStrategy effectStrategy;

    public EffectApply(IEffectStrategy effectStrategy)
    {
        this.effectStrategy = effectStrategy;
    }
    public void SetEffectStrategy(IEffectStrategy effectStrategy)
    {
        this.effectStrategy = effectStrategy;
    }
    public void ApplyEffect(Transform target)
    {
        effectStrategy.Apply(target);
    }
    public void CancelEffectStrategy(Transform target)
    {
        effectStrategy.Cancel(target);
    }

}

