using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Attach to a full-screen Image that uses the Custom/VignetteIris material.
/// Call TransitionToScene() to animate the iris closed then load the next scene.
/// On Start() it automatically plays the iris-open animation.
/// </summary>
public class SceneTransition : MonoBehaviour
{
    [SerializeField] private Image vignetteImage;
    [SerializeField] private float transitionDuration = 0.55f;

    private static readonly int RadiusId = Shader.PropertyToID("_Radius");
    private static readonly int AspectRatioId = Shader.PropertyToID("_AspectRatio");

    private Material _mat;
    private bool _busy;

    // Fully closed: radius just below 0 so the centre pixel is also black
    private const float ClosedRadius = -0.08f;

    // Open radius: sqrt((0.5 * aspect)^2 + 0.5^2) + margin — computed at runtime
    private float OpenRadius => Mathf.Sqrt(
        Mathf.Pow(0.5f * ((float)Screen.width / Screen.height), 2f) + 0.25f) + 0.1f;

    private void Awake()
    {
        if (vignetteImage == null)
        {
            Debug.LogError("[SceneTransition] vignetteImage is not assigned.", this);
            return;
        }

        // Always work on a material instance so we never modify the shared asset
        _mat = new Material(vignetteImage.material);
        vignetteImage.material = _mat;

        SetRadius(ClosedRadius);
    }

    private void Start()
    {
        StartCoroutine(AnimateRadius(ClosedRadius, OpenRadius, transitionDuration));
    }

    /// <summary>Animate iris closed, then load <paramref name="sceneName"/>.</summary>
    public void TransitionToScene(string sceneName, Action onBeforeLoad = null)
    {
        if (_busy) return;
        StartCoroutine(TransitionOutRoutine(sceneName, onBeforeLoad));
    }

    private IEnumerator TransitionOutRoutine(string sceneName, Action onBeforeLoad)
    {
        _busy = true;
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySwooshTransition();
        yield return StartCoroutine(AnimateRadius(OpenRadius, ClosedRadius, transitionDuration));
        onBeforeLoad?.Invoke();
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    private IEnumerator AnimateRadius(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            SetRadius(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t)));
            yield return null;
        }
        SetRadius(to);
    }

    private void SetRadius(float radius)
    {
        if (_mat == null) return;
        _mat.SetFloat(RadiusId, radius);
        _mat.SetFloat(AspectRatioId, (float)Screen.width / Screen.height);
    }
}
