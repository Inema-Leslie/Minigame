# Minigame

A 2D platformer built in Unity 6 (C#) where a frog collects bugs for points while avoiding a snake enemy and managing a limited energy resource. Built as a demonstration of core OOP principles, design patterns, and algorithmic thinking in a real, playable Unity project.


## Gameplay

Move the frog left and right, jump between platforms, and collect bugs scattered across the level. Energy drains as you move and slowly regenerates over time. Touching the snake deals damage. When energy hits zero, the round ends automatically, your score is added to a ranked leaderboard, and a Game Over screen appears.

The frog also moves differently depending on the terrain — normal speed on grass, faster on stone ground — powered by a swappable movement strategy.

---

## Tech Stack

- Unity 6
- C#
- Unity's new Input System
- TextMeshPro (UI)

---

## Part 1 — OOP Principles

### Encapsulation
Internal state is protected behind access modifiers, exposed only through controlled methods and properties.



### Abstraction
Interfaces expose *what* a class can do without revealing *how* — `ICollectible` declares `Collect()`, and each collectible type implements it differently.



### Inheritance
`Player` and `Wasp` both inherit shared state and behavior from the abstract `Character` base class.


### Polymorphism
The same method (`Move()`) behaves completely differently depending on the actual object — `Player` reads input and drains energy, `Wasp` does nothing at all. This is **method overriding**, made possible by `virtual`/`override` on an inherited method with the same name and parameters.

Overriding is used throughout the project; overloading (same method name, different parameters, resolved at compile time) was considered but isn't currently needed by the gameplay logic.

### How the principles work together
- **Encapsulation** protects internal state, so an internal change (like how energy regenerates) can't silently break another class relying on the public interface.
- **Abstraction** defines that public interface — the contract encapsulation protects and polymorphism depends on.
- **Inheritance** lets related classes (`Player`, `Wasp`) share and reuse a base class's resources instead of duplicating them.
- **Polymorphism** is what makes abstraction and inheritance pay off — the same call resolves differently depending on the object behind it.

---

## Part 2 — Design Patterns

Three patterns were chosen because each solves a real, recurring problem encountered while building the game.

### Singleton — `GameManager`
Guarantees exactly one authoritative source for score and round history, reachable from anywhere via `GameManager.Instance`.

Without this, `Bug.cs` would need a direct reference to a specific `Player` or score-tracking object. The Singleton lets any script call `GameManager.Instance.AddScore()` without being handed a reference first.

### Observer — `GameEvents`
A static hub of C# events decouples systems that raise events (`GameManager`, `EnergySystem`) from systems that react to them (`UIManager`), with no direct references between them.


This made it possible to add the Game Over panel and leaderboard display late in development — `UIManager` simply subscribed to one more event, with zero changes to any gameplay script.

### Strategy — `IMovementStrategy`
The frog's movement behavior is swapped at runtime depending on terrain — normal on grass, faster on stone — without any `if/else` terrain checks inside the movement code itself.


`Player` holds a reference to the interface, not a specific class, and swaps the concrete strategy object when entering a tagged trigger zone (`Ground` / `StoneGround`).

---

## Part 3 — Class Structure

`Character` (abstract) is the root of every actor in the game, owning shared state (`health`, `moveSpeed`) and declaring `Move()`. `Player` and `Wasp` both extend it. `Player` additionally composes an `IMovementStrategy` and an `EnergySystem` component. `GameManager` coordinates score and round history as a Singleton. `GameEvents` is the static Observer hub connecting gameplay systems to `UIManager`.

Interfaces used: `IDamageable` (implemented by `Character`), `ICollectible` (implemented by `Bug`), `IMovementStrategy` (implemented by `GroundMoveStrategy` / `BouncyMoveStrategy`).

---

## Part 4 — Algorithms

Two algorithms drive real gameplay decisions rather than simple control flow.

### 1. Energy Resource Optimization
**Problem:** the player needs a limited resource that creates pressure and a natural end condition for each round.

**How it works:**
- Energy starts at a maximum value.
- Every successful move drains a fixed amount, on a cooldown (not every frame).
- Energy regenerates a small amount on a separate timer, even while standing still.
- Hitting zero energy immediately ends the round and shows Game Over.


**Complexity:** O(1) per call — constant time regardless of level size or session length.

### 2. Leaderboard Sorting
**Problem:** scores need to be displayed ranked highest-to-lowest, not just in the order rounds were played.

**How it works:**
- When a round ends, the score is added to a running list of session scores.
- The full list is sorted in descending order.
- The sorted list is broadcast via `GameEvents` so the UI can display it without `GameManager` needing to know how.



**Complexity:** `List<T>.Sort()` runs in O(n log n) for n scores. Since the list only grows by one entry per round, this stays cheap for any realistic session length, even though re-sorting the whole list each time is less efficient than inserting into an already-sorted position.

**How the two connect:** energy depletion is what actually triggers the sort — `EnergySystem` calls `GameManager.EndRound()` the moment energy reaches zero, so the two algorithms are linked through one real gameplay sequence rather than being separate demos.
How to Run


Clone the repo


bash   git clone https://github.com/Inema-Leslie/Minigame.git


Open in Unity Hub

Click Add → select the cloned project folder



Open the scene

In the Project window, go to Assets/Scenes/ and open the main scene (SampleScene)



Press Play

Use A/D or Left/Right arrow keys to move
Press Space to jump
Walk into bugs to collect them, avoid the snake, and watch your energy bar — when it runs out, the round ends automatically and your score is added to the leaderboard
