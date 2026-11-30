
using TMPro;
using UnityEngine;

public class MessageCharacterCounter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_InputField messageInput;
    [SerializeField] private TMP_Text characterCounter;

    [Header("Settings")]
    [SerializeField] private int maxCharacters = 500;

    private void Awake()
    {
        messageInput.characterLimit = maxCharacters;

        messageInput.onValueChanged.AddListener(UpdateCounter);

        UpdateCounter(messageInput.text);
    }

    private void UpdateCounter(string message)
    {
        characterCounter.text = message.Length + "/" + maxCharacters;
    }

    private void OnDestroy()
    {
        if (messageInput != null)
            messageInput.onValueChanged.RemoveListener(UpdateCounter);
    }
}
