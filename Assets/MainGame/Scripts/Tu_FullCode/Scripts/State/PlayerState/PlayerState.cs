using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState : StateBase<PlayerCtrl>
{
    public PlayerState(PlayerCtrl character, string name) : base(character, name)
    {
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        
        if (Input.GetKeyDown(KeyCode.S) && character.CanDash())
        {
            character.StateMachine.ChangeState(character.DashState);
        }

        if (!character.IsGround) return;
        

        if (InputManager.Instance.JumpInput)
        {
            character.StateMachine.ChangeState(character.JumpSate);
        }
    }
}
