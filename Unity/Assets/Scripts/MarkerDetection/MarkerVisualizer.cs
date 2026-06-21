using UnityEngine;
using System.Collections.Generic;

public class MarkerVisualizer : MonoBehaviour
{
    [Header("References")]
    public UDPReceiver udpReceiver;
    public PythonRunner pythonRunner;
    public Transform plane;
    public MarkerPrefabLibrary prefabLibrary;

    [Header("Settings")]
    public float stableTime = 2f;
    public float moveThreshold = 0.02f;
    public float timeBeforeRemove = 1.0f;

    private Dictionary<int, TrackedMarker> trackedMarkers = new Dictionary<int, TrackedMarker>();
    
    private bool isRunning = false;
    private bool isReady = false;

    private float planeWidth;
    private float planeHeight;
    private float worldScaleMultiplier = 1f;

    // Start marker detection on startup
    void Start()
    {
        StartDetection();
    }

    // Begin tracking markers and launch the Python marker detection script
    public void StartDetection()
    {
        isRunning = true;
        trackedMarkers.Clear();
        pythonRunner.StartMarkerDetection();
    }

    // Stop tracking, destroy all instantiated marker objects and clear the registery
    public void StopDetection()
    {
        isRunning = false;
        pythonRunner.StopMarkerDetection();

        foreach (var m in trackedMarkers.Values)
        {
            if (m.obj != null)
            {
                Destroy(m.obj);
            }
        }

        trackedMarkers.Clear();
        MarkerRegistery.ActiveMarkers.Clear();
        MarkerRegistery.Grid.Rebuild(MarkerRegistery.ActiveMarkers);
        MarkerRegistery.NotifyChanged();
    }

    void Update()
    {
        if (!isRunning || !isReady || udpReceiver.markers == null)
        {
            return;
        }

        bool hasChanged = false;
        HashSet<int> seenThisFrame = new HashSet<int>();

        foreach (var marker in udpReceiver.markers)
        {
            int instanceId = marker.instance_id;
            seenThisFrame.Add(instanceId);

            Vector3 pos = ConvertToWorld(marker.x, marker.y);

            // Skip markers that fall outside the walkable play area
            if (MaskProjectionLoader.Instance != null && !MaskProjectionLoader.Instance.IsWalkable(pos))
            {
                continue;
            }

            if (!trackedMarkers.ContainsKey(instanceId))
            {
                trackedMarkers[instanceId] = new TrackedMarker(marker.type_id);
            }

            var tracked = trackedMarkers[instanceId];

            float distance = Vector3.Distance(pos, tracked.lastPosition);
            float threshold = tracked.isStable ? moveThreshold * 3f : moveThreshold;

            if (distance > threshold)
            {
                // Marker has moved: reset stability and remove its GameObject if not yet stable
                tracked.lastPosition = pos;
                tracked.timer = 0f;

                if (tracked.obj != null && !tracked.isStable)
                {
                    Destroy(tracked.obj);
                    tracked.obj = null;
                    hasChanged = true;
                }

                tracked.isStable = false;
            }
            else
            {
                tracked.timer += Time.deltaTime;

                // Marker has been stable long enough: instantiate its prefab
                if (!tracked.isStable && tracked.timer >= stableTime)
                {
                    tracked.isStable = true;

                    GameObject prefab = prefabLibrary.GetPrefab(marker.type_id);

                    if (prefab != null)
                    {
                        Quaternion rot = Quaternion.Euler(0f, -marker.angle, 0f);
                        GameObject obj = Instantiate(prefab, pos, rot);
                        obj.name = $"Marker_{instanceId}_Type_{tracked.typeID}";
                        obj.transform.localScale *= worldScaleMultiplier;
                        tracked.obj = obj;
                        hasChanged = true;
                    }
                }

                // Keep the instantiated object in sync with the detected marker position
                if (tracked.obj != null)
                {
                    tracked.obj.transform.position = pos;
                    tracked.obj.transform.rotation = Quaternion.Euler(0f, -marker.angle, 0f);
                }
            }
        }

        // Remove markers that have not been seen for longer than the removal threshold
        List<int> toRemove = new List<int>();

        foreach (var kvp in trackedMarkers)
        {
            int id = kvp.Key;
            var tracked = kvp.Value;

            if (!seenThisFrame.Contains(id))
            {
                tracked.timeSinceLastSeen += Time.deltaTime;

                float removeThreshold = tracked.obj != null ? 5f : timeBeforeRemove;

                if (tracked.timeSinceLastSeen > removeThreshold)
                {
                    if (tracked.obj != null)
                    {
                        Destroy(tracked.obj);
                        hasChanged = true;
                    }

                    toRemove.Add(id);
                }
            }
            else
            {
                tracked.timeSinceLastSeen = 0f;
            }
        }

        foreach (int id in toRemove)
        {
            trackedMarkers.Remove(id);
        }

        UpdateMarkerRegisteryFromRawData(ref hasChanged);

        if (hasChanged)
        {
            MarkerRegistery.NotifyChanged();
        }
    }

    // Update the marker registry and spatial grid from raw tracked positions,
    // filtering out duplicates before notifying the cluster system
    void UpdateMarkerRegisteryFromRawData(ref bool hasChanged)
    {
        int previousCount = MarkerRegistery.ActiveMarkers.Count;

        MarkerRegistery.ActiveMarkers.Clear();

        if (MarkerRegistery.Grid == null)
        {
            MarkerRegistery.Grid = new MarkerSpatialGrid();
        }

        foreach (var kvp in trackedMarkers)
        {
            var tracked = kvp.Value;

            if (tracked.lastPosition == Vector3.zero)
            {
                continue;
            }

            // Skip duplicate markers of the same type that are too close together
            bool isDuplicate = false;
            foreach (var existing in MarkerRegistery.ActiveMarkers)
            {
                if (existing.type == (MarkerType)tracked.typeID && Vector3.Distance(existing.WorldPosition, tracked.lastPosition) < 0.5f)
                {
                    isDuplicate = true;
                    break;
                }
            }

            if (isDuplicate)
            {
                continue;
            }

            MarkerRegistery.ActiveMarkers.Add(new MarkerDataRuntime
            {
                type = (MarkerType)tracked.typeID,
                WorldPosition = tracked.lastPosition
            });
        }

        MarkerRegistery.Grid.Rebuild(MarkerRegistery.ActiveMarkers);

        if (MarkerRegistery.ActiveMarkers.Count != previousCount)
        {
            hasChanged = true;
        }

        ClusterSystem.Rebuild();
    }

    // Store the world-space dimensions of the projection plane and mark the visualizer as ready
    public void SetPlaneSize(float width, float height)
    {
        planeWidth = width;
        planeHeight = height;

        isReady = true;
    }

    // Store the world scale multiplier for scaling instantiated prefabs
    public void SetWorldScale(float multiplier)
    {
        worldScaleMultiplier = multiplier;
    }

    // Convert a camera pixel position to a world position on the projection plane
    Vector3 ConvertToWorld(int x, int y)
    {
        float normX = x / 1920f;
        float normY = y / 1080f;

        // Flip X axis to match the projection orientation
        normX = 1f - normX;

        float worldX = (normX - 0.5f) * planeWidth;
        float worldZ = (normY - 0.5f) * planeHeight;

        return new Vector3(worldX, 0.05f, worldZ);
    }
}

// Tracks the state of a single detected marker across frames
public class TrackedMarker
{
    public int typeID;
    public Vector3 lastPosition;
    public float timer = 0f;
    public bool isStable = false;
    public float timeSinceLastSeen = 0f;
    public GameObject obj;

    public TrackedMarker(int typeID)
    {
        this.typeID = typeID;
        this.lastPosition = Vector3.zero;
    }
}
