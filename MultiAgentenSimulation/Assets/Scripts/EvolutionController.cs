using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Logging;
using NN;
using UnityEngine;
using Random = UnityEngine.Random;

public class EvolutionController : MonoBehaviour
{
    public GameObject p1Prefab;
    public GameObject p2Prefab;
    
    public Transform p1Parent;
    public Transform p2Parent;

    [Range(0, 1000)]
    public long numberOfEvolutions;

    [Range(0, 200)]
    public long populationSizePerGroup;

    public long maxEpochLengthMs;

    public Transform spawnAreaOne;
    public Transform spawnAreaTwo;

    [Header("Reload")] 
    public bool reload;
    public string loadFromPath;

    private readonly Dictionary<GameObject, Player> _playersOne = new();
    private readonly Dictionary<GameObject, Player> _playersTwo = new();
    
    private List<NeuralNetwork> _populationBackup = new();
    
    private float _timer;
    private long _epocheCount;

    public static EvolutionController Instance;

    private string startTime = "Data_" +  DateTime.UtcNow.ToString("s").Replace(":", "-");
    
    public FoodSpawner foodSpawner;

    private EpochData curData = new(0, 0, 0, 0, 0, 0, 0, 0);
    private List<EpochData> epochData = new();
    
    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (!reload)
        {
            InitiateAgentsRandom();
        }
        else
        {
            InitiateAgentsFromLoad();
        }
    }

    private void InitiateAgentsFromLoad()
    {
        if (!Directory.Exists(loadFromPath))
        {
            while (true)
            {
                throw new SystemException("Can't find load from " + loadFromPath);
            }
        }

        var nns = Directory.GetFiles(loadFromPath, "*.nn").Select(NeuralNetwork.Load).ToList();
        
        for (int i = 0; i < populationSizePerGroup; i++)
        {
            SpawnAgent(true, nns[i]);
            SpawnAgent(false, nns[i]);
        }
        BackupPopulation();
    }

    void FixedUpdate()
    {
        if (_epocheCount >= numberOfEvolutions)
        {
            return;
        }
        
        _timer += Time.fixedDeltaTime;
        if (_timer >= maxEpochLengthMs || _playersOne.Count == 0)
        {
            Time.timeScale = 1f;
            
            Debug.LogWarning($"Epoche took longer or Group One Lost." +
                           $" Timer: {_timer}. Group One: {_playersOne.Count}. Restarting");
            _timer = 0;
            ClearField();
            NextEpoche();
            curData.Wiederholungen++;
        } else if (_playersTwo.Count == 0)
        {
            curData.AnzahlUeberlebende = _playersOne.Count;
            curData.DauerEpoche = _timer;
            int allDeaths = (int)curData.ProzentGetoetet + (int)curData.ProzentTTL + (int)curData.ProzentVerhungert;
            curData.ProzentGetoetet = (curData.ProzentGetoetet / allDeaths) * 100;
            curData.ProzentTTL = (curData.ProzentTTL / allDeaths) * 100;
            curData.ProzentVerhungert = (curData.ProzentVerhungert / allDeaths) * 100;
            
            epochData.Add(curData);
            curData = new(epoche: (int)_epocheCount,
                anzahlUeberlebende: 0,
                anzahlReproduktionen: 0,
                prozentVerhungert: 0,
                prozentGetoetet: 0,
                prozentTTL: 0,
                dauerEpoche: 0,
                wiederholungen: 0);
            
            Time.timeScale = 1f;
            Debug.Log("Epoche erhöht");
            //Good Path
            BackupPopulation();
            ClearField();
            NextEpoche();
            _epocheCount++;
            _timer = 0;

            WriteToCSV();
        }
    }

    private void WriteToCSV()
    {
        var path = Path.Combine(Application.dataPath, "data", startTime, "values.csv");
        CsvExporter.WriteEpochData(path, epochData);
    }

    private void InitiateAgentsRandom()
    {
        for (int i = 0; i < populationSizePerGroup; i++)
        {
            SpawnAgent(true);
            SpawnAgent(false);
        }
        BackupPopulation();
    }

    private void NextEpoche()
    {
        SpawnAllFromBackup();
        FillMissingAgents();

        SpawnGroupTwo();
        foodSpawner.ResetFood();
    }

    private void SpawnGroupTwo()
    {
        foreach (var kvp in _playersOne)
        {
            SpawnAgent(false, kvp.Value.neuralNetwork);
        }
    }

    private void SpawnAllFromBackup()
    {
        foreach (var state in _populationBackup)
        {
            SpawnAgent(true, state);
        }
    }

    private void FillMissingAgents()
    {
        long remaining = populationSizePerGroup - _populationBackup.Count;
        if (remaining <= 0)
        {
            return;
        }

        for (int i = 0; i < remaining; i++)
        {
            SpawnAgent(true, _populationBackup[Random.Range(0, _populationBackup.Count)]);
        }
    }

    public GameObject SpawnAgent(bool firstGroup, INeuralNetwork state = null)
    {
        if (firstGroup)
        {
            return SpawnAgent(p1Prefab, spawnAreaOne, p1Parent, Quaternion.identity, _playersOne, state);
        }
        return SpawnAgent(p2Prefab, spawnAreaTwo, p2Parent, Quaternion.Euler(0, 0, 180), _playersTwo, state);
    }

    private GameObject SpawnAgent(GameObject prefab,
        Transform spawnArea,
        Transform parent,
        Quaternion rotation,
        Dictionary<GameObject, Player> dict,
        INeuralNetwork state = null)
    {
        var go = Instantiate(prefab, RandomPosition(spawnArea), rotation, parent);
        var player = go.GetComponent<Player>();
        player.neuralNetwork = state ?? player.InitNeuralNetwork();
        
        dict.Add(go, player);
        SetEvents(player);
        return go;
    }

    private void ClearField()
    {
        foreach (var keyValuePair in _playersOne)
        {
            Destroy(keyValuePair.Key);
        }

        foreach (var keyValuePair in _playersTwo)
        {
            Destroy(keyValuePair.Key);
        }
        
        _playersOne.Clear();
        _playersTwo.Clear();
    }

    private void BackupPopulation()
    {
        var alive = _playersOne.Select(kvp => (NeuralNetwork)kvp.Value.neuralNetwork.Clone()).ToList();
        
        //Assure, that there are at least 50% of the last generation. The rest will be filled with elements of the pre-previous generation
        long remaining = populationSizePerGroup / 2L - alive.Count;
        if (remaining > 0)
        {
            var l = new List<NeuralNetwork>();
            for (int i = 0; i < remaining; i++)
            {
                l.Add(alive[Random.Range(0, alive.Count)]);
            }
            alive.AddRange(l);
        }
        
        alive.AddRange(_populationBackup.Skip(alive.Count));
        _populationBackup = alive;

        SafeAllNeuralNetworksToFile();
    }

    private void SafeAllNeuralNetworksToFile()
    {
        string basePath = Application.dataPath;
        var pathToDir = Path.Combine(basePath, "data", startTime, "NeuralNetworks", _epocheCount.ToString());
        Directory.CreateDirectory(pathToDir);
        
        int counter = 0;
        foreach (var neuralNetwork in _populationBackup)
        {
            var pathToFile = Path.Combine(pathToDir, counter++ + ".nn");
            neuralNetwork.Safe(pathToFile);
        }
    }

    private Vector3 RandomPosition(Transform area)
    {
        return new Vector2(Random.Range(area.transform.position.x - area.lossyScale.x / 2, area.transform.position.x + area.lossyScale.x / 2), Random.Range(area.transform.position.y - area.lossyScale.y / 2, area.transform.position.y + area.lossyScale.y / 2));
    }

    private void SetEvents(params Player[] players)
    {
        foreach (Player player in players)
        {
            player.AddPlayer += AddPlayerHandler;
            player.DeletePlayer += DeletePlayerHandler;
        }
    }

    private void DeletePlayerHandler(GameObject playerToRemove, DeathCause cause)
    {
        if (_playersOne.ContainsKey(playerToRemove))
        {
            switch (cause)
            {
                case DeathCause.Killed:
                    curData.ProzentGetoetet++;
                    break;
                case DeathCause.Starved:
                    curData.ProzentVerhungert++;
                    break;
                case DeathCause.TimeToLiveExpired:
                    curData.ProzentTTL++;
                    break;
            }
        }
        _playersOne.Remove(playerToRemove);
        _playersTwo.Remove(playerToRemove);
        Destroy(playerToRemove);
    }

    private void AddPlayerHandler(GameObject playerToAdd)
    {
        var player = GetPlayerFromGameObject(playerToAdd);
        if (player is PlayerEvolutionary)
        {
            curData.AnzahlReproduktionen++;
        }
    }

    public Player GetPlayerFromGameObject(GameObject gameObject)
    {
        return _playersOne.TryGetValue(gameObject, out Player player) ? player : _playersTwo[gameObject];
    }

    public NeuralNetwork GetRandomFromBackup()
    {
        return _populationBackup[Random.Range(0, _populationBackup.Count)];
    }
}
