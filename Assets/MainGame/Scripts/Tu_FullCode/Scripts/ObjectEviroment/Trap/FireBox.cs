using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class FireBox : MonoBehaviour
{
    [SerializeField] private float timeCoolDown = 2f;
    private Transform firePrefab;
    private Animator ani;
    private void Awake()
    {
        ani = GetComponent<Animator>();
        firePrefab = transform.Find("Fire");
      
    }
    private void Start()
    {
        SetFireFalse();
        StartCoroutine(FireBoxHandle());
    }

    private IEnumerator FireBoxHandle()
    {
        while (true)
        {
            ani.Play("box");
            yield return new WaitForSeconds(timeCoolDown);
            ani.Play("fire");
        }
    }
    public void SetFireTrue() => firePrefab.gameObject.SetActive(true);

    public void SetFireFalse() => firePrefab.gameObject.SetActive(false);


}
