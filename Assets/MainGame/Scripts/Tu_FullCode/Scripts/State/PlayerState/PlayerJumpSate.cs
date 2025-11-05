using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class PlayerJumpSate : StateBase<PlayerCtrl>
{
    public PlayerJumpSate(PlayerCtrl character, string name) : base(character, name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        character.JumpHandle();
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        Debug.Log("Jump");

        if (character.Rb.velocity.y < 0)
        {
            character.StateMachine.ChangeState(character.FallState);
        }
       
    }
}
