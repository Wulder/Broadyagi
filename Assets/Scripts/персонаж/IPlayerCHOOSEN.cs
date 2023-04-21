using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class IPlayerCHOOSEN : State
{
    public GameObject Root;

    public GameObject Root2;
    
    public IPlayerCHOOSEN(GameObject hp, GameObject Slctn)
    {
        Root = hp;

        Root2 = Slctn;
    }
    
    public void Enter()
    {
        Root.SetActive(true);
        Root2.SetActive(true);
        Debug.Log(1);
    }

    public void Exit()
    {
        Root.SetActive(false);
        Root2.SetActive(false);
        Debug.Log(0);
    }

}
