using System;
using System.Collections.Generic;
using UnityEngine;

public class ReinforcementSensors : MonoBehaviour
{
    [Header("General")]
    [Tooltip("Il layer dei nemici")]
    public LayerMask enemyLayerMask;
    public GameObject laserPrefab;

    [Header("ValidShotRaycast")]
    [Tooltip("Booleano che diventa vero quando l'agente ha un nemico davanti e se spara lo dovrebbe colpire")]
    public bool validShotRaycastResult;
    public bool drawValidShotRaycastLine = true;
    private RaycastHit2D validShotRaycastHit;
    public LineRenderer validShotLineRenderer;

    [Header("NearestEnemies")]
    [Tooltip("Un array contenente gli x nemici più vicini al player")]
    public Vector2 [] nearestEnemies;
    [Tooltip("Il numero massimo di nemici a schermo")]
    public int maxNumberOfNearestEnemies = 5;
    public bool drawLinesToNearestEnemies;
    private List<GameObject> currentlyDrawnLinesToNearestEnemies = new List<GameObject>();

    void Start()
    {
        nearestEnemies = new Vector2[maxNumberOfNearestEnemies];
        validShotRaycastResult = validShotRaycastHit = Physics2D.Raycast(transform.position, transform.up, 12f, enemyLayerMask);
        if(validShotLineRenderer && drawValidShotRaycastLine)
        {
            validShotLineRenderer.SetPosition(0, transform.position);
            validShotLineRenderer.SetPosition(1, validShotRaycastHit.point);
            validShotLineRenderer.startWidth = validShotLineRenderer.endWidth = 0.075f;
            validShotLineRenderer.startColor = validShotLineRenderer.endColor = Color.green;        
        }
    }

    void Update()
    {
        UpdateValidShotRaycast();
        UpdateNearestEnemies();
    }

    void UpdateValidShotRaycast()
    {
        validShotRaycastResult = validShotRaycastHit = Physics2D.Raycast(transform.position, transform.up, 12f, enemyLayerMask);
        if(drawValidShotRaycastLine)
        {
            validShotLineRenderer.SetPosition(0, transform.position);
            validShotLineRenderer.SetPosition(1, validShotRaycastHit ? validShotRaycastHit.point : new Vector2(transform.position.x, 12f));
            validShotLineRenderer.startColor = validShotLineRenderer.endColor = validShotRaycastHit ? Color.red : Color.green;     
        }
        else validShotLineRenderer.startColor = validShotLineRenderer.endColor = Color.clear;
    }

    void UpdateNearestEnemies()
    {
        Collider2D[] tNearestEnemies = Physics2D.OverlapCircleAll(transform.position, 12f, enemyLayerMask);

        if(currentlyDrawnLinesToNearestEnemies.Count != 0)  foreach(GameObject v in currentlyDrawnLinesToNearestEnemies)    {Destroy(v);}
        currentlyDrawnLinesToNearestEnemies.Clear();
        
        for(int i = 0; i < nearestEnemies.Length; i ++)
        {
            float t = 100;
            int tid = 0;
            for(int j = 0; j < tNearestEnemies.Length; j++)
            {
                if(tNearestEnemies[j]!=null && Math.Abs(tNearestEnemies[j].transform.position.magnitude - transform.position.magnitude) < t)
                {
                    t = Math.Abs(tNearestEnemies[j].transform.position.magnitude - transform.position.magnitude);
                    nearestEnemies[i] = tNearestEnemies[j].transform.position;
                    tid = j;
                }
            }   
            if(tNearestEnemies[tid])    tNearestEnemies[tid] = null;
        }

        if(drawLinesToNearestEnemies)
        {
            foreach(Vector2 ne in nearestEnemies)
            {
                GameObject t = Instantiate(laserPrefab);
                LineRenderer tlr = t.GetComponent<LineRenderer>();
                tlr.SetPosition(0, transform.position);
                tlr.SetPosition(1, ne);
                tlr.startColor = tlr.endColor = Color.magenta;     
                tlr.startWidth = tlr.endWidth = 0.05f;
                currentlyDrawnLinesToNearestEnemies.Add(t);
            }   
        }
    }
}
