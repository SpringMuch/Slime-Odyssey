using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFallState : StateBase<PlayerCtrl>
{
    public PlayerFallState(PlayerCtrl character, string name) : base(character, name)
    {
    }

    public override void PhysicUpdate()
    {
        base.PhysicUpdate();
        character.FallHandle();
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (character.IsGround)
        {
            character.StateMachine.ChangeState(character.IdelState);
        }
    }
}
