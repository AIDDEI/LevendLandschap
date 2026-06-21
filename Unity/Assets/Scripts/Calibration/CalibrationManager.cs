using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CalibrationManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject loadingPanel;
    public GameObject editorPanel;

    [Header("Buttons")]
    public GameObject saveButton;
    public GameObject resetButton;
    public GameObject retryButton;

    [Header("Images")]
    public RawImage frameImage;
    public RawImage maskImage;

    [Header("Dependencies")]
    public UDPReceiver udpReceiver;
    public PythonRunner pythonRunner;
    public MaskEditor maskEditor;

    private Texture2D originalMask;
    private bool hasReceivedMask = false;

    // Begin mask detection on startup
    void Start()
    {
        StartDetection();
    }

    // Reset UI state, clear any previous mask and launch mask detection
    public void StartDetection()
    {
        hasReceivedMask = false;

        loadingPanel.SetActive(true);
        editorPanel.SetActive(false);

        saveButton.SetActive(false);
        resetButton.SetActive(false);
        retryButton.SetActive(false);

        udpReceiver.ClearMask();
        pythonRunner.StartMaskDetection();
    }

    // Wait until both the mask and frame textures have been received via UDP
    void Update()
    {
        if (!hasReceivedMask && udpReceiver.maskTexture != null && udpReceiver.frameTexture != null)
        {
            hasReceivedMask = true;
            OnMaskReceived();
        }
    }

    // Handle the received mask by stopping detection and showing the editor
    void OnMaskReceived()
    {
        pythonRunner.StopMaskDetection();

        loadingPanel.SetActive(false);
        editorPanel.SetActive(true);

        saveButton.SetActive(true);
        resetButton.SetActive(true);
        retryButton.SetActive(true);

        frameImage.texture = udpReceiver.frameTexture;
        maskImage.texture = udpReceiver.maskTexture;

        // Store a copy of the original mask to allow resetting
        originalMask = Instantiate(udpReceiver.maskTexture);
        maskEditor.Initialize();

        SetMaskTransparency(0.5f);
    }

    // Set the transparency of the mask overlay image
    void SetMaskTransparency(float alpha)
    {
        Color c = maskImage.color;
        c.a = alpha;
        maskImage.color = c;
    }

    // Reset the mask to its original detected state
    public void OnResetClicked()
    {
        maskImage.texture = Instantiate(originalMask);
        maskEditor.InitTexture();
    }

    // Restart the detection process
    public void OnRetryClicked()
    {
        StartDetection();
    }

    // Save the edited mask to disk and load the projection scene once the file is ready
    public void OnSaveClicked()
    {
        Texture2D tex = maskEditor.GetTexture();
        byte[] bytes = tex.EncodeToPNG();
        string path = "C:/Temp/MaskOutput/final_mask.png";

        System.IO.File.WriteAllBytes(path, bytes);

        udpReceiver.StopReceiver();

        StartCoroutine(LoadSceneWhenReady(path, bytes.Length));
    }

    // Wait until the saved mask file is fully written to disk before loading the next scene
    private IEnumerator LoadSceneWhenReady(string path, int expectedSize)
    {
        while (true)
        {
            if (System.IO.File.Exists(path))
            {
                var info = new System.IO.FileInfo(path);
                if (info.Length >= expectedSize)
                {
                    break;
                }
            }

            yield return new WaitForSeconds(0.1f);
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene(3);
    }
}
