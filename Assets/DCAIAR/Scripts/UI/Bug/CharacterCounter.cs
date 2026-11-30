
using TMPro;
using UnityEngine;

public class CharacterCounter : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TMP_Text counterText;

    private void OnEnable()
    {
        if (inputField != null)
        {
            inputField.onValueChanged.AddListener(UpdateCounter);
            UpdateCounter(inputField.text);
        }
    }

    private void OnDisable()
    {
        if (inputField != null)
        {
            inputField.onValueChanged.RemoveListener(UpdateCounter);
        }
    }

    private void UpdateCounter(string currentText)
    {
        if (counterText != null && inputField != null)
        {
            counterText.text = $"{currentText.Length}/{inputField.characterLimit}";
        }
    }
}
