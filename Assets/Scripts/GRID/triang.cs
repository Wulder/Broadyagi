using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class triang : MonoBehaviour, IPointerClickHandler
{

    public GameObject highlight;

    public Player player;

    public Vector3 V3;

    public bool GRID = false;
    public void Button()
    {
        GRID = !GRID;
    }
    private void Start()
    {
        highlight.SetActive(false);
    }

    private void OnMouseEnter()
    {
        if (GRID == true)
        {
            highlight.SetActive(true);
        }
    }
    private void OnMouseExit()
    {
        if (GRID == true)
        {
            highlight.SetActive(false);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
            if(eventData.pointerId == -1 & GRID == true)
            {
                V3 = this.transform.position;
                this.player.transform.position = V3;
                this.player.transform.Translate(0, 12, 0);
                Debug.Log(V3);
            }
    }
}
