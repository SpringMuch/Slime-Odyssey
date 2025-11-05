using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ObjectPoolData<T> : ScriptableObject where T : MonoBehaviour, IObjectPool
{
    [HideInInspector] public string id;
    public string nameObj;
    public T obj;

    private void OnValidate()
    {
        // Nếu chưa có ID thì tạo mới
        if (string.IsNullOrEmpty(id))
        {
            id = System.Guid.NewGuid().ToString();
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
    }
}
