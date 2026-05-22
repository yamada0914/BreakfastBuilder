# Breakfast Builder

A breakfast-making puzzle game that combines drop mechanics, merging, and orders.

Built on Suika Game–style controls with an evolution system for dishes and an order mechanic. Made with Unity 2D / C#. Planned release as a browser build via WebGL.

---

## Concept

Drop ingredients from above; when the same ingredients or specific pairs collide, they evolve into dishes. Combine completed dishes into breakfast sets to earn bonus score.

Orders also arrive with time limits. Complete the requested breakfast within the limit for an extra bonus. The run ends if the bowl overflows or order failures reach a set threshold.

The goal is to blend casual stacking (Suika Game–style) with strategic order management (Overcooked–style).

---

## Game Rules

### Basic Controls

Ingredients fall from the top of the screen. The player chooses where to drop with the mouse (or tap) and releases with a click. Dropped ingredients fall with physics and stack inside the bowl.

### Merge (Combine)

When ingredients collide, they can evolve into dishes depending on the rules.

**Same-type merge:** Two of the same ingredient collide to become an evolved dish.

| Combination | Result |
| --- | --- |
| Rice + Rice | Rice bowl |
| Egg + Egg | Omelet |
| Bread + Bread | Toast |

**Cross-type combination:** Specific pairs of different ingredients form a dish.

| Combination | Result |
| --- | --- |
| Miso + Water | Miso soup |
| Toast + Butter | Butter toast |

### Breakfast Sets

When specific completed dishes are present together, a breakfast set is completed. Those dishes are removed and bonus score is awarded.

| Breakfast set | Required dishes | Bonus |
| --- | --- | --- |
| Japanese breakfast | Rice bowl + Miso soup + Omelet | 500 |
| Western breakfast | Butter toast + Omelet | 400 |
| Simple breakfast | Rice bowl + Omelet | 200 |

### Order System

Up to 3 orders can be active at once (stack-style). Each order specifies a breakfast set and a time limit.

| Ordered breakfast | Typical time limit |
| --- | --- |
| Simple breakfast | 30 sec |
| Western breakfast | 45 sec |
| Japanese breakfast | 60 sec |

Complete the matching breakfast within the limit to fulfill the order and earn an extra bonus. When a slot opens, a new order is added. Completing a breakfast that does not match any active order still removes the dishes but does not clear an order.

### Game Over Conditions

The game ends when either of the following occurs.

**Bowl overflow:** Ingredients stay above the game-over line for a set duration (about 1.5 seconds).

**Order failure:** Cumulative order failures reach 3. This may later change to instant game over on failure.

---

## Ingredients & Dishes

### Ingredients (Level 1)

Six types drop from above: rice, egg, bread, miso, water, and butter.

### Dishes (Level 2+)

Five types created by merging: rice bowl, omelet, toast, miso soup, and butter toast.

---

## Tech Stack

Unity 6 (Unity 2D) with C#. Physics uses Rigidbody2D and Collider2D. Target release: WebGL build on itch.io. Version control with Git.

---

## Architecture Overview

All game data is managed as ScriptableObjects, separate from logic.

**Data layer:** `FoodData` holds per-ingredient/dish data (name, level, prefab, size, score, evolution target, etc.). `RecipeData` defines cross-type recipes (two ingredients and a result). `BreakfastSetData` defines breakfast sets (required dishes and bonus).

**Manager layer:** Singleton MonoBehaviours. `RecipeDatabase` holds all recipes and resolves combinations. `ScoreManager` handles score. `BreakfastSetChecker` watches dishes in the scene and detects completed sets. `GameOverManager` handles game over and restart. `OrderManager` is planned for the order system.

**Implementation layer:** `FoodItem` handles collision and merge per object. `FoodSpawner` handles random ingredient spawning.

---

## Development Progress

### Week 1 (Core Logic)

**Done.** Basic scene, drop system, ingredient data via `FoodData`, random spawn, same-type merge, cross-type merge, breakfast set completion, scoring, and game over detection.

### Week 2 (Order System & UI)

**Planned.** Order system (`OrderManager`, timers, success/failure) and UI for recipes, breakfast sets, orders, and score.

### Week 3 (Assets & Polish)

**Planned.** Ingredient/dish icons, merge and set-complete effects, BGM/SFX, balance tuning.

### Week 4 (Release & Final Pass)

**Planned.** WebGL build, itch.io release, screenshots and gameplay video, final tweaks.

---

## Future Considerations

Whether order failure should stay at “3 failures = game over” or become instant game over will be decided after playtesting. Order difficulty, time limits, and refill timing will be tuned through testing.
