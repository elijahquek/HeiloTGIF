using UnityEngine;

[System.Serializable]
public class Recipe
{
    public string name;
    public Sprite recipeImage;
    public Ingredient[] requiredIngredients;
    public int points = 100;
    public string recipeBenefit; // Trivia about the recipe

    public bool CanBeCompleted(System.Collections.Generic.List<Ingredient> availableIngredients)
    {
        foreach (var required in requiredIngredients)
        {
            if (!availableIngredients.Contains(required))
                return false;
        }
        return true;
    }
}