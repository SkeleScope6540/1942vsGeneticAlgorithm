using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public Rigidbody2D rb;
    public float shotSpeed = 8;
    public GameObject impactEffect;
    public float lifeTime;
    public int damageDealth = 1;    
    // Start is called before the first frame update
    void Start()
    {
        rb.linearVelocity = transform.up * shotSpeed;
        lifeTime = Time.time + 2f;
    }

    void Update()
    {
        if(Time.time > lifeTime)
        {
            Instantiate(impactEffect, transform.position, transform.rotation);
            GameObject.Find("Statistics").GetComponent<Statistics>().MissedShot();
            Destroy(gameObject);
        }
    }


    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        EnemyHealth enemy = hitInfo.GetComponent<EnemyHealth>();
        if(enemy != null)
        {
            enemy.TakeDamage(damageDealth);
            GameObject.Find("Statistics").GetComponent<Statistics>().HitShot();
        }
        else
        {
            GameObject.Find("Statistics").GetComponent<Statistics>().MissedShot();
        }
        Instantiate(impactEffect, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
