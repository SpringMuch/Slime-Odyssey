using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum BossState
{
    chase = 0,
    attack = 1,
    hit = 2,
    die = 4,
    idel = 5,
    skill = 6,
    jump = 7,
    fall = 8,
    skillTwo = 9,
}
public class BossAI : MonoBehaviour
{
    [SerializeField] private float attackDistance = 5f;
    private Boss boss;
    private BossState currentState = BossState.chase;

    //skill cooldown
    [SerializeField] private float duration = 10f;
    [SerializeField] private float duration_2 = 15f;
    private float time;
    private float time_2;

    private void Awake()
    {
        boss = GetComponent<Boss>();
    }
    private void Start()
    {
        time = duration;
        boss.BossHealth.OnDamage += Hit;
        boss.BossHealth.OnDead += Die;
    }
    private void OnDestroy() {
        boss.BossHealth.OnDamage -= Hit;
        boss.BossHealth.OnDead -= Die;
    }
    void Update()
    {
        time -= Time.deltaTime;
        time_2 -= Time.deltaTime;
        HandelBossState();
    }
    public void HandelBossState()
    {
        switch (currentState)
        {
            case BossState.chase:
                Chase();
                break;
            case BossState.attack:
                Attack();
                break;
            case BossState.hit:
                Hit();
                break;
            case BossState.die:
                Die();
                break;
            case BossState.idel:
                Idel();
                break;
            case BossState.skill:
                SkillTwo();
                break;
            case BossState.skillTwo:
                SystemSkillone();
                break;
            default:
                break;
        }
    }
    public void SystemSkillone()
    {
        boss.SkillOne();
        time_2 = duration_2;
        if (boss.IsGrounded)
        {
            ChangeState(BossState.idel);
        }
    }

    public void ChangeState(BossState newState)
    {
        if (currentState == newState) return;
        currentState = newState;
    }
    #region  Action Handle
 
    private void Die()
    {
        boss.Death();
    }
    private void Hit()
    {
        boss.Hit();
    }
    private void Chase()
    {
        boss.Move();
        if (boss.CanSeePlayer && boss.IsGrounded && time_2 < 0)
        {
            ChangeState(BossState.skillTwo);
        }
        if (time < 0)
        {
            ChangeState(BossState.skill);
        }
       
        if (boss.Dis < attackDistance)
        {
            ChangeState(BossState.attack);
        }
    }
    private void Attack()
    {
        boss.Attack();
        if (boss.CanSeePlayer && boss.IsGrounded && time_2 < 0)
        {
            ChangeState(BossState.skillTwo);
        }
        if (time < 0)
        {
            ChangeState(BossState.skill);
        }
        
        if (boss.Dis > attackDistance)
        {
            ChangeState(BossState.chase);
        }
    }
    private void SkillTwo()
    {
        boss.SkillTwoAction();
        //boss.JumpAttack();
        time = duration;
        if (time > 0)
        {
            ChangeState(BossState.idel);
        }
    }


    private void Idel()
    {
        boss.Idel();
        StartCoroutine(IdelHandleState());
    }

    private IEnumerator IdelHandleState()
    {
        yield return new WaitForSeconds(2f);
        if (boss.Dis < attackDistance)
        {
            ChangeState(BossState.attack);
        }
        else
        {
            ChangeState(BossState.chase);
        }
    }
    #endregion
}
