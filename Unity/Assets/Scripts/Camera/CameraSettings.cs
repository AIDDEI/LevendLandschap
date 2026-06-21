using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CameraSettings : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Dropdown cameraDropdown;
    public TMP_Text statusText;
    public Button saveButton;

    private WebCamDevice[] devices;

    // Populate the dropdown and reset UI state each time this panel becomes active
    void OnEnable()
    {
        PopulateCameraDropdown();

        if (statusText != null)
        {
            statusText.text = "";
        }

        if (saveButton != null)
        {
            saveButton.onClick.RemoveAllListeners();
            saveButton.onClick.AddListener(OnSaveClicked);
        }
    }

    // Retrieve all available camera devices and populate the dropdown
    void PopulateCameraDropdown()
    {
        devices = WebCamTexture.devices;
        cameraDropdown.ClearOptions();

        if (devices.Length == 0)
        {
            cameraDropdown.AddOptions(new System.Collections.Generic.List<string> { "No camera detected" });
            cameraDropdown.interactable = false;

            if (saveButton != null)
            {
                saveButton.interactable = false;
            }

            return;
        }

        var options = new System.Collections.Generic.List<string>();

        foreach (var device in devices)
        {
            options.Add(device.name);
        }

        cameraDropdown.AddOptions(options);
        cameraDropdown.interactable = true;

        if (saveButton != null)
        {
            saveButton.interactable = true;
        }

        // Restore the previously saved camera selection
        int savedIndex = PlayerPrefs.GetInt("CameraIndex", 0);
        savedIndex = Mathf.Clamp(savedIndex, 0, devices.Length - 1);
        cameraDropdown.value = savedIndex;
        cameraDropdown.RefreshShownValue();
    }

    // Save the selected camera index to PlayerPrefs and confirm in the UI
    void OnSaveClicked()
    {
        int selectedIndex = cameraDropdown.value;

        PlayerPrefs.SetInt("CameraIndex", selectedIndex);
        PlayerPrefs.Save();

        if (statusText != null)
        {
            statusText.text = $"Saved: {devices[selectedIndex].name}";
        }
    }
}
