
using UnityEngine;
using UnityEditor;

public class CenterAnimalModel
{
    [MenuItem("Tools/DCAIAR/Center Selected Animal Model")]
    private static void CenterSelectedModel()
    {
        GameObject selected = Selection.activeGameObject;

        if (selected == null)
        {
            Debug.LogWarning("Select the animal model root first.");
            return;
        }

        Renderer[] renderers =
            selected.GetComponentsInChildren<Renderer>(true);

        if (renderers.Length == 0)
        {
            Debug.LogWarning("No renderers found under the selected object.");
            return;
        }

        Bounds combinedBounds = renderers[0].bounds;

        for (int i = 1; i < renderers.Length; i++)
        {
            combinedBounds.Encapsulate(renderers[i].bounds);
        }

        GameObject cameraObject =
            GameObject.Find("AnimalModelCamera");

        Vector3 targetCenter = new Vector3(0f, 0f, 5f);

        if (cameraObject != null)
        {
            targetCenter =
                cameraObject.transform.position +
                cameraObject.transform.forward * 15f;
        }

        Undo.RecordObject(selected.transform, "Center Animal Model");

        Vector3 offset = targetCenter - combinedBounds.center;
        selected.transform.position += offset;

        Debug.Log(
            "Animal model centered. Original bounds center: " +
            combinedBounds.center +
            " | Applied offset: " + offset
        );
    }
}