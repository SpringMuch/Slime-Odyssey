using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdelState : PlayerState
{
    public PlayerIdelState(PlayerCtrl character, string name) : base(character, name)
    {
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        
        if(character.MoveDir != Vector3.zero)
        {
            character.StateMachine.ChangeState(character.MoveState);
        }
    }
    public override void PhysicUpdate()
    {
        base.PhysicUpdate();
        character.IdelHandle();
    }
}
