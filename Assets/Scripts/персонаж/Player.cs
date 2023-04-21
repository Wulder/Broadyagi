using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Player : MonoBehaviour
{

    public event Action OnActionEnd;

    private static Player _instance;

    [SerializeField]  private int _maxSteps = 2;

    [SerializeField] private int _currentActionsCount;
   public int CurrentActionCurrent => _currentActionsCount;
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
    private void OnEnable()
    {
        OnActionEnd += OnActionEndCallback;
    }

    private void OnDisable()
    {
        OnActionEnd -= OnActionEndCallback;
    }
    private void Start()
    {
        init();
        SetIdle();
        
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

    #region ActionsControl
    public void SetActionsCount(int count)
    {
        _currentActionsCount = count;
    }

    public void RemoveAction(int count = 1)
    {
        _currentActionsCount -= count;
        if (_currentActionsCount <= 0)
        {
            _currentActionsCount = 0;
            OnActionEnd?.Invoke();
            
        }
            
    }

    public void AddAction(int count = 1)
    {
        _currentActionsCount += count;
    }

    #endregion

    void OnActionEndCallback()
    {
        Debug.Log("Actions left");
        SetActionsCount(5);
    }

    private void OnGUI()
    {
        Rect rect = new Rect(Screen.width/2, Screen.height/2, 100, 100);
        GUI.color = Color.red;
        GUI.Label(rect, CurrentActionCurrent.ToString());
    }
}
