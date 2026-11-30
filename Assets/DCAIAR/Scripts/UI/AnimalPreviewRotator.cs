
using UnityEngine;
using UnityEngine.EventSystems;

public class AnimalPreviewRotator : MonoBehaviour, IDragHandler
{
    [Header("Animal Model")]
    [SerializeField] private Transform animalModel;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 0.3f;

    public void OnDrag(PointerEventData eventData)
    {
        if (animalModel == null)
            return;

        float horizontalRotation = -eventData.delta.x * rotationSpeed;
        float verticalRotation = eventData.delta.y * rotationSpeed;

        animalModel.Rotate(Vector3.up, horizontalRotation, Space.World);
        animalModel.Rotate(Vector3.right, verticalRotation, Space.Self);
    }
}
