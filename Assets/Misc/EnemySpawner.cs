using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    //Tipo di prefabbricato, offset x, offset y, tempo di attesa per prox wave
    [SerializeField]   public GameObject [] waves = new GameObject[10];
    [SerializeField]   public Transform [] positions = new Transform[10];
    public int currentWave = 0;
    public float nextWaveDuration = 2f;

    void Start()
    {
        StartCoroutine(NextWaveTimer(nextWaveDuration));
    }

    IEnumerator NextWaveTimer(float duration)
    {
        if(waves[currentWave] != null && positions[currentWave] != null)
        {
            Instantiate(waves[currentWave], positions[currentWave].position, Quaternion.identity);
        }
        yield return new WaitForSeconds(duration);
        currentWave++;
        if(currentWave<waves.Length)    StartCoroutine(NextWaveTimer(nextWaveDuration));
    }
}
