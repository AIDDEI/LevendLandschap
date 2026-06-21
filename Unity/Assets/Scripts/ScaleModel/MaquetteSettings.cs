using UnityEngine;
using TMPro;
using System.Collections;

public class MaquetteSettings : MonoBehaviour
{
    [Header("Input Fields")]
    public TMP_InputField widthInput;
    public TMP_InputField heightInput;

    [Header("Popup")]
    public GameObject popupPanel;
    public TMP_Text popupText;

    [Header("Saved Notification")]
    public TMP_Text savedText;
    public float savedTextDuration = 2f;

    private float pendingWidth;
    private float pendingHeight;

    // Load saved dimensions into the input fields and hide UI panels on startup
    void Start()
    {
        widthInput.text = MaquettePrefs.Width.ToString("F2");
        heightInput.text = MaquettePrefs.Height.ToString("F2");

        popupPanel.SetActive(false);

        savedText?.gameObject.SetActive(false);
    }

    // Validate the entered dimensions and either save them or show a correction popup
    public void OnSaveClicked()
    {
       float width = float.Parse(widthInput.text);
       float height = float.Parse(heightInput.text);

       if (!IsAspectRatioValid(width, height))
        {
            Vector2 suggestion = GetClosestAspect(width, height);

            pendingWidth = suggestion.x;
            pendingHeight = suggestion.y;

            popupText.text =
                $"Invalid aspect ratio\n\n" +
                $"Suggested size:\n" +
                $"Width {suggestion.x:F2} m\n" +
                $"Heigth {suggestion.y:F2} m\n\n" +
                $"(16:9 required)";
            
            popupPanel.SetActive(true);
            return;
        }

       Save(width, height);
    }

    // Reset the input fields to the last saved values
    public void OnCancelClicked()
    {
        widthInput.text = MaquettePrefs.Width.ToString("F2");
        heightInput.text = MaquettePrefs.Height.ToString("F2");
    }

    // Save the suggested dimensions and update the input fields accordingly
    public void OnPopupConfirm()
    {
        Save(pendingWidth, pendingHeight);

        widthInput.text = pendingWidth.ToString("F2");
        heightInput.text = pendingHeight.ToString("F2");

        popupPanel.SetActive(false);
    }

    // Dismiss the popup without saving
    public void OnPopupCancel()
    {
        popupPanel.SetActive(false);
    }

    // Save dimensions to MaquettePrefs and show a brief confirmation notification
    void Save(float width, float height)
    {
        MaquettePrefs.Save(width, height);

        if (savedText != null)
        {
            StartCoroutine(ShowSavedNotification());
        }
    }

    // Briefly show the saved notification text, then hide it
    private IEnumerator ShowSavedNotification()
    {
        savedText.gameObject.SetActive(true);
        yield return new WaitForSeconds(savedTextDuration);
        savedText.gameObject.SetActive(false);
    }

    // Check whether the given dimensions conform to a 16:9 aspect ratio within a small tolerance
    bool IsAspectRatioValid(float width, float height, float tolerance = 0.01f)
    {
        float ratio = width / height;
        float target = 16f / 9f;

        return Mathf.Abs(ratio - target) < tolerance;
    }

    // Return the closest valid 16:9 dimensions by adjusting either width or height
    Vector2 GetClosestAspect(float width, float height)
    {
        float heightFromWidth = width * (9f / 16f);
        float widthFromHeight = height * (16f / 9f);

        float diffHeight = Mathf.Abs(height - heightFromWidth);
        float diffWidth = Mathf.Abs(width - widthFromHeight);

        if (diffHeight < diffWidth)
        {
            return new Vector2(width, heightFromWidth);
        }
        else
        {
            return new Vector2(widthFromHeight, height);
        }
    }
}
