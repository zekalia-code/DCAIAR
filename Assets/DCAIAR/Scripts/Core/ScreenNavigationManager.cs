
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
    [SerializeField] private GameObject arCameraRoot;
    [SerializeField] private GameObject rootMainCamera;
    [SerializeField] private GameObject collectionScreen;
    [SerializeField] private GameObject profileScreen;
    [SerializeField] private GameObject settingsScreen;
    [SerializeField] private GameObject achievementsScreen;
    [SerializeField] private GameObject helpSupportScreen;
    [SerializeField] private GameObject loginScreen;
    [SerializeField] private GameObject signupScreen;

    [Header("Help & Support Screens")]
    [SerializeField] private GameObject faqsScreen;
    [SerializeField] private GameObject contactUsScreen;
    [SerializeField] private GameObject reportBugScreen;
    [SerializeField] private GameObject tipsGuideScreen;

    [Header("FAQ Category Panels")]
    [SerializeField] private GameObject faqPanelGeneral;
    [SerializeField] private GameObject faqPanelAccount;
    [SerializeField] private GameObject faqPanelCameraAR;
    [SerializeField] private GameObject faqPanelCharacters;
    [SerializeField] private GameObject faqPanelMaps;
    [SerializeField] private GameObject faqPanelCollection;

    [Header("Legal Screens")]
    [SerializeField] private GameObject privacyPanel;
    [SerializeField] private GameObject termsAndConditionsPanel;

    // App Navigation

    public void ShowSplash() => ShowScreen(splashScreen);
    public void ShowOnboarding1() => ShowScreen(onboarding1);
    public void ShowOnboarding2() => ShowScreen(onboarding2);
    public void ShowOnboarding3() => ShowScreen(onboarding3);

    public void ShowHome() => ShowScreen(homeScreen);
    public void ShowMap() => ShowScreen(mapScreen);

    public void ShowCamera()
    {
        ShowScreen(cameraScreen);

        if (rootMainCamera != null)
            rootMainCamera.SetActive(false);

        if (arCameraRoot != null)
            arCameraRoot.SetActive(true);
        else
            Debug.LogError("AR Camera Root is not assigned in the Inspector.");
    }

    public void ShowCollection() => ShowScreen(collectionScreen);
    public void ShowProfile() => ShowScreen(profileScreen);

    public void ShowSettings() => ShowScreen(settingsScreen);
    public void ShowAchievements() => ShowScreen(achievementsScreen);
    public void ShowHelpSupport() => ShowScreen(helpSupportScreen);

    // Help & Support Navigation

    public void ShowFAQs()
    {
        ShowScreen(faqsScreen);
        ShowFAQGeneral();
    }

    public void ShowContactUs() => ShowScreen(contactUsScreen);
    public void ShowReportBug() => ShowScreen(reportBugScreen);
    public void ShowTipsGuide() => ShowScreen(tipsGuideScreen);

    // Account Navigation

    public void ShowLogin() => ShowScreen(loginScreen);
    public void ShowSignup() => ShowScreen(signupScreen);

    // Legal Navigation

    public void ShowPrivacyPolicy() => ShowScreen(privacyPanel);
    public void ShowTermsAndConditions() => ShowScreen(termsAndConditionsPanel);

    // FAQ Category Navigation

    public void ShowFAQGeneral()
    {
        ShowFAQCategory(faqPanelGeneral);
    }

    public void ShowFAQAccount()
    {
        ShowFAQCategory(faqPanelAccount);
    }

    public void ShowFAQCameraAR()
    {
        ShowFAQCategory(faqPanelCameraAR);
    }

    public void ShowFAQCharacters()
    {
        ShowFAQCategory(faqPanelCharacters);
    }

    public void ShowFAQMaps()
    {
        ShowFAQCategory(faqPanelMaps);
    }

    public void ShowFAQCollection()
    {
        ShowFAQCategory(faqPanelCollection);
    }

    private void ShowFAQCategory(GameObject selectedPanel)
    {
        if (faqsScreen != null && !faqsScreen.activeSelf)
            faqsScreen.SetActive(true);

        GameObject[] categoryPanels =
        {
            faqPanelGeneral,
            faqPanelAccount,
            faqPanelCameraAR,
            faqPanelCharacters,
            faqPanelMaps,
            faqPanelCollection
        };

        foreach (GameObject panel in categoryPanels)
        {
            if (panel != null)
                panel.SetActive(false);
        }

        if (selectedPanel != null)
            selectedPanel.SetActive(true);
        else
            Debug.LogError("The selected FAQ category panel is not assigned in the Inspector.");
    }

    // General Screen Control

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
            profileScreen,
            settingsScreen,
            achievementsScreen,
            helpSupportScreen,
            faqsScreen,
            contactUsScreen,
            reportBugScreen,
            tipsGuideScreen,
            loginScreen,
            signupScreen,
            privacyPanel,
            termsAndConditionsPanel
        };

        foreach (GameObject screen in screens)
        {
            if (screen != null)
                screen.SetActive(false);
        }

        if (targetScreen != null)
            targetScreen.SetActive(true);

        // Return to the normal camera when leaving the AR Camera screen.
        if (arCameraRoot != null)
            arCameraRoot.SetActive(false);

        if (rootMainCamera != null)
            rootMainCamera.SetActive(true);
    }
}
