using UnityEngine;

public class EnemyPatrolState : EnemyState
{
    private float dir = 1f;

    public EnemyPatrolState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        base.EnterState();
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();
        if (enemy.DetectTargetBox() && enemy.InHomeBounds(enemy.transform.position.x) && !enemy.ExceedLeash())
        {
            enemy.StateMachine.ChangeState(enemy.ChaseState);
            return;
        }
        // Tính bước kế tiếp theo trục X
        float nextX = enemy.transform.position.x + dir * enemy.patrolSpeed * Time.deltaTime;

        //Biên tuần tra để quay đầu
        if (enemy.useHomeBounds)
        {
            if (nextX > enemy.homeMaxX)
            {
                nextX = enemy.homeMaxX;
                dir = -1f; // quay đầu tại biên
            }
            else if (nextX < enemy.homeMinX)
            {
                nextX = enemy.homeMinX;
                dir = 1f; // quay đầu tại biên
            }
        }

        enemy.MoveEnemy(new Vector2(dir * enemy.patrolSpeed, enemy.rb.velocity.y));
    }

    public override void ExitState()
    {
        base.ExitState();
    }
}
