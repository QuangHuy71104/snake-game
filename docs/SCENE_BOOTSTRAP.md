# Main Scene Bootstrap

Follow this order once to build a playable first level quickly.

1. Create a tilemap or simple platforms for floor.
2. Mark floor colliders as Ground layer.
3. Create player and assign PlayerController2D + PlayerLife.
4. Create GameManager object with GameManager script.
5. Attach CameraFollow2D to Main Camera and assign player target.
6. Place 8 to 12 coins with CoinCollectible.
7. Place 2 to 3 hazards with DamageZone.
8. Place at least 1 checkpoint object with Checkpoint.
9. Place 1 enemy with EnemyPatrol2D and two waypoint transforms.
10. Place 1 LevelGoal trigger at the end.
11. Build UI and connect HUDController references.
12. Press Play and tune movement numbers in PlayerController2D.

## Debug checklist

- Player cannot jump:
  - Ground layer mask is not set correctly.
  - GroundCheck transform is too high.

- HUD does not update:
  - HUDController references are missing.
  - No GameManager in scene.

- Enemy does not move:
  - pointA and pointB are not assigned.

- Player never takes damage:
  - Collider is not trigger/collision compatible.
  - Player object does not have PlayerLife.
