using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Player : MonoBehaviour
{

    private static Player _instance;

    [SerializeField]  private int _maxSteps = 2;
    public int MaxSteps => _maxSteps;

    private Dictionary<Type, State> MAP;

    private State CurrentState;

    public HealthBar _healthBar;

    public GameObject _selection;

    public static Player Instance;

    private void Awake()
    {
        if (_instance == null)
            Instance = this;
    }
    private void Start()
    {
      

        this.init();
        this.SetIdle();
    }
    private void SetState(State ns)
    {
        if(CurrentState != null)
        {
            CurrentState.Exit();
        }

        this.CurrentState = ns;
        this.CurrentState.Enter();
    }
    public void init()
    {
        MAP = new Dictionary<Type, State>();

        this.MAP[typeof(IPlayerCHOOSEN)] = new IPlayerCHOOSEN(_healthBar.Root, _selection);
        this.MAP[typeof(IPlayerIDLE)] = new IPlayerIDLE();
    }
    private common GetState<common>() where common : State
    {
        var Type = typeof(common);
        return (common)this.MAP[Type];
    }
    public void SetIdle()
    {
        var type = this.GetState<IPlayerIDLE>();
        this.SetState(type);
    }
    public void SetChoosen()
    {
        var type = this.GetState<IPlayerCHOOSEN>();
        this.SetState(type);
    }
}
