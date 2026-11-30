
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DropdownArrowController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Dropdown dropdown;
    [SerializeField] private Image arrowImage;

    [Header("Arrow Sprites")]
    [SerializeField] private Sprite rightArrow;
    [SerializeField] private Sprite downArrow;

    private void Update()
    {
        if (dropdown == null || arrowImage == null)
            return;

        arrowImage.sprite = dropdown.IsExpanded
            ? downArrow
            : rightArrow;
    }
}
