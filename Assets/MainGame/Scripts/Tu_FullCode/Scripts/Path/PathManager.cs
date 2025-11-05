using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathManager : Singleton<PathManager>
{
    [SerializeField] private Path[] pathsArray;

    private void Start()
    {
        pathsArray = GetComponentsInChildren<Path>();
    }
    private void Reset()
    {
        pathsArray = GetComponentsInChildren<Path>();
    }

    public Path GetPathByName(string name)
    {
        for (int i = 0; i < pathsArray.Length; i++)
        {
            if(pathsArray[i].GetPathName() == name ) return pathsArray[i];
        }
        return null;
    }
}
