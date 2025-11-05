using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Spawns<T> : MonoBehaviour where T : MonoBehaviour, IObjectPool
{
    [SerializeField] protected ObjectListData<T> objectListData;
    protected Transform holder;
    protected Dictionary<string, Queue<T>> objDic = new Dictionary<string, Queue<T>>();
    protected int count = 0;
    
    //get
    public int Count => count;

    public abstract string GetSpawnType();

    protected virtual void Awake()
    {
        holder = transform.Find("holder");
    }
    void Reset()
    {
        if (holder == null)
        {
            holder = new GameObject("holder").transform;
            holder.parent = transform;
        }
    }
    //DeSapwn
    public void DeSapwn(T obj)
    {
        string name = obj.GetObjectName();
        if (!objDic.ContainsKey(name))
        {
            objDic[name] = new Queue<T>();
        }

        objDic[name].Enqueue(obj);
        obj.gameObject.SetActive(false);
        count--;
    }

    //Spawn
    public T Spawn(string name, Vector3 pos, Quaternion rot)
    {
        T newObj = objectListData.GetObjByName(name);
        if (newObj == null)
        {
            return null;
        }
        return Spawn(newObj, pos, rot);
    }
    public T Spawn(T obj, Vector3 pos, Quaternion rot)
    {
        T newObj = GetObjFromPool(obj);

        newObj.gameObject.SetActive(true);
        newObj.transform.SetPositionAndRotation(pos, rot);
        SetParent(newObj.transform, holder);

        count++;
        return newObj;
    }

    private T GetObjFromPool(T obj)
    {
        string name = obj.GetObjectName();
        if (objDic.ContainsKey(name) && objDic[name].Count > 0)
        {
            return objDic[name].Dequeue();
        }
        T newObj = Instantiate(obj);
        newObj.name = name;
        return newObj;
    }
    public void SetParent(Transform child, Transform parent) {
        child.transform.parent = parent;
    }
    
}
