# HeiloTGIF - Quick Reference & Code Examples

## Quick Start Checklist

### In 5 Minutes:
1. ✓ Scripts created in `Assets/_Project/Scripts/`
2. ✓ Create `GameManager` GameObject → Attach `GameManager.cs`
3. ✓ Create `ConveyorBelt` GameObject → Attach `ConveyorBelt.cs`
4. ✓ Create `Player` GameObject → Attach `PlayerController.cs`
5. ✓ Create Canvas → Attach `RecipeUI.cs`
6. ✓ Create `NPC` GameObject → Attach `NPCManager.cs`
7. ✓ Create `RecipeDatabase` GameObject → Attach `RecipeDatabase.cs`

### Wire Up References (5 Minutes):
1. GameManager → Assign UI text fields
2. NPCManager → Assign Canvas, Image, Text
3. RecipeUI → Assign container, prefab

### Test Game (5 Minutes):
1. Press Play
2. Move with Arrow Keys
3. Press Space to grab
4. Press H for tips

---

## Common Code Examples

### Add a New Recipe Programmatically

```csharp
// In RecipeDatabase.cs or GameManager.cs
Ingredient cheese = new Ingredient("Cheese", cheeseSprite, 
    "Rich in calcium");
Ingredient pasta = new Ingredient("Pasta", pastaSprite, 
    "Good source of carbs");

Recipe pastaRecipe = new Recipe
{
    name = "Cheese Pasta",
    requiredIngredients = new[] { cheese, pasta },
    points = 150,
    recipeBenefit = "A delicious comfort food"
};

RecipeDatabase.Instance.AddRecipe(pastaRecipe);
```

### Change Game Difficulty at Runtime

```csharp
// Adjust ConveyorBelt difficulty
public class DifficultyManager : MonoBehaviour
{
    public void SetDifficulty(string difficulty)
    {
        ConveyorBelt belt = FindObjectOfType<ConveyorBelt>();
        GameManager gm = GameManager.Instance;
        
        switch(difficulty)
        {
            case "easy":
                belt.GetComponent<ConveyorBelt>().spawnRate = 0.5f;
                gm.gameDuration = 120f;
                break;
            case "hard":
                belt.GetComponent<ConveyorBelt>().spawnRate = 2f;
                gm.gameDuration = 30f;
                break;
        }
    }
}
```

### Detect Recipe Completion

```csharp
// This is already in GameManager, but here's how it works:
public bool IsRecipeComplete(Recipe recipe)
{
    List<Ingredient> collected = GameManager.Instance.GetCollectedIngredients();
    
    foreach (Ingredient required in recipe.requiredIngredients)
    {
        if (!collected.Contains(required))
            return false;
    }
    return true;
}
```

### Show Custom NPC Message

```csharp
// Call from anywhere
NPCManager npc = FindObjectOfType<NPCManager>();
npc.DisplayDialogue("Custom message here!", happySprite);

// In NPCManager.cs, make this public if not already:
public void DisplayDialogue(string message, Sprite sprite = null)
{
    // Implementation
}
```

### Add Score Multiplier

```csharp
// Modify in GameManager.cs
private float scoreMultiplier = 1f;

private void CompleteRecipe(Recipe recipe, int index)
{
    score += (int)(recipe.points * scoreMultiplier);
    // Rest of logic
}

public void SetScoreMultiplier(float multiplier)
{
    scoreMultiplier = multiplier;
}
```

### Create Combo System

```csharp
public class ComboSystem : MonoBehaviour
{
    private int comboCount = 0;
    private float comboTimer = 0f;
    private const float COMBO_TIMEOUT = 5f;

    private void Update()
    {
        comboTimer -= Time.deltaTime;
        if (comboTimer <= 0)
            comboCount = 0;
    }

    public void AddCombo()
    {
        comboCount++;
        comboTimer = COMBO_TIMEOUT;
        
        if (comboCount % 3 == 0)
            GameManager.Instance.SetScoreMultiplier(1 + (comboCount * 0.1f));
    }

    public int GetComboCount()
    {
        return comboCount;
    }
}
```

### Add Power-ups

```csharp
public enum PowerUpType { SlowTime, FastGrab, DoublePoints }

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;
    private float activationTime;

    public void Activate()
    {
        switch(type)
        {
            case PowerUpType.SlowTime:
                Time.timeScale = 0.5f;
                activationTime = 5f;
                break;
            case PowerUpType.FastGrab:
                // Increase grab radius temporarily
                break;
            case PowerUpType.DoublePoints:
                GameManager.Instance.SetScoreMultiplier(2f);
                activationTime = 10f;
                break;
        }
        
        StartCoroutine(DeactivateAfter(activationTime));
    }

    private System.Collections.IEnumerator DeactivateAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        Time.timeScale = 1f;
        GameManager.Instance.SetScoreMultiplier(1f);
        Destroy(gameObject);
    }
}
```

### Add Sound Effects

```csharp
// In GameManager.cs
[SerializeField] private AudioSource audioSource;
[SerializeField] private AudioClip grabSound;
[SerializeField] private AudioClip completeSound;
[SerializeField] private AudioClip failSound;

public void PlaySound(AudioClip clip)
{
    audioSource.PlayOneShot(clip);
}

// In CompleteRecipe()
PlaySound(completeSound);

// In ConveyorItem.Collect()
GameManager.Instance.PlaySound(grabSound);
```

### Add Particle Effects

```csharp
// In ConveyorItem.Collect()
public void Collect()
{
    if (isCollected) return;
    
    isCollected = true;
    
    // Spawn particle effect
    GameObject particles = Instantiate(particleEffectPrefab, 
        transform.position, Quaternion.identity);
    Destroy(particles, 1f);
    
    // Rest of collection logic
}
```

### Track Player Statistics

```csharp
public class GameStats : MonoBehaviour
{
    public static GameStats Instance { get; private set; }
    
    public int totalRecipesCompleted { get; private set; }
    public int totalScore { get; private set; }
    public float totalPlayTime { get; private set; }
    public int bestScore { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void RecordRecipeCompletion(int points)
    {
        totalRecipesCompleted++;
        totalScore += points;
        if (points > bestScore)
            bestScore = points;
    }

    public void SaveStats()
    {
        PlayerPrefs.SetInt("BestScore", bestScore);
        PlayerPrefs.SetInt("TotalRecipes", totalRecipesCompleted);
        PlayerPrefs.Save();
    }

    public void LoadStats()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        totalRecipesCompleted = PlayerPrefs.GetInt("TotalRecipes", 0);
    }
}
```

### Create Level System

```csharp
public enum GameLevel { Tutorial, Easy, Normal, Hard, Nightmare }

public class LevelManager : MonoBehaviour
{
    private GameLevel currentLevel = GameLevel.Normal;
    
    public void LoadLevel(GameLevel level)
    {
        currentLevel = level;
        
        switch(level)
        {
            case GameLevel.Tutorial:
                ConfigureTutorial();
                break;
            case GameLevel.Easy:
                ConfigureEasy();
                break;
            case GameLevel.Normal:
                ConfigureNormal();
                break;
            case GameLevel.Hard:
                ConfigureHard();
                break;
            case GameLevel.Nightmare:
                ConfigureNightmare();
                break;
        }
    }
    
    private void ConfigureTutorial()
    {
        GameManager.Instance.gameDuration = 120f;
        ConveyorBelt belt = FindObjectOfType<ConveyorBelt>();
        // belt.spawnRate = 0.3f;  // Very slow
    }
    
    private void ConfigureNormal()
    {
        GameManager.Instance.gameDuration = 60f;
        // belt.spawnRate = 1f;
    }
    
    private void ConfigureHard()
    {
        GameManager.Instance.gameDuration = 45f;
        // belt.spawnRate = 1.5f;
    }
    
    // etc...
}
```

### Add Leaderboard/Scoring

```csharp
[System.Serializable]
public class ScoreEntry
{
    public string playerName;
    public int score;
    public System.DateTime timestamp;
}

public class Leaderboard : MonoBehaviour
{
    private List<ScoreEntry> scores = new List<ScoreEntry>();
    private const int MAX_ENTRIES = 10;

    public void AddScore(string playerName, int score)
    {
        ScoreEntry entry = new ScoreEntry
        {
            playerName = playerName,
            score = score,
            timestamp = System.DateTime.Now
        };
        
        scores.Add(entry);
        scores.Sort((a, b) => b.score.CompareTo(a.score));
        
        if (scores.Count > MAX_ENTRIES)
            scores.RemoveAt(scores.Count - 1);
    }

    public List<ScoreEntry> GetTopScores()
    {
        return new List<ScoreEntry>(scores);
    }
}
```

### Add Pause System

```csharp
public class PauseManager : MonoBehaviour
{
    private bool isPaused = false;
    [SerializeField] private GameObject pauseMenu;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        pauseMenu.SetActive(isPaused);
    }
}
```

---

## Debugging Tips

### Log Ingredient Collection
```csharp
// In GameManager.AddIngredient()
Debug.Log($"Ingredient added: {ingredient.name}");
Debug.Log($"Total collected: {collectedIngredients.Count}");
```

### Log Recipe Status
```csharp
// In CheckRecipeCompletion()
foreach (Recipe recipe in activeRecipes)
{
    bool canComplete = recipe.CanBeCompleted(collectedIngredients);
    Debug.Log($"{recipe.name}: {(canComplete ? "READY" : "INCOMPLETE")}");
}
```

### Log Game State
```csharp
// Add to GameManager.Update()
if (Input.GetKeyDown(KeyCode.D))
{
    Debug.Log($"=== GAME STATE ===");
    Debug.Log($"Time: {timeRemaining:F2}s");
    Debug.Log($"Score: {score}");
    Debug.Log($"Active Recipes: {activeRecipes.Count}");
    Debug.Log($"Collected Items: {collectedIngredients.Count}");
}
```

### Monitor Frame Rate
```csharp
public class FPSCounter : MonoBehaviour
{
    private void OnGUI()
    {
        float fps = 1f / Time.deltaTime;
        GUI.Label(new Rect(10, 10, 200, 20), $"FPS: {fps:F2}");
    }
}
```

---

## Performance Optimization

### Object Pooling for Conveyor Items

```csharp
public class ConveyorItemPool : MonoBehaviour
{
    [SerializeField] private int poolSize = 50;
    private Queue<ConveyorItem> availableItems = new Queue<ConveyorItem>();

    private void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject item = Instantiate(itemPrefab);
            item.SetActive(false);
            availableItems.Enqueue(item.GetComponent<ConveyorItem>());
        }
    }

    public ConveyorItem GetItem()
    {
        if (availableItems.Count > 0)
        {
            ConveyorItem item = availableItems.Dequeue();
            item.gameObject.SetActive(true);
            return item;
        }
        return Instantiate(itemPrefab).GetComponent<ConveyorItem>();
    }

    public void ReturnItem(ConveyorItem item)
    {
        item.gameObject.SetActive(false);
        availableItems.Enqueue(item);
    }
}
```

---

**Pro Tips:**
- Use Debug.Log liberally while developing
- Test one feature at a time
- Keep scripts under 500 lines for readability
- Comment complex logic
- Use meaningful variable names
- Cache component references in Start()
- Use OnDrawGizmosSelected() for visual debugging

