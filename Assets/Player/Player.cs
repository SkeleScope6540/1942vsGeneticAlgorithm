using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Player : MonoBehaviour
{
    public bool canMove = true;
    public int maxBulletsOnScreen = 10;
    public LayerMask playerBulletMask;
    public float flySpeed = 8f;
    public Animator animator;
    public int health;
    public int maxHealth = 3;
    float horizontalMove;
    float verticalMove;
    public Collider2D playerCollider;
    public bool iFramesActive = false;
    public int isHit;
    public LayerMask obstacleLayer;
    public GameObject deathEffect;
    public GameObject bullet;
    public Transform fp1;
    public HeartManager heartManager;

    void Awake()
    {
        health = maxHealth;    
    }

    void Update()
    {
        //Per Contatto con ostacoli
        Collider2D[] colliders = new Collider2D[1]; // Adjust the size based on your needs
        ContactFilter2D obstContactFilter = new ContactFilter2D();
        obstContactFilter.SetLayerMask(obstacleLayer);

        //Gestione input sugli assi
        horizontalMove = Input.GetAxisRaw("Horizontal") * flySpeed;
        verticalMove = Input.GetAxisRaw("Vertical") * flySpeed;

        //Animazione destra/sinistra
        if(horizontalMove != 0)
        {
            animator.SetBool("isMoving", true);
            if(horizontalMove > 0)  animator.SetBool("MovingRight", true);
            else animator.SetBool("MovingRight", false);
        }
        else
        {
            animator.SetBool("isMoving", false);
        }

        
        Collider2D[] bulletsOnScreen = Physics2D.OverlapCircleAll(transform.position, 30, playerBulletMask);

        //Meccasnismo di fuoco
        if(Input.GetButtonDown("Fire1") && bulletsOnScreen.Count() < maxBulletsOnScreen)
        {
            Instantiate(bullet, fp1.position, Quaternion.identity);
        }

        isHit = Physics2D.OverlapCollider(playerCollider, obstContactFilter, colliders);

        //Gestione danni
        if(isHit != 0 && iFramesActive == false)
        {
            StartCoroutine(IFrames(1f));
        }

        //Game over: la nave esplode e appare una schermata con il cattivo che ride e i bottoni retry e menu
        if(health <= 0)
        {
            Die();
        }
    }

    void FixedUpdate()
    {
        if(canMove == true)
        {
            transform.position += new Vector3(horizontalMove * Time.fixedDeltaTime, verticalMove * Time.fixedDeltaTime,0);
        }
    }
    
    void Die()
    {
        Instantiate(deathEffect, transform.position, transform.rotation);
        GameObject.Find("Statistics").GetComponent<Statistics>().SetStatus("Dead");
        Destroy(gameObject);
    }

    public void TakeDamage(int damageTaken)
    {
        if(!iFramesActive)
        {
            health -= damageTaken;
            if(heartManager)heartManager.DrawHearts(health);
            StartCoroutine(IFrames(1f));
        }
    }

    IEnumerator IFrames(float duration)
    {
        iFramesActive = true;
        yield return new WaitForSeconds(duration);
        iFramesActive = false;
    }
}
