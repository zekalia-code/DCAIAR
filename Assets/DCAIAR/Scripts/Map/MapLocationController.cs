
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class MapLocationController : MonoBehaviour
{
    [Header("GPS Settings")]
    [SerializeField] private float desiredAccuracy = 10f;
    [SerializeField] private float updateDistance = 5f;
    [SerializeField] private float initializationTimeout = 60f;

    [Header("Location Events")]
    public UnityEvent<double, double> OnLocationUpdated;

    public double Latitude { get; private set; }
    public double Longitude { get; private set; }

    public bool IsLocationReady { get; private set; }

    private IEnumerator Start()
    {
        Debug.Log("GPS: Start() reached. Requesting location...");
        Input.location.Start(desiredAccuracy, updateDistance);

        float elapsed = 0f;

        while (Input.location.status == LocationServiceStatus.Initializing)
        {
            if (elapsed >= initializationTimeout)
            {
                Debug.LogError("GPS initialization timed out.");
                yield break;
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            Debug.LogError("GPS could not start: " + Input.location.status);
            yield break;
        }

        IsLocationReady = true;

        while (Input.location.status == LocationServiceStatus.Running)
        {
            LocationInfo location = Input.location.lastData;

            Latitude = location.latitude;
            Longitude = location.longitude;

            OnLocationUpdated?.Invoke(Latitude, Longitude);

            Debug.Log($"GPS Location: {Latitude}, {Longitude}");

            yield return new WaitForSeconds(2f);
        }

        IsLocationReady = false;
    }

    private void OnDestroy()
    {
        if (Input.location.status == LocationServiceStatus.Running ||
            Input.location.status == LocationServiceStatus.Initializing)
        {
            Input.location.Stop();
        }
    }
}
