using UnityEngine;

public class EnemyChaseState : EnemyState
{
    private float lostTimer = 0f;
    private const float LOST_COOLDOWN = 0.35f;

    public EnemyChaseState(Enemy enemy, EnemyStateMachine enemyStateMachine) : base(enemy, enemyStateMachine) { }

    public override void EnterState()
    {
        base.EnterState();
        lostTimer = 0f;
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();

        // Nếu mất target một lúc -> quay lại Patrol
        bool sees = enemy.DetectTargetBox();
        if (!sees)
        {
            lostTimer += Time.deltaTime;
            if (lostTimer >= LOST_COOLDOWN)
            {
                enemy.StateMachine.ChangeState(enemy.PatrolState);
                return;
            }
        }
        else lostTimer = 0f;

        if (!enemy.target)
        {
            enemy.StateMachine.ChangeState(enemy.PatrolState);
            return;
        }

        if (enemy.InStopBox())
        {
            enemy.StateMachine.ChangeState(enemy.AttackState);
            return;
        }

        // Hướng đuổi theo X
        float dir = Mathf.Sign(enemy.target.position.x - enemy.transform.position.x);

        // Nếu bước kế tiếp vượt biên hoặc vượt leash -> quay lại Patrol
        float nextX = enemy.transform.position.x + dir * enemy.chaseSpeed * Time.deltaTime;


        // Move theo X (flip tự xử lý trong MoveEnemy)
        enemy.MoveEnemy(new Vector2(dir * enemy.chaseSpeed, enemy.rb.velocity.y));
    }

    public override void ExitState()
    {
        base.ExitState();
        enemy.MoveEnemy(new Vector2(0f, enemy.rb.velocity.y));
    }
}
