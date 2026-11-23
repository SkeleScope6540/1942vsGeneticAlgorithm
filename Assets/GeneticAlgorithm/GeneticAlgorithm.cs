using UnityEngine;
using System.IO;
using UnityEngine.UI;

public class GeneticAlgorithm : MonoBehaviour
{
    //Up, down, left, right, shoot, nothing
    //I tasti direzionali sono toggle
    char [] commands = {'u','d','l','r','s','n'};
    float timeInBetweenCommands = 0.1f;
    private GeneticOutputLogger logger;
    public Text currentGenerationText;
    public Text bestGenScore;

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
        bestGenScore.text = "N/A";
        bestListOfCommands = GameObject.Find("PersistentVariables").GetComponent<DontDestroyComponentScript>().gaStarterCommandsList;
        Time.timeScale = simulationSpeed;
        string folder = GetOutputFolderPath();
        logger = new GeneticOutputLogger(folder, "output", ".txt");
        logger.WriteLine($"--- Run avviata il {System.DateTime.Now} ---");
        StartAlgorithm();
    }
    private string GetOutputFolderPath()
    {
        #if UNITY_EDITOR
            // In Editor: salva nella root del progetto (accanto ad Assets)
            // Path.GetFullPath risolve il "../" mostrando un percorso pulito nei log
            return Path.GetFullPath(Path.Combine(Application.dataPath, "../Outputs"));
        #else
            // In Build: salva nella cartella dati persistente del sistema operativo
            return Path.Combine(Application.dataPath, "./GAOutputs");
        #endif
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
            individuals[j] = new GAAgentEntry(1,1,0,"", 3, 0, 0, 0);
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
        bestGenScore.text = ""+bestIndividuals[0].fitness;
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
        bestGenScore.text = ""+bestIndividuals[0].fitness;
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
        individuals[currentIndividual].SetValues(currentGeneration, currentCycle, 0, null, livesLeft, score, hitShots, missedShots);
        individuals[currentIndividual].fitness = FitnessFunction(individuals[currentIndividual]);
        logger.WriteLine($"Agente "+ currentIndividual + ": fitness: " +  individuals[currentIndividual].fitness +" "+livesLeft+ " vite rimaste, " + "punteggio: " + score + ", precisione: " + accuracy + ", comandi eseguiti: "+individuals[currentIndividual].commands);
        currentIndividual++;
        ExecuteCurrentIndividuals();
    }

    int FitnessFunction(GAAgentEntry aAgentEntry)
    {
        int ffScore = aAgentEntry.lives * 500 + aAgentEntry.score + aAgentEntry.hitShots * 50 + aAgentEntry.missedShots * - 50;
        return ffScore;
    }

    void EvaluateCurrentGeneration()
    {
        GAAgentEntry tgaae = new GAAgentEntry();
        float currentBestFF = int.MinValue;
        int tID = 0;
        for(int i = 0; i < bestIndividuals.Length; i++)
        {
            //Reset per non incorrere in valori di generazioni precedenti
            bestIndividuals[i] = null;
            tID = 0;
            for(int j = 0; j < individuals.Length; j++)
            {
                if(individuals[j] != null && currentBestFF <= individuals[j].fitness)
                {
                    currentBestFF = individuals[j].fitness;
                    tgaae = individuals[j];
                    tID = j;
                }
            }
            bestIndividuals[i] = new GAAgentEntry().GAAgentEntryFromPrefab(tgaae);
            currentBestFF = int.MinValue;
            individuals[tID].fitness = int.MinValue;
        }

        logger.WriteLine($"-- Best of this cycle");

        int t = 0;
        for(int j = 0; j < bestIndividuals.Length; j++)
        {
            t++;
            logger?.WriteLine("Agente "+ t 
            + ": fitness: " +  bestIndividuals[j]?.fitness
            +" "+bestIndividuals[j]?.lives+ " vite rimaste, " +
            "punteggio: "+bestIndividuals[j]?.score+
            ", precisione: " + (float)bestIndividuals[j]?.hitShots/(bestIndividuals[j]?.hitShots+bestIndividuals[j]?.missedShots)*100f + 
            ", comandi eseguiti: "+bestIndividuals[j]?.commands);
        }

        logger.WriteLine($"\n");
    }

    void OnDestroy()
    {
        logger.WriteLine($"\n");
        logger.WriteLine($"--- Run terminata il {System.DateTime.Now} ---");
        logger.WriteLine($"--- Stringa migliore: {bestListOfCommands}");

        logger?.Dispose();
    }
}
