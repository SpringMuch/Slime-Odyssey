using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveState : PlayerState
{
    public PlayerMoveState(PlayerCtrl character, string name) : base(character, name)
    {
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (character.MoveDir == Vector3.zero)
        {
            character.StateMachine.ChangeState(character.IdelState);
        }
    }
    public override void PhysicUpdate()
    {
        base.PhysicUpdate();
        character.MoveHandle();
    }


}
