using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    public static T Instance { get; private set; }

    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Another instance of " + typeof(T) + " already exists. Destroying this one.");
        }
        else
        {
            Instance = this as T;
        }
    }

}
