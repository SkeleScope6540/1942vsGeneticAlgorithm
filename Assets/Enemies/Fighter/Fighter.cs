using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fighter : MonoBehaviour
{
    public Rigidbody2D rb;
    public float horSpeed = 6;
    public float flipTime = 1.5f; //Punto y al quale girare, ovviamente dipende dal mondo di gioco
    public int numberOfFlippes = 2;
    public Animator animator;

    void Start()
    {
        rb.linearVelocity = new Vector2(horSpeed, 0);
        animator = GetComponent<Animator>();
        animator.SetBool("Flipped", false);
        animator.SetBool("IsFlippingLeft", false);
        animator.SetBool("IsFlippingRight", false);
        flipTime += Time.time;
    }

    void Update()
    {
        if(Time.time > flipTime && numberOfFlippes != 0)
        {
            numberOfFlippes--;
            StartCoroutine(Flip(0.25f));
            flipTime += 1f;
        }
    }

    IEnumerator Flip(float duration)
    {
        rb.linearVelocity = new Vector2(0, 0);
        if(horSpeed > 0)
        {
            animator.SetBool("IsFlippingLeft", true);
            animator.SetBool("IsFlippingRight", false);
        }
        else
        {
            animator.SetBool("IsFlippingLeft", false);
            animator.SetBool("IsFlippingRight", true);
        }

        horSpeed = -horSpeed;
        animator.SetBool("Flipped", horSpeed<0?true:false);

        yield return new WaitForSeconds(duration);

        rb.linearVelocity = new Vector2(horSpeed, 0);
        animator.SetBool("IsFlippingLeft", false);
        animator.SetBool("IsFlippingRight", false);
    }
}
