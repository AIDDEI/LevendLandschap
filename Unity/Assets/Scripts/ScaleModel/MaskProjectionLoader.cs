using UnityEngine;
using System.IO;

public class MaskProjectionLoader : MonoBehaviour
{
    public static MaskProjectionLoader Instance { get; private set; }

    [Header("References")]
    public Transform plane;

    [Header("Projection Settings")]
    public Color parkColor = new Color(0.1f, 0.4f, 0.1f);
    public Color nonParkColor = new Color(0.2f, 0.2f, 0.2f);
    public bool invertMask = false;

    [Header("Flip Settings")]
    public bool flipX = false;
    public bool flipY = true;

    private string maskPath = "C:/Temp/MaskOutput/final_mask.png";

    private Texture2D maskTexture;
    private int maskWidth;
    private int maskHeight;

    public bool[,] walkableGrid;

    // Enforce a single instance of this component across the scene
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // Load the saved mask from disk, generate the walkable grid and apply the projection texture
    public void LoadAndApplyMask()
    {
        if (!File.Exists(maskPath))
        {
            return;
        }

        byte[] fileData = File.ReadAllBytes(maskPath);
        maskTexture = new Texture2D(2, 2);

        if (!maskTexture.LoadImage(fileData))
        {
            return;
        }

        maskTexture.filterMode = FilterMode.Point;
        maskTexture.wrapMode = TextureWrapMode.Clamp;

        maskWidth = maskTexture.width;
        maskHeight = maskTexture.height;

        Color32[] maskPixels = maskTexture.GetPixels32();

        GenerateGrid(maskPixels);
        ApplyProjectionTexture(maskPixels);
    }

    // Build a boolean walkable grid from the mask pixels
    void GenerateGrid(Color32[] maskPixels)
    {
        walkableGrid = new bool[maskWidth, maskHeight];

        for (int y = 0; y < maskHeight; y++)
        {
            for (int x = 0; x < maskWidth; x++)
            {
                Color32 c = maskPixels[y * maskWidth + x];

                bool isPark = c.r > 200;

                if (invertMask)
                {
                    isPark = !isPark;
                }

                walkableGrid[x, y] = isPark;
            }
        }
    }

    // Generate and apply a coloured projection texture based on the mask
    void ApplyProjectionTexture(Color32[] maskPixels)
    {
        Texture2D projectionTexture = new Texture2D(maskWidth, maskHeight, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[maskPixels.Length];

        for (int i = 0; i < maskPixels.Length; i++)
        {
            bool isPark = maskPixels[i].r > 200;

            if (invertMask)
            {
                isPark = !isPark;
            }

            pixels[i] = isPark ? parkColor : nonParkColor;
        }

        projectionTexture.SetPixels(pixels);
        projectionTexture.Apply();

        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            Material mat = new Material(Shader.Find("Unlit/Texture"));
            mat.mainTexture = projectionTexture;
            rend.material = mat;
        }
    }

    // Return whether the given world position falls within the walkable area
    public bool IsWalkable(Vector3 worldPos)
    {
        if (walkableGrid == null)
        {
            return false;
        }

        Vector2 grid = WorldToGrid(worldPos);
        return walkableGrid[(int)grid.x, (int)grid.y];
    }

    // Return whether the given world position and a surrounding margin are all walkable
    public bool IsSafeWalkable(Vector3 worldPos, int margin = 1)
    {
        if (walkableGrid == null)
        {
            return false;
        }

        Vector2 g = WorldToGrid(worldPos);

        for (int dx = -margin; dx <= margin; dx++)
        {
            for (int dy = -margin; dy <= margin; dy++)
            {
                int x = (int)g.x + dx;
                int y = (int)g.y + dy;

                if (x < 0 || y < 0 || x >= maskWidth || y >= maskHeight)
                {
                    return false;
                }

                if (!walkableGrid[x, y])
                {
                    return false;
                }
            }
        }

        return true;
    }

    // Return a random walkable world position within the mask, or Vector3.zero if none is found
    public Vector3 GetRandomWalkable(float planeWidth, float planeHeight)
    {
        for (int i = 0; i < 50; i++)
        {
            int x = Random.Range(0, maskWidth);
            int y = Random.Range(0, maskHeight);

            if (!walkableGrid[x, y])
            {
                continue;
            }

            Vector3 world =  GridToWorld(x, y);

            if (!IsSafeWalkable(world))
            {
                continue;
            }

            return world;
        }

        return Vector3.zero;
    }

    // Return a random position just outside one of the four edges of the plane
    public Vector3 GetRandomOutsidePosition(float planeWidth, float planeHeight)
    {
        float margin = 3f;
        int side = Random.Range(0, 4);

        switch (side)
        {
            case 0:
                return new Vector3(-planeWidth / 2f - margin, 0.05f, Random.Range(-planeHeight / 2f, planeHeight / 2f));
            case 1:
                return new Vector3(planeWidth / 2f + margin, 0.05f, Random.Range(-planeHeight / 2f, planeHeight / 2f));
            case 2:
                return new Vector3(Random.Range(-planeWidth / 2f, planeWidth / 2f), 0.05f, -planeHeight / 2f - margin);
            default:
                return new Vector3(Random.Range(-planeWidth / 2f, planeWidth / 2f), 0.05f, planeHeight / 2f + margin);
        }
    }

    // Convert a world position to grid coordinates, accounting for optional axis flipping
    Vector2 WorldToGrid(Vector3 worldPos)
    {
        var size = GetPlaneSize();

        float normX = (worldPos.x / size.x) + 0.5f;
        float normY = (worldPos.z / size.y) + 0.5f;

        if (flipX)
        {
            normX = 1f - normX;
        }

        if (flipY)
        {
            normY = 1f - normY;
        }

        int x = Mathf.Clamp(Mathf.FloorToInt(normX * maskWidth), 0, maskWidth - 1);
        int y = Mathf.Clamp(Mathf.FloorToInt(normY * maskHeight), 0 , maskHeight - 1);

        return new Vector2(x, y);
    }

    // Convert grid coordinates to a world position, accounting for optional axis flipping
    Vector3 GridToWorld(int x, int y)
    {
        var size = GetPlaneSize();

        float normX = (float)x / maskWidth;
        float normY = (float)y / maskHeight;

        if (flipX)
        {
            normX = 1f - normX;
        }

        if (flipY)
        {
            normY = 1f - normY;
        }

        float worldX = (normX - 0.5f) * size.x;
        float worldZ = (normY - 0.5f) * size.y;

        return new Vector3(worldX, 0.5f, worldZ);
    }

    // Retrieve the world-space width and depth of the projection plane
    Vector2 GetPlaneSize()
    {
        var size = plane.GetComponent<Renderer>().bounds.size;
        return new Vector2(size.x, size.z);
    }
}
