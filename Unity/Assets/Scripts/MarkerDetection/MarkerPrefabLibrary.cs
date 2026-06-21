using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class MarkerPrefabEntry
{
    public MarkerType type;
    public GameObject prefab;
}

public class MarkerPrefabLibrary : MonoBehaviour
{
    public List<MarkerPrefabEntry> entries;
    private Dictionary<MarkerType, GameObject> lookup;

    // Build a dictionary from the inspector-assigned entries for fast prefab lookup
    void Awake()
    {
        lookup = new Dictionary<MarkerType, GameObject>();

        foreach (var entry in entries)
        {
            if (!lookup.ContainsKey(entry.type))
            {
                lookup.Add(entry.type, entry.prefab);
            }
        }
    }

    // Return the prefab associated with the given marker type ID, or null if not found
    public GameObject GetPrefab(int typeId)
    {
        MarkerType type = (MarkerType)typeId;

        if (lookup.ContainsKey(type))
        {
            return lookup[type];
        }

        return null;
    }
}
