using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IPlayerIDLE : IPlayerCHOOSEN, State
{
    public void Enter()
    {
        ch = 0;
        Debug.Log(ch);
    }

    public void Exit()
    {
        ch = 1;
        Debug.Log(ch);
    }
}
