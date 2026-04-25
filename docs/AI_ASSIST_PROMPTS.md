# AI Prompt Pack for Unity 2D Platformer

Use these prompts directly in Copilot Chat while editing your Unity project.

## Extend movement

Prompt:
Improve my PlayerController2D with variable jump height (short jump when jump key released early), without breaking coyote time and jump buffer.
Return only the script changes.

Prompt:
Add wall slide and wall jump to my existing PlayerController2D.
Keep current movement feel and expose all tuning values in the Inspector.

## Add combat

Prompt:
Create a melee attack system for my 2D platformer player.
Requirements: attack cooldown, attack hitbox, enemy damage, and a simple animation trigger called Attack.
Use clean, reusable C# scripts.

Prompt:
Refactor my enemy scripts so all enemies inherit from a BaseEnemy class with shared health and damage behavior.
Keep current EnemyPatrol2D behavior working.

## Level design helpers

Prompt:
Generate a LevelValidator MonoBehaviour that checks scene setup at runtime and logs warnings for missing references:
- no GameManager
- player missing PlayerLife
- camera missing CameraFollow2D target
- no LevelGoal in scene

Prompt:
Create a one-way platform script for Unity 2D using PlatformEffector2D.
Allow dropping down when pressing Down + Jump.

## UI and progression

Prompt:
Upgrade my HUDController to support TextMeshPro instead of legacy Text, while preserving current behavior.
Provide all required using statements.

Prompt:
Add a level timer and best-time tracking using PlayerPrefs.
Show current time and best time in HUD.

## Quality and architecture

Prompt:
Review my Unity 2D platformer scripts for performance and architecture.
List top 5 risks and provide exact refactoring steps.

Prompt:
Split my gameplay constants into ScriptableObjects (movement, combat, enemy settings) and update scripts to read from those assets.

## Bug-fix prompt template

Prompt:
I have this bug in my Unity 2D platformer:
[describe bug]

Context:
- Unity version: [version]
- Repro steps: [steps]
- Expected: [expected]
- Actual: [actual]

Please:
1. Identify likely root causes.
2. Propose minimal fix first.
3. Provide exact code edits.
4. Add one quick debug strategy to verify the fix.
