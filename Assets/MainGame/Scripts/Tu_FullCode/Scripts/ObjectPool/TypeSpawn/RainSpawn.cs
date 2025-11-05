using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainSpawn : Spawns<RainDrop>
{
    public override string GetSpawnType()
    {
        return Const.RAIN;
    }
}
