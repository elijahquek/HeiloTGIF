using UnityEngine;
using System.Collections.Generic;

public class ConveyorBelt : MonoBehaviour
{
    [SerializeField] private float beltSpeed = 5f;
    [SerializeField] private float spawnRate = 1f;
    [SerializeField] private Vector3 spawnPosition;
    [SerializeField] private Vector3 despawnPosition;
    [SerializeField] private float beltLength = 20f;
    
    private List<ConveyorItem> activeItems = new List<ConveyorItem>();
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

        // Move all items
        for (int i = activeItems.Count - 1; i >= 0; i--)
        {
            ConveyorItem item = activeItems[i];
            item.Move(beltSpeed * Time.deltaTime);

            // Remove if past despawn position
            if (item.transform.position.x > despawnPosition.x)
            {
                Destroy(item.gameObject);
                activeItems.RemoveAt(i);
            }
        }
    }

    private void SpawnItem()
    {
        if (availableIngredients.Length == 0) return;

        // Create a simple visual representation for the ingredient
        GameObject itemGO = new GameObject("IngredientItem");
        itemGO.transform.position = spawnPosition;
        itemGO.transform.parent = transform;

        // Add sprite renderer
        SpriteRenderer spriteRenderer = itemGO.AddComponent<SpriteRenderer>();
        spriteRenderer.color = new Color(Random.value, Random.value, Random.value, 1f);

        // Add collider for interaction
        CircleCollider2D collider = itemGO.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        collider.isTrigger = true;

        // Add the ConveyorItem script
        ConveyorItem conveyorItem = itemGO.AddComponent<ConveyorItem>();
        Ingredient ingredient = availableIngredients[Random.Range(0, availableIngredients.Length)];
        conveyorItem.Initialize(ingredient);

        activeItems.Add(conveyorItem);
    }

    public void RemoveItem(ConveyorItem item)
    {
        activeItems.Remove(item);
    }
}

public class ConveyorItem : MonoBehaviour
{
    private Ingredient ingredient;
    private bool isCollected = false;
    private bool isDragging = false;
    private Vector3 originalPosition;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    public void Initialize(Ingredient ingredient)
    {
        this.ingredient = ingredient;
        
        // Set sprite text as placeholder
        GetComponent<SpriteRenderer>().sprite = ingredient.icon;
    }

    public void Move(float distance)
    {
        if (!isCollected && !isDragging)
        {
            transform.Translate(Vector3.right * distance);
        }
    }

    public Ingredient GetIngredient()
    {
        return ingredient;
    }

    public void StartDrag()
    {
        isDragging = true;
        originalPosition = transform.position;
        if (rb != null)
        {
            rb.isKinematic = true;
        }
        
        // Visual feedback - highlight the item
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(1f, 1f, 0.5f, 1f); // Slight yellow tint while dragging
        }
    }

    public void EndDrag()
    {
        isDragging = false;
        if (rb != null)
        {
            rb.isKinematic = false;
        }
        
        // Remove visual feedback
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.white;
        }
    }

    public void SetPosition(Vector3 newPosition)
    {
        if (isDragging)
        {
            transform.position = newPosition;
        }
    }

    public void Collect()
    {
        if (isCollected) return;

        isCollected = true;
        GameManager.Instance.AddIngredient(ingredient);
        
        // Add a simple pickup animation
        StartCoroutine(PickupAnimation());
    }

    private System.Collections.IEnumerator PickupAnimation()
    {
        float duration = 0.3f;
        float elapsed = 0f;
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + Vector3.up * 2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;
            transform.position = Vector3.Lerp(startPos, endPos, progress);
            GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1 - progress);
            yield return null;
        }

        Destroy(gameObject);
    }
}
