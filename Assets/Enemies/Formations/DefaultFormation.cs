using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefaultFormation : MonoBehaviour
{
    public Vector2 pivot;
    public GameObject [] enemyPrefabs;
    public Transform [] spawnPoints;
    public float [] timersInBetweenSteps;
    public int currentPoint = 0;

    void Start()
    {
        transform.position = pivot;
        StartCoroutine(SpawnerCoroutine());
    }

    IEnumerator SpawnerCoroutine()
    {
        for(;currentPoint < timersInBetweenSteps.Length; currentPoint++)
        {
            Instantiate(enemyPrefabs[currentPoint], spawnPoints[currentPoint].position, Quaternion.identity);
            if(timersInBetweenSteps[currentPoint] != 0) yield return new WaitForSeconds(timersInBetweenSteps[currentPoint]);
        }
        Destroy(gameObject);
    }
}
