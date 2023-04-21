
using UnityEngine;
using UnityEngine.EventSystems;



public class GRID : MonoBehaviour
{
    [SerializeField] private int x, y;

    [SerializeField] private GameObject triangle;

    [SerializeField] private Transform cam;

    public GameObject[] Player;

    
    public void Start()
    {
        for (int a = 0; a < x*13; a+=13)
        {
            for (int b = 0; b < y*13; b+=13)
            {
                {
                    var create = Instantiate(triangle, new Vector3(b, 0, a), Quaternion.identity);
                    create.name = $"GameObject {a/13} {b/13} ";
                }
            }
        }
    }
}
