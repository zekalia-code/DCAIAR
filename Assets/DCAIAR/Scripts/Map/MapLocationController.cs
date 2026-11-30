
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class AnimalZoneEvent : UnityEvent<string> { }

[Serializable]
public class DiscoveryZone
{
    [Header("Zone Information")]
    public string zoneName;
    public string animalName;

    [Header("GPS Coordinates")]
    public double latitude;
    public double longitude;

    [Header("Discovery Radius")]
    public float radiusInMeters = 50f;

    [NonSerialized]
    public bool wasInside;
}

public class MapLocationController : MonoBehaviour
{
    [Header("GPS Settings")]
    [SerializeField] private float desiredAccuracy = 10f;
    [SerializeField] private float updateDistance = 5f;
    [SerializeField] private float initializationTimeout = 60f;

    [Header("Discovery Zones")]
    [SerializeField] private DiscoveryZone[] discoveryZones;

    [Header("Location Events")]
    public UnityEvent<double, double> OnLocationUpdated;

    [Header("Animal Zone Events")]
    public AnimalZoneEvent OnAnimalZoneEntered;

    public double Latitude { get; private set; }
    public double Longitude { get; private set; }

    public bool IsLocationReady { get; private set; }

    public bool IsInsideDiscoveryZone { get; private set; }

    public string CurrentZoneAnimal { get; private set; }

    public string CurrentZoneName { get; private set; }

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

            CheckDiscoveryZones();

            OnLocationUpdated?.Invoke(Latitude, Longitude);

            Debug.Log($"GPS Location: {Latitude}, {Longitude}");

            yield return new WaitForSeconds(2f);
        }

        IsLocationReady = false;
    }

    private void CheckDiscoveryZones()
    {
        IsInsideDiscoveryZone = false;
        CurrentZoneAnimal = null;
        CurrentZoneName = null;

        if (discoveryZones == null)
            return;

        foreach (DiscoveryZone zone in discoveryZones)
        {
            if (zone == null)
                continue;

            double distance = CalculateDistance(
                Latitude,
                Longitude,
                zone.latitude,
                zone.longitude
            );

            bool isInside = distance <= zone.radiusInMeters;

            if (isInside)
            {
                if (!IsInsideDiscoveryZone)
                {
                    IsInsideDiscoveryZone = true;
                    CurrentZoneAnimal = zone.animalName;
                    CurrentZoneName = zone.zoneName;
                }

                if (!zone.wasInside)
                {
                    Debug.Log(
                        "Entered discovery zone: " + zone.zoneName +
                        " | Animal: " + zone.animalName
                    );

                    OnAnimalZoneEntered?.Invoke(zone.animalName);
                }
            }
            else if (zone.wasInside)
            {
                Debug.Log("Exited discovery zone: " + zone.zoneName);
            }

            zone.wasInside = isInside;
        }
    }

    private double CalculateDistance(
        double latitude1,
        double longitude1,
        double latitude2,
        double longitude2)
    {
        const double earthRadius = 6371000.0;

        double latDifference =
            DegreesToRadians(latitude2 - latitude1);

        double lonDifference =
            DegreesToRadians(longitude2 - longitude1);

        double a =
            Math.Sin(latDifference / 2) * Math.Sin(latDifference / 2) +
            Math.Cos(DegreesToRadians(latitude1)) *
            Math.Cos(DegreesToRadians(latitude2)) *
            Math.Sin(lonDifference / 2) *
            Math.Sin(lonDifference / 2);

        double c = 2 * Math.Atan2(
            Math.Sqrt(a),
            Math.Sqrt(1 - a)
        );

        return earthRadius * c;
    }

    private double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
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
