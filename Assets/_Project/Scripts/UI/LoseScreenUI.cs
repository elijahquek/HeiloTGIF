using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoseScreenUI : MonoBehaviour
{
    [Header("Display")]
    [SerializeField] private TMP_Text timeTakenText;

    [Header("Yum Animation")]
    [SerializeField] private RectTransform yum1;
    [SerializeField] private RectTransform yum2;
    [SerializeField] private RectTransform yum3;
    [SerializeField] private float activeDuration = 0.4f;   // how long one yum stays big
    [SerializeField] private float transitionTime = 0.15f;  // time to scale between sizes
    [SerializeField] private float activeScale = 1.2f;   // scale of the highlighted yum
    [SerializeField] private float inactiveScale = 0.8f;   // scale of the other two

    [Header("Buttons")]
    [SerializeField] private Button tapAnywhereArea;

    [Header("Transition")]
    [SerializeField] private SceneTransition sceneTransition;

    private bool _transitioning;

    private void Start()
    {
        float totalTime = GameManager.GetTotalTime();

        if (timeTakenText != null)
            timeTakenText.text = $"{totalTime:F2}s";

        if (tapAnywhereArea != null)
            tapAnywhereArea.onClick.AddListener(GoToMainMenu);

        // Start all at inactive scale
        SetScale(yum1, inactiveScale);
        SetScale(yum2, inactiveScale);
        SetScale(yum3, inactiveScale);

        StartCoroutine(YumLoop());
    }

    private IEnumerator YumLoop()
    {
        RectTransform[] yums = { yum1, yum2, yum3 };
        int active = 0;

        while (true)
        {
            // Start all three transitions at the same time
            for (int i = 0; i < yums.Length; i++)
                StartCoroutine(ScaleTo(yums[i], i == active ? activeScale : inactiveScale));

            // Wait for transitions to finish, then hold
            yield return new WaitForSeconds(transitionTime);
            yield return new WaitForSeconds(activeDuration);

            active = (active + 1) % yums.Length;
        }
    }

    private IEnumerator ScaleTo(RectTransform rt, float target)
    {
        if (rt == null) yield break;

        float start = rt.localScale.x;
        float elapsed = 0f;

        while (elapsed < transitionTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / transitionTime));
            SetScale(rt, Mathf.Lerp(start, target, t));
            yield return null;
        }

        SetScale(rt, target);
    }

    private static void SetScale(RectTransform rt, float s)
    {
        if (rt != null) rt.localScale = new Vector3(s, s, 1f);
    }

    private void GoToMainMenu()
    {
        if (_transitioning) return;
        _transitioning = true;
        GameManager.ResetCombinedRecipeTimeData();

        if (sceneTransition != null)
            sceneTransition.TransitionToScene("MainMenu");
        else
            SceneManager.LoadScene("MainMenu");
    }
}
