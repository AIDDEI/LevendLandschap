using UnityEngine;
using System.Collections.Generic;

public class MarkerSpatialGrid
{
    private Dictionary<Vector2Int, List<MarkerDataRuntime>> grid = new();
    private float cellSize = 5f;

    // Rebuild the grid from the current list of active markers
    public void Rebuild(List<MarkerDataRuntime> markers)
    {
        grid.Clear();

        foreach (var m in markers)
        {
            Vector2Int cell = WorldToCell(m.WorldPosition);

            if (!grid.ContainsKey(cell))
            {
                grid[cell] = new List<MarkerDataRuntime>();
            }

            grid[cell].Add(m);
        }
    }

    // Return all markers within a given radius of a world position
    public List<MarkerDataRuntime> GetNearby(Vector3 worldPos, float radius)
    {
        List<MarkerDataRuntime> result = new List<MarkerDataRuntime>();

        int cellRadius = Mathf.CeilToInt(radius / cellSize);

        Vector2Int center = WorldToCell(worldPos);

        for (int x = -cellRadius; x <= cellRadius; x++)
        {
            for (int y = -cellRadius; y <= cellRadius; y++)
            {
                Vector2Int cell = new Vector2Int(center.x + x, center.y + y);

                if (!grid.ContainsKey(cell))
                {
                    continue;
                }

                result.AddRange(grid[cell]);
            }
        }

        return result;
    }

    // Convert a world position to a grid cell coordinate
    private Vector2Int WorldToCell(Vector3 pos)
    {
        return new Vector2Int(
            Mathf.FloorToInt(pos.x / cellSize),
            Mathf.FloorToInt(pos.z / cellSize)
        );
    }
}
