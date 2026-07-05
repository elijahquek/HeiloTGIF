using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class NPCManager : MonoBehaviour
{
    [SerializeField] private Image npcImage;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI dialogueHeaderText;
    [SerializeField] private GameObject dialogueTextBGPanel;
    [SerializeField] private GameObject dialoguePanel;

    [Header("Autoplay Timing")]
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private Vector2 timeBetweenDialoguesRange = new Vector2(4f, 8f);

    [Header("Panel Slide")]
    [SerializeField] private float panelSlideDuration = 0.35f;
    [SerializeField] private float offscreenPadding = 60f;

    [Header("NPC Sprites")]
    [SerializeField] private Sprite defaultNPCSprite;
    [SerializeField] private Sprite[] tipSprites = new Sprite[3];
    [SerializeField] private Sprite[] triviaSprites = new Sprite[3];

    private int currentTipSpriteIndex = 0;
    private int currentTriviaSpriteIndex = 0;
    private bool showTipNext = true;
    private RectTransform dialoguePanelRect;
    private Vector2 panelVisiblePosition;
    private Vector2 panelHiddenLeftPosition;
    private Coroutine dialogueLoopCoroutine;

    private List<string> tips = new List<string>()
    {
        "Look for ingredients that match the recipe colors!",
        "Grab ingredients quickly - they move fast on the belt!",
        "You can grab multiple ingredients before completing a recipe!",
        "Try to spot patterns in the ingredient sequence!",
        "Some recipes need more ingredients than others - prioritize!",
        "Keep an eye on the timer at the top!",
        "Don't waste time on ingredients you don't need!",
        "Moving ingredients faster means more points!",
    };

    private List<string> trivias = new List<string>()
    {
        "Tomato contains lycopene, a powerful antioxidant!",
        "Seaweed is packed with minerals like iodine and potassium!",
        "Rice is a staple food for over half the world's population!",
        "Chicken breast has more protein than most other meats!",
        "Garlic has been used for thousands of years for its health benefits!",
        "Cheese contains calcium that strengthens your bones!",
        "Onions contain compounds that may help fight inflammation!",
    };

    private void Start()
    {
        InitializePanelPositions();
        HideImmediately();
        GameManager.Instance.StartSequenceEndedEvent.AddListener(OnStartSequenceEnded);
        GameManager.Instance.EndSequenceStartedEvent.AddListener(OnEndSequenceStarted);
    }

    private void OnStartSequenceEnded()
    {
        dialogueLoopCoroutine = StartCoroutine(AutoDialogueLoop());
    }

    private void OnEndSequenceStarted()
    {
        if (dialogueLoopCoroutine != null)
        {
            StopCoroutine(dialogueLoopCoroutine);
            dialogueLoopCoroutine = null;
        }

        HideImmediately();
    }

    private void OnDisable()
    {
        if (dialogueLoopCoroutine != null)
        {
            StopCoroutine(dialogueLoopCoroutine);
            dialogueLoopCoroutine = null;
        }
    }

    private IEnumerator AutoDialogueLoop()
    {
        if (dialoguePanelRect == null)
            yield break;

        while (true)
        {
            float minWait = Mathf.Min(timeBetweenDialoguesRange.x, timeBetweenDialoguesRange.y);
            float maxWait = Mathf.Max(timeBetweenDialoguesRange.x, timeBetweenDialoguesRange.y);
            float waitTime = Random.Range(minWait, maxWait);
            yield return new WaitForSeconds(waitTime);

            string message;
            string headerText;
            Sprite sprite;
            GetNextAutoplayDialogue(out message, out headerText, out sprite);
            yield return StartCoroutine(PlayDialogueSequence(message, headerText, sprite));
        }
    }

    private void InitializePanelPositions()
    {
        if (dialoguePanel == null)
            return;

        dialoguePanelRect = dialoguePanel.GetComponent<RectTransform>();
        if (dialoguePanelRect == null)
            return;

        panelVisiblePosition = dialoguePanelRect.anchoredPosition;

        float panelWidth = dialoguePanelRect.rect.width;
        RectTransform parentRect = dialoguePanelRect.parent as RectTransform;
        float halfParentWidth = parentRect != null ? parentRect.rect.width * 0.5f : panelWidth;
        float hideDistance = halfParentWidth + panelWidth + offscreenPadding;
        panelHiddenLeftPosition = panelVisiblePosition + Vector2.left * hideDistance;
    }

    private IEnumerator PlayDialogueSequence(string message, string headerText, Sprite sprite)
    {
        if (dialoguePanel == null || dialoguePanelRect == null)
            yield break;

        dialoguePanel.SetActive(true);
        dialoguePanelRect.anchoredPosition = panelHiddenLeftPosition;

        if (npcImage != null)
        {
            Sprite selectedSprite = sprite != null ? sprite : defaultNPCSprite;
            if (selectedSprite != null)
            {
                npcImage.sprite = selectedSprite;
                //npcImage.preserveAspect = true;
            }
        }

        if (dialogueTextBGPanel != null)
            dialogueTextBGPanel.SetActive(false);

        yield return StartCoroutine(SlidePanel(panelHiddenLeftPosition, panelVisiblePosition, panelSlideDuration));

        if (dialogueTextBGPanel != null)
        {
            dialogueHeaderText.text = headerText;
            dialogueText.text = message;
            dialogueTextBGPanel.SetActive(true);
        }

        yield return new WaitForSeconds(displayDuration);

        if (dialogueTextBGPanel != null)
            dialogueTextBGPanel.SetActive(false);

        yield return StartCoroutine(SlidePanel(panelVisiblePosition, panelHiddenLeftPosition, panelSlideDuration));
        dialoguePanel.SetActive(false);
    }

    private IEnumerator SlidePanel(Vector2 from, Vector2 to, float duration)
    {
        if (dialoguePanelRect == null)
            yield break;

        if (duration <= 0f)
        {
            dialoguePanelRect.anchoredPosition = to;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = Mathf.SmoothStep(0f, 1f, t);
            dialoguePanelRect.anchoredPosition = Vector2.Lerp(from, to, eased);
            yield return null;
        }

        dialoguePanelRect.anchoredPosition = to;
    }

    private void GetNextAutoplayDialogue(out string message, out string headerText, out Sprite sprite)
    {
        bool canShowTips = tips != null && tips.Count > 0;
        bool canShowTrivias = trivias != null && trivias.Count > 0;

        if (!canShowTips && !canShowTrivias)
        {
            message = "Keep cooking!";
            headerText = "Tip";
            sprite = defaultNPCSprite;
            return;
        }

        bool showTip = canShowTips && (!canShowTrivias || showTipNext);
        showTipNext = !showTipNext;

        if (showTip)
        {
            message = tips[Random.Range(0, tips.Count)];
            headerText = "Not finding it?\nHere's a tip!";
            sprite = GetNextSprite(tipSprites, ref currentTipSpriteIndex);
            return;
        }

        message = trivias[Random.Range(0, trivias.Count)];
        headerText = "Did you know?";
        sprite = GetNextSprite(triviaSprites, ref currentTriviaSpriteIndex);
    }

    private Sprite GetNextSprite(Sprite[] sprites, ref int index)
    {
        if (sprites == null || sprites.Length == 0)
            return defaultNPCSprite;

        Sprite selected = sprites[index % sprites.Length];
        index = (index + 1) % sprites.Length;
        return selected != null ? selected : defaultNPCSprite;
    }

    private void HideImmediately()
    {
        if (dialogueTextBGPanel != null)
            dialogueTextBGPanel.SetActive(false);

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
            if (dialoguePanelRect != null)
                dialoguePanelRect.anchoredPosition = panelHiddenLeftPosition;
        }
    }
}
