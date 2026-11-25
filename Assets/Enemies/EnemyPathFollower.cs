using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPathFollower : MonoBehaviour
{
    //Ultimo dei 3 script scritti da Gemini, questo è per far seguire il FlightPath all'aereo
    public FlightPath path;
    public string pathname;
    public float speed = 5f;

    // Direzione normalizzata attuale, utile se il tuo script di rotazione vuole leggerla direttamente
    public Vector2 MoveDirection { get; private set; }

    private Rigidbody2D rb;
    private List<Vector3> waypoints;
    private int currentIndex = 0;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // Assicura che la gravità non trascini l'aereo verso il basso
    }

    private void Start()
    {
        path = GameObject.Find(pathname).GetComponent<FlightPath>();

        if (path != null)
        {
            waypoints = path.GetEvenlySpacedPoints(0.2f);
            if (waypoints.Count > 0)
            {
                rb.position = waypoints[0];
                transform.position = waypoints[0];
            }
        }
        else
        {
            Debug.LogError("Enemy "+this.name+" did not find a valid path! Destroying gameObject!");
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        if (waypoints == null || waypoints.Count == 0) return;

        float step = speed * Time.fixedDeltaTime;
        Vector2 target = waypoints[currentIndex];

        // Passa al punto successivo quando siamo entro la distanza di un frame fisico
        while (Vector2.Distance(rb.position, target) <= Mathf.Max(0.05f, step))
        {
            currentIndex++;
            if (currentIndex >= waypoints.Count)
            {
                if (path.isLoop)
                {
                    currentIndex = 0;
                }
                else
                {
                    rb.linearVelocity = Vector2.zero;
                    Destroy(gameObject);
                    return;
                }
            }
            target = waypoints[currentIndex];
        }

        // Aggiorna esclusivamente il vettore velocità senza toccare la rotazione
        MoveDirection = (target - rb.position).normalized;
        rb.linearVelocity = MoveDirection * speed;
    }
}