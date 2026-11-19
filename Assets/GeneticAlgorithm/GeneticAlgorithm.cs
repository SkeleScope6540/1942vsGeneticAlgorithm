using UnityEngine;
using System.IO;
using System;
using UnityEngine.UI;

public class GeneticAlgorithm : MonoBehaviour
{
    //Up, down, left, right, shoot, nothing
    //I tasti direzionali sono toggle
    char [] commands = {'u','d','l','r','s','n'};
    float timeInBetweenCommands = 0.1f;
    private GeneticOutputLogger logger;
    public Text currentGenerationText;

    [Header("Sessione attuale")]
    public float simulationSpeed = 1f;
    public GameObject playerPrefab;
    public EnemySpawner enemySpawner;
    public GameObject currentPlayerRef;
    [Tooltip("La migliore lista di comandi finora ottenuta, è la somma di tutti i migliori genomi")]
    public string bestListOfCommands = "";
    [Tooltip("La lista di tutti gli individui iniziali della generazione corrente")]
    public GAAgentEntry [] individuals;
    [Tooltip("La lista di tutti gli individui migliori della generazione corrente, selezionati per essere l'origine di tutti i prossimi")]
    public GAAgentEntry [] bestIndividuals;
    [Tooltip("La generazione corrente")]
    public int currentGeneration = 1;
    [Tooltip("L'iterazione attuale di questa generazione, un'aggiunta mia finalizzata a raffinare ulteriormente il genoma attuale")]
    public int currentCycle = 1;

    [Header("Hyperparameters")]
    [Tooltip("Numero di generazioni totali che il programma dovrà simulare")]
    public int maxNumberOfGenerations = 10;
    [Tooltip("Numero di individui selezionati per generazione")]
    public int numberOfIndividuals = 10;
    private int currentIndividual = 0;
    [Tooltip("Nel nostro caso consideriamo come genoma la parte finale della lista di istruzioni, qui indichiamo quante ne contiamo")]
    public int lenghtOfGenome = 5;
    [Tooltip("Numero di iterazioni che eseguiamo su una singola sequenza di istruzioni, al fine di perfezionarla (se nessun agente sopravvive, si ritenta il ciclo corrente)")]
    public int cyclesPerGenome = 3;
    
    //Crossover
    //Mutazione
    //Selezione in base alla fitness function
    
    void Start()
    {
        currentGenerationText.text = "1.1";
        Time.timeScale = simulationSpeed;
        string folder = Path.Combine(Application.dataPath, "./GAOutputs");
        logger = new GeneticOutputLogger(folder, "output", ".txt");
        logger.WriteLine($"--- Run avviata il {System.DateTime.Now} ---");
        StartAlgorithm();
    }

    public void StartAlgorithm()
    {
        individuals = new GAAgentEntry[(numberOfIndividuals * numberOfIndividuals) + numberOfIndividuals];
        bestIndividuals = new GAAgentEntry[numberOfIndividuals];
        GenerateInitialPopulation();
        ExecuteCurrentIndividuals();
    }

    void GenerateInitialPopulation()
    {
        logger.WriteLine($"-- Generazione "+ currentGeneration);
        logger.WriteLine($"-- Ciclo "+ currentCycle);
        for(int j = 0; j < individuals.Length; j++)
        {
            if(individuals[j] == null)  individuals[j] = new GAAgentEntry(1,1,0,"", 3, 0, 0, 0);
            for(int i = 0; i < lenghtOfGenome; i++)
            {
                individuals[j].commands += commands[UnityEngine.Random.Range(0, commands.Length)];
            }
        }
    }

    void NextCycle()
    {
        EvaluateCurrentGeneration();
        if(currentCycle == cyclesPerGenome) NextGeneration();
        else currentCycle++;
        currentGenerationText.text = currentGeneration+"."+currentCycle;
        logger.WriteLine($"-- Generazione "+ currentGeneration);
        logger.WriteLine($"-- Ciclo "+ currentCycle);
        //Con k size della migliore generazione, consideriamo k * k indici per gli elementi dati dal crossover e altri k per la mutazione
        for(int i = 0; i < numberOfIndividuals; i++)
        {
            for(int j = 0; j < numberOfIndividuals; j++)
            {
                individuals[i+j].commands = Crossover(bestIndividuals[i].commands, bestIndividuals[j].commands);
            }
        }
        for(int i = 0; i < numberOfIndividuals; i++)
        {
            //Consideriamo da k * k a k * k + k - 1
            individuals[numberOfIndividuals * numberOfIndividuals + i].commands = Mutate(bestIndividuals[i].commands);
        }

        currentIndividual = 0;
        ExecuteCurrentIndividuals();
    }

    void NextGeneration()
    {
        bestListOfCommands += bestIndividuals[0].commands;
        currentGeneration++;
        currentCycle = 1;
        currentGenerationText.text = currentGeneration+"."+currentCycle;
        GenerateInitialPopulation();
    }

    string Crossover(string a, string b)
    {
        string t = "";
        for(int i = 0; i < a.Length; i ++)
        {
            t += i<(a.Length/2) ? a[i] : b[i];
        }
        return t;
    }

    string Mutate(string s)
    {
        char [] a = s.ToCharArray();
        a[UnityEngine.Random.Range(0, s.Length)] = commands[UnityEngine.Random.Range(0, commands.Length)];
        return new string(a);
    }

    void ExecuteCurrentIndividuals()
    {
        if(currentIndividual == individuals.Length)
        {
            if(currentGeneration == maxNumberOfGenerations)
            {
                Debug.Log("No more generations to do: script ended!");
            }
            Debug.Log("No more agents in this cycle!");
            NextCycle();
            return;
        }
        enemySpawner.Reset();
        currentPlayerRef = Instantiate(playerPrefab, new Vector2(0,-4), Quaternion.identity);
        currentPlayerRef.GetComponent<GAAgentPlane>().SetCommandListAndStart(currentIndividual, bestListOfCommands + individuals[currentIndividual].commands, timeInBetweenCommands, this);
    }

    public void AgentPing(int score, int livesLeft, float accuracy, int hitShots, int missedShots)
    {
        Debug.Log("Agent "+ currentIndividual +" has terminated his execution with score "+score+", "+livesLeft+" lives left and "+accuracy+"% accuracy!");
        individuals[currentIndividual].SetValues(currentGeneration, currentCycle, FitnessFunction(), null, livesLeft, score, hitShots, missedShots);
        logger.WriteLine($"Agente "+ currentIndividual 
        + ": fitness: " +  FitnessFunction()
        +" "+livesLeft+ " vite rimaste, " +
        "punteggio: "+score+
        ", precisione: " + accuracy + 
        ", comandi eseguiti: "+individuals[currentIndividual].commands);
        currentIndividual++;
        //Deve salvare generazione, ciclo, comandi, posizione, vite, punteggio, precisione (colpi a segno e mancati)
        ExecuteCurrentIndividuals();
    }

    int FitnessFunction()
    {
        int ffScore = individuals[currentIndividual].lives * 500 + individuals[currentIndividual].score + individuals[currentIndividual].hitShots * 50 + individuals[currentIndividual].missedShots * - 50;
        return ffScore;
    }

    void EvaluateCurrentGeneration()
    {
        Array.Sort(individuals, (a, b) => b.fitness.CompareTo(a.fitness));
        for(int i = 0; i < bestIndividuals.Length; i++)
        {
            bestIndividuals[i] = individuals [i];
        }

        logger.WriteLine($"-- Best of this cycle");

        int t = 0;
        foreach(GAAgentEntry gae in bestIndividuals)
        {
            t++;
            logger.WriteLine($"Agente "+ t 
            + ": fitness: " +  gae.fitness
            +" "+gae.lives+ " vite rimaste, " +
            "punteggio: "+gae.score+
            ", precisione: " + (float)gae.hitShots/(gae.hitShots+gae.missedShots)*100f + 
            ", comandi eseguiti: "+gae.commands);
            currentIndividual++;   
        }

        logger.WriteLine($"\n");
    }

    void OnDestroy()
    {
        logger.WriteLine($"--- Run terminata il {System.DateTime.Now} ---");

        logger?.Dispose();
    }
}
