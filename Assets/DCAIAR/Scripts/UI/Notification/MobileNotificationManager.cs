
using System;
using System.Collections;
using UnityEngine;
using Unity.Notifications;

public class MobileNotificationManager : MonoBehaviour
{
    private const string ChannelId = "dcaiar_notifications";
    private const string NotificationPreferenceKey = "DCAIAR_NotificationsEnabled";

    private void Awake()
    {
        NotificationCenterArgs args = NotificationCenterArgs.Default;
        args.AndroidChannelId = ChannelId;
        args.AndroidChannelName = "DCAIAR Notifications";
        args.AndroidChannelDescription =
            "Animal discoveries, events, and app announcements.";

        NotificationCenter.Initialize(args);
    }

    public void EnableNotifications()
    {
        StartCoroutine(RequestNotificationPermission());
    }

    private IEnumerator RequestNotificationPermission()
    {
        var request = NotificationCenter.RequestPermission();

        if (request.Status == NotificationsPermissionStatus.RequestPending)
        {
            yield return request;
        }

        Debug.Log("Notification permission result: " + request.Status);

        if (request.Status == NotificationsPermissionStatus.Granted)
        {
            PlayerPrefs.SetInt(NotificationPreferenceKey, 1);
            PlayerPrefs.Save();

            Debug.Log("DCAIAR notifications enabled.");
        }
        else
        {
            PlayerPrefs.SetInt(NotificationPreferenceKey, 0);
            PlayerPrefs.Save();

            Debug.LogWarning(
                "Notification permission was not granted."
            );
        }
    }

    public void DisableNotifications()
    {
        PlayerPrefs.SetInt(NotificationPreferenceKey, 0);
        PlayerPrefs.Save();

        NotificationCenter.CancelAllScheduledNotifications();

        Debug.Log("DCAIAR notifications disabled.");
    }

    public void SendTestNotification()
    {
        if (PlayerPrefs.GetInt(NotificationPreferenceKey, 0) != 1)
        {
            Debug.LogWarning("Notifications are not enabled.");
            return;
        }

        Notification notification = new Notification()
        {
            Title = "DCAIAR",
            Text = "Your notification settings are working!",
        };

        NotificationCenter.ScheduleNotification(
            notification,
            new NotificationIntervalSchedule(TimeSpan.FromSeconds(5))
        );

        Debug.Log("Test notification scheduled.");
    }
}
