using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class AnimalTypeSettings : MonoBehaviour
{
    [Header("UI Elements")]
    public Transform toggleContainer;
    public GameObject togglePrefab;

    private List<(AnimalType type, Toggle toggle)> toggles = new List<(AnimalType, Toggle)>();

    // Rebuild the toggle list each time this panel becomes active
    void OnEnable()
    {
        BuildToggles();
    }

    // Instantiate a toggle for each animal type and bind it to AnimalSettings
    void BuildToggles()
    {
        foreach (Transform child in toggleContainer)
        {
            Destroy(child.gameObject);
        }

        toggles.Clear();

        foreach (AnimalType type in System.Enum.GetValues(typeof(AnimalType)))
        {
            GameObject obj = Instantiate(togglePrefab, toggleContainer);

            Toggle toggle = obj.GetComponent<Toggle>();
            Text label = obj.GetComponentInChildren<Text>();

            if (label != null)
            {
                label.text = GetDisplayName(type);
            }

            bool IsEnabled = AnimalSettings.IsEnabled(type);
            toggle.isOn = IsEnabled;

            // Capture the type variable to avoid closure issues in the listener
            AnimalType capturedType = type;
            toggle.onValueChanged.AddListener((value) =>
            {
                AnimalSettings.SetEnabled(capturedType, value);
            });

            toggles.Add((type, toggle));
        }
    }

    // Return the Dutch display name for the given animal type
    string GetDisplayName(AnimalType type)
    {
        switch(type)
        {
            case AnimalType.DaubentonsBat: return "Watervleermuis";
            case AnimalType.SmallTortoiseshell: return "Kleine Vos";
            case AnimalType.HouseSparrow: return "Huismus";
            case AnimalType.LongTailedTit: return "Staartmees";
            case AnimalType.Hedgehog: return "Egel";
            default: return type.ToString();
        }
    }
}
