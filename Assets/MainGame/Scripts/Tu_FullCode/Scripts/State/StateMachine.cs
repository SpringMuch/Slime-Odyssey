using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine<T> where T : CharacterCtrl { 

    protected StateBase<T> currentState;

    public void InitState(StateBase<T> initState) 
    {
        if (initState == null) return;
        currentState = initState;
        currentState.Enter();
    }
    public void ChangeState(StateBase<T> newState) 
    {
        if (newState == null || currentState == newState) return;
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }
    public void UpdateLogic()=> currentState?.LogicUpdate();
    public void UpdatePhysic()=> currentState?.PhysicUpdate();

}
