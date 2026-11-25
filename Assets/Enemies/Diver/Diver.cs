using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Diver : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = -6f;
    public float horSpeed = 0;
    public float flipPoint = -4.4f; //Punto y al quale girare, ovviamente dipende dal mondo di gioco
    public Animator animator;
    public bool randomHorizontalSpeed = false;
    public float rangeHorizontal = 1.1f;

    void Start()
    {
        if(randomHorizontalSpeed)
        {
            horSpeed = Random.Range(-rangeHorizontal, rangeHorizontal);
        }
        rb.linearVelocity = new Vector2(horSpeed, speed);
        animator = GetComponent<Animator>();
        animator.SetBool("Flipped", false);
        animator.SetBool("IsFlipping", false);
    }

    void Update()
    {
        if(transform.position.y < flipPoint)
        {
            StartCoroutine(Flip(0.25f));
        }
    }

    IEnumerator Flip(float duration)
    {
        rb.linearVelocity = new Vector2(0, 0);
        animator.SetBool("IsFlipping", true);
        animator.SetBool("Flipped", true);

        yield return new WaitForSeconds(duration);

        rb.linearVelocity = new Vector2(horSpeed, -speed);
        animator.SetBool("IsFlipping", false);
    }
}
