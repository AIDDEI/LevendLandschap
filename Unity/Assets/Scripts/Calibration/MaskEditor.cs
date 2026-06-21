using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MaskEditor : MonoBehaviour
{
    [Header("Brush Settings")]
    public int brushSize = 20;
    public bool eraseMode = false;

    [Header("UI Elements")]
    public TMP_Text modeText;
    public Image staticBrushPreview;
    public Image cursorBrushPreview;
    public Slider brushSlider;

    private RawImage maskImage;
    private Texture2D editableTexture;

    // Initialise the editor by setting up the texture, UI and slider
    public void Initialize()
    {
        maskImage = GetComponent<RawImage>();
        InitTexture();
        UpdateModeUI();
        UpdateBrushPreviews();
        SetupSlider();
    }

    // Configure the brush size slider and attach the change listener
    void SetupSlider()
    {
        if (brushSlider != null)
        {
            brushSlider.minValue = 1;
            brushSlider.maxValue = 50;
            brushSlider.wholeNumbers = true;
            brushSlider.value = brushSize;

            brushSlider.onValueChanged.RemoveAllListeners();
            brushSlider.onValueChanged.AddListener(OnSliderChanged);
        }
    }

    // Copy the current mask texture into an editable RGBA32 texture
    public void InitTexture()
    {
        Texture2D source = maskImage.texture as Texture2D;

        editableTexture = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
        editableTexture.SetPixels(source.GetPixels());
        editableTexture.Apply();

        maskImage.texture = editableTexture;
    }

    // Update the cursor preview position and handle mouse drawing each frame
    void Update()
    {
        UpdateCursorPreview();

        if (Input.GetMouseButton(0))
        {
            DrawAtMouse();
        }
    }

    // Update the size and colour of both brush preview indicators
    void UpdateBrushPreviews()
    {
        if (staticBrushPreview != null)
        {
            staticBrushPreview.rectTransform.sizeDelta = new Vector2(brushSize * 2, brushSize * 2);
            staticBrushPreview.color = eraseMode ? Color.red : Color.green;
        }

        if (cursorBrushPreview != null)
        {
            cursorBrushPreview.rectTransform.sizeDelta = new Vector2(brushSize * 2, brushSize * 2);
            cursorBrushPreview.color = eraseMode ? Color.red : Color.green;
        }
    }

    // Show the cursor brush preview when hovering over the mask image
    void UpdateCursorPreview()
    {
        if (cursorBrushPreview == null || maskImage == null)
        {
            return;
        }

        bool inside = RectTransformUtility.RectangleContainsScreenPoint(maskImage.rectTransform, Input.mousePosition);

        cursorBrushPreview.gameObject.SetActive(inside);

        if (inside)
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(maskImage.rectTransform, Input.mousePosition, null, out localPoint);
            cursorBrushPreview.rectTransform.localPosition = localPoint;
        }
    }

    // Convert the mouse position to texture coordinates and draw at that position
    void DrawAtMouse()
    {
        Vector2 localPoint;
        RectTransform rectTransform = maskImage.rectTransform;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, Input.mousePosition, null, out localPoint))
        {
            return;
        }

        Rect rect = rectTransform.rect;
        
        float x = (localPoint.x - rect.x) / rect.width;
        float y = (localPoint.y - rect.y) / rect.height;

        int texX = (int)(x * editableTexture.width);
        int texY = (int)(y * editableTexture.height);

        DrawCircle(texX, texY);
    }

    // Paint or erase a circular area on the editable texture at the given coordinates
    void DrawCircle(int centerX, int centerY)
    {
        Color color = eraseMode
            ? new Color(0, 0, 0, 1)
            : new Color(1, 1, 1, 1);

        for (int x = -brushSize; x <= brushSize; x++)
        {
            for (int y = -brushSize; y <= brushSize; y++)
            {
                // Skip pixels outside the circular brush shape
                if (x * x + y * y > brushSize * brushSize)
                {
                    continue;
                }

                int px = centerX + x;
                int py = centerY + y;

                // Skip pixels outside the texture bounds
                if (px < 0 || py < 0 || px >= editableTexture.width || py >= editableTexture.height)
                {
                    continue;
                }

                editableTexture.SetPixel(px, py, color);
            }
        }

        editableTexture.Apply();
    }

    // Return the current state of the editable texture
    public Texture2D GetTexture()
    {
        return editableTexture;
    }

    // Toggle between draw and erase mode and update the UI accordingly
    public void ToggleErase()
    {
        eraseMode = !eraseMode;
        UpdateModeUI();
        UpdateBrushPreviews();
    }

    // Update the mode label text and colour to reflect the current brush mode
    public void UpdateModeUI()
    {
        if (eraseMode)
        {
            modeText.text = "Erasing";
            modeText.color = Color.red;
        }
        else
        {
            modeText.text = "Drawing";
            modeText.color = Color.green;
        }
    }

    // Update the brush size when the slider value changes
    public void OnSliderChanged(float value)
    {
        brushSize = Mathf.RoundToInt(value);
        UpdateBrushPreviews();
    }
}
