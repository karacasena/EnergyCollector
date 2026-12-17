# Energy Collector

A simple 3D collecting game made with basic cubes. The player moves a cube with the arrow keys (or WASD).
Traps reduce the player's energy and fruits restore it. When energy reaches 0, the player can no longer move.

## Roles
- **Main character** = `PlayerController` (the cube the player moves with the keyboard)
- **Protected value** = `Energy` (always between 0 and maxEnergy, with `IsAlive` as a calculated property)
- **Decreases it** = `Trap` (removes energy on contact)
- **Increases it** = `Fruit` (adds energy when collected)
- **Data class** = `Collectible(name, points)` (created with `new` inside `Fruit`)
