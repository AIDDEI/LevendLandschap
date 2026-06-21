using UnityEngine;

[System.Serializable]
public class AnimalPopulationSettings
{
    public AnimalType type;

    [Header("Baseline")]
    public int initialAmount = 0;

    [Header("Dynamic population")]
    public int minAmount = 0;
    public int maxAmount = 10;
    public float spawnMultiplier = 1f;
}
