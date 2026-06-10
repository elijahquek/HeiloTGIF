using UnityEngine;

[System.Serializable]
public class Ingredient
{
    public string name;
    public Sprite icon;
    public string benefit; // Health benefit or trivia

    public Ingredient(string name, Sprite icon = null, string benefit = "")
    {
        this.name = name;
        this.icon = icon;
        this.benefit = benefit;
    }

    public override bool Equals(object obj)
    {
        return obj is Ingredient ingredient && ingredient.name == this.name;
    }

    public override int GetHashCode()
    {
        return name.GetHashCode();
    }
}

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
