using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private float gameDuration = 60f;
    [SerializeField] private int maxRecipes = 3;
    private float timeRemaining;
    private int score = 0;
    private bool isGameActive = true;

    private List<Recipe> activeRecipes = new List<Recipe>();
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
        GenerateActiveRecipes();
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

    private void GenerateActiveRecipes()
    {
        activeRecipes.Clear();
        RecipeDatabase database = RecipeDatabase.Instance;
        
        for (int i = 0; i < maxRecipes; i++)
        {
            Recipe recipe = database.GetRandomRecipe();
            activeRecipes.Add(recipe);
            Debug.Log($"Generated Recipe: {recipe.name}");
        }

        if (recipeUIManager != null)
            recipeUIManager.DisplayRecipes(activeRecipes);
    }

    public void AddIngredient(Ingredient ingredient)
    {
        if (!isGameActive) return;

        collectedIngredients.Add(ingredient);
        Debug.Log($"Collected: {ingredient.name}");

        // Check if any recipe can be completed
        CheckRecipeCompletion();
    }

    private void CheckRecipeCompletion()
    {
        for (int i = activeRecipes.Count - 1; i >= 0; i--)
        {
            if (activeRecipes[i].CanBeCompleted(collectedIngredients))
            {
                CompleteRecipe(activeRecipes[i], i);
            }
        }
    }

    private void CompleteRecipe(Recipe recipe, int index)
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

        // Remove from active recipes
        activeRecipes.RemoveAt(index);

        // Generate new recipe
        RecipeDatabase database = RecipeDatabase.Instance;
        Recipe newRecipe = database.GetRandomRecipe();
        activeRecipes.Add(newRecipe);

        if (recipeUIManager != null)
            recipeUIManager.DisplayRecipes(activeRecipes);

        UpdateUIDisplay();
    }

    private void UpdateUIDisplay()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = $"{minutes}:{seconds:D2}";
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

    public List<Recipe> GetActiveRecipes() => new List<Recipe>(activeRecipes);

    public List<Ingredient> GetCollectedIngredients() => new List<Ingredient>(collectedIngredients);

    private void EndGame()
    {
        isGameActive = false;
        Debug.Log($"Game Over! Final Score: {score}");
        if (npcManager != null)
            npcManager.ShowGameOver();
    }

    public bool IsGameActive => isGameActive;
}
