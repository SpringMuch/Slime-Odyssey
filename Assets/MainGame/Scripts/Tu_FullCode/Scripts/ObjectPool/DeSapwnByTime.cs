using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DeSapwnByTime<T> : DeSapwns<T> where T : MonoBehaviour, IObjectPool
{
    private Coroutine despawnRoutine;
    protected float lifeTime = 3f;

    protected virtual void Start()
    {
        despawnRoutine = StartCoroutine(DespawnAfter(lifeTime));
    }
    private void OnDestroy()
    {
        if (despawnRoutine != null) StopCoroutine(despawnRoutine);
    }
    void OnDisable()
    {
        if (despawnRoutine != null) StopCoroutine(despawnRoutine);
    }
    private IEnumerator DespawnAfter(float time)
    {
        yield return new WaitForSeconds(time);
        DeSpawn();
    }
}
