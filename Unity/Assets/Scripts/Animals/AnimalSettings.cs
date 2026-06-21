using UnityEngine;

public static class AnimalSettings
{
    // Generate a unique PlayerPrefs key for the given animal type
    private static string GetKey(AnimalType type)
    {
        return $"Animal_Enabled_{type}";
    }

    // Return whether the given animal type is enabled (defaults to true)
    public static bool IsEnabled(AnimalType type)
    {
        return PlayerPrefs.GetInt(GetKey(type), 1) == 1;
    }

    // Save the enabled state of the given animal type to PlayerPrefs
    public static void SetEnabled(AnimalType type, bool enabled)
    {
        PlayerPrefs.SetInt(GetKey(type), enabled ? 1 : 0);
        PlayerPrefs.Save();
    }
}
