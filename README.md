# Unity 2D Platformer Starter (AI Assisted)

This workspace now contains a complete script foundation for a 2D platformer in Unity.

## Instant playable mode

You can now press Play in an empty scene and the game is auto-generated at runtime.

- No manual scene wiring is required for a first playable build.
- No external sprite assets are required.
- The auto-bootstrap script is at Assets/Scripts/Bootstrap/AutoPlatformerRuntimeBootstrap.cs.
- Main menu overlay with level selection is generated automatically.
- Progress and best-time records are saved via PlayerPrefs.

Controls:

- A / D or Left / Right: move
- Space: jump
- Esc: open or close the main menu
- Collect all coins and reach the green goal pillar to win

## What is included

- Player movement with jump buffering and coyote time
- Lives, respawn, checkpoints, and hazard damage
- Coin collection and level goal logic
- Enemy patrol with optional stomp defeat
- Moving platforms and camera follow
- TextMeshPro HUD with timer and best-time
- Main menu + level selection (3 levels)
- Runtime sprite motion animations (player, enemies, coins)

## Folder layout

- Assets/Scripts/Core
- Assets/Scripts/Player
- Assets/Scripts/Enemies
- Assets/Scripts/World
- Assets/Scripts/Collectibles
- Assets/Scripts/UI
- docs

## Quick setup in Unity

1. Open Unity Hub and create a new project using the 2D (Built-In Render Pipeline) template.
2. Use Unity 2021.3 LTS or newer.
3. Copy this workspace folder into the Unity project root, or copy only the Assets/Scripts and docs folders into your project.
4. Create a scene named Main.

## Scene setup checklist

1. Ground layer
- Add a layer named Ground.
- Assign all floor/tilemap colliders to Ground.

2. GameManager
- Create an empty object named GameManager.
- Add the GameManager script.
- Optionally set nextSceneName for multi-level flow.

3. Player
- Create a player object with SpriteRenderer, Rigidbody2D, CapsuleCollider2D.
- Add PlayerController2D and PlayerLife scripts.
- In PlayerController2D, set groundLayer to Ground.
- Optional: add a child transform named GroundCheck and assign it.

4. Camera
- Add CameraFollow2D to Main Camera.
- Assign player transform to target.

5. Coins and goal
- Create coin prefabs with trigger colliders and CoinCollectible.
- Create a goal object with trigger collider and LevelGoal.

6. Hazards and checkpoints
- Add DamageZone to spikes, lava, etc.
- Add Checkpoint to checkpoint objects (trigger collider).

7. Enemy
- Add EnemyPatrol2D to enemy object.
- Set two waypoint transforms for pointA and pointB.
- Ensure enemy and player have colliders for collision events.

8. Moving platform
- Add MovingPlatform2D and define pointA/pointB transforms.

9. UI
- Create a Canvas with Text labels for coins and lives.
- Add win panel and lose panel.
- Add buttons for restart and next level.
- Add HUDController to a UI object and wire references.

## Input mapping

Scripts use legacy input axes:

- Horizontal
- Jump

These are available by default in Unity Input Manager. If you use the new Input System package, adapt PlayerController2D input reads.

## Suggested next features

- Wall jump and dash
- Enemy ranged attacks
- Save/load checkpoints
- Add real sprite sheets and Animator controllers
- Sound effects and background music

## AI assistance workflow

See docs/AI_ASSIST_PROMPTS.md for concrete prompts you can use with GitHub Copilot Chat while building this game.
