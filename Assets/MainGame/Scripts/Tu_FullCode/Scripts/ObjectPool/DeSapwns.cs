using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DeSapwns<T> : MonoBehaviour where T : MonoBehaviour, IObjectPool
{
    protected T parent;
    protected Spawns<T> spawn;

    public virtual void DeSpawn()
    {
        spawn.DeSapwn(parent);
    }
    public void SetParentDespawn(T parent)
    {
        this.parent = parent;
    }
}
