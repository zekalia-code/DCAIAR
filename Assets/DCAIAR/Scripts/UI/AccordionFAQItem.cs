
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AccordionFAQItem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button questionButton;
    [SerializeField] private RectTransform arrow;
    [SerializeField] private GameObject answerContainer;
    [SerializeField] private LayoutElement answerLayout;
    [SerializeField] private TMP_Text answerText;
    [SerializeField] private CanvasGroup answerCanvasGroup;

    [Header("Animation")]
    [SerializeField] private float animationDuration = 0.25f;
    [SerializeField] private float answerPadding = 24f;

    private bool isOpen;
    private Coroutine animationRoutine;

    private void Awake()
    {
        questionButton.onClick.AddListener(ToggleAnswer);
        answerLayout.preferredHeight = 0f;
        answerCanvasGroup.alpha = 0f;
        answerCanvasGroup.interactable = false;
        answerCanvasGroup.blocksRaycasts = false;
    }

    private void ToggleAnswer()
    {
        isOpen = !isOpen;

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(AnimateAnswer());
    }

    private IEnumerator AnimateAnswer()
    {
        float startHeight = answerLayout.preferredHeight;
        float targetHeight = isOpen
            ? answerText.preferredHeight + answerPadding
            : 0f;

        float startAlpha = answerCanvasGroup.alpha;
        float targetAlpha = isOpen ? 1f : 0f;

        Quaternion startRotation = arrow.localRotation;
        Quaternion targetRotation = Quaternion.Euler(
            0f, 0f, isOpen ? -90f : 0f
        );

        float elapsed = 0f;

        answerCanvasGroup.interactable = isOpen;
        answerCanvasGroup.blocksRaycasts = isOpen;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            answerLayout.preferredHeight =
                Mathf.Lerp(startHeight, targetHeight, smoothT);

            answerCanvasGroup.alpha =
                Mathf.Lerp(startAlpha, targetAlpha, smoothT);

            arrow.localRotation =
                Quaternion.Slerp(startRotation, targetRotation, smoothT);

            LayoutRebuilder.MarkLayoutForRebuild(
                answerLayout.transform as RectTransform
            );

            yield return null;
        }

        answerLayout.preferredHeight = targetHeight;
        answerCanvasGroup.alpha = targetAlpha;
        arrow.localRotation = targetRotation;

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            transform as RectTransform
        );

        animationRoutine = null;
    }
}
