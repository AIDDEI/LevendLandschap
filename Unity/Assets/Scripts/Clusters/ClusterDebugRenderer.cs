using UnityEngine;

public class ClusterDebugRenderer : MonoBehaviour
{
    void OnDrawGizmos()
    {
        if (ClusterSystem.Clusters == null)
        {
            return;
        }

        foreach (var cluster in ClusterSystem.Clusters)
        {
            Gizmos.color = Color.purple;
            Gizmos.DrawSphere(cluster.center, 0.5f);

            Gizmos.color = Color.white;

            foreach (var marker in cluster.markers)
            {
                Gizmos.DrawLine(cluster.center, marker.WorldPosition);
            }
        }
    }
}
