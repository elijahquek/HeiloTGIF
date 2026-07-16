using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private float gameDuration = 60f;
    private float timeRemaining;
    private int score = 0;
    private bool isGameActive = true;
    private bool isTimerPaused = false;
    private bool completionSequenceActive = false;
    private Recipe recipeToShowAfterSequence;
    private float completionStageTimer = 0f;
    private int completionStage = 0;
    private float recipeStartElapsedSceneTime = 0f;
    private string recipeStartSceneName = "";

    // Compounded time data that survives scene loads.
    // Key: recipe name -> (scene name -> combined time in seconds)
    private static readonly Dictionary<string, Dictionary<string, float>> combinedRecipeTimeByScene =
        new Dictionary<string, Dictionary<string, float>>();

    [Header("Completion Sequence")]
    [SerializeField] private RectTransform conveyorBeltImage;
    [SerializeField] private RectTransform conveyorBeltImage2;
    [SerializeField] private float conveyorExitDistance = 1200f;
    [SerializeField] private RectTransform translateTarget;
    [SerializeField] private float translateDistanceX = 1500f;
    [SerializeField] private GameObject recipeUIGroup;
    [SerializeField] private GameObject stoveOnState;
    [SerializeField] private RectTransform domeLidTransform;
    [SerializeField] private float domeLidMoveDistance_X = 75f;
    [SerializeField] private float domeLidMoveDistance_Y = 75f;
    [SerializeField] private float domeLidRotationDegrees = 90f;
    [SerializeField] private Transform foodGraphic;
    [SerializeField] private Transform pawowGraphic;
    [SerializeField] private float sequenceDuration = 1.0f;
    [SerializeField] private float revealDuration = 0.8f;
    [SerializeField] private float revealStartScale = 0.2f;
    [SerializeField] private float graphicActivationDelay = 0.3f;
    [SerializeField] private float completionSequenceStartDelay = 0.5f;
    [SerializeField] private float nextLevelDelay = 1.0f;
    [SerializeField] private float completionScreenDelay = 1.0f;
    [SerializeField] private GameObject VFXDishReveal1;
    [SerializeField] private GameObject VFXDishReveal2;
    [SerializeField] private GameObject IncompletePanel;
    [SerializeField] private GameObject CompletePanel;
    [SerializeField] private TextMeshProUGUI CompletePanelTimeTakenText;
    [Header("Transition")]
    [SerializeField] private SceneTransition sceneTransition;

    private Vector2 beltStartPosition;
    private Vector2 beltStartPosition2;
    private Vector2 beltTargetPosition;
    private Vector2 beltTargetPosition2;
    private Vector2 translateStartPosition;
    private Vector2 translateTargetPosition;
    private Vector3 domeLidStartRotation;
    private Vector3 domeLidTargetRotation;
    private Vector2 domeLidStartPosition;
    private Vector2 domeLidTargetPosition;
    private Vector3 foodStartScale;
    private Vector3 foodTargetScale;
    private Vector3 pawowStartScale;
    private Vector3 pawowTargetScale;
    private RectTransform pawowGraphicRect;
    private Vector2 pawowTargetAnchoredPos;
    private UnityEvent endSequenceStartedEvent = new UnityEvent();
    public UnityEvent EndSequenceStartedEvent => endSequenceStartedEvent;
    private UnityEvent startSequenceEndedEvent = new UnityEvent();
    public UnityEvent StartSequenceEndedEvent => startSequenceEndedEvent;
    private UnityEvent onTimePenaltyAdded = new UnityEvent();
    public UnityEvent OnTimePenaltyAdded => onTimePenaltyAdded;
    private bool penaltyCouroutineRunning = false;
    private bool last20SecPlayed = false;

    private List<Recipe> recipeQueue = new List<Recipe>();
    private Recipe currentRecipe;
    private List<Ingredient> collectedIngredients = new List<Ingredient>();
    // UI References
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Slider timeSlider;
    [SerializeField] private Image timeFill;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private RecipeUI recipeUIManager;

    [Header("Intro Sequence")]
    [SerializeField] private GameObject introPanel;
    [SerializeField] private GameObject recipeNameImage;
    [SerializeField] private GameObject letsGetCookingImage;
    [SerializeField] private float recipeNameDisplayDuration = 1.5f;
    [SerializeField] private float letsGetCookingDisplayDuration = 1.5f;
    [SerializeField] private float slideInDuration = 0.5f;
    [SerializeField] private float slideOffscreenX = 1200f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    private void Start()
    {
        timeRemaining = gameDuration;
        //isTimerPaused = true; // pause until intro finishes

        LoadRecipeQueue();
        ShowCurrentRecipe();
        UpdateUIDisplay();
        StartCoroutine(PlayIntroSequence()); // to use for intro when they give us the image
        isGameActive = false; // pause until intro finishes
    }

    private System.Collections.IEnumerator SlideIn(RectTransform rt, float duration)
    {
        Vector2 targetPos = rt.anchoredPosition;
        Vector2 startPos = targetPos + new Vector2(slideOffscreenX, 0f);
        rt.anchoredPosition = startPos;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            rt.anchoredPosition = Vector2.Lerp(startPos, targetPos, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration)));
            yield return null;
        }
        rt.anchoredPosition = targetPos;
    }

    private System.Collections.IEnumerator SlideOut(RectTransform rt, float duration)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySwooshText();
        Vector2 startPos = rt.anchoredPosition;
        Vector2 targetPos = startPos - new Vector2(slideOffscreenX, 0f);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            rt.anchoredPosition = Vector2.Lerp(startPos, targetPos, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration)));
            yield return null;
        }
        rt.anchoredPosition = targetPos;
        rt.gameObject.SetActive(false);
    }

    private System.Collections.IEnumerator PlayIntroSequence()
    {
        if (introPanel != null)
            introPanel.SetActive(true);

        // Slide in first image
        if (recipeNameImage != null)
        {
            recipeNameImage.SetActive(true);
            //yield return StartCoroutine(SlideIn(recipeNameImage.GetComponent<RectTransform>(), slideInDuration));
        }

        yield return new WaitForSeconds(recipeNameDisplayDuration);

        // Slide out first + slide in second simultaneously
        if (recipeNameImage != null)
            StartCoroutine(SlideOut(recipeNameImage.GetComponent<RectTransform>(), slideInDuration));

        yield return new WaitForSeconds(0.3f); // delay so the words don't hit each other
        if (letsGetCookingImage != null)
        {
            letsGetCookingImage.SetActive(true);
            yield return StartCoroutine(SlideIn(letsGetCookingImage.GetComponent<RectTransform>(), slideInDuration));
        }

        yield return new WaitForSeconds(letsGetCookingDisplayDuration);

        // Slide out second image
        if (letsGetCookingImage != null)
            yield return StartCoroutine(SlideOut(letsGetCookingImage.GetComponent<RectTransform>(), slideInDuration));

        if (introPanel != null)
            introPanel.SetActive(false);

        yield return new WaitForSeconds(0.5f); // small delay before starting the game

        //turn on stove and resume game
        if (stoveOnState != null)
            stoveOnState.SetActive(true);

        isTimerPaused = false;
        startSequenceEndedEvent.Invoke();
        isGameActive = true; // resume game after intro
    }

    private void Update()
    {
        if (completionSequenceActive)
        {
            UpdateCompletionSequence(Time.deltaTime);
            UpdateUIDisplay();
            return;
        }

        if (!isGameActive) return;

        if (!isTimerPaused)
        {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0)
            {
                EndGame();
                return;
            }

            if (!last20SecPlayed && timeRemaining <= 11f)
            {
                last20SecPlayed = true;
                if (AudioManager.Instance != null) AudioManager.Instance.PlayLast20Sec();
            }
        }

        UpdateUIDisplay();
    }

    private void LoadRecipeQueue()
    {
        RecipeDatabase database = RecipeDatabase.Instance;
        if (database == null)
        {
            Debug.LogWarning("RecipeDatabase instance not found.");
            return;
        }

        recipeQueue = database.GetAllRecipes();
        if (recipeQueue.Count == 0)
        {
            Debug.LogWarning("No recipes found in RecipeDatabase.");
        }
    }

    private void ShowCurrentRecipe()
    {
        if (recipeQueue.Count > 0)
        {
            currentRecipe = recipeQueue[0];
            recipeStartElapsedSceneTime = gameDuration - timeRemaining;
            recipeStartSceneName = SceneManager.GetActiveScene().name;
        }
        else
        {
            currentRecipe = null;
            //end game if no more recipes
            EndGame("Congratulations! You've completed all recipes!");
        }

        if (recipeUIManager != null)
        {
            recipeUIManager.DisplayRecipe(currentRecipe);
            recipeUIManager.UpdateRecipeProgress();
        }
    }

    public void AddIngredient(Ingredient ingredient)
    {
        if (!isGameActive) return;

        if (!collectedIngredients.Contains(ingredient))
        {
            collectedIngredients.Add(ingredient);
            Debug.Log($"Collected: {ingredient.name}");
        }

        // Update UI progress immediately
        if (recipeUIManager != null)
            recipeUIManager.UpdateRecipeProgress();

        // Check if the current recipe can be completed
        CheckRecipeCompletion();
    }

    public bool TryAddIngredient(Ingredient ingredient)
    {
        if (!isGameActive || completionSequenceActive || ingredient == null || currentRecipe == null)
            return false;

        bool isRequired = System.Array.Exists(currentRecipe.requiredIngredients, required => required.Equals(ingredient));
        if (!isRequired)
        {
            Debug.Log($"Ingredient {ingredient.name} is not required for the active recipe.");
            return false;
        }

        if (collectedIngredients.Contains(ingredient))
        {
            Debug.Log($"Ingredient {ingredient.name} has already been collected.");
            return false;
        }

        AddIngredient(ingredient);
        return true;
    }

    private void CheckRecipeCompletion()
    {
        if (currentRecipe == null)
            return;

        if (currentRecipe.CanBeCompleted(collectedIngredients))
        {
            CompleteRecipe(currentRecipe);
        }
    }

    private void CompleteRecipe(Recipe recipe)
    {
        float currentElapsedSceneTime = gameDuration - timeRemaining;
        float recipeTimeTaken = Mathf.Max(0f, currentElapsedSceneTime - recipeStartElapsedSceneTime);
        string sceneName = string.IsNullOrEmpty(recipeStartSceneName)
            ? SceneManager.GetActiveScene().name
            : recipeStartSceneName;

        AddRecipeSceneTime(recipe.name, sceneName, recipeTimeTaken);

        // Remove ingredients used for this recipe
        foreach (var ingredient in recipe.requiredIngredients)
        {
            collectedIngredients.Remove(ingredient);
        }

        // Add score
        score += recipe.points;
        Debug.Log($"Recipe Completed: {recipe.name} | Score: {score} | Time: {recipeTimeTaken:F2}s | Scene: {sceneName}");

        // Remove recipe from queue and start the completion sequence.
        recipeQueue.RemoveAt(0);
        recipeToShowAfterSequence = recipeQueue.Count > 0 ? recipeQueue[0] : null;

        StartCoroutine(StartRecipeCompletionSequenceAfterDelay());
    }

    private System.Collections.IEnumerator StartRecipeCompletionSequenceAfterDelay()
    {
        if (completionSequenceStartDelay > 0f)
            yield return new WaitForSeconds(completionSequenceStartDelay);

        StartRecipeCompletionSequence();
    }

    private void UpdateUIDisplay()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = $"{minutes}:{seconds:D2}";
            if (timeRemaining <= 10f && !penaltyCouroutineRunning)
            {
                timerText.color = Color.red;
                timeFill.color = Color.red;
            }
            else if (timeRemaining <= 30f && !penaltyCouroutineRunning)
            {
                timerText.color = new Color(1f, 0.65f, 0f); // Orange
                timeFill.color = new Color(1f, 0.65f, 0f);
            }
        }

        if (scoreText != null)
            scoreText.text = $"Score: {score}";

        if (timeSlider != null)
            timeSlider.value = timeRemaining / gameDuration;
    }

    private void StartRecipeCompletionSequence()
    {
        isTimerPaused = true;
        completionSequenceActive = true;
        completionStage = 0;
        completionStageTimer = 0f;
        endSequenceStartedEvent.Invoke();
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySwooshConveyor();

        if (recipeUIGroup != null)
            recipeUIGroup.SetActive(false);

        if (stoveOnState != null)
            stoveOnState.SetActive(false);

        if (foodGraphic != null)
            foodGraphic.gameObject.SetActive(false);

        if (pawowGraphic != null)
        {
            pawowGraphicRect = pawowGraphic.GetComponent<RectTransform>();
            if (pawowGraphicRect != null) pawowTargetAnchoredPos = pawowGraphicRect.anchoredPosition;
            pawowGraphic.gameObject.SetActive(false);
        }

        if (conveyorBeltImage != null)
        {
            beltStartPosition = conveyorBeltImage.anchoredPosition;
            beltTargetPosition = beltStartPosition + new Vector2(0f, conveyorExitDistance);
        }
        if (conveyorBeltImage2 != null)
        {
            beltStartPosition2 = conveyorBeltImage2.anchoredPosition;
            beltTargetPosition2 = beltStartPosition2 + new Vector2(0f, conveyorExitDistance);
        }

        if (translateTarget != null)
        {
            translateStartPosition = translateTarget.anchoredPosition;
            translateTargetPosition = translateStartPosition + new Vector2(translateDistanceX, 0f);
        }

        if (domeLidTransform != null)
        {
            domeLidStartPosition = domeLidTransform.anchoredPosition;
            domeLidTargetPosition = domeLidStartPosition + new Vector2(domeLidMoveDistance_X, domeLidMoveDistance_Y);
            domeLidStartRotation = domeLidTransform.localEulerAngles;
            domeLidTargetRotation = domeLidStartRotation + new Vector3(0f, 0f, domeLidRotationDegrees);
        }

        if (foodGraphic != null)
        {
            foodTargetScale = foodGraphic.localScale;
            foodStartScale = foodTargetScale * revealStartScale;
            foodGraphic.localScale = foodStartScale;
        }

        if (pawowGraphic != null)
        {
            pawowTargetScale = pawowGraphic.localScale;
            pawowStartScale = pawowTargetScale * revealStartScale;
            pawowGraphic.localScale = pawowStartScale;
            if (pawowGraphicRect != null)
                pawowGraphicRect.anchoredPosition = domeLidStartPosition;
        }
    }

    private void UpdateCompletionSequence(float deltaTime)
    {
        completionStageTimer += deltaTime;

        if (completionStage == 0)
        {
            float progress = Mathf.Clamp01(completionStageTimer / sequenceDuration);
            float eased = Mathf.SmoothStep(0f, 1f, progress);

            if (conveyorBeltImage != null)
                conveyorBeltImage.anchoredPosition = Vector2.Lerp(beltStartPosition, beltTargetPosition, eased);

            if (conveyorBeltImage2 != null)
                conveyorBeltImage2.anchoredPosition = Vector2.Lerp(beltStartPosition2, beltTargetPosition2, eased);

            if (translateTarget != null)
                translateTarget.anchoredPosition = Vector2.Lerp(translateStartPosition, translateTargetPosition, eased);

            if (progress >= 1f)
            {
                completionStage = 1;
                completionStageTimer = 0f;
            }

            return;
        }

        if (completionStage == 1)
        {
            if (completionStageTimer >= graphicActivationDelay)
            {
                float graphicDuration = Mathf.Max(revealDuration - graphicActivationDelay, 0.01f);
                float graphicProgress = Mathf.Clamp01((completionStageTimer - graphicActivationDelay) / graphicDuration);
                float graphicEased = Mathf.SmoothStep(0f, 1f, graphicProgress);

                if (foodGraphic != null)
                {
                    if (!foodGraphic.gameObject.activeSelf)
                        foodGraphic.gameObject.SetActive(true);
                    foodGraphic.localScale = Vector3.Lerp(foodStartScale, foodTargetScale, graphicEased);
                }

                if (pawowGraphic != null)
                {
                    if (!pawowGraphic.gameObject.activeSelf)
                        pawowGraphic.gameObject.SetActive(true);
                    pawowGraphic.localScale = Vector3.Lerp(pawowStartScale, pawowTargetScale, graphicEased);
                    if (pawowGraphicRect != null)
                        pawowGraphicRect.anchoredPosition = Vector2.Lerp(domeLidStartPosition, pawowTargetAnchoredPos, graphicEased);
                }
            }

            float progress = Mathf.Clamp01(completionStageTimer / revealDuration);
            float eased = Mathf.SmoothStep(0f, 1f, progress);

            if (domeLidTransform != null)
            {
                domeLidTransform.anchoredPosition = Vector2.Lerp(domeLidStartPosition, domeLidTargetPosition, eased);
                domeLidTransform.localEulerAngles = Vector3.Lerp(domeLidStartRotation, domeLidTargetRotation, eased);
            }

            if (progress >= 1f)
            {
                FinishCompletionSequence();
                VFXDishReveal1.SetActive(true);
                VFXDishReveal2.SetActive(true);
            }
        }
    }

    private void FinishCompletionSequence()
    {
        completionSequenceActive = false;
        isTimerPaused = false;
        isGameActive = false; // Pause the game after the sequence

        currentRecipe = recipeToShowAfterSequence;
        //ShowCurrentRecipe();
        UpdateUIDisplay();

        Debug.Log("Recipe completion sequence finished.");

        StartCoroutine(ShowLevelCompletionScreen());
    }
    private System.Collections.IEnumerator ShowLevelCompletionScreen()
    {
        yield return new WaitForSeconds(completionScreenDelay);
        if (CompletePanel != null && CompletePanelTimeTakenText != null)
        {
            CompletePanel.SetActive(true);
            CompletePanelTimeTakenText.text = $"{gameDuration - timeRemaining:F2}s";
            if (AudioManager.Instance != null) AudioManager.Instance.PlayStageClear();
        }
        StartCoroutine(LoadNextLevelAfterDelay());
    }
    private System.Collections.IEnumerator LoadNextLevelAfterDelay()
    {
        yield return new WaitForSeconds(nextLevelDelay);
        LoadNextLevel();
    }

    private void LoadNextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            string nextName = System.IO.Path.GetFileNameWithoutExtension(
                SceneUtility.GetScenePathByBuildIndex(nextIndex));

            // If the next scene is an end state we've finished all game levels
            if (nextName == "EndScreen" || nextName == "LoseScreen")
            {
                NavigateToEndState();
                return;
            }

            //SceneManager.LoadScene(nextIndex);
            sceneTransition.TransitionToScene(nextName);
        }
        else
        {
            NavigateToEndState();
        }
    }

    private void NavigateToEndState()
    {
        bool qualifies = LocalLeaderboard.Instance.WouldQualify(GetTotalTime());
        //SceneManager.LoadScene(qualifies ? "EndScreen" : "LoseScreen");
        string nextName = qualifies ? "EndScreen" : "LoseScreen";
        sceneTransition.TransitionToScene(nextName);
    }

    /// <summary>Sum of all recipe times recorded across every game scene.</summary>
    public static float GetTotalTime()
    {
        float total = 0f;
        foreach (var recipeEntry in combinedRecipeTimeByScene.Values)
            foreach (var sceneTime in recipeEntry.Values)
                total += sceneTime;
        return total;
    }

    public bool IsCompletionSequenceActive => completionSequenceActive;

    public void PlayerStuck()
    {
        // NPC dialogue is autonomous and no longer event-driven.
    }

    public Recipe CurrentRecipe => currentRecipe;

    public List<Recipe> GetActiveRecipes() => new List<Recipe>(recipeQueue);

    public List<Ingredient> GetCollectedIngredients() => new List<Ingredient>(collectedIngredients);

    public void AddTimePenalty(float seconds)
    {
        if (!isGameActive) return;
        timeRemaining = Mathf.Max(0f, timeRemaining - seconds);
    }
    public System.Collections.IEnumerator AddTimePenaltyCoroutine()
    {
        if (timeFill == null || timerText == null) yield break;
        Color fillCurrentColor = timeFill.color;
        Color textCurrentColor = timerText.color;
        penaltyCouroutineRunning = true;

        timeFill.color = Color.red;
        timerText.color = Color.red;

        yield return new WaitForSeconds(0.25f);

        timeFill.color = fillCurrentColor;
        timerText.color = textCurrentColor;

        yield return new WaitForSeconds(0.1f);
        penaltyCouroutineRunning = false;
    }
    // End scene can use this to read compounded time by recipe and scene.
    public static Dictionary<string, Dictionary<string, float>> GetCombinedRecipeTimeByScene()
    {
        var copy = new Dictionary<string, Dictionary<string, float>>();
        foreach (var recipeEntry in combinedRecipeTimeByScene)
            copy[recipeEntry.Key] = new Dictionary<string, float>(recipeEntry.Value);
        return copy;
    }

    // Optional: call at the start of a new game session.
    public static void ResetCombinedRecipeTimeData()
    {
        combinedRecipeTimeByScene.Clear();
    }

    private static void AddRecipeSceneTime(string recipeName, string sceneName, float deltaTime)
    {
        if (string.IsNullOrEmpty(recipeName) || string.IsNullOrEmpty(sceneName))
            return;

        if (!combinedRecipeTimeByScene.TryGetValue(recipeName, out var sceneTimes))
        {
            sceneTimes = new Dictionary<string, float>();
            combinedRecipeTimeByScene[recipeName] = sceneTimes;
        }

        if (!sceneTimes.ContainsKey(sceneName))
            sceneTimes[sceneName] = 0f;

        sceneTimes[sceneName] += Mathf.Max(0f, deltaTime);
    }

    private void EndGame(string reason = "Time's up!")
    {
        isGameActive = false;
        Debug.Log($"Reason: {reason} | Final Score: {score}");
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopLast20Sec();
            AudioManager.Instance.PlayStageFail();
        }

        if (currentRecipe != null)
        {
            float currentElapsedSceneTime = gameDuration - timeRemaining;
            float recipeTimeTaken = Mathf.Max(0f, currentElapsedSceneTime - recipeStartElapsedSceneTime);
            string sceneName = string.IsNullOrEmpty(recipeStartSceneName)
                ? SceneManager.GetActiveScene().name
                : recipeStartSceneName;

            AddRecipeSceneTime(currentRecipe.name, sceneName, recipeTimeTaken);
        }

        // for (int i = SceneManager.GetActiveScene().buildIndex + 1; i < SceneManager.sceneCountInBuildSettings - 1; i++)
        // {
        //     string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
        //     string temp = System.IO.Path.GetFileNameWithoutExtension(scenePath);
        //     AddRecipeSceneTime(temp, temp, gameDuration);
        // }

        if (IncompletePanel != null)
        {
            IncompletePanel.SetActive(true);
        }

        StartCoroutine(LoadNextEndLevelAfterDelay());
    }

    private System.Collections.IEnumerator LoadNextEndLevelAfterDelay()
    {
        yield return new WaitForSeconds(nextLevelDelay);
        LoadEndLevel();
    }
    private void LoadEndLevel()
    {
        // Time ran out — always a loss
        //SceneManager.LoadScene("LoseScreen");
        sceneTransition.TransitionToScene("LoseScreen");
    }
    public bool IsGameActive => isGameActive;

}
