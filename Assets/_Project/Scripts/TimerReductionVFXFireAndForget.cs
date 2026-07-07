using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class TimerReductionVFXFireAndForget : MonoBehaviour
{
    [Header("Exit Sequence")]
    [SerializeField] private float holdDelay = 0.3f;
    [SerializeField] private float slideDownDistance = 80f;
    [SerializeField] private float fadeDuration = 0.35f;
    [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        StartCoroutine(PlayAndCleanup());
    }

    private IEnumerator PlayAndCleanup()
    {
        if (holdDelay > 0f)
            yield return new WaitForSeconds(holdDelay);

        Vector2 startPosition = rectTransform.anchoredPosition;
        Vector2 endPosition = startPosition + Vector2.down * slideDownDistance;
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, fadeDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float curvedT = fadeCurve != null ? fadeCurve.Evaluate(t) : t;

            rectTransform.anchoredPosition = Vector2.LerpUnclamped(startPosition, endPosition, curvedT);
            canvasGroup.alpha = 1f - curvedT;

            yield return null;
        }

        Destroy(gameObject);
    }
}
