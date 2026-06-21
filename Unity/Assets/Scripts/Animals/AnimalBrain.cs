using UnityEngine;

public class AnimalBrain : MonoBehaviour
{
    [Header("Settings")]
    public float decisionInterval = 4f;
    public float clusterSwitchThreshold = 1.5f;
    public float wanderRadius = 4f;
    public float reevaluationCooldown = 2f;

    [Header("Runtime")]
    public bool forceReevaluation;

    private Animal animal;
    private AnimalType type;

    private float lastDecisionTime;
    private float lastReevaluationRequest;
    private MarkerCluster currentCluster;

    // Get a reference to the Animal component and read its type via reflection
    void Awake()
    {
        animal = GetComponent<Animal>();
        type = GetAnimalType(animal);
    }

    // Subscribe to cluster updates when this component becomes active
    void OnEnable()
    {
        ClusterSystem.OnClustersUpdated += OnClustersUpdated;
    }

    // Unsubscribe from cluster updates when this component is disabled
    void OnDisable()
    {
        ClusterSystem.OnClustersUpdated -= OnClustersUpdated;
    }

    void Update()
    {
        // Skip decision-making if the animal is leaving or in a busy state
        if (animal.IsLeaving || animal.IsBusyState)
        {
            return;
        }

        float interval = forceReevaluation ? 0.5f : decisionInterval;

        if (Time.time - lastDecisionTime < interval)
        {
            return;
        }

        lastDecisionTime = Time.time;
        forceReevaluation = false;

        ChooseBestCluster();
    }

    // Flag this animal for early re-evaluation when clusters are updated,
    // respecting a cooldown to avoid excessive re-evaluation
    void OnClustersUpdated()
    {
        if (Time.time - lastReevaluationRequest < reevaluationCooldown)
        {
            return;
        }

        lastReevaluationRequest = Time.time;
        forceReevaluation = true;
    }

    // Evaluate all clusters and direct the animal toward the most suitable one
    void ChooseBestCluster()
    {
        if (animal.CurrenState == Animal.State.Resting && animal.RestTimeRemaining > 0f)
        {
            return;
        }

        if (ClusterSystem.Clusters == null || ClusterSystem.Clusters.Count == 0)
        {
            // No clusters available: switch to wandering
            currentCluster = null;
            animal.SetInterest(Animal.Interest.Wander);

            if (animal.CurrenState != Animal.State.Wandering)
            {
                animal.SetInterest(Animal.Interest.Wander);
                animal.SetState(Animal.State.Wandering);
            }
            
            return;
        }

        // Find the cluster with the highest ecological score for this animal type
        MarkerCluster best = null;
        float bestScore = float.MinValue;

        foreach (var cluster in ClusterSystem.Clusters)
        {
            float score = cluster.GetScore(type);

            if (score > bestScore)
            {
                bestScore = score;
                best = cluster;
            }
        }

        if (best == null)
        {
            animal.SetState(Animal.State.Wandering);
            return;
        }

        // If avoidance is high enough, flee away from the cluster centre
        float avoidance = best.GetAvoidance(type);
        if (avoidance > 3f)
        {
            Vector3 fleeDir = (animal.transform.position - best.center).normalized;

            animal.SetInterest(Animal.Interest.Flee);
            animal.SetTarget(animal.transform.position + fleeDir * 6f);
            animal.SetState(Animal.State.Fleeing);

            return;
        }

        // Switch to a better cluster if the score improvement exceeds the threshold
        float currentScore = currentCluster != null
            ? currentCluster.GetScore(type)
            : float.MinValue;
        bool shouldSwitch = currentCluster == null || bestScore > currentScore + clusterSwitchThreshold;

        bool clusterChanged = false;

        if (shouldSwitch)
        {
            clusterChanged = currentCluster != best;
            currentCluster = best;
        }

        // Determine whether a new target within the cluster is needed
        bool isWanderingWithClusterInterest = animal.CurrenState == Animal.State.Wandering && currentCluster != null;
        bool needsNewTarget = clusterChanged || animal.HasReachedTarget() || isWanderingWithClusterInterest;

        if (!needsNewTarget)
        {
            return;
        }

        Vector3 target = FindValidTargetInCluster(best);
        animal.SetInterest(Animal.Interest.Cluster);
        animal.SetTarget(target);
        animal.SetState(Animal.State.Interested);
    }

    // Read the private type field from the Animal component using reflection
    AnimalType GetAnimalType(Animal a)
    {
        var field = typeof(Animal).GetField("type",
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance);
        
        return (AnimalType)field.GetValue(a);
    }

    // Find a random walkable position within the given cluster, falling back to the cluster centre
    Vector3 FindValidTargetInCluster(MarkerCluster cluster)
    {
        for (int i = 0; i < 10; i++)
        {
            Vector2 circle = Random.insideUnitCircle * wanderRadius;
            Vector3 target = cluster.center + new Vector3(circle.x, 0, circle.y);
            target.y = animal.transform.position.y;

            var mask = MaskProjectionLoader.Instance;

            if (mask == null || mask.IsWalkable(target))
            {
                return target;
            }
        }

        return cluster.center;
    }
}
