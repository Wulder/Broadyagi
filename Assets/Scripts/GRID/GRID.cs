
using System;
using UnityEngine;
using UnityEngine.EventSystems;



public class GRID : MonoBehaviour
{

    private static GRID _instance;

    [SerializeField] private int x, y, _cellsOfset;
    [SerializeField] private Vector2Int _startPosition;

    [SerializeField] private GameObject triangle;

    [SerializeField] private Transform cam;

    private triang[,] _cells;
    public triang[,] Cells => _cells;

    private triang _triangWithPlayer;

    public triang TriangWithPlayer => _triangWithPlayer;
    public static GRID Instance => _instance;

    static public bool ShowGrid;


    private void Awake()
    {
        if(_instance == null)
            _instance = this;
    }

    public void Start()
    {

        GenerateGrid();
        Init();
    }

    [ContextMenu("Generate")]
    public void GenerateGrid()
    {
        

        if(_cells != null)   
        foreach (var cell in _cells) { Destroy(cell.gameObject); }

        _cells = new triang[x, y];

        for (int a = 0; a < x; a++)
        {
            for (int b = 0; b < y; b++)
            {
                {
                    var create = Instantiate(triangle, new Vector3(b * _cellsOfset, 0, a * _cellsOfset), Quaternion.identity);
                    create.transform.SetParent(transform);
                    _cells[a, b] = create.GetComponent<triang>();
                    create.name = $"GameObject {a} {b} ";
                }
            }
        }
    }

    public void SwitchGridVisible()
    {
        ShowGrid = !ShowGrid;
    }

    void Init()
    {
        _triangWithPlayer = Cells[_startPosition.x, _startPosition.y];
        var V3 = Cells[_startPosition.x, _startPosition.y].transform.position;
        Player.Instance.transform.position = new Vector3(V3.x, V3.y + 1, V3.z);
    }
    public void MovePlayer(triang t)
    {
        var V3 = t.transform.position;

        Player.Instance.transform.position = new Vector3(V3.x, V3.y + 1, V3.z);
        _triangWithPlayer = t;
        
    }

    public void MovePlayer(triang t, int maxSteps = 3)
    {
        int xDiff = (int)Mathf.Abs(t.transform.position.x - Player.Instance.transform.position.x);
        int yDiff = (int)Mathf.Abs(t.transform.position.y - Player.Instance.transform.position.y);
       if (xDiff <= maxSteps && yDiff <= maxSteps
            && xDiff <= Player.Instance.CurrentActionCurrent && yDiff <= Player.Instance.CurrentActionCurrent)
        {
            MovePlayer(t);
            Player.Instance.RemoveAction(Math.Max(xDiff,yDiff));
        }
    }
}
