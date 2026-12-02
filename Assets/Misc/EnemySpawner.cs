using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    //Tipo di prefabbricato, offset x, offset y, tempo di attesa per prox wave
    public GameObject [] waves;
    public float [] pauseAfterWave;
    public int currentWave = 0;
    public LayerMask enemyMask;
    public Coroutine currentCoroutine;
    public List<GameObject> activeWaves = new List<GameObject>();

    void Start()
    {
        currentCoroutine = StartCoroutine(NextWaveTimer());
    }

    IEnumerator NextWaveTimer()
    {
        if(waves[currentWave] != null)
        {
            activeWaves.Add(Instantiate(waves[currentWave]));
        }
        if(pauseAfterWave[currentWave] != 0)    yield return new WaitForSeconds(pauseAfterWave[currentWave]);
        currentWave++;
        if(currentWave<waves.Length)    
        {
            currentCoroutine = StartCoroutine(NextWaveTimer());
        }
        else
        {
            Reset();
        }
    }

    public void Reset()
    {
        if(currentCoroutine != null)    StopCoroutine(currentCoroutine);
        if(GameObject.Find("PPOPLane")!= null)
        {
            GameObject.Find("PPOPLane").GetComponent<PPOAgentPlane>().EndEpisode();
        }
        currentWave = 0;
        foreach(GameObject w in activeWaves) Destroy(w);
        activeWaves.Clear();
        Collider2D[] enemiesOnScreen = Physics2D.OverlapCircleAll(transform.position, 30, enemyMask);
        foreach(Collider2D e in enemiesOnScreen) Destroy(e.gameObject);
        StartCoroutine(NextWaveTimer());
    }
}
