using UnityEngine;
using System;
using System.Collections.Generic;

public static class MarkerRegistery
{
    // List of all currently active markers in the scene
    public static List<MarkerDataRuntime> ActiveMarkers = new List<MarkerDataRuntime>();

    // Fired when any marker is added, removed or updated
    public static event Action OnMarkerChanged;
    public static event Action OnMarkersUpdated;

    // Notify all listeners that the marker state has changed and rebuild the spatial grid
    public static void NotifyChanged()
    {
        OnMarkerChanged?.Invoke();
        OnMarkersUpdated?.Invoke();
    }

    public static MarkerSpatialGrid Grid = new MarkerSpatialGrid();

    // Initialise or rebuild the spatial grid based on the current active markers
    public static void Initialize()
    {
        if (Grid == null)
        {
            Grid = new MarkerSpatialGrid();
        }

        Grid.Rebuild(ActiveMarkers);
    }
}

// Runtime representation of a detected marker, storing its type and world position
public class MarkerDataRuntime
{
    public MarkerType type;
    public Vector3 WorldPosition;
}
