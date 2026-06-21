using UnityEngine;
using System.Collections.Generic;

public static class ClusterSystem
{
    public static List<MarkerCluster> Clusters = new List<MarkerCluster>();
    public static float clusterRadius = 4f;
    public static event System.Action OnClustersUpdated;

    private static float lastRebuildTime = 0f;
    private static float rebuildCooldown = 1f;

    // Rebuild all clusters from the current active markers, respecting a cooldown to limit frequency
    public static void Rebuild()
    {
        if (Time.time - lastRebuildTime < rebuildCooldown)
        {
            return;
        }

        lastRebuildTime = Time.time;

        var markers = MarkerRegistery.ActiveMarkers;

        if (markers == null || markers.Count == 0)
        {
            Clusters.Clear();
            OnClustersUpdated?.Invoke();
            return;
        }

        Clusters.Clear();

        // Group markers into clusters using flood fill based on proximity
        HashSet<MarkerDataRuntime> visited = new HashSet<MarkerDataRuntime>();

        foreach (var marker in markers)
        {
            if (visited.Contains(marker))
            {
                continue;
            }

            MarkerCluster cluster = new MarkerCluster();
            FloodFill(marker, markers, visited, cluster);
            cluster.RecalculateCenter();
            cluster.CalculateDensity();
            Clusters.Add(cluster);
        }

        CalculateScores();
        OnClustersUpdated?.Invoke();
    }

    // Expand a cluster by adding all markers within clusterRadius using breadth-first search
    static void FloodFill(
        MarkerDataRuntime start,
        List<MarkerDataRuntime> all,
        HashSet<MarkerDataRuntime> visited,
        MarkerCluster cluster)
    {
        Queue<MarkerDataRuntime> queue = new Queue<MarkerDataRuntime>();
        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            cluster.markers.Add(current);

            foreach (var other in all)
            {
                if (visited.Contains(other))
                {
                    continue;
                }

                if (Vector3.Distance(current.WorldPosition, other.WorldPosition) <= clusterRadius)
                {
                    visited.Add(other);
                    queue.Enqueue(other);
                }
            }
        }
    }

    // Calculate the ecological score for each animal type per cluster based on marker weights and density
    static void CalculateScores()
    {
        foreach (var cluster in Clusters)
        {
            cluster.ClearScores();

            foreach (AnimalType type in System.Enum.GetValues(typeof(AnimalType)))
            {
                float score = 0f;

                foreach (var marker in cluster.markers)
                {
                    score += AnimalWeightDatabase.GetWeight(type, marker.type);
                }

                // Add a density bonus to favour larger clusters
                score += cluster.density * 0.25f;

                cluster.scores[type] = score;
            }

            cluster.CalculateAttractionAvoidance();
        }
    }
}
