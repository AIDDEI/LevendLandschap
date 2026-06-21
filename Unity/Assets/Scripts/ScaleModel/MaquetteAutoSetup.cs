using UnityEngine;

public class MaquetteAutoSetup : MonoBehaviour
{
    [Header("References")]
    public Transform plane;
    public Camera cam;
    public MarkerVisualizer markerVisualizer;

    [Header("Scaling")]
    public float worldScaleMultiplier = 5f;

    private const float UNITY_PLANE_SIZE = 10f;

    // Apply settings and notify dependents of the plane size on startup
    void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;

        ApplySettings();
        NotifyPlaneSize();
    }

    // Scale the projection plane and camera based on the saved maquette dimensions
    public void ApplySettings()
    {
        if (plane == null || cam == null)
        {
            return;
        }

        float width = MaquettePrefs.Width;
        float height = MaquettePrefs.Height;

        height = width * (9f / 16f);

        float scaleX = (width / UNITY_PLANE_SIZE) * worldScaleMultiplier;
        float scaleZ = (height / UNITY_PLANE_SIZE) * worldScaleMultiplier;

        plane.localScale = new Vector3(scaleX, 1, scaleZ);

        // Position and orient the orthographic camera to match the projection plane
        cam.orthographic = true;
        cam.transform.position = new Vector3(0, 5f, 0);
        cam.transform.rotation = Quaternion.Euler(90f, 180f, 0f);
        cam.orthographicSize = (height / 2f) * worldScaleMultiplier;

        // Load the mask and notify the marker visualizer of the current world scale
        if (MaskProjectionLoader.Instance != null)
        {
            MaskProjectionLoader.Instance.LoadAndApplyMask();
        }

        if (markerVisualizer != null)
        {
            markerVisualizer.SetWorldScale(worldScaleMultiplier);
        }
    }

    // Pass the actual world-space plane dimensions to the marker visualizer
    void NotifyPlaneSize()
    {
        var size = plane.GetComponent<Renderer>().bounds.size;

        if (markerVisualizer != null)
        {
            markerVisualizer.SetPlaneSize(size.x, size.z);
        }
    }
}
