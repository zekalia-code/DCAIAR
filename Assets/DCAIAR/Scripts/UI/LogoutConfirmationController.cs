
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class LogoutConfirmationController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject confirmationPanel;
    public RawImage blurBackground;
    public Button confirmLogoutButton;
    public Button cancelButton;

    [Header("Logout Event")]
    public UnityEvent onLogoutConfirmed;

    private Texture2D capturedScreen;

    private void Start()
    {
        confirmationPanel.SetActive(false);

        confirmLogoutButton.onClick.AddListener(ConfirmLogout);
        cancelButton.onClick.AddListener(CancelLogout);
    }

    public void ShowConfirmation()
    {
        StartCoroutine(CaptureAndShowPopup());
    }

    private IEnumerator CaptureAndShowPopup()
    {
        // Wait until the current frame finishes rendering
        yield return new WaitForEndOfFrame();

        // Capture the Settings screen before showing the popup
        Texture2D newCapture = ScreenCapture.CaptureScreenshotAsTexture();

        if (newCapture == null)
        {
            Debug.LogError("Failed to capture Settings screen.");
            yield break;
        }

        if (capturedScreen != null)
            Destroy(capturedScreen);

        capturedScreen = newCapture;

        // Display captured screen behind the popup
        blurBackground.texture = capturedScreen;

        // Show confirmation panel
        confirmationPanel.SetActive(true);
    }

    public void CancelLogout()
    {
        confirmationPanel.SetActive(false);
    }

    public void ConfirmLogout()
    {
        confirmationPanel.SetActive(false);

        // Authentication logout will be connected here
        onLogoutConfirmed.Invoke();
    }

    private void OnDestroy()
    {
        if (capturedScreen != null)
            Destroy(capturedScreen);
    }
}
