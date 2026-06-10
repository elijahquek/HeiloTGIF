# HeiloTGIF - Game Architecture & System Flow

## System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                         GAME MANAGER                             │
│  ├─ Game Loop & Timing                                          │
│  ├─ Score Management                                            │
│  ├─ Recipe Active List                                          │
│  └─ Collected Ingredients                                       │
└─────────────────────────────────────────────────────────────────┘
              ↓         ↓          ↓           ↓
    ┌─────────┴──┬──────┴──┬──────┴───┬───────┴─────────┐
    ↓            ↓         ↓          ↓                 ↓
┌────────┐  ┌──────────┐ ┌────────┐ ┌────────┐   ┌──────────┐
│ PLAYER │  │ CONVEYOR │ │ RECIPE │ │  NPC   │   │UI SYSTEM │
│        │  │  BELT    │ │   DB   │ │MANAGER │   │          │
│ Control│  │          │ │        │ │        │   │Display   │
│Grabbing│  │ Spawning │ │ Stores │ │ Tips & │   │Recipes   │
│Move    │  │ Movement │ │ Recipes│ │Trivia  │   │Progress  │
└────────┘  └──────────┘ └────────┘ └────────┘   └──────────┘
    ↓            ↓         ↓          ↓                 ↓
    └─────────────┬────────┴──────────┴────────────────┘
                  ↓
          ┌───────────────┐
          │ GAME STATE    │
          │ Score, Timer  │
          │ Recipes Done  │
          └───────────────┘
```

## Game Flow Sequence

```
START GAME
    ↓
[GameManager.Start()]
    ├─ Initialize timer
    ├─ Generate 3 active recipes
    └─ Load recipe database
    ↓
[ConveyorBelt.Start()]
    ├─ Load ingredients from recipes
    └─ Start spawning items
    ↓
GAMEPLAY LOOP
    │
    ├─→ [Player.Update()]
    │    ├─ Check input (movement, grab, help)
    │    └─ Handle actions
    │
    ├─→ [ConveyorBelt.Update()]
    │    ├─ Spawn new items
    │    └─ Move items across belt
    │
    ├─→ [GameManager.Update()]
    │    ├─ Decrease timer
    │    ├─ Update UI
    │    └─ Check game over
    │
    └─→ When item grabbed:
        [PlayerController.GrabItem()]
            ↓
        [GameManager.AddIngredient()]
            ↓
        [GameManager.CheckRecipeCompletion()]
            ├─ Recipe complete?
            │   ├─ YES → [NPCManager.ShowRecipeCompletion()]
            │   │          Add score
            │   │          Generate new recipe
            │   └─ Update UI
            └─ Continue
    ↓
TIMER REACHES 0
    ↓
[GameManager.EndGame()]
    ├─ Stop accepting input
    ├─ Show final score
    └─ [NPCManager.ShowGameOver()]
```

## Data Flow: Recipe Completion

```
Ingredient spawned on belt
    ↓
Player moves to ingredient
    ↓
Player presses SPACE
    ↓
[ConveyorItem.Collect()]
    │
    ├─ Mark as collected
    ├─ Play pickup animation
    └─ Call GameManager.AddIngredient(ingredient)
        ↓
    [GameManager.AddIngredient()]
        │
        ├─ Add to collectedIngredients list
        └─ Call CheckRecipeCompletion()
            ↓
        [CheckRecipeCompletion()]
            │
            ├─ For each active recipe:
            │   ├─ Check if all required ingredients in collected list
            │   ├─ If complete:
            │   │   ├─ Remove used ingredients
            │   │   ├─ Add points to score
            │   │   ├─ Show NPC reaction
            │   │   ├─ Remove recipe from active list
            │   │   └─ Generate new recipe
            │   └─ Update UI
            └─ Continue gameplay
```

## Data Flow: NPC Interaction

```
SCENARIO 1: Player Presses H (Help)
    ↓
[PlayerController.Update()]
    └─ Input.GetKeyDown(KeyCode.H)
        ↓
    [GameManager.PlayerStuck()]
        ↓
    [NPCManager.ShowTip()]
        ├─ Select random tip from tips list
        ├─ Change NPC sprite to "thinking"
        ├─ Display text
        ├─ Trigger "Think" animation
        └─ Set display timer

SCENARIO 2: Recipe Completed
    ↓
[GameManager.CompleteRecipe()]
    ├─ Remove ingredients
    ├─ Add score
    └─ [NPCManager.ShowRecipeCompletion(recipe)]
        ├─ Create message with recipe name + benefit
        ├─ Change NPC sprite to "happy"
        ├─ Display dialogue
        ├─ Trigger "Celebrate" animation
        └─ Set display timer

SCENARIO 3: Game Over
    ↓
[GameManager.EndGame()]
    ├─ Set isGameActive = false
    └─ [NPCManager.ShowGameOver()]
        ├─ Create game over message
        ├─ Change NPC sprite
        ├─ Trigger "Wave" animation
        └─ Display final message
```

## Ingredient Management System

```
┌─────────────────────────────────────┐
│   RECIPE DATABASE                   │
│  ├─ Tomato Seaweed Onigiri         │
│  │  └─ [Tomato, Seaweed, Rice]     │
│  ├─ Chicken Lasagna                │
│  │  └─ [Chicken, Pasta, Cheese]    │
│  └─ [More recipes...]              │
└─────────────────────────────────────┘
           ↓
┌─────────────────────────────────────┐
│  INGREDIENT POOL (from all recipes) │
│  [Tomato, Seaweed, Rice, Chicken,   │
│   Pasta, Cheese, Garlic, Onion...] │
└─────────────────────────────────────┘
           ↓
┌─────────────────────────────────────┐
│  CONVEYOR BELT                      │
│  Randomly spawns from pool          │
│  [Item1, Item2, Item3, ...]        │
└─────────────────────────────────────┘
           ↓
┌─────────────────────────────────────┐
│  COLLECTED INGREDIENTS (Player)     │
│  [Tomato, Seaweed, Rice, Pasta...]  │
└─────────────────────────────────────┘
           ↓
┌─────────────────────────────────────┐
│  RECIPE COMPLETION CHECK            │
│  Required: [Tomato, Seaweed, Rice] │
│  Have: [Tomato, Seaweed, Rice, ...]│
│  STATUS: ✓ COMPLETE                 │
└─────────────────────────────────────┘
```

## Class Responsibilities

| Class | Responsibility |
|-------|-----------------|
| **GameManager** | Main game controller, timing, scoring, recipe management |
| **ConveyorBelt** | Spawning and managing ingredient items |
| **ConveyorItem** | Individual ingredient behavior on belt |
| **PlayerController** | Player input handling and grabbing |
| **Ingredient** | Data structure for ingredient properties |
| **Recipe** | Data structure for recipe and completion logic |
| **RecipeDatabase** | Central ingredient and recipe storage |
| **NPCManager** | Dialogue, animations, and feedback |
| **RecipeUI** | Recipe display and progress visualization |
| **RecipeUIItem** | Individual recipe UI element |

## State Machine: Game States

```
┌──────────────┐
│   INIT       │ - Load database
│              │ - Create player
└──────┬───────┘
       ↓
┌──────────────┐
│   PLAYING    │ - Accept input
│              │ - Spawn items
│              │ - Update recipes
│              │ - Check completion
└──────┬───────┘
       │
       └─ Timer reaches 0
              ↓
       ┌──────────────┐
       │   GAME OVER  │ - Stop input
       │              │ - Show final score
       │              │ - Display end message
       └──────────────┘
```

## Integration Points

1. **GameManager ↔ RecipeDatabase**
   - GameManager gets recipes to display
   - Checks recipe completion against database recipes

2. **PlayerController ↔ GameManager**
   - Sends collected ingredients
   - Requests help (tips)

3. **ConveyorBelt ↔ GameManager**
   - Gets ingredient pool from recipes
   - Sends completed game state

4. **NPCManager ↔ GameManager**
   - Receives events (recipe complete, player stuck, game over)
   - Displays appropriate response

5. **RecipeUI ↔ GameManager**
   - Gets active recipes to display
   - Gets collected ingredients for progress update

## Configuration Values (Adjustable)

**GameManager:**
- `gameDuration` - Total game time (seconds)
- `maxRecipes` - Active recipes at once

**ConveyorBelt:**
- `beltSpeed` - How fast items move
- `spawnRate` - How often items spawn
- `beltLength` - Visual length of belt

**PlayerController:**
- `grabRadius` - Distance to grab items
- `grabKey` - Key to grab
- `moveSpeed` - Player movement speed

**NPCManager:**
- `displayDuration` - How long dialogues stay visible
- `tips` - Array of tip messages
- `trivias` - Array of trivia messages

---

*This architecture is designed to be modular and easily extensible for new features like multiple difficulty levels, power-ups, combo systems, or multiplayer modes.*
