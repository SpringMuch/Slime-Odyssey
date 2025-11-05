using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillPoint : MonoBehaviour
{
    public void SpawnEarth(int x)
    {
        Vector2 pos = new Vector2(transform.position.x, transform.position.y + 0.9f);
        EarthSkill earth = SpawnManager.Instance.ProjectileSpawn.Spawn(Const.EARTHSKILL,pos,Quaternion.identity) as EarthSkill; //Instantiate(earthPrefab, pos, Quaternion.identity).GetComponent<EarthSkill>();
        earth.FlipSystem(x);
        StartCoroutine(DeSpawn(earth,0.8f));
    }
    public IEnumerator DeSpawn(EarthSkill earthSkill,float time)
    {
        yield return new WaitForSeconds(time);
        earthSkill.DeSpawn.DeSpawn();
    }
}
