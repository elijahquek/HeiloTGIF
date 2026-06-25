using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class ConveyorBelt : MonoBehaviour
{
    [SerializeField] private float beltSpeed = 5f;
    [SerializeField] private float spawnRate = 1f;
    [SerializeField] private Vector3 spawnPosition;
    [SerializeField] private Vector3 despawnPosition;
    // Optional UI container to spawn UI items (so items appear above UI panels)
    [Header("UI Mode (optional)")]
    [SerializeField] private RectTransform uiBeltContainer;
    [SerializeField] private float uiMoveSpeed = 400f; // pixels per second
    private List<ConveyorItemUI> activeUIItems = new List<ConveyorItemUI>();
    private float spawnTimer = 0f;
    private Ingredient[] availableIngredients;

    private void Start()
    {
        // Get available ingredients from recipe database
        RecipeDatabase database = RecipeDatabase.Instance;
        if (database != null)
        {
            List<Ingredient> allIngredients = new List<Ingredient>();
            foreach (var recipe in database.GetAllRecipes())
            {
                foreach (var ingredient in recipe.requiredIngredients)
                {
                    if (!allIngredients.Contains(ingredient))
                        allIngredients.Add(ingredient);
                }
            }
            availableIngredients = allIngredients.ToArray();
        }
    }

    private void Update()
    {
        if (!GameManager.Instance.IsGameActive) return;

        // Spawn new items
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= 1f / spawnRate)
        {
            SpawnItem();
            spawnTimer = 0f;
        }

        // Move UI items if any
        if (uiBeltContainer != null)
        {
            for (int i = activeUIItems.Count - 1; i >= 0; i--)
            {
                ConveyorItemUI uiItem = activeUIItems[i];
                if (uiItem == null)
                {
                    activeUIItems.RemoveAt(i);
                    continue;
                }

                uiItem.Move(uiMoveSpeed * Time.deltaTime);

                float halfWidth = uiBeltContainer.rect.width * 0.5f;
                if (uiItem.Rect.anchoredPosition.x > halfWidth + 100f)
                {
                    Destroy(uiItem.gameObject);
                    activeUIItems.RemoveAt(i);
                }
            }
        }
    }

    private void SpawnItem()
    {
        if (availableIngredients == null || availableIngredients.Length == 0) return;

        Ingredient ingredient = availableIngredients[Random.Range(0, availableIngredients.Length)];

        // If a UI container is set, spawn a UI element instead so it appears above UI panels
        if (uiBeltContainer != null)
        {
            GameObject uiGO = new GameObject("UIIngredientItem", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            uiGO.transform.SetParent(uiBeltContainer, false);

            RectTransform rt = uiGO.GetComponent<RectTransform>();
            // Start slightly off the left edge
            float startX = -uiBeltContainer.rect.width * 0.5f - 50f;
            rt.anchoredPosition = new Vector2(startX, 0f);

            UnityEngine.UI.Image img = uiGO.GetComponent<UnityEngine.UI.Image>();
            img.sprite = ingredient.icon;

            Rect spriteRect = ingredient.icon.rect;
            rt.sizeDelta = new Vector2(spriteRect.width / 10f,  spriteRect.height / 10f);

            ConveyorItemUI uiItem = uiGO.AddComponent<ConveyorItemUI>();
            uiItem.Initialize(ingredient, rt);
            activeUIItems.Add(uiItem);
            return;
        }
    }
}

