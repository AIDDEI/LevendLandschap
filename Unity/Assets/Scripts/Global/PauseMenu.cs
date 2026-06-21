using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [Header("References")]
    public GameObject menuPanel;

    // Ensure the menu panel is hidden on startup
    void Start()
    {
        menuPanel.SetActive(false);
    }

    // Toggle the menu panel when the Escape key is pressed
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (menuPanel.activeSelf)
            {
                menuPanel.SetActive(false);
            }
            else
            {
                menuPanel.SetActive(true);
            }
        }
    }

    // Close the menu panel, used by UI buttons
    public void CloseMenuPanel()
    {
        menuPanel.SetActive(false);
    }
}
