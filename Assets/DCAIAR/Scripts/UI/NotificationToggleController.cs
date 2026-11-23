
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_ANDROID
using Unity.Notifications.Android;
#elif UNITY_IOS
using Unity.Notifications.iOS;
#endif

public class NotificationToggleController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Toggle notificationToggle;
    [SerializeField] private RectTransform knob;
    [SerializeField] private Image background;

    [Header("Switch Positions")]
    [SerializeField] private float offPosition = -110f;
    [SerializeField] private float onPosition = -10f;
    [SerializeField] private float animationSpeed = 0.15f;

    private readonly Color offColor =
        new Color32(191, 197, 194, 255);

    private readonly Color onColor =
        new Color32(22, 133, 81, 255);

    private const string NotificationKey = "NotificationsEnabled";

    private Coroutine animationCoroutine;
    private bool suppressCallback;

    private void Start()
    {
        bool savedState =
            PlayerPrefs.GetInt(NotificationKey, 0) == 1;

        notificationToggle.SetIsOnWithoutNotify(savedState);
        UpdateAppearance(savedState);

        notificationToggle.onValueChanged.AddListener(UpdateToggle);
    }

    private void UpdateToggle(bool isOn)
    {
        if (suppressCallback)
            return;

        if (isOn)
        {
            StartCoroutine(RequestNotificationPermission());
        }
        else
        {
            PlayerPrefs.SetInt(NotificationKey, 0);
            PlayerPrefs.Save();

            UpdateAppearance(false);
        }
    }

    private IEnumerator RequestNotificationPermission()
    {
        bool granted = false;

#if UNITY_ANDROID
        var request = new PermissionRequest();

        while (request.Status == PermissionStatus.RequestPending)
        {
            yield return null;
        }

        granted = request.Status == PermissionStatus.Allowed;

#elif UNITY_IOS
        using (var request = new AuthorizationRequest(
            AuthorizationOption.Alert |
            AuthorizationOption.Badge |
            AuthorizationOption.Sound,
            false))
        {
            while (!request.IsFinished)
            {
                yield return null;
            }

            granted = request.Granted;
        }

#elif UNITY_EDITOR
        granted = true;
#endif

        suppressCallback = true;
        notificationToggle.SetIsOnWithoutNotify(granted);
        suppressCallback = false;

        PlayerPrefs.SetInt(NotificationKey, granted ? 1 : 0);
        PlayerPrefs.Save();

        UpdateAppearance(granted);

        if (granted)
        {
            Debug.Log("Notifications enabled.");
        }
        else
        {
            Debug.Log("Notification permission denied.");
        }
    }

    private void UpdateAppearance(bool isOn)
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(AnimateToggle(isOn));
    }

    private IEnumerator AnimateToggle(bool isOn)
    {
        float targetPosition = isOn ? onPosition : offPosition;
        Color targetColor = isOn ? onColor : offColor;

        Vector2 startPosition = knob.anchoredPosition;
        Color startColor = background.color;

        float elapsed = 0f;

        while (elapsed < animationSpeed)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / animationSpeed);

            knob.anchoredPosition = new Vector2(
                Mathf.Lerp(startPosition.x, targetPosition, t),
                startPosition.y
            );

            background.color = Color.Lerp(startColor, targetColor, t);

            yield return null;
        }

        knob.anchoredPosition = new Vector2(
            targetPosition,
            startPosition.y
        );

        background.color = targetColor;
        animationCoroutine = null;
    }

    private void OnDestroy()
    {
        if (notificationToggle != null)
        {
            notificationToggle.onValueChanged.RemoveListener(UpdateToggle);
        }
    }
}
