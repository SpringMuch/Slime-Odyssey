using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillPath : MonoBehaviour
{
    [SerializeField] float timedelay = 1;
    private SkillPoint[] skillPoints;

    private void Awake()
    {
        skillPoints = GetComponentsInChildren<SkillPoint>();
    }

    public void Spawn(int x)
    {
        StartCoroutine(EarthSkillAction(x));
    }
    private IEnumerator EarthSkillAction(int x)
    {
        for (int i = 0; i < skillPoints.Length; i++)
        {
            skillPoints[i].SpawnEarth(x);
            yield return new WaitForSeconds(timedelay);
        }
    }
}
