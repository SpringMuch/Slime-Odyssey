using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class StateBase<T> where T : CharacterCtrl
{
    protected T character;
    protected string name;
    public StateBase(T character, string name)
    {
        this.character = character;
        this.name = name;
    }
    public virtual void Enter() 
    {
        character.Ani.SetBool(name, true);
    }
    public virtual void Exit() 
    {
        character.Ani.SetBool(name, false);
    }
    public virtual void LogicUpdate() { }
    public virtual void PhysicUpdate() { }

}
