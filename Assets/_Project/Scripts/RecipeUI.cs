using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class RecipeUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private Transform ingredientContainer;
    [SerializeField] private GameObject ingredientSlotPrefab;

    private List<RecipeUIItem> ingredientSlots = new List<RecipeUIItem>();

    public void DisplayRecipe(Recipe recipe)
    {
        // Clear existing ingredient slots
        foreach (Transform child in ingredientContainer)
        {
            Destroy(child.gameObject);
        }
        ingredientSlots.Clear();

        if (recipe == null)
            return;

        // Display recipe name
        if (recipeNameText != null)
            recipeNameText.text = recipe.name;

        // Create ingredient slots
        foreach (var ingredient in recipe.requiredIngredients)
        {
            GameObject slotGO = Instantiate(ingredientSlotPrefab, ingredientContainer);
            slotGO.SetActive(true);

            RecipeUIItem slotItem = slotGO.GetComponent<RecipeUIItem>();
            if (slotItem != null)
            {
                slotItem.Initialize(ingredient);
                ingredientSlots.Add(slotItem);
            }
        }
    }

    public void UpdateRecipeProgress()
    {
        List<Ingredient> collected = GameManager.Instance.GetCollectedIngredients();

        foreach (RecipeUIItem slot in ingredientSlots)
        {
            Ingredient ingredient = slot.GetIngredient();
            bool isCollected = collected.Contains(ingredient);
            slot.SetCollected(isCollected);
        }
    }
}
