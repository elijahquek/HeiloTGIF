using System.Collections;
using UnityEngine;

public class TimerReductionVFXSpawnAndSlideIn : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject timerReductionVFXPrefab;
    [SerializeField] private RectTransform timerSourceRect;
    [SerializeField] private RectTransform effectParent;

    [Header("Slide In")]
    [SerializeField] private Vector2 slideInOffset = new Vector2(120f, 0f);
    [SerializeField] private float slideInDuration = 0.18f;
    [SerializeField] private AnimationCurve slideInCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private void Start()
    {
        if(GameManager.Instance != null)
        {
            GameManager.Instance.OnTimePenaltyAdded.AddListener(Play);
        }
    }
    
    public void Play()
    {
        if (timerReductionVFXPrefab == null || timerSourceRect == null)
            return;

        RectTransform parentRect = ResolveParentRect();
        if (parentRect == null)
            return;

        GameObject effectObject = Instantiate(timerReductionVFXPrefab, parentRect, false);
        RectTransform effectRect = effectObject.GetComponent<RectTransform>();
        if (effectRect == null)
            return;

        effectRect.position = GetTimerWorldCenter();

        Vector2 startPosition = effectRect.anchoredPosition;
        Vector2 endPosition = startPosition + slideInOffset;

        StartCoroutine(SlideIn(effectRect, startPosition, endPosition));
    }

    private RectTransform ResolveParentRect()
    {
        if (effectParent != null)
            return effectParent;

        return timerSourceRect.parent as RectTransform;
    }

    private Vector3 GetTimerWorldCenter()
    {
        return timerSourceRect.TransformPoint(timerSourceRect.rect.center);
    }

    private IEnumerator SlideIn(RectTransform effectRect, Vector2 startPosition, Vector2 endPosition)
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, slideInDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float curvedT = slideInCurve != null ? slideInCurve.Evaluate(t) : t;
            effectRect.anchoredPosition = Vector2.LerpUnclamped(startPosition, endPosition, curvedT);
            yield return null;
        }

        effectRect.anchoredPosition = endPosition;
    }
}
