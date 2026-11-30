
using UnityEngine;

public class ARModeController : MonoBehaviour
{
    [Header("AR References")]
    public GameObject arCameraRoot;

    [Header("Main App References")]
    public GameObject homeScreen;
    public Camera mainCamera;

    public void OpenAR()
    {
        homeScreen.SetActive(false);

        if (mainCamera != null)
            mainCamera.enabled = false;

        arCameraRoot.SetActive(true);
    }

    public void CloseAR()
    {
        arCameraRoot.SetActive(false);

        if (mainCamera != null)
            mainCamera.enabled = true;

        homeScreen.SetActive(true);
    }
}
