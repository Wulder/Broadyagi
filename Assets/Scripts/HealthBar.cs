using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public int hp;
    public int maxhp;

    public Image[] lives;

    public Sprite FullHp;
    public Sprite EmptyHp;

    void Start()
    {
        
    }

    
    void Update()
    {
        for (int i = 0; i < lives.Length; i++)
        {
            if (hp > maxhp)
            {
                hp = maxhp;
            }

            if (i < hp)
            {
                lives[i].sprite = FullHp;
            }
            else
            {
                lives[i].sprite = EmptyHp;
            }

            if (i < maxhp)
            {
                lives[i].enabled = true;
            }
            else
            {
                lives[i].enabled = false;
            }
        }
    }
}
