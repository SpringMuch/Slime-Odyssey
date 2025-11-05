using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Rain Drop",menuName ="Data/Rain Drop")]
public class RainData : ObjectPoolData<RainDrop>
{
    public float damage;
}
