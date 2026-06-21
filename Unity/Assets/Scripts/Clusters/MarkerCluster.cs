using UnityEngine;
using System.Collections.Generic;

public class MarkerCluster
{
    public List<MarkerDataRuntime> markers = new List<MarkerDataRuntime>();
    public Dictionary<AnimalType, float> scores = new Dictionary<AnimalType, float>();

    public Vector3 center;
    public float density;

    public Dictionary<AnimalType, float> attraction = new Dictionary<AnimalType, float>();
    public Dictionary<AnimalType, float> avoidance = new Dictionary<AnimalType, float>();

    // Recalculate the centre position as the average of all marker positions
    public void RecalculateCenter()
    {
        if (markers.Count == 0)
        {
            center = Vector3.zero;
            return;
        }

        Vector3 sum = Vector3.zero;
        foreach (var m in markers)
        {
            sum += m.WorldPosition;
        }

        center = sum / markers.Count;
    }

    // Clear all scores, attraction and avoidance values
    public void ClearScores()
    {
        scores.Clear();
        attraction.Clear();
        avoidance.Clear();
    }

    // Return the total ecological score for the given animal type, or 0 if not set
    public float GetScore(AnimalType type)
    {
        if (scores.TryGetValue(type, out float value))
        {
            return value;
        }

        return 0f;
    }

    // Return the attraction value for the given animal type, or 0 if not set
    public float GetAttraction(AnimalType type)
    {
        if (attraction.TryGetValue(type, out float value))
        {
            return value;
        }

        return 0f;
    }

    // Return the avoidance value for the given animal type, or 0 if not set
    public float GetAvoidance(AnimalType type)
    {
        if (avoidance.TryGetValue(type, out float value))
        {
            return value;
        }

        return 0f;
    }

    // Set the cluster density based on the number of markers it contains
    public void CalculateDensity()
    {
        density = markers.Count;
    }

    // Split each score into a separate attraction or avoidance value based on its sign
    public void CalculateAttractionAvoidance()
    {
        foreach (var kvp in scores)
        {
            float score = kvp.Value;

            if (score >= 0f)
            {
                attraction[kvp.Key] = score;
                avoidance[kvp.Key] = 0f;
            }
            else
            {
                attraction[kvp.Key] = 0f;
                avoidance[kvp.Key] = -score;
            }
        }
    }
}
