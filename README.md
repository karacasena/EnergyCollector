# Energy Collector

A simple 3D collecting game made with basic cubes. The player moves a cube with the arrow keys (or WASD).
Traps reduce the player's energy, fruits restore it and poison cuts it in half. When energy reaches 0, the player can no longer move.

## Step 1 Roles
- **Main character** = `PlayerController` (the cube the player moves with the keyboard)
- **Protected value** = `Energy` (always between 0 and maxEnergy, with `IsAlive` as a calculated property)
- **Decreases it** = `Trap` (removes energy on contact)
- **Increases it** = `Fruit` (adds energy when collected)
- **Data class** = `Collectible(name, points)` (created with `new` inside `Fruit`)

## Step 2 Inheritance
- **Base class** = `Interactable` (contains the shared touch code: OnTriggerEnter, GetComponent, Destroy)
- **Virtual method** = `protected virtual void Apply(PlayerController player)`
- **Child classes** = `Trap`, `Fruit`, `Poison` (each overrides `Apply` and does something different)
- `amount` is `protected` so the children can use it
- Children call `base.Apply(player)` to add the parent's log message
