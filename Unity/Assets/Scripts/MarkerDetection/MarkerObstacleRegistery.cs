using UnityEngine;
using System.Collections.Generic;

public static class MarkerObstacleRegistery
{
    private static readonly List<Bounds> obstacleBounds = new List<Bounds>();

    // Rebuild the obstacle list from the current set of active marker GameObjects
    public static void Rebuild(IEnumerable<GameObject> markerObjects)
    {
        obstacleBounds.Clear();

        foreach (var obj in markerObjects)
        {
            if (obj == null)
            {
                continue;
            }

            // Prefer collider bounds; fall back to renderer bounds if no collider is found
            Collider col = obj.GetComponentInChildren<Collider>();
            if (col != null)
            {
                obstacleBounds.Add(col.bounds);
                continue;
            }

            Renderer rend = obj.GetComponentInChildren<Renderer>();
            if (rend != null)
            {
                obstacleBounds.Add(rend.bounds);
            }
        }
    }

    // Return whether the given world position falls within any obstacle's footprint
    public static bool IsBlocked(Vector3 worldPos)
    {
        Vector3 flat = new Vector3(worldPos.x, 0f, worldPos.z);

        foreach (var b in obstacleBounds)
        {
            // Flatten the bounds on the Y axis to perform a top-down footprint check
            Vector3 center = new Vector3(b.center.x, 0f, b.center.z);
            Vector3 extents = new Vector3(b.extents.x, 999f, b.extents.z);
            Bounds flatBounds = new Bounds(center, extents * 2f);

            if (flatBounds.Contains(flat))
            {
                return true;
            }
        }

        return false;
    }

    // Calculate a steering force that pushes an agent away from nearby obstacles
    public static Vector3 GetAvoidanceSteering(Vector3 agentPos, float avoidanceRadius, float strength)
    {
        Vector3 force = Vector3.zero;

        foreach (var b in obstacleBounds)
        {
            Vector3 closest = b.ClosestPoint(agentPos);
            closest.y = agentPos.y;

            Vector3 away = agentPos - closest;
            float dist = away.magnitude;

            // Prevent division by zero with a small random offset if the agent is inside the obstacle
            if (dist < 0.001f)
            {
                away = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized;
                dist = 0.001f;
            }

            if (dist < avoidanceRadius)
            {
                float weight = 1f - (dist / avoidanceRadius);
                force += away.normalized * weight * strength;
            }
        }

        return force;
    }

    // Return the number of currently registered obstacles
    public static int Count => obstacleBounds.Count;
}
