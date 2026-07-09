using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;

public class RecipeUIItem : MonoBehaviour
{
    private Ingredient ingredient;
    [SerializeField] private Image ingredientIcon;
    [SerializeField] private TextMeshProUGUI ingredientNameText;

    public void Initialize(Ingredient ingredient)
    {
        this.ingredient = ingredient;

        if (ingredientIcon != null)
        {
            ingredientIcon.sprite = ingredient.icon;
            ingredientIcon.preserveAspect = true;
            SetAlpha(0.5f);
        }

        if (ingredientNameText != null)
            ingredientNameText.text = !string.IsNullOrEmpty(ingredient.displayName)
                ? ingredient.displayName
                : Regex.Replace(ingredient.name.ToString(), "(?<=[a-z])([A-Z])", " $1");
    }

    public void SetCollected(bool isCollected)
    {
        if (ingredientIcon != null)
            SetAlpha(isCollected ? 1f : 0.5f);
    }

    public Ingredient GetIngredient()
    {
        return ingredient;
    }

    public void SetAlpha(float alphaValue)
    {
        Color tempColor = ingredientIcon.color;
        tempColor.a = alphaValue;
        ingredientIcon.color = tempColor;
    }
}