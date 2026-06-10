# HeiloTGIF - Asset Setup & Customization Guide

## Required Assets

### Sprites Needed

1. **Player Character**
   - Recommended size: 64x64 or 128x128 pixels
   - Should have grab/idle animations
   - Format: PNG with transparency

2. **NPC Character**
   - Multiple expressions recommended:
     - Default/Neutral
     - Happy/Celebrating
     - Thinking/Pondering
     - Waving
   - Recommended size: 200x200 pixels
   - Format: PNG with transparency

3. **Ingredient Icons**
   - Small icons for UI display: 64x64 pixels
   - Food item sprites for conveyor belt: 96x96 pixels
   - One for each ingredient type
   - Examples:
     - Tomato
     - Seaweed
     - Rice
     - Chicken
     - Pasta
     - Cheese
     - Garlic
     - Onion

4. **Recipe Preview Images**
   - Display in recipe UI: 128x128 pixels
   - Shows completed dish
   - One for each recipe

5. **UI Elements**
   - Timer display background
   - Score display background
   - Recipe slot background
   - Ingredient slot empty/full indicators

## Prefab Setup Examples

### Recipe Item UI Prefab

```
RecipeItemPrefab
├─ Image (Background) [640x200]
│  ├─ LayoutElement
│  └─ Image component
├─ Panel (Recipe Info)
│  ├─ Text - Recipe Name
│  ├─ Image - Recipe Image
│  └─ Panel (Ingredients)
│     ├─ Image - Ingredient Slot 1
│     ├─ Image - Ingredient Slot 2
│     └─ Image - Ingredient Slot 3
```

Script attached: `RecipeUIItem.cs`

### Ingredient Item Prefab (Conveyor)

```
IngredientItemPrefab
├─ SpriteRenderer (ingredient sprite)
├─ CircleCollider2D (trigger)
└─ (ConveyorItem script added at runtime)
```

## Adding New Ingredients

### Step 1: Create Sprite
- Create PNG file of ingredient
- Import into Assets/Sprites/Ingredients/
- Set Texture Type to "Sprite (2D and UI)"
- Apply

### Step 2: Update RecipeDatabase.cs

```csharp
private void InitializeSampleRecipes()
{
    // Add new ingredient
    Ingredient cucumber = new Ingredient(
        "Cucumber", 
        Resources.Load<Sprite>("Sprites/Ingredients/Cucumber"),
        "Low in calories, high in hydration"
    );
    
    // Add to recipes
    Recipe saladRecipe = new Recipe
    {
        name = "Fresh Salad",
        requiredIngredients = new[] { tomato, cucumber, onion },
        points = 100,
        recipeBenefit = "A refreshing and healthy meal"
    };
    
    recipes.Add(saladRecipe);
}
```

### Step 3: Verify in ConveyorBelt
- ConveyorBelt automatically pulls from all recipe ingredients
- New ingredient will appear on belt automatically

## Adding New Recipes

### Method 1: In Inspector (Easy)
1. Select RecipeDatabase in scene
2. Add element to recipes array
3. Create new Recipe and fill in:
   - Name
   - Required ingredients (select from existing)
   - Points value
   - Recipe benefit description

### Method 2: In Code (Recommended)

```csharp
public void AddCustomRecipe(string name, Ingredient[] ingredients, 
    int points, string benefit)
{
    Recipe newRecipe = new Recipe
    {
        name = name,
        requiredIngredients = ingredients,
        points = points,
        recipeBenefit = benefit
    };
    recipes.Add(newRecipe);
}
```

## Animation Setup

### Player Character Animation States
- Idle (default)
- Walk Left / Walk Right
- Grab (optional)

### NPC Animation States
- Idle (default)
- Think
- Celebrate
- Wave

### Setup in Unity:
1. Create Animator Controller
2. Add animation clips
3. Set up state transitions:
   - Default state: Idle
   - Think trigger → Think animation → back to Idle
   - Celebrate trigger → Celebrate animation → back to Idle
   - Wave trigger → Wave animation → back to Idle

Example code that uses animations:
```csharp
if (animator != null)
    animator.SetTrigger("Celebrate");
```

## Sound Setup (Optional)

### Add AudioSources to GameManager

```csharp
[SerializeField] private AudioClip grabSound;
[SerializeField] private AudioClip recipeCompleteSound;
[SerializeField] private AudioClip gameOverSound;

private AudioSource audioSource;

void Start()
{
    audioSource = GetComponent<AudioSource>();
}

void PlaySound(AudioClip clip)
{
    audioSource.PlayOneShot(clip);
}
```

### Call in appropriate locations:
```csharp
// In ConveyorItem.Collect()
PlaySound(grabSound);

// In GameManager.CompleteRecipe()
PlaySound(recipeCompleteSound);

// In GameManager.EndGame()
PlaySound(gameOverSound);
```

## UI Canvas Setup

### Recommended Hierarchy

```
Canvas
├─ Panel - GameUI
│  ├─ Text - Timer (top left)
│  ├─ Text - Score (top right)
│  ├─ Panel - RecipesContainer
│  │  └─ [Recipe items appear here]
│  └─ Panel - DialogueCanvas
│     ├─ Image - NPCImage (left side)
│     └─ Panel - DialogueBox
│        └─ Text - DialogueText
├─ Image - ConveyorBelt (bottom)
└─ Canvas Scaler (Set to "Scale with Screen Size")
```

### Canvas Settings
- Render Mode: Screen Space - Overlay
- Canvas Scaler: UI Scale Mode = Scale with Screen Size
- Reference Resolution: 1920x1080 (or your target)

## Color Coding System

### Ingredient Collection States
```csharp
// Not collected yet
Color incompleteColor = Color.gray; // RGB(0.5, 0.5, 0.5)

// Collected
Color completeColor = Color.white; // RGB(1, 1, 1)

// Highlighted/Selected
Color highlightColor = Color.yellow; // RGB(1, 1, 0)
```

## Difficulty Tuning

### Easy Mode
```csharp
public void SetDifficultyEasy()
{
    gameDuration = 120f;        // More time
    spawnRate = 0.5f;           // Fewer items
    beltSpeed = 2f;             // Slower items
    grabRadius = 3f;            // Easier grab
}
```

### Normal Mode
```csharp
public void SetDifficultyNormal()
{
    gameDuration = 60f;         // Standard time
    spawnRate = 1f;             // Standard spawn
    beltSpeed = 5f;             // Standard speed
    grabRadius = 2f;            // Standard grab
}
```

### Hard Mode
```csharp
public void SetDifficultyHard()
{
    gameDuration = 45f;         // Less time
    spawnRate = 1.5f;           // More items
    beltSpeed = 8f;             // Faster items
    grabRadius = 1.5f;          // Harder grab
}
```

## Quick Customization Checklist

- [ ] **Create Player Sprite** (128x128 or 64x64)
- [ ] **Create NPC Sprite** (200x200) with variants
- [ ] **Create Ingredient Sprites** (96x96 each)
- [ ] **Create Recipe Preview Images** (128x128 each)
- [ ] **Set up Animator** with NPC animations
- [ ] **Configure RecipeDatabase** with real recipes
- [ ] **Adjust Game Duration** for your desired game length
- [ ] **Tune ConveyorBelt speed** for difficulty
- [ ] **Add Audio Clips** (optional)
- [ ] **Create Start/End Screens** (optional)
- [ ] **Add Difficulty Settings** (optional)
- [ ] **Create Level/Stage System** (advanced)

## Performance Tips

1. **Use object pooling** for frequently spawned items
2. **Limit active recipes** to 3-5 for better performance
3. **Use sprite atlases** for ingredient sprites
4. **Cache component references** (don't use GetComponent repeatedly)
5. **Disable/Enable objects** instead of Instantiate/Destroy if possible

## Common Issues & Solutions

### Issue: Items not appearing on conveyor belt
- Solution: Check ConveyorBelt spawn position is within camera view
- Solution: Verify RecipeDatabase has loaded ingredients
- Solution: Check spawnRate isn't set to 0

### Issue: Player can't grab items
- Solution: Verify CircleCollider2D is set to isTrigger
- Solution: Check grabRadius is large enough
- Solution: Ensure player has Physics2D components

### Issue: NPC dialogue not showing
- Solution: Verify NPCManager has Canvas reference assigned
- Solution: Check dialogueText is not null
- Solution: Verify displayDuration > 0

### Issue: Recipes not completing
- Solution: Debug log ingredient collection
- Solution: Verify recipe required ingredients match exactly
- Solution: Check ingredient Equals() method works correctly

---

**Remember:** All scripts are designed to work with both inspector-assigned values and runtime creation. Feel free to mix and match setup methods based on your workflow preference!
