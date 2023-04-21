using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class triang : MonoBehaviour, IPointerClickHandler
{

    public GameObject highlight;


    public Vector3 V3;


    private void Start()
    {
        highlight.SetActive(false);
    }

    private void OnMouseEnter()
    {
        if (Mathf.Abs(transform.position.x - Player.Instance.transform.position.x) <= Player.Instance.MaxSteps
            && Mathf.Abs(transform.position.z - Player.Instance.transform.position.z) <= Player.Instance.MaxSteps
            && transform.position != GRID.Instance.TriangWithPlayer.transform.position)
            if (GRID.ShowGrid == true)
        {
            highlight.SetActive(true);
        }
    }
    private void OnMouseExit()
    {
        if (GRID.ShowGrid == true)
        {
            highlight.SetActive(false);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
            if(eventData.pointerId == -1 & GRID.ShowGrid == true && transform.position != GRID.Instance.TriangWithPlayer.transform.position)
            {
            GRID.Instance.MovePlayer(this, Player.Instance.MaxSteps);
            }
    }
}
