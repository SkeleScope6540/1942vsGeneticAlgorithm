using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Interceptor : MonoBehaviour
{
    [Header("Logic")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public float speed = 2f;
    public Vector2 [] checkpoints;
    public int currentDestination = 0;
    public Vector2 direction;
    public GameObject bulletPrefab;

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
        transform.position = checkpoints[currentDestination];
        currentDestination++;
    }

    void Update()
    {
        if(Math.Abs(checkpoints[currentDestination].x - transform.position.x) <= 0.2f && Math.Abs(checkpoints[currentDestination].y - transform.position.y) <= 0.2f)
        {
            //Siamo ad un checkpoint
            if(currentDestination == checkpoints.Length-1)
            {
                //Checkpoint finale, distruggiamo
                Destroy(gameObject);
            }
            else
            {
                transform.position = checkpoints[currentDestination];
                currentDestination++;
            }
        }

        direction = ((Vector3)checkpoints[currentDestination] - transform.position).normalized;

        //I valori decimali sono per dare un po' di tolleranza alle animazioni
        if(direction.x > 0.1f)
        {
            if(direction.y > 0.1f)
            {
                ChangeSprite(upRight);   
            }    
            else if(direction.y < -0.1f)
            {
                ChangeSprite(downRight);
            }
            else
            {
                ChangeSprite(right);
            }
        }
        else if (direction.x == 0)
        {
            if(direction.y > 0.1f)
            {
                ChangeSprite(up);   
            }    
            else if(direction.y < -0.1f)
            {
                ChangeSprite(down);
            }
            else
            {
                ChangeSprite(up);
            }
        }
        else if (direction.x < -0.1f)
        {
            if(direction.y > 0.1f)
            {
                ChangeSprite(upLeft);   
            }    
            else if(direction.y < -0.1f)
            {
                ChangeSprite(downLeft);
            }
            else
            {
                ChangeSprite(left);
            }       
        }    
            

        rb.velocity = direction * speed;
    }

    private void ChangeSprite(Sprite s)
    {
        spriteRenderer.sprite = s;
    }
}
