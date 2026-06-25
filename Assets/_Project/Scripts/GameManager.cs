using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private float gameDuration = 60f;
    private float timeRemaining;
    private int score = 0;
    private bool isGameActive = true;

    private List<Recipe> recipeQueue = new List<Recipe>();
    private Recipe currentRecipe;
    private List<Ingredient> collectedIngredients = new List<Ingredient>();
    
    // UI References
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Slider timeSlider;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private RecipeUI recipeUIManager;
    [SerializeField] private NPCManager npcManager;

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
        LoadRecipeQueue();
        ShowCurrentRecipe();
        UpdateUIDisplay();
    }

    private void Update()
    {
        if (!isGameActive) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0)
        {
            EndGame();
            return;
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
            currentRecipe = recipeQueue[0];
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

        if(!collectedIngredients.Contains(ingredient))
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
        if (!isGameActive || ingredient == null || currentRecipe == null)
            return false;

        bool isRequired = System.Array.Exists(currentRecipe.requiredIngredients, required => required.Equals(ingredient));
        if (!isRequired)
        {
            Debug.Log($"Ingredient {ingredient.name} is not required for the active recipe.");
            npcManager.ShowTip();
            return false;
        }

        if (collectedIngredients.Contains(ingredient))
        {
            Debug.Log($"Ingredient {ingredient.name} has already been collected.");
            npcManager.ShowTip();
            return false;
        }

        AddIngredient(ingredient);
        npcManager.ShowIngredientTrivia();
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
        // Remove ingredients used for this recipe
        foreach (var ingredient in recipe.requiredIngredients)
        {
            collectedIngredients.Remove(ingredient);
        }

        // Add score
        score += recipe.points;
        Debug.Log($"Recipe Completed: {recipe.name} | Score: {score}");

        // Show NPC reaction
        if (npcManager != null)
            npcManager.ShowRecipeCompletion(recipe);

        // Remove recipe from queue and show next recipe
        recipeQueue.RemoveAt(0);
        ShowCurrentRecipe();
        UpdateUIDisplay();
    }

    private void UpdateUIDisplay()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = $"{minutes}:{seconds:D2}";
            if(timeRemaining <= 10f)
                timerText.color = Color.red;
        }

        if (scoreText != null)
            scoreText.text = $"Score: {score}";

        if (timeSlider != null)
            timeSlider.value = timeRemaining / gameDuration;
    }

    public void PlayerStuck()
    {
        if (npcManager != null)
            npcManager.ShowTip();
    }

    public Recipe CurrentRecipe => currentRecipe;

    public List<Recipe> GetActiveRecipes() => new List<Recipe>(recipeQueue);

    public List<Ingredient> GetCollectedIngredients() => new List<Ingredient>(collectedIngredients);

    private void EndGame(string reason = "Time's up!")
    {
        isGameActive = false;
        Debug.Log($"Reason: {reason} | Final Score: {score}");
        if (npcManager != null)
            npcManager.ShowGameOver(reason);
    }

    public bool IsGameActive => isGameActive;
}
