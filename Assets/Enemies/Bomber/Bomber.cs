using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomber : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 2f;
    public bool goingLeft = true;
    public bool goingUp = true;
    public Vector2 [] checkpoints;
    public int currentDestination = 0;
    public Vector2 direction;
    public Animator animator;
    public GameObject dronePrefab;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        transform.position = checkpoints[currentDestination];
        currentDestination++;
    }

    void Update()
    {
        direction = ((Vector3)checkpoints[currentDestination] - transform.position).normalized;

        if(direction.x == 0 && direction.y == 0)
        {
            //Siamo ad un checkpoint
            if(currentDestination == checkpoints.Length-1)
            {
                //Checkpoint finale, distruggiamo
                Destroy(gameObject);
            }
            else
            {
                currentDestination++;
            }
        }

        if(direction.y == 1)    goingUp = true;
        else    goingUp = false;

        if(direction.x == -1)    goingLeft = true;
        else goingLeft = false;

        rb.velocity = direction * speed;        

        animator.SetBool("goingUp", goingUp);
        animator.SetBool("goingLeft", goingLeft);
    }
}
