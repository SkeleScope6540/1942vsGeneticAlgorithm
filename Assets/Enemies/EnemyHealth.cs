using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 1;
    public GameObject deathEffect;
    public Collider2D hitbox;
    public int points = 100;
    void Start()
    {
        hitbox = GetComponent<Collider2D>();
        Destroy(gameObject, 30f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if(player)
        {
            player.TakeDamage(1);
            Explode();
        }
        GAAgentPlane gaplayer = collision.GetComponent<GAAgentPlane>();
        if(gaplayer)
        {
            gaplayer.TakeDamage(1);
            Explode();
        }
        PPOAgentPlane ppoplayer = collision.GetComponent<PPOAgentPlane>();
        if(ppoplayer)
        {
            ppoplayer.TakeDamage(1);
            Explode();
        }
    }

    public void TakeDamage(int damageTaken)
    {
        health -= damageTaken;
        if(health <= 0)
        {
            GameObject.Find("Statistics").GetComponent<Statistics>().AdjustScore(points);
            Explode();
        }
    }

    public void Explode()
    {
        Instantiate(deathEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
