using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    //Tipo di prefabbricato, offset x, offset y, tempo di attesa per prox wave
    public GameObject [] waves;
    public float [] pauseAfterWave;
    public int currentWave = 0;

    void Start()
    {
        StartCoroutine(NextWaveTimer());
    }

    IEnumerator NextWaveTimer()
    {
        if(waves[currentWave] != null)
        {
            Instantiate(waves[currentWave]);
        }
        if(pauseAfterWave[currentWave] != 0)    yield return new WaitForSeconds(pauseAfterWave[currentWave]);
        currentWave++;
        if(currentWave<waves.Length)    StartCoroutine(NextWaveTimer());
    }
}
