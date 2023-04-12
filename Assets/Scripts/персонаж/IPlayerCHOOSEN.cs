using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IPlayerCHOOSEN : State
{
    public int ch = 0;

    public GameObject Root;
    public void Enter()
    {
        ch = 1;
        Debug.Log(ch);
    }

    public void Exit()
    {
        ch = 0;
        Debug.Log(ch);
    }

}
