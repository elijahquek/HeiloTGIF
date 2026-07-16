using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

public class NPCManager : MonoBehaviour
{
    [SerializeField] private Image npcImage;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI dialogueHeaderText;
    [SerializeField] private Image triviaImage;
    [SerializeField] private GameObject dialogueTextBGPanel;
    [SerializeField] private GameObject dialoguePanel;

    [Header("Autoplay Timing")]
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private Vector2 timeBetweenDialoguesRange = new Vector2(4f, 8f);

    [Header("Panel Slide")]
    [SerializeField] private float panelSlideDuration = 0.35f;
    [SerializeField] private float offscreenPadding = 60f;
    [SerializeField] private float dialogueMinWidth = 220f;
    [SerializeField] private float dialogueMaxWidth = 400f;

    [Header("Trivia Image")]
    [SerializeField] private Vector2 triviaImageSize = new Vector2(120f, 120f);

    [Header("NPC Sprites")]
    [SerializeField] private Sprite[] npcSprites = new Sprite[6];

    private List<Sprite> _spriteDeck = new List<Sprite>();
    private int _spriteDeckIndex = 0;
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

    private List<KeyValuePair<IngredientTypes, string>> trivias = new List<KeyValuePair<IngredientTypes, string>>()
    {
        //NaturelOrganicPastaSauceWithKale
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelOrganicPastaSauceWithKale, "Authentic Italian Flavours"),
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelOrganicPastaSauceWithKale, "Tomato-Rich Perfection"),
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelOrganicPastaSauceWithKale, "A Taste of Italy"),

        //NaturelOrganicSpaghetti
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelOrganicSpaghetti, "Perfectly Al Dente"),
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelOrganicSpaghetti, "Italian Comfort in Every Bite"),
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelOrganicSpaghetti, "Crafted the Italian Way"),
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelOrganicSpaghetti, "Authentic Italian Tradition"),

        //NaturelPureOliveOil
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelPureOliveOil, "Mediterranean Liquid Gold"),
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelPureOliveOil, "Rich in Natural Antioxidants"),
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelPureOliveOil, "Smooth, Rich & Versatile"),

        //NaturelOrganicMixedRice
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelOrganicMixedRice, "Wholegrain Goodness"),
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelOrganicMixedRice, "Fuel Your Day Naturally"),
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelOrganicMixedRice, "Packed with Wholegrain Power"),
        new KeyValuePair<IngredientTypes, string>(IngredientTypes.NaturelOrganicMixedRice, "Nourishment in Every Grain"),

    };

    private void Start()
    {
        InitializePanelPositions();
        HideImmediately();
        GameManager.Instance.StartSequenceEndedEvent.AddListener(OnStartSequenceEnded);
        GameManager.Instance.EndSequenceStartedEvent.AddListener(OnEndSequenceStarted);

        Recipe sample = RecipeDatabase.Instance.GetAllRecipes().First();
        List<Ingredient> ingredients = sample.requiredIngredients.ToList();
        trivias.RemoveAll(trivia => !ingredients.Any(ing => ing.name == trivia.Key));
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
            Sprite triviaSprite;
            GetNextAutoplayDialogue(out message, out headerText, out sprite, out triviaSprite);
            yield return StartCoroutine(PlayDialogueSequence(message, headerText, sprite, triviaSprite));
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

    private IEnumerator PlayDialogueSequence(string message, string headerText, Sprite sprite, Sprite triviaSprite)
    {
        if (dialoguePanel == null || dialoguePanelRect == null)
            yield break;

        dialoguePanel.SetActive(true);
        dialoguePanelRect.anchoredPosition = panelHiddenLeftPosition;

        if (npcImage != null && sprite != null)
        {
            npcImage.sprite = sprite;
            npcImage.preserveAspect = true;
        }

        if (dialogueTextBGPanel != null)
            dialogueTextBGPanel.SetActive(false);

        yield return StartCoroutine(SlidePanel(panelHiddenLeftPosition, panelVisiblePosition, panelSlideDuration));

        if (dialogueTextBGPanel != null)
        {
            dialogueHeaderText.text = headerText;
            dialogueText.text = message;
            if (triviaImage.gameObject.activeSelf)
            {
                triviaImage.sprite = triviaSprite;
                triviaImage.preserveAspect = true;
                triviaImage.rectTransform.sizeDelta = triviaImageSize;
            }
            dialogueTextBGPanel.SetActive(true);
            // Measure unconstrained preferred width, clamp it, then let height wrap to fit
            float preferredW = dialogueText.GetPreferredValues(float.PositiveInfinity, float.PositiveInfinity).x;
            float targetW = Mathf.Clamp(preferredW, dialogueMinWidth, dialogueMaxWidth);
            dialogueText.rectTransform.sizeDelta = new Vector2(targetW, dialogueText.rectTransform.sizeDelta.y);
            LayoutRebuilder.ForceRebuildLayoutImmediate(dialogueTextBGPanel.GetComponent<RectTransform>());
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

    private void GetNextAutoplayDialogue(out string message, out string headerText, out Sprite sprite, out Sprite triviaSprite)
    {
        bool canShowTips = tips != null && tips.Count > 0;
        bool canShowTrivias = trivias != null && trivias.Count > 0;

        if (!canShowTips && !canShowTrivias)
        {
            message = "Keep cooking!";
            headerText = "Tip";
            sprite = GetRandomSprite();
            triviaSprite = null;
            return;
        }

        bool showTip = canShowTips && (!canShowTrivias || showTipNext);
        showTipNext = !showTipNext;

        if (showTip)
        {
            triviaImage.gameObject.SetActive(false);
            message = tips[Random.Range(0, tips.Count)];
            headerText = "Not finding it?\nHere's a tip!";
            sprite = GetRandomSprite();
            triviaSprite = null;
            return;
        }

        triviaImage.gameObject.SetActive(true);
        KeyValuePair<IngredientTypes, string> trivia = trivias[Random.Range(0, trivias.Count)];
        message = trivia.Value.ToString();
        headerText = "Did you know?";
        sprite = GetRandomSprite();
        Recipe sample = RecipeDatabase.Instance.GetAllRecipes().First();
        List<Ingredient> ingredients = sample.requiredIngredients.ToList();
        triviaSprite = ingredients.Find(ing => ing.name == trivia.Key)?.icon;
    }

    private Sprite GetRandomSprite()
    {
        if (npcSprites == null || npcSprites.Length == 0)
            return null;

        if (_spriteDeck.Count == 0)
        {
            _spriteDeck = npcSprites.Where(s => s != null).ToList();
            if (_spriteDeck.Count == 0)
                return null;
        }

        if (_spriteDeckIndex >= _spriteDeck.Count)
        {
            Sprite lastSprite = _spriteDeck[_spriteDeck.Count - 1];
            // Fisher-Yates shuffle
            for (int i = _spriteDeck.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (_spriteDeck[i], _spriteDeck[j]) = (_spriteDeck[j], _spriteDeck[i]);
            }
            // Avoid same sprite back-to-back across reshuffles
            if (_spriteDeck.Count > 1 && _spriteDeck[0] == lastSprite)
            {
                int swap = Random.Range(1, _spriteDeck.Count);
                (_spriteDeck[0], _spriteDeck[swap]) = (_spriteDeck[swap], _spriteDeck[0]);
            }
            _spriteDeckIndex = 0;
        }

        return _spriteDeck[_spriteDeckIndex++];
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
