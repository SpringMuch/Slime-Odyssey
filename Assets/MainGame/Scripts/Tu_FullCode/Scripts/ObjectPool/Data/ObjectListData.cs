using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class ObjectListData<T> : ScriptableObject where T : MonoBehaviour, IObjectPool
{
    [SerializeField] protected List<ObjectPoolData<T>> objPoolList = new List<ObjectPoolData<T>>();

    public T GetObjByName(string name)
    {
        foreach (var data in objPoolList)
        {
            string nameObj = data.obj.GetObjectName();
            if (nameObj == null || data == null) continue;
            if (nameObj == name) return data.obj;
        }
        return null;
    }

    public T GetRandomObj()
    {
        return objPoolList[Random.Range(0, objPoolList.Count)].obj;
    }

}
