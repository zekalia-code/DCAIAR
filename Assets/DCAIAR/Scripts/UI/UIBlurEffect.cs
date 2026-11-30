using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class UIBlurEffect : MonoBehaviour
{
    [Header("Blur Settings")]
    [Range(1, 8)] public int downscale = 4;
    [Range(1, 6)] public int blurPasses = 3;
    [Range(0f, 1f)] public float tintAlpha = 0.25f;
    public Color tintColor = new Color(0.07f, 0.37f, 0.23f, 1f); // #115E3B

    private RawImage rawImage;
    private Texture2D blurredTexture;
    private Coroutine captureRoutine;

    private void Awake()
    {
        rawImage = GetComponent<RawImage>();
        rawImage.color = Color.white;
    }

    private void OnEnable()
    {
        if (captureRoutine != null)
            StopCoroutine(captureRoutine);

        captureRoutine = StartCoroutine(CaptureAndBlurRoutine());
    }

    private void OnDisable()
    {
        if (captureRoutine != null)
        {
            StopCoroutine(captureRoutine);
            captureRoutine = null;
        }

        if (rawImage != null)
            rawImage.texture = null;

        if (blurredTexture != null)
        {
            Destroy(blurredTexture);
            blurredTexture = null;
        }
    }

    private IEnumerator CaptureAndBlurRoutine()
    {
        // Hide modal panel briefly so we only capture SettingsScreen behind it
        Transform modal = transform.parent;
        Transform confirmBox = modal != null ? modal.Find("ConfirmationContainer") : null;
        Transform dimOverlay = modal != null ? modal.Find("DimOverlay") : null;

        if (confirmBox != null) confirmBox.gameObject.SetActive(false);
        if (dimOverlay != null) dimOverlay.gameObject.SetActive(false);
        rawImage.enabled = false;

        yield return new WaitForEndOfFrame();

        int fullW = Screen.width;
        int fullH = Screen.height;

        Texture2D fullScreen = new Texture2D(fullW, fullH, TextureFormat.RGB24, false);
        fullScreen.ReadPixels(new Rect(0, 0, fullW, fullH), 0, 0);
        fullScreen.Apply();

        // Restore overlay and confirmation dialog
        rawImage.enabled = true;
        if (dimOverlay != null) dimOverlay.gameObject.SetActive(true);
        if (confirmBox != null) confirmBox.gameObject.SetActive(true);

        int w = Mathf.Max(16, fullW / downscale);
        int h = Mathf.Max(16, fullH / downscale);

        Color[] pixels = ResizeBilinear(fullScreen, w, h);
        Destroy(fullScreen);

        for (int pass = 0; pass < blurPasses; pass++)
        {
            pixels = BoxBlur(pixels, w, h);
        }

        ApplyTint(pixels, tintColor, tintAlpha);

        if (blurredTexture != null)
            Destroy(blurredTexture);

        blurredTexture = new Texture2D(w, h, TextureFormat.RGB24, false);
        blurredTexture.filterMode = FilterMode.Bilinear;
        blurredTexture.wrapMode = TextureWrapMode.Clamp;
        blurredTexture.SetPixels(pixels);
        blurredTexture.Apply();

        rawImage.texture = blurredTexture;
    }

    private Color[] ResizeBilinear(Texture2D source, int newWidth, int newHeight)
    {
        Color[] result = new Color[newWidth * newHeight];
        float xRatio = (float)source.width / newWidth;
        float yRatio = (float)source.height / newHeight;

        for (int y = 0; y < newHeight; y++)
        {
            float srcY = y * yRatio;
            int y0 = Mathf.FloorToInt(srcY);
            int y1 = Mathf.Min(y0 + 1, source.height - 1);
            float ty = srcY - y0;

            for (int x = 0; x < newWidth; x++)
            {
                float srcX = x * xRatio;
                int x0 = Mathf.FloorToInt(srcX);
                int x1 = Mathf.Min(x0 + 1, source.width - 1);
                float tx = srcX - x0;

                Color c00 = source.GetPixel(x0, y0);
                Color c10 = source.GetPixel(x1, y0);
                Color c01 = source.GetPixel(x0, y1);
                Color c11 = source.GetPixel(x1, y1);

                Color top = Color.Lerp(c00, c10, tx);
                Color bottom = Color.Lerp(c01, c11, tx);
                result[y * newWidth + x] = Color.Lerp(top, bottom, ty);
            }
        }

        return result;
    }

    private Color[] BoxBlur(Color[] src, int width, int height)
    {
        Color[] temp = new Color[width * height];
        Color[] dst = new Color[width * height];

        // Horizontal pass (radius 2)
        for (int y = 0; y < height; y++)
        {
            int row = y * width;
            for (int x = 0; x < width; x++)
            {
                Color sum = Color.black;
                int count = 0;
                for (int k = -2; k <= 2; k++)
                {
                    int sx = Mathf.Clamp(x + k, 0, width - 1);
                    sum += src[row + sx];
                    count++;
                }
                temp[row + x] = sum / count;
            }
        }

        // Vertical pass (radius 2)
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color sum = Color.black;
                int count = 0;
                for (int k = -2; k <= 2; k++)
                {
                    int sy = Mathf.Clamp(y + k, 0, height - 1);
                    sum += temp[sy * width + x];
                    count++;
                }
                dst[y * width + x] = sum / count;
            }
        }

        return dst;
    }

    private void ApplyTint(Color[] pixels, Color tint, float alpha)
    {
        float a = Mathf.Clamp01(alpha);
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.Lerp(pixels[i], tint, a);
        }
    }
}