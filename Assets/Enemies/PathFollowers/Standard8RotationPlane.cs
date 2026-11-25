using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Standard8RotationPlane : MonoBehaviour
{
    //Questo script è stato riscritto in funzione di FlightPath, ora è solo per cambiare le sprite
    [Header("Logic")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public Vector2 direction;
    public float animationTollerance = 0.25f;

    [Header("Sprites")]
    public Sprite up;
    public Sprite upRight;
    public Sprite right;
    public Sprite downRight;
    public Sprite down;
    public Sprite downLeft;
    public Sprite left;
    public Sprite upLeft;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        direction = rb.linearVelocity.normalized;

        //I valori decimali sono per dare un po' di tolleranza alle animazioni
        if(direction.x > animationTollerance)
        {
            if(direction.y > animationTollerance)
            {
                ChangeSprite(upRight);   
            }    
            else if(direction.y < -animationTollerance)
            {
                ChangeSprite(downRight);
            }
            else
            {
                ChangeSprite(right);
            }
        }
        else if (direction.x < -animationTollerance)
        {
            if(direction.y > animationTollerance)
            {
                ChangeSprite(upLeft);   
            }    
            else if(direction.y < -animationTollerance)
            {
                ChangeSprite(downLeft);
            }
            else
            {
                ChangeSprite(left);
            }       
        }
        else //if (direction.x == 0)
        {
            if(direction.y > animationTollerance)
            {
                ChangeSprite(up);   
            }    
            else if(direction.y < -animationTollerance)
            {
                ChangeSprite(down);
            }
            else
            {
                //Default
                ChangeSprite(up);
            }
        }
    }

    private void ChangeSprite(Sprite s)
    {
        spriteRenderer.sprite = s;
    }
}
