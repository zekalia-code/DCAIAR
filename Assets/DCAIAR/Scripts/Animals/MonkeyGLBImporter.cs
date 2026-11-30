
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using GLTFast;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;

public class MonkeyGLBImporter : MonoBehaviour
{
    [Header("AR References")]
    public ARRaycastManager raycastManager;

    [Header("GPS Discovery Zone")]
    public MapLocationController mapLocationController;

    [Header("Character Model")]
    public string glbPath = "Animals/japanese_monkey.glb";
    public string characterName = "Japanese Monkey";

    private GltfImport gltfImport;
    private GameObject characterRoot;

    private bool isModelLoaded = false;
    private bool isLoading = false;
    private bool isPlacing = false;

    private int loadRequestId = 0;

    private static readonly List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    private void Update()
    {
        if (!IsInsideCorrectDiscoveryZone())
            return;

        if (!isModelLoaded && !isLoading)
        {
            _ = LoadCharacter(glbPath, characterName);
            return;
        }

        if (!isModelLoaded ||
            isLoading ||
            isPlacing ||
            characterRoot != null ||
            raycastManager == null)
        {
            return;
        }

        Vector2 screenCenter = new Vector2(
            Screen.width / 2f,
            Screen.height / 2f
        );

        if (raycastManager.Raycast(
            screenCenter,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            PlaceCharacter(hits[0].pose);
        }
    }

    private bool IsInsideCorrectDiscoveryZone()
    {
        return mapLocationController != null &&
               mapLocationController.IsLocationReady &&
               mapLocationController.IsInsideDiscoveryZone &&
               string.Equals(
                   mapLocationController.CurrentZoneAnimal,
                   characterName,
                   StringComparison.OrdinalIgnoreCase
               );
    }

    public async Task LoadCharacter(
        string newGlbPath,
        string newCharacterName)
    {
        if (isPlacing || isLoading || isModelLoaded)
            return;

        if (string.IsNullOrWhiteSpace(newGlbPath) ||
            string.IsNullOrWhiteSpace(newCharacterName))
        {
            Debug.LogError("Character path or name is missing.");
            return;
        }

        int currentRequestId = ++loadRequestId;

        isLoading = true;

        GltfImport newImport = new GltfImport();

        string fullPath =
            Application.streamingAssetsPath.TrimEnd('/', '\\')
            + "/" + newGlbPath;

#if UNITY_ANDROID && !UNITY_EDITOR
        // Android StreamingAssets uses a packaged URL.
#else
        // Convert local Editor and iOS paths into file URIs.
        fullPath = new Uri(fullPath).AbsoluteUri;
#endif

        Debug.Log("Loading character: " + newCharacterName);
        Debug.Log("Character path: " + fullPath);

        bool success = await newImport.Load(fullPath);

        if (currentRequestId != loadRequestId)
            return;

        if (!success)
        {
            Debug.LogError(
                "Failed to load character: " + newCharacterName
            );

            isLoading = false;
            return;
        }

        gltfImport = newImport;

        characterName = newCharacterName;
        glbPath = newGlbPath;

        isModelLoaded = true;
        isLoading = false;

        Debug.Log(characterName + " loaded successfully.");
    }

    private async void PlaceCharacter(Pose hitPose)
    {
        if (isPlacing || characterRoot != null)
            return;

        if (!IsInsideCorrectDiscoveryZone())
            return;

        isPlacing = true;

        characterRoot = new GameObject(characterName);

        characterRoot.transform.SetPositionAndRotation(
            hitPose.position,
            hitPose.rotation
        );

        bool success = await gltfImport.InstantiateMainSceneAsync(
            characterRoot.transform
        );

        if (!success || !IsInsideCorrectDiscoveryZone())
        {
            if (!success)
            {
                Debug.LogError(
                    "Failed to instantiate " + characterName
                );
            }
            else
            {
                Debug.Log(
                    "Player left the discovery zone. " +
                    characterName + " spawn cancelled."
                );
            }

            Destroy(characterRoot);
            characterRoot = null;
        }
        else
        {
            Debug.Log(characterName + " spawned successfully.");
        }

        isPlacing = false;
    }
}
