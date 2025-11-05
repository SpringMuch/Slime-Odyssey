using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackState : EnemyState
{
    // Đứng yên khi tấn công & xoay mặt về target
    bool LOCK_FEET = true;
    bool FACE_TARGET = true;
    float timer;

    bool wantExit;
    EnemyState nextAfterAttack;
    public EnemyAttackState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine)
    {
    }

    public override void AnimationTriggerEvent(Enemy.AnimationTriggersType triggertype)
    {
        switch (triggertype)
        {
            case Enemy.AnimationTriggersType.Attack_Impact:
                enemy.PerformAttack();
                break;

            case Enemy.AnimationTriggersType.Attack_End:
                if (wantExit)
                {
                    enemy.StateMachine.ChangeState(nextAfterAttack ?? enemy.PatrolState);
                }
                break;
        }
    }

    public override void EnterState()
    {
        base.EnterState();
        timer = 0f;
        wantExit = false;
        nextAfterAttack = null;

        if (LOCK_FEET) enemy.MoveEnemy(new Vector2(0f, enemy.rb.velocity.y));
        enemy.AnimSetMove(false);
    }

    public override void ExitState()
    {
        base.ExitState();
        timer = 0f;
        enemy.AnimSetIdle();
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();
        if (!enemy.InStopBox())
        {
            wantExit = true;
            nextAfterAttack = enemy.DetectTargetBox() ? (EnemyState)enemy.ChaseState : (EnemyState)enemy.PatrolState;
        }

        // Xoay mặt về phía target mà không cần di chuyển
        if (FACE_TARGET && enemy.target)
        {
            float dx = enemy.target.position.x - enemy.transform.position.x;
            // Mượn hàm flip sẵn có (không đổi vận tốc thực)
            enemy.CheckForLeftOrRightFacing(new Vector2(Mathf.Sign(dx) * 0.1f, 0f));
        }

        // Giữ đứng yên khi đang attack 
        if (LOCK_FEET) enemy.MoveEnemy(new Vector2(0f, enemy.rb.velocity.y));

        float interval = Mathf.Max(0f, enemy.attackCooldown);
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            enemy.AnimTriggerAttack();
            timer = 0f;
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

}
