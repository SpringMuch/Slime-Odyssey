using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDashState : PlayerState
{
    private float dashEndTime;
    public PlayerDashState(PlayerCtrl character, string name) : base(character, name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        character.DashHandle();
        dashEndTime = Time.time + character.DashDuration;
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (Time.time < dashEndTime) return;

        if (character.Rb.velocity.y < 0)
        {
            character.StateMachine.ChangeState(character.FallState);
        }
        else if (character.IsGround)
        {
            character.StateMachine.ChangeState(character.IdelState);
        }
    }

}
