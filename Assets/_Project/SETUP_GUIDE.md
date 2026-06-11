# HeiloTGIF - 2D Cooking Game Setup Guide

## Game Overview
HeiloTGIF is a fast-paced 2D cooking game where players grab ingredients from a conveyor belt to complete recipes. An animated NPC provides helpful tips and trivia while players work against the clock.

## Core Systems Created

### 1. **GameManager.cs**
- Controls overall game flow and timing
- Manages score and recipe progression
- Handles recipe completion detection
- Triggers NPC interactions

### 2. **Ingredient.cs & Recipe.cs**
- Data structures for ingredients and recipes
- Stores ingredient benefits and recipe trivia
- Recipe completion logic

### 3. **RecipeDatabase.cs**
- Centralized repository for all recipes
- Sample recipes included (Tomato Seaweed Onigiri, Chicken Lasagna)
- Easy to expand with new recipes

### 4. **ConveyorBelt.cs & ConveyorItem.cs**
- Spawns ingredients on the conveyor belt
- Items move across the screen automatically
- Pickup animation when collected
- Configurable spawn rate and speed

### 5. **PlayerController.cs**
- Handles player movement (Arrow Keys or WASD)
- Grab items with Space key
- Request help with H key
- Grab radius detection

### 6. **NPCManager.cs**
- Displays tips when player is stuck
- Shows celebration messages for completed recipes
- Provides ingredient/recipe trivia
- Multiple emotional states (happy, thinking, etc.)
- Animator support for character animations

### 7. **RecipeUI.cs**
- Displays active recipes on screen
- Shows ingredient progress
- Updates visual feedback for collected ingredients

## Setup Instructions

### Step 1: Create Game Objects in Scene
1. Create a new 2D scene or use existing one
2. Create the following empty GameObjects:

```
Scene
├── GameManager
├── ConveyorBelt
├── Player
├── NPC
├── UICanvas
│   ├── TimerText
│   ├── ScoreText
│   ├── RecipesContainer
│   └── DialogueCanvas
│       ├── NPCImage
│       └── DialogueText
└── RecipeDatabase
```

### Step 1B: Create Canvas & UI Setup (Detailed)

#### Create Main Canvas
1. **Right-click in Hierarchy** → UI → Canvas
2. Name it `UICanvas`
3. **Select UICanvas** and configure in Inspector:
   - **Canvas Component:**
     - Render Mode: `Screen Space - Overlay`
     - Sorting Order: `0`
   - **Canvas Scaler Component:**
     - UI Scale Mode: `Scale with Screen Size`
     - Reference Resolution: `1920 x 1080`
     - Screen Match Mode: `Match Width or Height`
     - Match: `0.5` (balance)
   - **Rect Transform:**
     - Anchor Preset: `Stretch - Stretch` (fill entire screen)
     - Left/Right/Top/Bottom: `0`
     - Width/Height: `0`
   - **GraphicRaycaster Component:** Keep default

#### Create Game UI Panel (Top HUD)
1. **Right-click on UICanvas** → UI → Panel
2. Name it `GameUIPanel`
3. **Configure Rect Transform:**
   - Anchor Preset: `Top - Stretch` (top of screen)
   - Pos X: `0`, Pos Y: `-50`
   - Width: `0`, Height: `100`
4. **Configure Image Component:**
   - Color: `Black` with Alpha `0.3` (semi-transparent background)

#### Create Timer Text (Top-Left)
1. **Right-click on GameUIPanel** → UI → Text (TextMeshPro)
2. Name it `TimerText`
3. **Configure Rect Transform:**
   - Anchor Preset: `Top-Left`
   - Pos X: `50`, Pos Y: `-25`
   - Width: `200`, Height: `50`
   - Alignment: Top-Left
4. **Configure TextMeshProUGUI Component:**
   - Text: `0:60`
   - Font: Default TMP Font
   - Font Size: `60`
   - Color: `White` (255, 255, 255)
   - Alignment: `Top-Left`
   - Text Settings:
     - Font Style: Bold
     - Font Weight: Bold

#### Create Score Text (Top-Right)
1. **Right-click on GameUIPanel** → UI → Text (TextMeshPro)
2. Name it `ScoreText`
3. **Configure Rect Transform:**
   - Anchor Preset: `Top-Right`
   - Pos X: `-50`, Pos Y: `-25`
   - Width: `400`, Height: `50`
   - Alignment: Top-Right
4. **Configure TextMeshProUGUI Component:**
   - Text: `Score: 0`
   - Font Size: `50`
   - Color: `Yellow` (255, 255, 0)
   - Text Settings:
     - Font Style: Bold
     - Font Weight: Bold

#### Create Recipes Container (Middle-Right)
1. **Right-click on UICanvas** → UI → Panel
2. Name it `RecipesContainer`
3. **Configure Rect Transform:**
   - Anchor Preset: `Right - Stretch`
   - Pos X: `-360`, Pos Y: `0`
   - Width: `720`, Height: `0`
   - Pivot: `1, 0.5` (right side)
4. **Configure Image Component:**
   - Color: `Dark Gray` with Alpha `0.5` (slightly transparent)
5. **Add Layout Group Component:**
   - **Vertical Layout Group:**
     - Child Force Expand: Height = ON, Width = ON
     - Child Control Size: Height = ON, Width = ON
     - Spacing: `10`
     - Padding: `10` (all sides)
     - Child Layout Toggle: ON

#### Create Dialogue Canvas (Overlay for NPC)
1. **Right-click on UICanvas** → UI → Panel
2. Name it `DialogueCanvas`
3. **Configure Rect Transform:**
   - Anchor Preset: `Left - Stretch`
   - Pos X: `50`, Pos Y: `0`
   - Width: `600`, Height: `0`
   - Pivot: `0, 0.5` (left side)
4. **Configure Image Component:**
   - Color: `Black` with Alpha `0.7` (dark semi-transparent)
   - Image Type: Simple
5. **Add Layout Group Component:**
   - **Horizontal Layout Group:**
     - Child Force Expand: Both ON
     - Child Control Size: Both ON
     - Spacing: `20`
     - Padding: `20` (all sides)

#### Create NPC Image (Left side of dialogue)
1. **Right-click on DialogueCanvas** → UI → Image
2. Name it `NPCImage`
3. **Configure Rect Transform:**
   - Width: `200`, Height: `200`
   - Layout Element: Preferred Width = `200`, Preferred Height = `200`
4. **Configure Image Component:**
   - Color: `White` (no tint)
   - Preserve Aspect: ON
   - Set Image: (Assign your NPC sprite later)

#### Create Dialogue Text (Right side of dialogue)
1. **Right-click on DialogueCanvas** → UI → Text (TextMeshPro)
2. Name it `DialogueText`
3. **Configure Rect Transform:**
   - Anchor Preset: `Stretch - Stretch`
   - All offsets: `0`
4. **Configure TextMeshProUGUI Component:**
   - Text: `"Hello! I'm here to help!"`
   - Font Size: `36`
   - Color: `White`
   - Alignment: `Center-Middle`
   - Overflow: `Wrap`
   - Text Settings:
     - Font Style: Normal
     - Font Weight: SemiBold

#### Create Conveyor Belt Background Panel
1. **Right-click on UICanvas** → UI → Panel
2. Name it `ConveyorBeltPanel`
3. **Configure Rect Transform:**
   - Anchor Preset: `Bottom - Stretch`
   - Pos X: `0`, Pos Y: `100`
   - Width: `0`, Height: `280`
   - Pivot: `0.5, 0`
4. **Configure Image Component:**
   - Color: `Dark Green` with Alpha `0.8` or use a conveyor belt texture
   - Image Type: `Simple`
5. **Add child UI elements for belt details:**
   - Add a thin strip to represent the moving belt path
   - Use UI Images or sprites for ingredient marker slots
   - Optionally add a semi-transparent rectangle for the player zone

#### Add Conveyor Belt Markers and Player Zone
1. **Right-click on ConveyorBeltPanel** → UI → Image
2. Name it `BeltPath`
3. **Configure Rect Transform:**
   - Anchor Preset: `Stretch - Stretch`
   - Left: `20`, Right: `-20`, Top: `40`, Bottom: `20`
4. **Configure Image Component:**
   - Color: `Black` with Alpha `0.9`
   - Optionally assign a conveyor belt strip sprite

5. **Right-click on ConveyorBeltPanel** → UI → Panel
6. Name it `PlayerIndicator`
7. **Configure Rect Transform:**
   - Anchor Preset: `Bottom - Center`
   - Pos X: `0`, Pos Y: `40`
   - Width: `220`, Height: `160`
   - Pivot: `0.5, 0`
8. **Configure Image Component:**
   - Color: `White` with Alpha `0.1`
   - Use as visual guide for player grab area

#### Create Recipe Item Prefab
1. **Right-click on RecipesContainer** → UI → Panel
2. Name it `RecipeItemPrefab`
3. **Configure Rect Transform:**
   - Height: `180`
   - Layout Element: Preferred Height = `180`
4. **Configure Image Component:**
   - Color: `Light Gray` (200, 200, 200)
   - Border: `10`
5. **Create child elements:**

   **a) Recipe Name Text**
   - Right-click RecipeItemPrefab → UI → Text (TextMeshPro)
   - Name: `RecipeNameText`
   - Rect Transform:
     - Anchor Preset: `Top - Stretch`
     - Pos Y: `-15`
     - Height: `40`
   - TextMeshPro Settings:
     - Font Size: `30`
     - Color: `Black`
     - Text: `Recipe Name`
     - Alignment: `Top-Center`
     - Font Style: Bold

   **b) Recipe Image**
   - Right-click RecipeItemPrefab → UI → Image
   - Name: `RecipeImage`
   - Rect Transform:
     - Anchor Preset: `Top-Left`
     - Pos X: `10`, Pos Y: `-50`
     - Width: `100`, Height: `100`
   - Image Component:
     - Color: `White`
     - Preserve Aspect: ON

   **c) Ingredients Container (Horizontal Layout)**
   - Right-click RecipeItemPrefab → UI → Panel
   - Name: `IngredientsPanel`
   - Rect Transform:
     - Anchor Preset: `Bottom - Stretch`
     - Height: `80`
     - Pivot: `0, 0`
   - Image Component:
     - Color: `White` with Alpha `0`
     - Image Type: None
   - Horizontal Layout Group:
     - Spacing: `5`
     - Padding: `5`
     - Child Control Size: Both ON
     - Child Force Expand: Both ON

   **d) Ingredient Slots (Create 5 for max recipes)**
   - Right-click IngredientsPanel → UI → Image
   - Name: `IngredientSlot_0` (repeat 0-4)
   - Rect Transform:
     - Width: `60`, Height: `60`
     - Aspect Ratio: 1:1
   - Image Component:
     - Color: `Gray` (initially)
     - Preserve Aspect: ON
     - Set Sprite: (Assign ingredient sprites later)

6. **Make it a Prefab:**
   - Drag RecipeItemPrefab from Hierarchy to Assets/Prefabs/
   - Delete from scene (will be instantiated at runtime)

#### Final Canvas Hierarchy
```
UICanvas (Canvas - Render Mode: Screen Space - Overlay)
├── GameUIPanel (Image - semi-transparent black background)
│   ├── TimerText (TextMeshPro - white, bold, top-left)
│   └── ScoreText (TextMeshPro - yellow, bold, top-right)
├── RecipesContainer (Panel - dark gray, right side)
│   └── [Recipe items will spawn here at runtime]
└── DialogueCanvas (Panel - dark semi-transparent, left side)
    ├── NPCImage (Image - 200x200)
    └── DialogueText (TextMeshPro - white, center-middle)
```

#### Canvas Layer Order
- DialogueCanvas appears in front when NPC is speaking
- RecipesContainer visible on right for recipe tracking
- GameUIPanel shows timer/score at top

### Step 2: Attach Scripts

**GameManager Object:**
- Add `GameManager.cs` script
- Assign references in Inspector:
  - Timer Text → UI Text for timer
  - Score Text → UI Text for score
  - Recipe UI Manager → Panel with RecipeUI script
  - NPC Manager → GameObject with NPCManager script

**ConveyorBelt Object:**
- Add `ConveyorBelt.cs` script
- Set spawn rate (default 1.0)
- Set belt speed (default 5.0)
- Define spawn and despawn positions

**Player Object:**
- Add `PlayerController.cs` script
- Add Sprite Renderer with character sprite
- Grab radius: 2.0 (adjustable)

**NPC Object:**
- Add `NPCManager.cs` script
- Add Animator component
- Assign UI references:
  - NPC Image → Image component
  - Dialogue Text → UI Text
  - Dialogue Canvas → Canvas with dialogue UI

**RecipeDatabase Object:**
- Add `RecipeDatabase.cs` script
- Will auto-initialize with sample recipes

**UI Setup - Wire References:**

1. **Select RecipesContainer Panel:**
   - Add `RecipeUI.cs` script
   - In Inspector, assign:
     - **Recipes Container:** Drag RecipesContainer Panel
     - **Recipe Item Prefab:** Drag the RecipeItemPrefab you created above

2. **Select GameUIPanel:**
   - Verify it has Image component (semi-transparent background)
   - This acts as container for Timer and Score

3. **Select DialogueCanvas:**
   - Leave enabled/disabled state as-is
   - NPCManager will control visibility at runtime

4. **Verify All UI Element Names Match Script References:**
   - TimerText (exact name)
   - ScoreText (exact name)
   - NPCImage (exact name)
   - DialogueText (exact name)
   - DialogueCanvas (exact name - parent canvas)
   - RecipesContainer (exact name)

### Step 3: Configure Recipe Database
Edit `RecipeDatabase.cs` to add your own recipes:

```csharp
Recipe myRecipe = new Recipe
{
    name = "My Recipe Name",
    requiredIngredients = new[] { ingredient1, ingredient2, ingredient3 },
    points = 150,
    recipeBenefit = "Description of health benefits"
};
recipes.Add(myRecipe);
```

### Step 4: Set Game Duration
In GameManager Inspector:
- Set Game Duration (default 60 seconds)
- Set Max Recipes (how many active recipes at once)

## Game Controls

| Key | Action |
|-----|--------|
| **Arrow Keys / WASD** | Move player |
| **Space** | Grab ingredient |
| **H** | Request help (triggers NPC tip) |

## Features Implemented

✅ **Conveyor Belt System** - Ingredients spawn and move automatically
✅ **Recipe Management** - Multiple active recipes with completion detection
✅ **Player Interaction** - Grab and collect ingredients
✅ **NPC Dialogue** - Tips, trivia, and encouragement
✅ **UI System** - Recipe display with progress tracking
✅ **Scoring System** - Points for completing recipes
✅ **Timer** - Countdown game mode
✅ **Help System** - Tips when player is stuck

## Customization Options

### Adjust Game Difficulty
- Increase `spawnRate` in ConveyorBelt for more items
- Increase `beltSpeed` to make items move faster
- Decrease `gameDuration` for shorter games
- Adjust `grabRadius` for easier/harder grabbing

### Add More Recipes
Edit `RecipeDatabase.cs` and add new Recipe objects with custom ingredients

### Customize NPC
- Replace sprite assets in NPCManager references
- Add new animations (Think, Celebrate, Wave)
- Expand tips and trivia lists

## UI Layout & Responsive Design

### Screen Layout Map
```
┌──────────────────────────────────────────────────────────────┐
│  [TIMER 0:60]                          [SCORE: 0]           │ ← GameUIPanel
├──────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌──────────────────┐                  ┌──────────────────┐  │
│  │   NPC Image      │ Hi! Here are     │ Recipe 1         │  │
│  │   (200x200)      │ some tips to     │ ╔════╦════╦════╗ │  │
│  │                  │ help you!        │ ║ing1║ing2║ing3║ │  │
│  └──────────────────┘                  │ ╚════╩════╩════╝ │  │
│  ↑ DialogueCanvas                      │ ┌──────────────┐  │  │
│  (appears on demand)                   │ │ Recipe 2     │  │  │
│                                        │ │ ingredients  │  │  │
│                                        │ └──────────────┘  │  │
│                                        │                  │  │
│                                        │ ┌──────────────┐  │  │
│                                        │ │ Recipe 3     │  │  │
│                                        │ │ ingredients  │  │  │
│                                        │ └──────────────┘  │  │
│                                        └──────────────────┘  │
│                                        ↑ RecipesContainer    │
├──────────────────────────────────────────────────────────────┤
│              [CONVEYOR BELT AREA]                            │
│  Ingredients move from left to right →                       │
│                                  [Player sprite here]        │
└──────────────────────────────────────────────────────────────┘
```

### Anchor & Pivot Points Explained

**Timer Text (Top-Left):**
- Anchor: `Top-Left` corner
- Pivot: `0, 1` (position relative to top-left)
- Stays fixed in top-left regardless of screen size

**Score Text (Top-Right):**
- Anchor: `Top-Right` corner
- Pivot: `1, 1` (position relative to top-right)
- Stays fixed in top-right regardless of screen size

**RecipesContainer (Right Side):**
- Anchor: `Right - Stretch`
- Stretches vertically, fixed width on right
- Scrollable if needed

**DialogueCanvas (Left Side):**
- Anchor: `Left - Stretch`
- Stretches vertically, fixed width on left
- Overlays game when NPC speaks

### Responsive Canvas Settings

**Canvas Scaler (Critical for all screen sizes):**
```
UI Scale Mode: "Scale with Screen Size"
Reference Resolution: 1920 x 1080
Screen Match Mode: "Match Width or Height"
Match: 0.5 (balances width/height scaling)
```

This ensures your UI scales correctly on:
- Mobile phones (various aspect ratios)
- Tablets
- Widescreen monitors
- Ultra-wide displays

### Text Component Best Practices

**For Bold, Readable Text:**
```
Font Size: 60 (Timer)
Line Spacing: 1.0
Margin: 5 pixels all sides
Font Style: Bold
Font Weight: Bold
```

**For Body Text (DialogueText):**
```
Font Size: 36
Line Spacing: 1.2
Margin: 10 pixels all sides
Overflow: Wrap
Font Style: Normal
```

## UI Troubleshooting Guide

### Problem: UI Elements Not Visible

**Cause 1: Canvas set to wrong render mode**
- Solution: Check Canvas component → Render Mode = "Screen Space - Overlay"
- If using "Screen Space - Camera", ensure camera is assigned

**Cause 2: UI elements outside screen bounds**
- Solution: Select element → Inspector → Rect Transform
- Use Anchor Presets to reposition
- Verify Pos X, Pos Y values are reasonable

**Cause 3: Layer/Sorting issues**
- Solution: Ensure Canvas is on top layer
- Check Canvas → Sorting Order = 0 (or higher if needed)
- GraphicRaycaster component should be on Canvas

**Cause 4: Image component disabled**
- Solution: Select UI element → Check Image component is enabled
- Verify Color Alpha is not 0

### Problem: Text Not Readable

**Cause 1: Font size too small**
- Solution: Increase Font Size in TextMeshPro component
- Start with 40-60 for UI text

**Cause 2: Text color same as background**
- Solution: Change text Color to contrasting color
- Timer: White text on black background
- Score: Yellow text on dark background
- Dialogue: White text on dark background

**Cause 3: Text overlapping other elements**
- Solution: Adjust Rect Transform width/height
- Use Layout Group components for automatic spacing

**Cause 4: Font not assigned**
- Solution: Verify TextMeshPro font is assigned
- Use default TMP Font if none selected

### Problem: UI Layout Breaking on Different Resolutions

**Cause 1: Canvas Scaler not configured**
- Solution: See "Responsive Canvas Settings" above
- Always use "Scale with Screen Size" mode

**Cause 2: Fixed pixel sizes instead of flexible layouts**
- Solution: Replace fixed sizes with Layout Groups
- Use Vertical/Horizontal Layout Group for spacing
- Use Preferred Width/Height for flexible sizing

**Cause 3: Aspect ratio not maintained**
- Solution: Add Aspect Ratio Enforcer component to images
- Or set Image → Preserve Aspect = ON

### Problem: Recipe Items Not Appearing

**Cause 1: RecipeItemPrefab not assigned**
- Solution: In RecipeUI script, assign prefab in Inspector
- Prefab must be in Assets folder, not scene

**Cause 2: Recipe item prefab missing components**
- Solution: Verify prefab has:
  - Image component (for background)
  - RecipeUIItem script (if using custom logic)
  - Child Text and Image elements

**Cause 3: RecipesContainer panel too small**
- Solution: Increase panel height or width
- Layout Group should auto-size to fit children

### Problem: NPC Dialogue Not Showing

**Cause 1: DialogueCanvas visibility**
- Solution: Verify DialogueCanvas exists in hierarchy
- NPCManager script sets visibility (initially disabled)
- Check NPCManager has Canvas reference assigned

**Cause 2: Text or Image fields null**
- Solution: Select NPCManager object
- Verify Inspector shows:
  - NPC Image field assigned
  - Dialogue Text field assigned
  - Dialogue Canvas field assigned

**Cause 3: Display duration is 0**
- Solution: Check NPCManager displayDuration > 0
- Default is 3 seconds

### Problem: TextMeshPro Import Errors

**Cause: TextMeshPro not imported**
- Solution 1: Create any TextMeshPro element (Text)
- Unity will auto-import TMP essentials
- Solution 2: Window → TextMeshPro → Import TMP Essential Resources

## UI Performance Tips

### Optimize Canvas Rendering
- **Use Canvas Groups:** Minimize overdraw with Canvas Groups
- **Sort by depth:** Place Canvas with high content below others
- **Disable when not needed:** Turn off DialogueCanvas when NPC not speaking
- **Use simple colors:** Avoid complex gradients and images on UI

### Optimize Text Rendering
- **Limit text updates:** Only update text when content changes
- **Use TextMeshPro:** Much faster than standard Unity Text
- **Pool text objects:** If spawning many UI elements
- **Use font atlases:** Pre-render common characters

### Optimize Image Rendering
- **Use atlases:** Group multiple sprites into one texture
- **Limit sprite animations:** Don't animate many UI images simultaneously
- **Compress textures:** Use appropriate compression for target platform
- **Consider 9-slice:** Use UI.Image with 9-slice for efficient stretching

## Next Steps

1. Create visual assets:
   - Player character sprite
   - NPC character sprite with animations
   - Ingredient sprites and icons
   - Recipe preview images

2. Create animations:
   - Player movement/grabbing animation
   - NPC expressions (happy, thinking, waving)
   - Item pickup effects

3. Add sound effects and background music

4. Create start/end screens with UI Manager

5. Add difficulty levels or game modes

## Script Dependencies

```
GameManager
├── RecipeDatabase
├── RecipeUI
└── NPCManager

ConveyorBelt
└── GameManager

PlayerController
└── GameManager

RecipeUI
└── (Prefabs for recipe items)
```

## Tips for Development

- Use the Console to debug ingredient collection
- Test recipe completion by manually creating collected ingredient lists
- Adjust physics and speeds in real-time during game testing
- Create reusable prefabs for recipe UI items
- Consider adding sound feedback for item pickup and recipe completion
