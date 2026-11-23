
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SplashScreenController : MonoBehaviour
{
    [SerializeField] private ScreenNavigationManager navigationManager;
    [SerializeField] private Slider loadingIndicator;
    [SerializeField] private float splashDuration = 3f;

    private IEnumerator Start()
    {
        loadingIndicator.value = 0f;

        float elapsed = 0f;

        while (elapsed < splashDuration)
        {
            elapsed += Time.deltaTime;
            loadingIndicator.value = Mathf.Clamp01(elapsed / splashDuration);
            yield return null;
        }

        loadingIndicator.value = 1f;

        if (PlayerPrefs.GetInt("HasCompletedOnboarding", 0) == 0)
        {
            navigationManager.ShowOnboarding1();
        }
        else
        {
            navigationManager.ShowLogin();
        }
    }
}
