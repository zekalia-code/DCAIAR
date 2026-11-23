
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class LinkHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private TMP_Text linkText;

    private const string SignUpNormal =
        "Don't have an account? <u><color=#2196F3>Sign Up</color></u>";

    private const string SignUpHover =
        "Don't have an account? <u><color=#1565C0>Sign Up</color></u>";

    private const string LoginNormal =
        "Already have an account? <u><color=#2196F3>Log In</color></u>";

    private const string LoginHover =
        "Already have an account? <u><color=#1565C0>Log In</color></u>";

    private void Awake()
    {
        linkText = GetComponent<TMP_Text>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        linkText.text = linkText.name == "SignUpPromptText"
            ? SignUpHover
            : LoginHover;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        linkText.text = linkText.name == "SignUpPromptText"
            ? SignUpNormal
            : LoginNormal;
    }
}