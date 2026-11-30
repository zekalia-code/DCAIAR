
using UnityEngine;
using UnityEngine.UI;

public class ScreenshotPicker : MonoBehaviour
{
    [Header("Screenshot Preview")]
    [SerializeField] private Image previewImage;

    private Sprite selectedScreenshot;

    public void OpenGallery()
    {
        if (NativeGallery.IsMediaPickerBusy())
            return;

        NativeGallery.GetImageFromGallery((path) =>
        {
            if (string.IsNullOrEmpty(path))
                return;

            Texture2D texture = NativeGallery.LoadImageAtPath(path, 1024);

            if (texture == null)
            {
                Debug.LogError("Failed to load selected screenshot.");
                return;
            }

            if (selectedScreenshot != null)
                Destroy(selectedScreenshot);

            selectedScreenshot = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );

            previewImage.sprite = selectedScreenshot;
            previewImage.preserveAspect = true;
        }, "Select a screenshot", "image/*");
    }
}
