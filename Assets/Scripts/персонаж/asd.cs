using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class asd : MonoBehaviour, IPointerClickHandler
{
    public Player player;

    public triang triangle;

    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.pointerId == -1)
        {
            this.player.SetChoosen();
        }
        if(eventData.pointerId != -1)
        {
            this.player.SetIdle();
        }
    }
}
