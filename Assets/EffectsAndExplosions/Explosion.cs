using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    float lifeTime;
    public float duration = 0.25f;
    // Start is called before the first frame update
    void Start()
    {
        lifeTime = Time.time + duration;
    }

    void Update()
    {
        if(lifeTime < Time.time)
        {
            Destroy(gameObject);
        }
    }
}
