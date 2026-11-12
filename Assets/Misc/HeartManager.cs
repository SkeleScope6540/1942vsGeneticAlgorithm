using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class HeartManager : MonoBehaviour
{
    public Image [] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    void Start()
    {
        DrawHearts(3);
    }

    public void DrawHearts(int n)
    {
        for(int i = 0; i < hearts.Length; i++)
        {
            if(i<n) hearts[i].sprite = fullHeart;
            else hearts[i].sprite = emptyHeart;
        }
    }
}
