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
