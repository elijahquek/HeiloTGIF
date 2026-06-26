using UnityEngine;

public class TestLeaderboard : MonoBehaviour
{
    void Start()
    {
        var data = GameManager.GetCombinedRecipeTimeByScene();

        foreach (var recipeEntry in data)
        {
            string recipeName = recipeEntry.Key;
            foreach (var sceneEntry in recipeEntry.Value)
            {
                string sceneName = sceneEntry.Key;
                float seconds = sceneEntry.Value;
                Debug.Log($"{recipeName} | {sceneName} | {seconds:F2}s");
            }
        }
    }
}
