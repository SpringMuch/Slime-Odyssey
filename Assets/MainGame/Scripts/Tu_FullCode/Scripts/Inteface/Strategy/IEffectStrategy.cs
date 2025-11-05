using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEffectStrategy
{
    public void Apply(Transform target);
    public void Cancel(Transform target);
}
