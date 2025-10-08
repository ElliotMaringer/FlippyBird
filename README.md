# Doodle Jump (Unity/C# Clone)

A compact vertical platformer inspired by Doodle Jump. The project emphasizes clean C#, simple 2D physics, layered platform generation without overlaps, and a lightweight UI/logic loop. Gameplay centers on climbing as high as possible while platforms spawn just ahead of the camera. Bounce is trigger-based and uses `Rigidbody2D.linearVelocity`.

---

## Game Overview

The player moves left/right while the world scrolls upward. Platforms are spawned in “layers” ahead of the camera: each layer places 1–3 platforms within a thin vertical band, spaced to avoid overlap and kept inside the camera width. Some platforms are “broken”: they behave like normal for a single bounce, then immediately lose support and fall away. Score is the maximum world Y reached; a persistent high score is tracked.

---

## Core Mechanics

- Horizontal movement: set each physics step via `Rigidbody2D.linearVelocity.x`.
- Vertical bounce: trigger-based impulse when the player crosses a platform while descending.
- Platform spawning: stochastic layers with min/max spacing and per-layer non-overlap checks.
- Broken platforms: bounce once, then switch Static → Dynamic and drop under gravity.
- Camera follow: vertical smoothing with “never look down” behavior.
- Score/High score: current peak vs. saved best; simple game over and restart.

---

## Script Breakdown

### `DoodleScript.cs` (Player horizontal movement)
Purpose: Reads raw horizontal input and applies it to the player’s `Rigidbody2D` using `linearVelocity` in `FixedUpdate` (preserving the current Y component).
Key ideas:
- Raw input for snappy feel (`GetAxisRaw`).
- Physics-friendly write in `FixedUpdate`.
- Leaves vertical motion to gravity/bounce.

### `BouncePlatform.cs` (Trigger-based bounce)
Purpose: When the player’s collider enters the platform trigger while falling (velocity.y ≤ 0), replace the player’s Y speed with a configured bounce speed.
Key ideas:
- `OnTriggerEnter2D` only, no rigidbody on the platform required.
- Uses `attachedRigidbody.linearVelocity` to preserve X while setting Y.
- Works for both normal and broken platforms.

### `BrokenBounce.cs` (Bounce once, then drop)
Purpose: Gives broken platforms normal bounce behavior, then removes support on the next frame and makes them fall.
Key ideas:
- Platforms start with `Rigidbody2D` set to `Static` and collider as trigger.
- On valid player trigger: start a coroutine, wait 1 frame (so bounce already applied), then:
  - Disable the collider (no further support).
  - Switch `bodyType` to `Dynamic`, set `gravityScale`, clear constraints.
  - Optionally nudge `linearVelocity.y` slightly negative so they start falling immediately.
- When despawned and pooled, reset to `Static` and zero velocities before reuse.

### `PlatformSpawner.cs` (Layered spawning + pooling)
Purpose: Continuously fills space above the camera with safe platform layers and recycles off-screen platforms.
Key ideas:
- Layer band: pick a `baseY` = highestSpawnY + random gap; place 1–3 platforms within `[baseY, baseY + layerThickness]`.
- Non-overlap: approximate platform bounds via half-size and add `sameLayerPadding`; reject candidates that overlap already-placed positions in the layer.
- X placement: random between camera edges, padded so platforms never clip.
- Variant selection: `brokenChance` chooses normal vs. broken prefab.
- Pools: separate queues for normal/broken; active list holds both; despawn when below camera by a padding.
- Safety: fallback place if a layer cannot find positions.

### `CameraFollow2D.cs` (Vertical follow)
Purpose: Smoothly move the camera to follow the player upward while optionally refusing to look down.
Key ideas:
- Record highest Y seen and clamp the camera’s target Y to this value when “never look down” is enabled.
- Smooth damping avoids jitter; X is locked for a vertical game.

### `PlayerHeightReporter.cs` (Score feed + death check)
Purpose: Reports the player’s new max Y to the logic layer; detects when the player has fallen below the screen and triggers game over.
Key ideas:
- Compare current Y to `maxY` each frame; call `RegisterHeight`.
- Compute camera bottom and compare with a padding to decide death.

### `DoodleLogic.cs` (Score, high score, game over)
Purpose: Centralizes UI state and high score persistence.
Key ideas:
- `RegisterHeight(y)`: floor and display current score; update high score in memory and UI.
- `GameOver()`: show panel, persist best to `PlayerPrefs`, optionally pause with `Time.timeScale = 0`.
- `Restart()`: reload active scene, resume time.

---

## Data and Tunables

- Bounce: per-platform bounce speed.
- Spawner: `minVerticalGap`, `maxVerticalGap`, `layerThickness`, `minPlatforms`, `maxPlatforms`, `sameLayerPadding`, `spawnAhead`, `despawnPadding`, `brokenChance`.
- Camera: `smoothTime`, `neverLookDown`.
- Logic UI labels: optional “Score: ”, “High Score: ” prefixes.

---

## Interactions (high level flow)

1. Player moves horizontally each physics step; gravity and bounce drive vertical motion.
2. On platform trigger while falling, player receives upward velocity.
3. Broken platform, after a valid bounce, disables its collider and falls under gravity.
4. Camera follows upward; spawner maintains a buffer of layers above the view.
5. Reporter sends new max height to logic; logic updates score/high score.
6. If the player drops below view, logic shows Game Over and awaits restart.

---

## Extensibility Ideas

- Moving platforms, springs, power-ups.
- Hazard platforms (spikes, one-way, slippery).
- Parallax backgrounds, particles, sound cues.
- Difficulty curves via gap ranges and brokenChance ramps.
- Save multiple stats (runs, best streaks) alongside high score.
