using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class triang : MonoBehaviour
{

    [SerializeField] private GameObject highlight;
    void Start()
    {
        highlight.SetActive(false);
    }

    private void OnMouseEnter()
    {
        highlight.SetActive(true);
    }
    private void OnMouseExit()
    {
        highlight.SetActive(false);
    }
}
