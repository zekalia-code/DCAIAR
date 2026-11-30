
using UnityEngine;

public class FAQCategoryManager : MonoBehaviour
{
    [Header("FAQ Category Panels")]
    [SerializeField] private GameObject faqPanelAccount;
    [SerializeField] private GameObject faqPanelCameraAR;
    [SerializeField] private GameObject faqPanelCharacters;
    [SerializeField] private GameObject faqPanelMaps;
    [SerializeField] private GameObject faqPanelCollection;

    public void ShowAccountFAQs()
    {
        ShowCategory(faqPanelAccount);
    }

    public void ShowCameraARFAQs()
    {
        ShowCategory(faqPanelCameraAR);
    }

    public void ShowCharactersFAQs()
    {
        ShowCategory(faqPanelCharacters);
    }

    public void ShowMapsFAQs()
    {
        ShowCategory(faqPanelMaps);
    }

    public void ShowCollectionFAQs()
    {
        ShowCategory(faqPanelCollection);
    }

    private void ShowCategory(GameObject selectedPanel)
    {
        GameObject[] categoryPanels =
        {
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
    }
}
