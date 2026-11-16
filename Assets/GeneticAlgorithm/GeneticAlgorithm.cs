using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using UnityEngine;

public class GeneticAlgorithm : MonoBehaviour
{
    //Up, down, left, right, shoot, nothing
    //I tasti direzionali sono toggle
    char [] commands = {'u','d','l','r','s','n'};
    float timeInBetweenCommands = 0.1f;

    [Header("Sessione attuale")]
    public GameObject playerPrefab;
    public EnemySpawner enemySpawner;
    public GameObject currentPlayerRef;
    [Tooltip("La migliore lista di comandi finora ottenuta, è la somma di tutti i migliori genomi")]
    public string bestListOfCommands = "";
    [Tooltip("La lista di tutti gli individui iniziali della generazione corrente")]
    public GAAgentEntry [] individuals;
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
        //TODO: creare un file di testo dove salvare un dizionario di agenti passati con relative istruzioni
        StartAlgorithm();
    }

    public void StartAlgorithm()
    {
        individuals = new GAAgentEntry[numberOfIndividuals];
        GenerateInitialPopulation(lenghtOfGenome);
        ExecuteCurrentGeneration();
    }

    void GenerateInitialPopulation(int lenghtOfGenome)
    {
        for(int j = 0; j < individuals.Length; j++)
        {
            if(individuals[j] == null)  individuals[j] = new GAAgentEntry(1,1,"", new Vector2(0,-4), 3, 0, 0, 0);
            for(int i = 0; i < lenghtOfGenome; i++)
            {
                individuals[j].commands += commands[Random.Range(0, commands.Length)];
            }
        }
    }

    void Crossover()
    {}

    void Mutate()
    {}

    void ExecuteCurrentGeneration()
    {
        if(currentIndividual == individuals.Length)
        {
            Debug.Log("No more agents in this generation!");
            //Qui va la logica per proseguire alle prossime generazioni
            return;
        }
        enemySpawner.Reset();
        currentPlayerRef = Instantiate(playerPrefab, individuals[currentIndividual].position, Quaternion.identity);
        currentPlayerRef.GetComponent<GAAgentPlane>().SetCommandListAndStart(currentIndividual, individuals[currentIndividual].commands, timeInBetweenCommands, this);
    }

    public void AgentPing(int score, int livesLeft, float accuracy, int hitShots, int missedShots, Vector2 position)
    {
        Debug.Log("Agent "+ currentIndividual +" has terminated his execution with score "+score+", "+livesLeft+" lives left and "+accuracy+"% accuracy!");
        individuals[currentIndividual].SetValues(currentGeneration, currentCycle, null, position, livesLeft, score, hitShots, missedShots);
        currentIndividual++;
        //Deve salvare generazione, ciclo, comandi, posizione, vite, punteggio, precisione (colpi a segno e mancati)
        ExecuteCurrentGeneration();
    }

    void FitnessFunction()
    {}
}
