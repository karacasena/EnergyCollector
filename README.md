# Energy Collector

A simple 3D collecting game made in Unity (2022.3.62f3) with basic shapes.

You move the player on a plane and collect fruits. Every fruit gives **20 points** and some energy.
Red traps move left and right and take 20 energy. Poison cuts your energy in half. The yellow box makes you faster.

- **Win:** collect all 5 fruits (100 points)
- **Lose:** your energy becomes 0

| Key | Action |
|---|---|
| Arrow keys / WASD | Move |
| R | Restart |

**How to run:** open the project in Unity, open `Assets/Scenes/SampleScene.unity` and press Play.

## OOP MAP

All scripts are in `Assets/Scripts/`.

| # | Checklist item | Where (file and class) | Concept from class |
|---|---|---|---|
| 1a | All fields private / protected / `[SerializeField] private` | Every class. Only `amount` and `startPosition` in `Interactable.cs` are `protected`, because the children use them | **Encapsulation** |
| 1b | Properties with a guard in the setter | `PlayerController.cs`: `Energy` (0 to maxEnergy) and `Speed` (0 to maxSpeed). `ScoreBoard.cs`: `Score` (0 to targetScore, private setter) | **Encapsulation, properties** |
| 2 | Normal C# class with a constructor with parameters | `Collectible.cs`: `Collectible(string name, int points)`, created in `Fruit.Awake`. `ScoreBoard.cs`: `ScoreBoard(int targetScore)`, created in `PlayerController.Awake` | **Classes, objects, constructors** |
| 3 | 1 base class and at least 3 child classes | Base: `Interactable.cs`. Children: `Fruit.cs`, `Trap.cs`, `Poison.cs`, `SpeedBoost.cs` | **Inheritance** |
| 4 | Virtual / override method called through a list of the base type | `Interactable.Animate()` is virtual. `Trap`, `Poison` and `SpeedBoost` override it, `Fruit` uses the parent version. Called in `GameManager.Update()` with `foreach` on `List<Interactable>` | **Polymorphism** |
| 5a | Abstract base class with an abstract method | `Interactable.cs`: `public abstract class Interactable`, `protected abstract void Apply(PlayerController player)` | **Abstraction** |
| 5b | 1 interface used in at least 2 classes | `IResettable.cs`: `ResetState()`. Implemented by `PlayerController`, `Interactable` (and its children) and `ScoreBoard`. `GameManager.Restart()` calls it on `List<IResettable>` | **Interface** |
| 6 | At least 6 own classes, no class does everything | 10 classes, see the table below | **Single responsibility** |

## Classes

| Class | Its one job |
|---|---|
| `PlayerController` | Movement, energy and speed of the player |
| `Interactable` (abstract) | Shared touch code of all items |
| `Fruit` | Gives energy and score |
| `Trap` | Takes energy, moves left and right |
| `Poison` | Cuts energy in half |
| `SpeedBoost` | Makes the player faster |
| `Collectible` | Data of one item (name, points) |
| `ScoreBoard` | Keeps the score and the target |
| `GameManager` | Win, lose and restart rules |
| `GameUI` | Shows information on the screen |

There is also one interface (`IResettable`) and one enum (`GameState`: Playing, Won, Lost).

## AI use

This project was made with the help of Claude (AI).
