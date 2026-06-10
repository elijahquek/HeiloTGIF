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

**UI Setup:**
- Create Canvas for game UI
- Create Panel for RecipeUI
- Assign RecipeUI.cs to the recipes panel
- Assign references for recipe item display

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
