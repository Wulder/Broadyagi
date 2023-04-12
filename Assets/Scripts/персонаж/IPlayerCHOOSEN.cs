using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IPlayerCHOOSEN : State
{
    public int ch = 0;

    public GameObject Root;
    
    public IPlayerCHOOSEN(GameObject hp)
    {
        Root = hp;
    }
    
    public void Enter()
    {
        ch = 1;
        Root.SetActive(true);
        Debug.Log(ch);
    }

    public void Exit()
    {
        ch = 0;
        Root.SetActive(false);
        Debug.Log(ch);
    }

}
