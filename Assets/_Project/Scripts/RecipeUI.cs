using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class RecipeUI : MonoBehaviour
{
    [SerializeField] private Transform recipesContainer;
    [SerializeField] private GameObject recipeItemPrefab;
    [SerializeField] private Color completedColor = Color.green;
    [SerializeField] private Color incompleteColor = Color.white;

    private List<RecipeUIItem> recipeItems = new List<RecipeUIItem>();

    public void DisplayRecipes(List<Recipe> recipes)
    {
        // Clear existing recipe UI items
        foreach (Transform child in recipesContainer)
        {
            Destroy(child.gameObject);
        }
        recipeItems.Clear();

        // Create UI items for each recipe
        foreach (Recipe recipe in recipes)
        {
            GameObject itemGO = Instantiate(recipeItemPrefab, recipesContainer);
            itemGO.active = true;
            RecipeUIItem recipeItem = itemGO.GetComponent<RecipeUIItem>();
            
            if (recipeItem != null)
            {
                recipeItem.Initialize(recipe);
                recipeItems.Add(recipeItem);
            }
        }
    }

    public void UpdateRecipeProgress()
    {
        List<Ingredient> collected = GameManager.Instance.GetCollectedIngredients();

        foreach (RecipeUIItem item in recipeItems)
        {
            item.UpdateProgress(collected);
        }
    }
}

public class RecipeUIItem : MonoBehaviour
{
    private Recipe recipe;
    [SerializeField] private Text recipeNameText;
    [SerializeField] private Image recipeImage;
    [SerializeField] private Transform ingredientContainer;
    [SerializeField] private GameObject ingredientSlotPrefab;
    private List<Image> ingredientSlots = new List<Image>();

    public void Initialize(Recipe recipe)
    {
        this.recipe = recipe;

        if (recipeNameText != null)
            recipeNameText.text = recipe.name;

        if (recipeImage != null)
            recipeImage.sprite = recipe.recipeImage;

        // Create ingredient slots
        foreach (Transform child in ingredientContainer)
        {
            Destroy(child.gameObject);
        }
        ingredientSlots.Clear();

        foreach (var ingredient in recipe.requiredIngredients)
        {
            GameObject slotGO = Instantiate(ingredientSlotPrefab, ingredientContainer);
            Image slotImage = slotGO.GetComponent<Image>();
            if (slotImage != null)
            {
                slotImage.sprite = ingredient.icon;
                slotImage.color = Color.gray;
                ingredientSlots.Add(slotImage);
            }
        }
    }

    public void UpdateProgress(System.Collections.Generic.List<Ingredient> collected)
    {
        for (int i = 0; i < recipe.requiredIngredients.Length; i++)
        {
            Ingredient required = recipe.requiredIngredients[i];
            
            if (collected.Contains(required) && i < ingredientSlots.Count)
            {
                ingredientSlots[i].color = Color.white;
            }
        }
    }
}
