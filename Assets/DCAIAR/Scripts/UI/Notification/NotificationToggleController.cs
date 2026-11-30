
using UnityEngine;
using UnityEngine.UI;

public class NotificationToggleController : MonoBehaviour
{
    [Header("Toggle References")]
    [SerializeField] private Toggle notificationToggle;
    [SerializeField] private Image switchBackground;
    [SerializeField] private RectTransform switchHandle;

    [Header("Notification Manager")]
    [SerializeField] private MobileNotificationManager notificationManager;

    [Header("Switch Colors")]
    [SerializeField] private Color offColor = new Color32(189, 189, 189, 255);
    [SerializeField] private Color onColor = new Color32(0, 150, 80, 255);

    [Header("Handle Positions")]
    [SerializeField] private float offPositionX = 18f;
    [SerializeField] private float onPositionX = 52f;

    private bool isInitialized;

    private void Awake()
    {
        notificationToggle.onValueChanged.AddListener(UpdateSwitch);

        isInitialized = true;
        UpdateSwitch(notificationToggle.isOn);
    }

    private void UpdateSwitch(bool isOn)
    {
        switchBackground.color = isOn ? onColor : offColor;

        Vector2 position = switchHandle.anchoredPosition;
        position.x = isOn ? onPositionX : offPositionX;
        switchHandle.anchoredPosition = position;

        if (!isInitialized || notificationManager == null)
            return;

        if (isOn)
            notificationManager.EnableNotifications();
        else
            notificationManager.DisableNotifications();
    }

    private void OnDestroy()
    {
        notificationToggle.onValueChanged.RemoveListener(UpdateSwitch);
    }
}
