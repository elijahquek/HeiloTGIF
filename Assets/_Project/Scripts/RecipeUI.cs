using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class RecipeUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private Transform topShelfContainer;
    [SerializeField] private Transform bottomShelfContainer;
    [SerializeField] private GameObject ingredientSlotPrefab;
    [SerializeField] private int maxTopShelfCount = 4;
    [SerializeField] private float textWidth = 180f;

    private List<RecipeUIItem> ingredientSlots = new List<RecipeUIItem>();

    public void DisplayRecipe(Recipe recipe)
    {
        ClearShelf(topShelfContainer);
        ClearShelf(bottomShelfContainer);
        ingredientSlots.Clear();

        if (recipe == null)
            return;

        if (recipeNameText != null)
            recipeNameText.text = recipe.name;

        for (int i = 0; i < recipe.requiredIngredients.Length; i++)
        {
            Transform shelf = i < maxTopShelfCount ? topShelfContainer : bottomShelfContainer;
            SpawnSlot(recipe.requiredIngredients[i], shelf);
        }
    }

    private void ClearShelf(Transform shelf)
    {
        if (shelf == null) return;
        foreach (Transform child in shelf)
            Destroy(child.gameObject);
    }

    private void SpawnSlot(Ingredient ingredient, Transform shelf)
    {
        if (shelf == null) return;

        GameObject slotGO = Instantiate(ingredientSlotPrefab, shelf);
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
