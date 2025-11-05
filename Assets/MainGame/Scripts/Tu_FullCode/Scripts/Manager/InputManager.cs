using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    private bool jumpInput;
    private float xInput;

    //skill
    private bool skill_1;
    private bool skill_2;
    private bool skill_3;
    private bool skill_4;

    //get
    public float XInput => xInput;
    public bool JumpInput=>jumpInput;

    public bool Skill_1 => skill_1;
    public bool Skill_2 => skill_2;
    public bool Skill_3 => skill_3;
    public bool Skill_4 => skill_4;

    private void Update()
    {
        SetActionMoveInput();
        SetSkillinput();
    }

    private void SetSkillinput()
    {
        skill_1 = Input.GetKeyDown(KeyCode.J);
        skill_2 = Input.GetKeyDown(KeyCode.K);
        skill_3 = Input.GetKeyDown(KeyCode.L);
        skill_4 = Input.GetKeyDown(KeyCode.P);
    }

    private void SetActionMoveInput()
    {
        jumpInput = Input.GetButtonDown("Jump");
        xInput = Input.GetAxis("Horizontal");
    }
}
