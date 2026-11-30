
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ForgotPasswordHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private TMP_Text label;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        label.color = new Color32(21, 101, 192, 255);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        label.color = new Color32(33, 150, 243, 255);
    }
}