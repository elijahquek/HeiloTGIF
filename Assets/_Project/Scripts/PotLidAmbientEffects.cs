using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PotLidAmbientEffects : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform potLidRect;
    [SerializeField] private GameObject smokePrefab;

    [Header("Time-Based Shake")]
    [SerializeField] private Vector2 shakeIntervalRange = new Vector2(2.5f, 5f);
    [SerializeField] private float lidShakeDuration = 0.2f;
    [SerializeField] private float lidShakeStrength = 12f;
    [SerializeField] private float lidShakeRotationZ = 14f;
    [SerializeField] private bool useUnscaledTime = true;

    [Header("Smoke Spawn")]
    [SerializeField] private Vector2 smokeOffsetFromLid = new Vector2(40f, 0f);
    [SerializeField] private int smokeSortingOrder = 1000;
    [SerializeField] private float smokeScaleMultiplier = 2f;

    private Canvas parentCanvas;
    private Coroutine ambientLoopCoroutine;
    private Vector2 originalLidAnchoredPosition;
    private Vector3 originalLidLocalEuler;

    private void Awake()
    {
        if (potLidRect != null)
        {
            originalLidAnchoredPosition = potLidRect.anchoredPosition;
            originalLidLocalEuler = potLidRect.localEulerAngles;
        }

        parentCanvas = GetComponentInParent<Canvas>();
    }
    private void Start()
    {
        GameManager.Instance.EndSequenceStartedEvent.AddListener(OnEndSequenceStarted);
        GameManager.Instance.StartSequenceEndedEvent.AddListener(OnStartSequenceEnded);
    }

    private void OnStartSequenceEnded()
    {
        if (ambientLoopCoroutine == null)
            ambientLoopCoroutine = StartCoroutine(AmbientLoopRoutine());
    }

    private void OnEndSequenceStarted()
    {
        if (ambientLoopCoroutine != null)
        {
            StopCoroutine(ambientLoopCoroutine);
            ambientLoopCoroutine = null;
        }
        if (potLidRect != null)
        {
            potLidRect.anchoredPosition = originalLidAnchoredPosition;
            potLidRect.localEulerAngles = originalLidLocalEuler;
        }
    }

    // private void OnEnable()
    // {
    //     if (ambientLoopCoroutine == null)
    //         ambientLoopCoroutine = StartCoroutine(AmbientLoopRoutine());
    // }

    private void OnDisable()
    {
        if (ambientLoopCoroutine != null)
        {
            StopCoroutine(ambientLoopCoroutine);
            ambientLoopCoroutine = null;
        }

        if (potLidRect != null)
        {
            potLidRect.anchoredPosition = originalLidAnchoredPosition;
            potLidRect.localEulerAngles = originalLidLocalEuler;
        }
    }

    private IEnumerator AmbientLoopRoutine()
    {
        if (potLidRect == null)
            yield break;

        while (true)
        {
            float minWait = Mathf.Min(shakeIntervalRange.x, shakeIntervalRange.y);
            float maxWait = Mathf.Max(shakeIntervalRange.x, shakeIntervalRange.y);
            float wait = Random.Range(minWait, maxWait);
            if (useUnscaledTime)
                yield return new WaitForSecondsRealtime(wait);
            else
                yield return new WaitForSeconds(wait);

            Transform effectParent = GetEffectParent();
            SpawnUIEffect(smokePrefab, effectParent, GetSmokeSpawnPosition());
            yield return StartCoroutine(ShakeLidRoutine());
        }
    }

    private void SpawnUIEffect(GameObject effectPrefab, Transform effectParent, Vector3 worldPosition)
    {
        if (effectPrefab == null || effectParent == null)
            return;

        GameObject effectInstance = Instantiate(effectPrefab, effectParent, false);
        RectTransform effectRect = effectInstance.GetComponent<RectTransform>();
        RectTransform parentRect = effectParent as RectTransform;

        if (effectRect != null && parentRect != null)
        {
            Camera cam = parentCanvas != null && parentCanvas.worldCamera != null ? parentCanvas.worldCamera : Camera.main;
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, worldPosition);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPoint, cam, out Vector2 localPoint);
            effectRect.anchoredPosition = localPoint;
        }
        else
        {
            effectInstance.transform.position = worldPosition;
        }
    }
    private Transform GetEffectParent()
    {
        if (potLidRect != null && potLidRect.parent != null)
            return potLidRect.parent;

        return transform.parent != null ? transform.parent : transform;
    }
    private Vector3 GetSmokeSpawnPosition()
    {
        Vector3 lidRightCenter = potLidRect.TransformPoint(new Vector3(potLidRect.rect.xMax, potLidRect.rect.center.y, 0f));
        return lidRightCenter + (potLidRect.right * smokeOffsetFromLid.x) + (potLidRect.up * smokeOffsetFromLid.y);
    }

    private IEnumerator ShakeLidRoutine()
    {
        if (potLidRect == null)
            yield break;

        originalLidAnchoredPosition = potLidRect.anchoredPosition;
        originalLidLocalEuler = potLidRect.localEulerAngles;
        float elapsed = 0f;

        while (elapsed < lidShakeDuration)
        {
            elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsed / lidShakeDuration);
            float falloff = 1f - normalizedTime;

            float offsetX = Random.Range(-1f, 1f) * lidShakeStrength * falloff;
            float offsetY = Random.Range(-1f, 1f) * (lidShakeStrength * 0.35f) * falloff;
            float offsetZ = Random.Range(-1f, 1f) * lidShakeRotationZ * falloff;
            potLidRect.anchoredPosition = originalLidAnchoredPosition + new Vector2(offsetX, offsetY);
            potLidRect.localEulerAngles = originalLidLocalEuler + new Vector3(0f, 0f, offsetZ);

            yield return null;
        }

        potLidRect.anchoredPosition = originalLidAnchoredPosition;
        potLidRect.localEulerAngles = originalLidLocalEuler;
    }
}
