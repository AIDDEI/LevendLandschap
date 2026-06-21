using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AnimalSpawner : MonoBehaviour
{
    [Header("References")]
    public Transform plane;

    [Header("Prefabs")]
    public GameObject daubentonsBatPrefab;
    public GameObject smallTortoiseshellPrefab;
    public GameObject houseSparrowPrefab;
    public GameObject longTailedTitPrefab;
    public GameObject hedgehogPrefab;

    [Header("Population Settings")]
    public List<AnimalPopulationSettings> populationSettings = new List<AnimalPopulationSettings>();

    [Header("Settings")]
    public float updateCooldown = 1f;

    private float lastUpdateTime = 0f;
    private bool isInitialized = false;

    private float planeWidth;
    private float planeHeight;

    private Dictionary<AnimalType, List<Animal>> activeAnimals = new Dictionary<AnimalType, List<Animal>>();

    // Subscribe to marker change events when this component becomes active
    void OnEnable()
    {
        MarkerRegistery.OnMarkerChanged += OnMarkerChanged;
    }

    // Unsubscribe from marker change events when this component is disabled
    void OnDisable()
    {
        MarkerRegistery.OnMarkerChanged -= OnMarkerChanged;
    }

    // Initialise plane dimensions, spawn the initial population and begin update cycle
    IEnumerator Start()
    {
        var size = plane.GetComponent<Renderer>().bounds.size;
        planeWidth = size.x;
        planeHeight = size.z;

        InitLists();

        // Wait for the mask and marker systems to be ready before spawning
        yield return new WaitForSeconds(1.0f);

        SpawnInitialPopulation();

        isInitialized = true;
        UpdateAnimals();
    }

    // Initialise an empty animal list for each animal type
    void InitLists()
    {
        foreach (AnimalType type in System.Enum.GetValues(typeof(AnimalType)))
        {
            activeAnimals[type] = new List<Animal>();
        }
    }

    // Trigger an animal population update when markers change, respecting the cooldown
    void OnMarkerChanged()
    {
        if (!isInitialized)
        {
            return;
        }

        if (Time.time - lastUpdateTime < updateCooldown)
        {
            return;
        }

        lastUpdateTime = Time.time;
        UpdateAnimals();
    }

    // Update the population for all animal types
    void UpdateAnimals()
    {
        HandleType(daubentonsBatPrefab, AnimalType.DaubentonsBat);
        HandleType(smallTortoiseshellPrefab, AnimalType.SmallTortoiseshell);
        HandleType(houseSparrowPrefab, AnimalType.HouseSparrow);
        HandleType(longTailedTitPrefab, AnimalType.LongTailedTit);
        HandleType(hedgehogPrefab, AnimalType.Hedgehog);
    }

    // Spawn or remove animals of the given type to match the calculated target population
    void HandleType(GameObject prefab, AnimalType type)
    {
        if (prefab == null)
        {
            return;
        }

        var list = activeAnimals[type];

        // If this species is disabled, send all active animals to leave
        if (!AnimalSettings.IsEnabled(type))
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                Animal animal = list[i];

                if (animal != null && !animal.IsLeaving)
                {
                    Vector3 exit = MaskProjectionLoader.Instance.GetRandomOutsidePosition(planeWidth, planeHeight);
                    animal.StartLeaving(exit);
                }
            }

            list.RemoveAll(item => item == null);
            return;
        }

        int maxSpawnPerUpdate = 2;
        int spawned = 0;
        int targetAmount = CalculatePopulation(type);

        // Spawn new animals from outside the park until the target is reached
        while (list.Count < targetAmount && spawned < maxSpawnPerUpdate)
        {
            Vector3 pos = MaskProjectionLoader.Instance.GetRandomOutsidePosition(planeWidth, planeHeight);

            GameObject obj = Instantiate(prefab, pos, Quaternion.identity);

            Animal animal = obj.GetComponent<Animal>();
            if (animal != null)
            {
                animal.Initialize(type, planeWidth, planeHeight);
            }

            list.Add(animal);
            spawned++;
        }

        // Send excess animals to leave if the population exceeds the target
        int excess = list.Count - targetAmount;
        for (int i = list.Count - 1; i >= 0 && excess > 0; i--)
        {
            Animal animal = list[i];

            if (animal != null && !animal.IsLeaving)
            {
                Vector3 exit = MaskProjectionLoader.Instance.GetRandomOutsidePosition(planeWidth, planeHeight);
                animal.StartLeaving(exit);
                excess--;
            }
        }

        list.RemoveAll(item => item == null);
    }

    // Spawn the initial baseline population for each species at startup
    void SpawnInitialPopulation()
    {
        foreach (AnimalPopulationSettings settings in populationSettings)
        {
            if (settings.initialAmount <= 0)
            {
                continue;
            }

            if (!AnimalSettings.IsEnabled(settings.type))
            {
                continue;
            }

            GameObject prefab = GetPrefab(settings.type);
            if (prefab == null)
            {
                continue;
            }

            var list = activeAnimals[settings.type];

            for (int i = 0; i < settings.initialAmount; i++)
            {
                Vector3 pos = MaskProjectionLoader.Instance.GetRandomOutsidePosition(planeWidth, planeHeight);
                GameObject obj = Instantiate(prefab, pos, Quaternion.identity);

                Animal animal = obj.GetComponent<Animal>();
                if (animal != null)
                {
                    animal.Initialize(settings.type, planeWidth, planeHeight);
                }

                list.Add(animal);
            }
        }
    }

    // Calculate the target population for a species based on cluster scores
    int CalculatePopulation(AnimalType type)
    {
        var settings = GetSettings(type);

        if (ClusterSystem.Clusters == null || ClusterSystem.Clusters.Count == 0)
        {
            return settings.initialAmount;
        }

        float score = GetClusterScore(type);
        float spawnThreshold = GetSpawnThreshold(type);

        if (score < spawnThreshold)
        {
            return 0;
        }

        // Normalise the score between the threshold and threshold+5 to determine population size
        float normalized = Mathf.InverseLerp(spawnThreshold, spawnThreshold + 5f, score);
        int target = Mathf.RoundToInt(Mathf.Lerp(settings.minAmount, settings.maxAmount, normalized));
        target = Mathf.Min(target, GetHardMax(type));

        return target;
    }

    // Calculate the weighted average cluster score for the given animal type
    float GetClusterScore(AnimalType type)
    {
        float total = 0f;
        int count = 0;

        foreach (var cluster in ClusterSystem.Clusters)
        {
            total += cluster.GetScore(type) * Mathf.Sqrt(cluster.markers.Count);
            count++;
        }

        if (count == 0)
        {
            return 0f;
        }

        return total / count;
    }

    // Return the population settings for the given animal type, or default values if not found
    AnimalPopulationSettings GetSettings(AnimalType type)
    {
        foreach (var s in populationSettings)
        {
            if (s.type == type)
            {
                return s;
            }
        }

        return new AnimalPopulationSettings
        {
            type = type,
            minAmount = 0,
            maxAmount = 5
        };
    }

    // Return the prefab associated with the given animal type
    GameObject GetPrefab(AnimalType type)
    {
        switch (type)
        {
            case AnimalType.DaubentonsBat:
                return daubentonsBatPrefab;

            case AnimalType.SmallTortoiseshell:
                return smallTortoiseshellPrefab;

            case AnimalType.HouseSparrow:
                return houseSparrowPrefab;

            case AnimalType.LongTailedTit:
                return longTailedTitPrefab;

            case AnimalType.Hedgehog:
                return hedgehogPrefab;

            default:
                return null;
        }
    }

    // Return the minimum ecological score required before a species begins spawning
    float GetSpawnThreshold(AnimalType type)
    {
        switch (type)
        {
            case AnimalType.DaubentonsBat:
                return 4.5f;
            
            case AnimalType.SmallTortoiseshell:
                return 2.0f;
            
            case AnimalType.HouseSparrow:
                return 1.5f;
            
            case AnimalType.LongTailedTit:
                return 3f;
            
            case AnimalType.Hedgehog:
                return 3.5f;
            
            default:
                return 2f;
        }
    }

    // Return the absolute maximum number of animals allowed per species regardless of score
    int GetHardMax(AnimalType type)
    {
        switch (type)
        {
            case AnimalType.DaubentonsBat:
                return 2;

            case AnimalType.SmallTortoiseshell:
                return 4;
            
            case AnimalType.HouseSparrow:
                return 6;
            
            case AnimalType.LongTailedTit:
                return 4;
            
            case AnimalType.Hedgehog:
                return 2;
            
            default:
                return 2;
        }
    }
}
