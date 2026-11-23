using UnityEngine;

public class ScreenNavigationManager : MonoBehaviour
{
    [Header("App Screens")]
    [SerializeField] private GameObject splashScreen;
    [SerializeField] private GameObject onboarding1;
    [SerializeField] private GameObject onboarding2;
    [SerializeField] private GameObject onboarding3;
    [SerializeField] private GameObject homeScreen;
    [SerializeField] private GameObject mapScreen;
    [SerializeField] private GameObject cameraScreen;
    [SerializeField] private GameObject collectionScreen;
    [SerializeField] private GameObject loginScreen;
    [SerializeField] private GameObject signupScreen;

    public void ShowSplash() => ShowScreen(splashScreen);
    public void ShowOnboarding1() => ShowScreen(onboarding1);
    public void ShowOnboarding2() => ShowScreen(onboarding2);
    public void ShowOnboarding3() => ShowScreen(onboarding3);
    public void ShowHome() => ShowScreen(homeScreen);
    public void ShowMap() => ShowScreen(mapScreen);
    public void ShowCamera() => ShowScreen(cameraScreen);
    public void ShowCollection() => ShowScreen(collectionScreen);
    public void ShowLogin() => ShowScreen(loginScreen);
    public void ShowSignup() => ShowScreen(signupScreen);

    private void ShowScreen(GameObject targetScreen)
    {
        GameObject[] screens =
        {
            splashScreen,
            onboarding1,
            onboarding2,
            onboarding3,
            homeScreen,
            mapScreen,
            cameraScreen,
            collectionScreen,
            loginScreen,
            signupScreen
        };

        foreach (GameObject screen in screens)
        {
            if (screen != null)
                screen.SetActive(false);
        }

        if (targetScreen != null)
            targetScreen.SetActive(true);
    }
}