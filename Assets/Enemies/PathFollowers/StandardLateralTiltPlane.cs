using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomber : MonoBehaviour
{
    //Questo script è stato riscritto in funzione di FlightPath, ora è solo per cambiare le sprite
    [Header("Logic")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public Vector2 direction;
    public float animationTollerance = 0.25f;

    [Header("Sprites")]
    public Sprite up;
    public Sprite tiltRight;
    public Sprite tiltLeft;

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
            ChangeSprite(tiltRight);
        }
        else if(direction.x < -animationTollerance)
        {
            ChangeSprite(tiltLeft);            
        }
        else
        {
            ChangeSprite(up);
        }
    }

    private void ChangeSprite(Sprite s)
    {
        spriteRenderer.sprite = s;
    }
}
