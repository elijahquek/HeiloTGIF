using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class RecipeUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private Transform ingredientContainer;
    [SerializeField] private GameObject ingredientSlotPrefab;
    [SerializeField] private int columnCount = 3;
    [SerializeField] private Vector2 cellSize = new Vector2(130f, 130f);
    [SerializeField] private Vector2 spacing = new Vector2(10f, 50f);
    [SerializeField] private float textWidth = 180f; // add this

    private List<RecipeUIItem> ingredientSlots = new List<RecipeUIItem>();
    private GridLayoutGroup gridLayout;

    private void OnEnable()
    {
        if (gridLayout == null && ingredientContainer != null)
            gridLayout = ingredientContainer.GetComponent<GridLayoutGroup>();
    }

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

        // Apply column constraint
        if (gridLayout == null)
            gridLayout = ingredientContainer.GetComponent<GridLayoutGroup>();
        if (gridLayout != null)
        {
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = columnCount;
            gridLayout.cellSize = cellSize;

            gridLayout.spacing = spacing;
        }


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
                var tmp = slotGO.GetComponentInChildren<TextMeshProUGUI>();
                if (tmp != null)
                {
                    RectTransform tmpRect = tmp.GetComponent<RectTransform>();
                    tmpRect.sizeDelta = new Vector2(textWidth, tmpRect.sizeDelta.y);
                    tmpRect.anchoredPosition = new Vector2(-textWidth / 2f, tmpRect.anchoredPosition.y);
                }
            }
        }

        // After all slots are created, measure and apply the largest size to GridLayoutGroup
        AdjustGridLayoutTolargestSlot();
    }

    private void AdjustGridLayoutTolargestSlot()
    {
        if (gridLayout == null)
            gridLayout = ingredientContainer.GetComponent<GridLayoutGroup>();

        if (gridLayout == null || ingredientSlots.Count == 0)
            return;

        float maxWidth = 0f;
        float maxHeight = 0f;

        // Measure each slot's current size after instantiation
        foreach (RecipeUIItem slot in ingredientSlots)
        {
            RectTransform slotRect = slot.GetComponent<RectTransform>();
            if (slotRect != null)
            {
                // Use the rendered rect size
                float width = slotRect.rect.width > 0 ? slotRect.rect.width : 100f;
                float height = slotRect.rect.height > 0 ? slotRect.rect.height : 140f;

                maxWidth = Mathf.Max(maxWidth, width);
                maxHeight = Mathf.Max(maxHeight, height);
            }
        }

        // Apply the largest size to the grid layout
        //gridLayout.cellSize = new Vector2(maxWidth > 0 ? maxWidth : 100f, maxHeight > 0 ? maxHeight : 140f);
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
