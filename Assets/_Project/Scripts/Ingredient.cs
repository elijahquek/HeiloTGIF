using UnityEngine;

public enum IngredientTypes
{
    //Main ingredients
    GreenZucchini,
    ShioKombu,
    ShreddedNori,
    MincedChicken,
    Garlic,
    Mozarella,
    Parmesan,
    FreshThyme,
    NaturelPureOliveOil,
    NaturelOrganicSpaghetti,
    NaturelOrganicPastaSauceWithKale,
    NaturelOrganicMixedRice,
    //Extra filler ingredients
    SlicedCheese,
    Tomato,
    NaturelRiceBranOil,
    GroundedBeef,
    Egg,
    Carrot
}
[System.Serializable]
public class Ingredient
{
    public IngredientTypes name;
    public string displayName;

    public Sprite icon;
    public string benefit; // Health benefit or trivia

    public Ingredient(IngredientTypes name, string displayName, Sprite icon = null, string benefit = "")
    {
        this.name = name;
        this.displayName = displayName;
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
