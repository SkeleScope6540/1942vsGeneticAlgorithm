using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GAAgentPlane : MonoBehaviour
{
    [Header("Genetic Algorithm Logic")]
    public string commands;
    // char [] commands = {'u','d','l','r','s','n'};
    [Tooltip("In seconds")]
    public float timeInBetweenCommands = 0.1f;
    public GeneticAlgorithm geneticAlgorithm;

    [Header("GAAgent Script Logic")]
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
    public Statistics statistics;

    void Awake()
    {
        health = maxHealth;   
        heartManager = GameObject.Find("LivesText").GetComponent<HeartManager>();
        statistics = GameObject.Find("Statistics").GetComponent<Statistics>();
        heartManager.DrawHearts(health);
    }

    public void SetCommandListAndStart(int agentNumber, string commandList, float timeInBetweenCommands, GeneticAlgorithm ga)
    {
        statistics.Reset();
        statistics.SetPlayerName("GAA"+agentNumber);
        this.timeInBetweenCommands = timeInBetweenCommands;
        commands = commandList;
        geneticAlgorithm = ga;
        StartCoroutine(ExecuteCommands());
    }

    IEnumerator ExecuteCommands()
    {
        for(int i = 0; i < commands.Length; i++)
        {
            switch (commands[i])
            {
                case 'u': //Up
                    verticalMove = verticalMove == 0 ? flySpeed : 0;
                    break;

                case 'd': //Down
                    verticalMove = verticalMove == 0 ? -flySpeed : 0;
                    break;

                case 'r': //Right
                    horizontalMove = horizontalMove == 0 ? flySpeed : 0;
                    break;

                case 'l': //Left
                    horizontalMove = horizontalMove == 0 ? -flySpeed : 0;
                    break;

                case 's': //Shoot           
                    Collider2D[] bulletsOnScreen = Physics2D.OverlapCircleAll(transform.position, 30, playerBulletMask);

                    if(bulletsOnScreen.Count() < maxBulletsOnScreen)
                    {
                        Instantiate(bullet, fp1.position, Quaternion.identity);
                    }
                    break;

                case 'n': //Nothing
                    horizontalMove = 0;
                    verticalMove = 0;
                    break;

                default:
                    Debug.LogError("Carattere "+ commands[i] +" non riconosciuto!");
                    break;
            }
            yield return new WaitForSeconds(timeInBetweenCommands);
        }
        TerminateExecution();
    }

    void TerminateExecution()
    {
        geneticAlgorithm.AgentPing(statistics.currentScore, health, statistics.accuracyValue, statistics.hitShots, statistics.missedShots);
        Die();
    }

    void Update()
    {
        //Per Contatto con ostacoli
        Collider2D[] colliders = new Collider2D[1];
        ContactFilter2D obstContactFilter = new ContactFilter2D();
        obstContactFilter.SetLayerMask(obstacleLayer);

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

        isHit = Physics2D.OverlapCollider(playerCollider, obstContactFilter, colliders);

        //Gestione danni
        if(isHit != 0 && iFramesActive == false)
        {
            StartCoroutine(IFrames(1f));
        }

        //Game over
        if(health <= 0)
        {
            TerminateExecution();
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
