using UnityEngine;
using System.Collections.Generic;

public class MarkerFeedbackUI : MonoBehaviour
{
    [Header("References")]
    public AnimalSpawner animalSpawner;
    
    private List<MarkerDataRuntime> previousMarkers = new List<MarkerDataRuntime>();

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

    // Compare the current marker list to the previous frame and trigger feedback for new markers
    void OnMarkerChanged()
    {
        List<MarkerDataRuntime> current = MarkerRegistery.ActiveMarkers;

        foreach (var marker in current)
        {
            bool isNew = true;

            foreach (var prev in previousMarkers)
            {
                if (prev.type == marker.type && Vector3.Distance(prev.WorldPosition, marker.WorldPosition) < 0.5f)
                {
                    isNew = false;
                    break;
                }
            }

            if (isNew)
            {
                ShowFeedbackForMarker(marker.type);
            }
        }

        previousMarkers = new List<MarkerDataRuntime>(current);
    }

    // Show positive or negative feedback on all active animals based on the placed marker's ecological weight
    void ShowFeedbackForMarker(MarkerType markerType)
    {
        // Access the private activeAnimals dictionary from AnimalSpawner via reflection
        var field = typeof(AnimalSpawner).GetField(
            "activeAnimals",
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance
        );

        if (field == null)
        {
            return;
        }

        var activeAnimals = field.GetValue(animalSpawner) as Dictionary<AnimalType, List<Animal>>;

        if (activeAnimals == null)
        {
            return;
        }

        foreach (var kvp in activeAnimals)
        {
            AnimalType animalType = kvp.Key;
            List<Animal> animals = kvp.Value;

            float weight = AnimalWeightDatabase.GetWeight(animalType, markerType);

            // Skip if this marker has no ecological effect on this species
            if (weight == 0f || animals.Count == 0)
            {
                continue;
            }

            bool isPositive = weight > 0f;

            foreach (var animal in animals)
            {
                if (animal == null)
                {
                    continue;
                }

                animal.ShowFeedback(isPositive);
            }
        }
    }
}
