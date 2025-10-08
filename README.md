# Flippy Bird (Unity/C#)

A compact Flappy Bird–style arcade game. The bird flaps upward against gravity, threading gaps between moving pipe pairs while the level scrolls left. Score increments on each successful pass through a pipe. A simple logic layer handles score UI and game over.

---

## Game Overview

The player taps/flaps to add an upward impulse. Pipes continuously spawn at random vertical offsets and move left; passing the midpoint awards a point. Going out of bounds or colliding with pipes ends the run. A minimal UI displays score and a game-over screen with restart.

---

## Core Systems

- Input and physics: discrete flap adds an upward `linearVelocity` impulse against gravity.
- Obstacles: spawner creates pipe prefabs at a fixed horizontal origin with randomized Y; movers translate left and self-destroy off-screen.
- Scoring: a trigger collider placed between pipes increments score when the bird passes.
- Clouds/background: lightweight spawner and mover for parallax-style ambience.
- Game flow: central logic updates score text, shows game over panel, and restarts the scene.

---

## Script Breakdown

### BirdScript.cs
Purpose: Reads input, applies flap impulse to the bird’s `Rigidbody2D`, bounds-checks vertical limits, and triggers game over on collision. Also sets a simple flap animation trigger on input. :contentReference[oaicite:0]{index=0}

Key ideas:
- Space key to flap: set `linearVelocity` upward by `flapStrength`.
- Out-of-bounds guard ends the run.
- Collision with any obstacle calls `logic.gameOver()` and disables further input.

### PipeSpawnerScript.cs
Purpose: Periodically instantiates pipe pairs at a fixed X with a randomized Y within `heightOffset`. Starts with an initial spawn on `Start()`. :contentReference[oaicite:1]{index=1}

Key ideas:
- `spawnRate` timer loop.
- `Random.Range` between `transform.position.y ± heightOffset`.

### PipeMoveScript.cs
Purpose: Translates pipes left each frame at `moveSpeed` and destroys them beyond `deadZone` to keep memory clean. :contentReference[oaicite:2]{index=2}

Key ideas:
- Frame-rate–independent movement using `Time.deltaTime`.
- Simple off-screen culling with a log for debugging.

### PipeMiddleScript.cs
Purpose: A thin trigger placed between top/bottom pipes. When the bird (layer 3) enters, award one point via the logic controller. :contentReference[oaicite:3]{index=3}

Key ideas:
- Uses tag/scene lookup for `LogicScript`.
- `OnTriggerEnter2D` increments score only for the bird layer.

### LogicScript.cs
Purpose: Central UI/gameflow: maintains integer score, updates TextMeshPro label, shows the game-over screen, and restarts the active scene. :contentReference[oaicite:4]{index=4}

Key ideas:
- `AddScore(int)`: updates state and score text.
- `gameOver()`: activates the panel.
- `restartGame()`: reloads current scene by name.

### CloudSpawnerScript.cs
Purpose: Spawns two cloud instances per interval at randomized X/Y within offsets for lightweight background motion. :contentReference[oaicite:5]{index=5}

Key ideas:
- Separate `spawnRate` timer from pipes.
- Independent horizontal placement band via `distanceOffset`.

### CloudMoveScript.cs
Purpose: Moves each cloud left and destroys it after crossing a left-side `deadZone`. :contentReference[oaicite:6]{index=6}

Key ideas:
- Same movement pattern as pipes; separate speed/dead zone for parallax feel.

---

## Data and Tunables

- Bird: `flapStrength`.
- Pipes: `spawnRate`, `heightOffset`, pipe `moveSpeed`, `deadZone`.
- Clouds: `spawnRate`, `heightOffset`, `distanceOffset`, cloud `moveSpeed`, `deadZone`.
- UI/Logic: score text reference, game-over panel reference.

---

## Interaction Flow (High Level)

1. Player presses Space; BirdScript applies upward `linearVelocity`.
2. Pipes spawn on a timer and drift left; clouds do likewise for ambience.
3. When the bird crosses the pipe midpoint trigger, LogicScript increments score.
4. Collision with pipes or leaving vertical bounds triggers game over.
5. Restart button calls back into LogicScript to reload the scene.

