
using UnityEngine;
using UnityEngine.EventSystems;



public class GRID : MonoBehaviour
{
    [SerializeField] private int x, y;

    [SerializeField] private GameObject треугольник;

    [SerializeField] private Transform cam;

    public GameObject[] Персонаж;

    
    public void Start()
    {
        for (int a = 0; a < x*11; a+=12)
        {
            for (int b = 0; b < y*11; b+=12)
            {
                if (a%24==0)
                {
                    var create = Instantiate(треугольник, new Vector3(b, 0, a), Quaternion.identity);
                    create.transform.localScale = new Vector3(6, 1, 6);
                    create.name = $"GameObject {a} {b} ";
                    var create2 = Instantiate(треугольник, new Vector3(b-6, 0, a), Quaternion.Euler(0, 180, 0));
                    create2.transform.localScale = new Vector3(6, 1, 6);
                    create2.name = $"GameObject {a - 1} {b - 1}";
                }
                else
                {
                    var create = Instantiate(треугольник, new Vector3(b, 0, a), Quaternion.Euler(0, 180, 0));
                    create.transform.localScale = new Vector3(6, 1, 6);
                    create.name = $"GameObject {a} {b} ";
                    var create2 = Instantiate(треугольник, new Vector3(b-6, 0, a), Quaternion.identity);
                    create2.transform.localScale = new Vector3(6, 1, 6);
                    create2.name = $"GameObject {a} {b} ";
                }

            }
        }
        cam.transform.position = new Vector3(43, 101.8f, -54.8f) ;
    }
}
