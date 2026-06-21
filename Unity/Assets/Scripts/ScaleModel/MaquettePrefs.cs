using UnityEngine;

public static class MaquettePrefs
{
    private const string WIDTH_KEY = "maquette_width";
    private const string HEIGHT_KEY = "maquette_height";

    // Default dimensions represent a 16:9 aspect ratio in metres
    private const float DEFAULT_WIDTH = 2.0f;
    private const float DEFAULT_HEIGHT = 1.125f;

    // Save the maquette dimensions to PlayerPrefs
    public static void Save(float width, float height)
    {
        PlayerPrefs.SetFloat(WIDTH_KEY, width);
        PlayerPrefs.SetFloat(HEIGHT_KEY, height);
        PlayerPrefs.Save();
    }

    // Retrieve the saved width, falling back to the default if not set
    public static float Width => PlayerPrefs.GetFloat(WIDTH_KEY, DEFAULT_WIDTH);
    
    // Retrieve the saved height, falling back to the default if not set
    public static float Height => PlayerPrefs.GetFloat(HEIGHT_KEY, DEFAULT_HEIGHT);
}
