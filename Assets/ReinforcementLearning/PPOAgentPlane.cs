using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class PPOAgentPlane : Agent
{
    [Header("Impostazioni Movimento e Combattimento")]
    public bool canMove = true;
    public float flySpeed = 8f;
    public int maxBulletsOnScreen = 10;
    public LayerMask playerBulletMask;
    public LayerMask enemyLayer; // Layer dei nemici per il sensore frontale

    [Header("Limiti Area di Gioco (Local Position)")]
    public Vector2 minBounds = new Vector2(-8f, -4.5f);
    public Vector2 maxBounds = new Vector2(8f, 4.5f);

    [Header("Salute e Riferimenti Scena")]
    public int health;
    public int maxHealth = 3;
    public bool iFramesActive = false;
    public Collider2D playerCollider;
    public Animator animator;
    public GameObject deathEffect;
    public GameObject bullet;
    public Transform fp1;
    public HeartManager heartManager;
    public Statistics statistics;

    private float horizontalMove;
    private float verticalMove;
    private Vector3 startLocalPosition;
    private int lastScore = 0;

    public override void Initialize()
    {
        startLocalPosition = transform.localPosition;
        if (heartManager == null) heartManager = GameObject.Find("LivesText")?.GetComponent<HeartManager>();
        if (statistics == null) statistics = GameObject.Find("Statistics")?.GetComponent<Statistics>();
    }

    // Sostituisce Awake + SetCommandListAndStart + Die/Destroy
    public override void OnEpisodeBegin()
    {
        // 1. Reset posizione e stato aereo
        transform.localPosition = startLocalPosition;
        horizontalMove = 0f;
        verticalMove = 0f;
        canMove = true;
        iFramesActive = false;
        StopAllCoroutines();

        // 2. Reset salute e UI
        health = maxHealth;
        if (heartManager != null) heartManager.DrawHearts(health);

        // 3. Reset statistiche e punteggio
        if (statistics != null)
        {
            statistics.Reset();
            statistics.SetPlayerName("PPO_Agent");
        }
        lastScore = 0;

        // 4. IMPORTANTE: Qui devi resettare i nemici e i proiettili del livello
        GameObject.Find("Background").GetComponent<EnemySpawner>().Reset();
    }

    // Input per la rete neurale (Space Size = 5)
    public override void CollectObservations(VectorSensor sensor)
    {
        // 1-2. Posizione normalizzata dell'aereo (-1 a 1)
        float normX = Mathf.InverseLerp(minBounds.x, maxBounds.x, transform.localPosition.x) * 2f - 1f;
        float normY = Mathf.InverseLerp(minBounds.y, maxBounds.y, transform.localPosition.y) * 2f - 1f;
        sensor.AddObservation(normX);
        sensor.AddObservation(normY);

        // 3. Salute attuale normalizzata (0 a 1)
        sensor.AddObservation((float)health / maxHealth);

        // 4. Può sparare? (controlla il tuo limite maxBulletsOnScreen)
        Collider2D[] bulletsOnScreen = Physics2D.OverlapCircleAll(transform.position, 30f, playerBulletMask);
        bool canShoot = bulletsOnScreen.Length < maxBulletsOnScreen;
        sensor.AddObservation(canShoot ? 1f : 0f);

        // 5. Booleano: nemico direttamente davanti (BoxCast verticale largo come l'aereo)
        RaycastHit2D enemyAhead = Physics2D.BoxCast(fp1.position, new Vector2(0.8f, 0.2f), 0f, Vector2.up, 15f, enemyLayer);
        sensor.AddObservation(enemyAhead.collider != null ? 1f : 0f);
    }

    // Sostituisce il tuo switch(commands[i])
    public override void OnActionReceived(ActionBuffers actions)
    {
        int actX = actions.DiscreteActions[0];     // 0: fermo, 1: sinistra, 2: destra
        int actY = actions.DiscreteActions[1];     // 0: fermo, 1: giù, 2: su
        int actShoot = actions.DiscreteActions[2]; // 0: non sparare, 1: spara

        // Movimento Orizzontale
        if (actX == 1) horizontalMove = -flySpeed;
        else if (actX == 2) horizontalMove = flySpeed;
        else horizontalMove = 0f;

        // Movimento Verticale
        if (actY == 1) verticalMove = -flySpeed;
        else if (actY == 2) verticalMove = flySpeed;
        else verticalMove = 0f;

        // Sparo
        if (actShoot == 1)
        {
            Collider2D[] bulletsOnScreen = Physics2D.OverlapCircleAll(transform.position, 30f, playerBulletMask);
            if (bulletsOnScreen.Length < maxBulletsOnScreen)
            {
                Instantiate(bullet, fp1.position, Quaternion.identity);
                // Piccola penalità per evitare che spari a vuoto continuamente
                AddReward(-0.002f);
            }
        }

        // Controlla se statistics.currentScore è aumentato (es. nemico abbattuto)
        if (statistics != null && statistics.currentScore > lastScore)
        {
            int deltaScore = statistics.currentScore - lastScore;
            AddReward(deltaScore * 0.01f); // Scala il punteggio in ricompensa (es. +100 pt -> +1.0 reward)
            lastScore = statistics.currentScore;
        }

        // Piccola ricompensa di sopravvivenza per ogni step
        AddReward(0.001f);
    }

    // Per testare manualmente con la tastiera (Behavior Type = Heuristic Only)
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discrete = actionsOut.DiscreteActions;
        discrete[0] = Input.GetAxisRaw("Horizontal") < 0 ? 1 : (Input.GetAxisRaw("Horizontal") > 0 ? 2 : 0);
        discrete[1] = Input.GetAxisRaw("Vertical") < 0 ? 1 : (Input.GetAxisRaw("Vertical") > 0 ? 2 : 0);
        discrete[2] = Input.GetKey(KeyCode.Space) ? 1 : 0;
    }

    void Update()
    {
        // Gestione animazioni identica al tuo script originale
        if (animator != null)
        {
            if (horizontalMove != 0)
            {
                animator.SetBool("isMoving", true);
                animator.SetBool("MovingRight", horizontalMove > 0);
            }
            else
            {
                animator.SetBool("isMoving", false);
            }
        }
    }

    void FixedUpdate()
    {
        if (canMove)
        {
            Vector3 nextPos = transform.localPosition + new Vector3(horizontalMove * Time.fixedDeltaTime, verticalMove * Time.fixedDeltaTime, 0f);
            // Blocca l'aereo dentro i bordi dello schermo
            nextPos.x = Mathf.Clamp(nextPos.x, minBounds.x, maxBounds.x);
            nextPos.y = Mathf.Clamp(nextPos.y, minBounds.y, maxBounds.y);
            transform.localPosition = nextPos;
        }
    }

    // Chiamato dai nemici o dai proiettili nemici quando colpiscono il player
    public void TakeDamage(int damageTaken)
    {
        if (!iFramesActive)
        {
            health -= damageTaken;
            if (heartManager != null) heartManager.DrawHearts(health);

            // Penalità per aver subito danno
            AddReward(-0.5f);

            if (health <= 0)
            {
                if (deathEffect != null) Instantiate(deathEffect, transform.position, transform.rotation);
                AddReward(-1.0f); // Penalità morte
                EndEpisode();     // Riavvia subito l'episodio senza distruggere il GameObject
            }
            else
            {
                StartCoroutine(IFrames(1f));
            }
        }
    }

    // Chiama questo metodo dallo script di fine livello quando il player supera lo stage
    public void OnLevelCleared()
    {
        AddReward(5.0f);
        EndEpisode();
    }

    private System.Collections.IEnumerator IFrames(float duration)
    {
        iFramesActive = true;
        yield return new WaitForSeconds(duration);
        iFramesActive = false;
    }
}