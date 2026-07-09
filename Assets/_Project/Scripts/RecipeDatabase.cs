using UnityEngine;
using System.Collections.Generic;

public class RecipeDatabase : MonoBehaviour
{
    public static RecipeDatabase Instance { get; private set; }

    [SerializeField] private List<Recipe> recipes = new List<Recipe>();
    [SerializeField] private List<Ingredient> extraIngredients = new List<Ingredient>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;

        // Initialize sample recipes if not already set in inspector
        // if (recipes.Count == 0)
        //     InitializeSampleRecipes();
    }

    // private void InitializeSampleRecipes()
    // {
    //     // Create sample ingredients
    //     Ingredient tomato = new Ingredient("Tomato", null, "Rich in vitamin C and lycopene");
    //     Ingredient seaweed = new Ingredient("Seaweed", null, "High in iodine and minerals");
    //     Ingredient rice = new Ingredient("Rice", null, "Good source of carbohydrates");
    //     Ingredient onion = new Ingredient("Onion", null, "Contains beneficial sulfur compounds");
        
    //     Ingredient chicken = new Ingredient("Chicken", null, "Excellent source of lean protein");
    //     Ingredient pasta = new Ingredient("Pasta", null, "Provides energy through carbs");
    //     Ingredient cheese = new Ingredient("Cheese", null, "Rich in calcium for bone health");
    //     Ingredient garlic = new Ingredient("Garlic", null, "Natural immune booster");
        
    //     // Create recipes
    //     Recipe onigiri = new Recipe
    //     {
    //         name = "Tomato Seaweed Onigiri",
    //         requiredIngredients = new[] { tomato, seaweed, rice },
    //         points = 150,
    //         recipeBenefit = "A healthy Japanese rice ball packed with nutrients"
    //     };

    //     Recipe lasagna = new Recipe
    //     {
    //         name = "Chicken Lasagna",
    //         requiredIngredients = new[] { chicken, pasta, cheese, garlic },
    //         points = 200,
    //         recipeBenefit = "Protein-rich Italian pasta dish for muscle growth"
    //     };

    //     recipes.Add(onigiri);
    //     recipes.Add(lasagna);

    //     // Optional extra ingredients that are not required by the active recipe
    //     extraIngredients.Add(onion);
    // }

    public List<Ingredient> GetExtraIngredients()
    {
        return new List<Ingredient>(extraIngredients);
    }

    public Recipe GetRandomRecipe()
    {
        if (recipes.Count == 0)
            return null;

        return recipes[Random.Range(0, recipes.Count)];
    }

    public void AddRecipe(Recipe recipe)
    {
        recipes.Add(recipe);
    }

    public List<Recipe> GetAllRecipes()
    {
        return new List<Recipe>(recipes);
    }
}
