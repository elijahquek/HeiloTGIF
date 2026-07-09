using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class ConveyorBelt : MonoBehaviour
{
    //[SerializeField] private float beltSpeed = 5f;
    [SerializeField] private float spawnRate = 1f;
    //[SerializeField] private Vector3 spawnPosition;
    //[SerializeField] private Vector3 despawnPosition;
    // Optional UI container to spawn UI items (so items appear above UI panels)
    [Header("UI Mode (optional)")]
    [SerializeField] private RectTransform uiBeltContainer;
    [SerializeField] private float uiMoveSpeed = 400f; // pixels per second
    [SerializeField][Range(0f, 1f)] private float extraIngredientChance = 0.2f;

    [Header("Belt Loop (optional)")]
    [SerializeField] private RectTransform beltImageA;
    [SerializeField] private RectTransform beltImageB;
    [SerializeField] private float beltScrollSpeed = 200f;
    [SerializeField] private bool initializeBeltOffscreenRight = true;

    private List<ConveyorItemUI> activeUIItems = new List<ConveyorItemUI>();
    private float spawnTimer = 0f;
    private Ingredient[] extraIngredients;
    private int nextIngredientIndex = 0;
    private Recipe currentRecipe;
    private Ingredient[] currentRecipeSpawnOrder;
    private float beltSegmentWidth = 0f;
    private bool isStartSequenceEnded = false;

    private void Start()
    {
        // Get available extra ingredients from recipe database
        RecipeDatabase database = RecipeDatabase.Instance;
        if (database != null)
        {
            extraIngredients = database.GetExtraIngredients().ToArray();
            currentRecipe = GameManager.Instance.CurrentRecipe;
            currentRecipeSpawnOrder = CreateShuffledIngredientOrder(currentRecipe);
        }

        InitializeBeltLoop();
        GameManager.Instance.StartSequenceEndedEvent.AddListener(OnStartSequenceEnded);
    }

    private void OnStartSequenceEnded()
    {
        isStartSequenceEnded = true;
    }

    private void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (!GameManager.Instance.IsCompletionSequenceActive && GameManager.Instance.IsGameActive && isStartSequenceEnded)
            UpdateBeltLoop(Time.deltaTime);

        if (GameManager.Instance.IsCompletionSequenceActive)
        {
            ClearActiveUIItems();
            return;
        }

        if (!GameManager.Instance.IsGameActive)
            return;

        if (!isStartSequenceEnded)
            return;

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
                if (uiItem.Rect.anchoredPosition.x < -halfWidth - 100f)
                {
                    Destroy(uiItem.gameObject);
                    activeUIItems.RemoveAt(i);
                }
            }
        }
    }

    private void SpawnItem()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsCompletionSequenceActive)
            return;

        Recipe activeRecipe = GameManager.Instance.CurrentRecipe;
        if (activeRecipe != currentRecipe)
        {
            currentRecipe = activeRecipe;
            nextIngredientIndex = 0;
        }

        Ingredient ingredient = null;
        if (currentRecipe != null && currentRecipeSpawnOrder != null && currentRecipeSpawnOrder.Length > 0)
        {
            bool spawnExtra = Random.value < extraIngredientChance && extraIngredients != null && extraIngredients.Length > 0;
            if (spawnExtra)
            {
                ingredient = extraIngredients[Random.Range(0, extraIngredients.Length)];
            }

            if (ingredient == null)
            {
                ingredient = currentRecipeSpawnOrder[nextIngredientIndex];
                nextIngredientIndex = (nextIngredientIndex + 1) % currentRecipeSpawnOrder.Length;
            }
        }
        else if (extraIngredients != null && extraIngredients.Length > 0)
        {
            ingredient = extraIngredients[Random.Range(0, extraIngredients.Length)];
        }
        else
        {
            return;
        }

        // If a UI container is set, spawn a UI element instead so it appears above UI panels
        if (uiBeltContainer != null)
        {
            GameObject uiGO = new GameObject("UIIngredientItem", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            uiGO.transform.SetParent(uiBeltContainer, false);

            RectTransform rt = uiGO.GetComponent<RectTransform>();
            // Start slightly off the right edge
            float startX = uiBeltContainer.rect.width * 0.5f + 50f;
            rt.anchoredPosition = new Vector2(startX, 50f);

            UnityEngine.UI.Image img = uiGO.GetComponent<UnityEngine.UI.Image>();
            img.sprite = ingredient.icon;

            Rect spriteRect = ingredient.icon.rect;
            rt.sizeDelta = new Vector2(spriteRect.width / 10f, spriteRect.height / 10f);

            ConveyorItemUI uiItem = uiGO.AddComponent<ConveyorItemUI>();
            uiItem.Initialize(ingredient, rt);
            activeUIItems.Add(uiItem);
            return;
        }
    }

    private void ClearActiveUIItems()
    {
        for (int i = activeUIItems.Count - 1; i >= 0; i--)
        {
            if (activeUIItems[i] != null)
                Destroy(activeUIItems[i].gameObject);
        }

        activeUIItems.Clear();
    }

    private Ingredient[] CreateShuffledIngredientOrder(Recipe recipe)
    {
        if (recipe == null || recipe.requiredIngredients == null || recipe.requiredIngredients.Length == 0)
            return null;

        Ingredient[] shuffledIngredients = (Ingredient[])recipe.requiredIngredients.Clone();
        for (int i = shuffledIngredients.Length - 1; i > 0; i--)
        {
            int swapIndex = Random.Range(0, i + 1);
            Ingredient temp = shuffledIngredients[i];
            shuffledIngredients[i] = shuffledIngredients[swapIndex];
            shuffledIngredients[swapIndex] = temp;
        }

        return shuffledIngredients;
    }

    private void InitializeBeltLoop()
    {
        if (beltImageA == null || beltImageB == null)
            return;

        beltSegmentWidth = GetBeltSegmentWidth();
        if (beltSegmentWidth <= 0f)
            return;

        Vector2 aPos = beltImageA.anchoredPosition;
        Vector2 bPos = beltImageB.anchoredPosition;

        // Keep belt A where it is in the scene. Only align belt B so the loop is seamless.
        if (initializeBeltOffscreenRight)
            beltImageB.anchoredPosition = new Vector2(aPos.x + beltSegmentWidth - 2f, aPos.y);
        else
            beltImageB.anchoredPosition = new Vector2(aPos.x - beltSegmentWidth + 2f, bPos.y);
    }

    private float GetBeltSegmentWidth()
    {
        if (beltImageA == null)
            return 0f;

        // anchoredPosition is in parent-local UI units, so use local scale (not lossy/world scale).
        return beltImageA.rect.width * Mathf.Abs(beltImageA.localScale.x);
    }

    private void UpdateBeltLoop(float deltaTime)
    {
        if (beltImageA == null || beltImageB == null)
            return;

        if (beltSegmentWidth <= 0f)
            beltSegmentWidth = GetBeltSegmentWidth();

        if (beltSegmentWidth <= 0f)
            return;

        float moveAmount = beltScrollSpeed * deltaTime;
        beltImageA.anchoredPosition += Vector2.left * moveAmount;
        beltImageB.anchoredPosition += Vector2.left * moveAmount;

        RectTransform parentRect = beltImageA.parent as RectTransform;
        float halfParentWidth = parentRect != null ? parentRect.rect.width * 0.5f : 0f;
        float offLeftBoundary = -halfParentWidth - beltSegmentWidth * 0.5f;

        // Use while loops so the belt still catches up if a frame moves more than one segment width.
        while (beltImageA.anchoredPosition.x <= offLeftBoundary)
        {
            Vector2 aPos = beltImageA.anchoredPosition;
            beltImageA.anchoredPosition = new Vector2(beltImageB.anchoredPosition.x + beltSegmentWidth - 2f, aPos.y);
        }

        while (beltImageB.anchoredPosition.x <= offLeftBoundary)
        {
            Vector2 bPos = beltImageB.anchoredPosition;
            beltImageB.anchoredPosition = new Vector2(beltImageA.anchoredPosition.x + beltSegmentWidth - 2f, bPos.y);
        }
    }
}

