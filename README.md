# PROJECT HORIZON

A futuristic 2D top-down **1v1 local multiplayer shooter** built in Unity with C#.
Two players share one keyboard and fight in a neon arena. First to win 3 rounds wins the match.

## 1. Tools Used

| Tool | Purpose |

| Unity (2D project) | Game engine, physics, rendering |
| Visual Studio Code | Writing and editing the C# scripts |
| C# | Programming language for all game logic |

---


## 2. How to Play

### Starting
- Press **Enter** or **Space** on the title screen.
- A **3-2-1 countdown** runs before every round. Nobody can move or shoot until it ends.

### Controls

| Action | Player 1 (Cyan) | Player 2 (Magenta) |
|---|---|---|
| Move up | `W` | `Up Arrow` |
| Move down | `S` | `Down Arrow` |
| Move left | `A` | `Left Arrow` |
| Move right | `D` | `Right Arrow` |
| **Shoot** | `Space` | `Right Shift` |

Other keys:
- `R` restarts the whole match at any time.

### Aiming
There is no mouse aiming. Your ship **faces the direction you last moved**, and the white barrel shows where you will shoot. Movement works in 8 directions, including diagonals.

### Rules
- Each player starts every round with **5 HP**, shown as segmented bars at the top of the screen and a small bar above each ship.
- Each bullet that hits an opponent does **1 damage**.
- You cannot hurt yourself with your own bullets.
- Bullets are stopped by walls and cover blocks, so use the cover for protection.
- When a player reaches 0 HP, the other player **wins the round** and scores a point. If both die at the same moment, the round is a **draw** and nobody scores.
- The **first player to win 3 rounds wins the match**.
- After a match ends, press `R` to play again.

### Tips
- Keep moving, because standing still makes you an easy target.
- Use the center cover blocks to break line of sight.
- Your fire rate is limited, so make your shots count.

---

## 3. Features

- Title screen, countdown, round system, scoring, and win screen
- Two-player local multiplayer on one keyboard
- Physics-based movement and collisions (Unity 2D physics)
- Neon sci-fi visuals generated entirely in code, with no imported art
  - glowing players and bullets with light trails
  - spark and explosion particle effects
  - screen shake on hits and kills
- Works with both Unity input systems (the old Input Manager and the new Input System)

---

## 4. Project Files

| File | What it does |
|---|---|
| `GameBootstrap.cs` | Runs automatically on Play. Builds the camera, arena, and players, and generates all sprites in code. |
| `GameManager.cs` | Controls the game state (Title, Countdown, Playing, RoundOver, MatchOver), tracks scores, and draws the HUD and menus. |
| `Player.cs` | Handles movement, facing direction, shooting with a cooldown, health, and taking damage. |
| `Bullet.cs` | Moves the projectile, detects hits on players or walls, applies damage, and cleans itself up. |
| `FxParticle.cs` | Creates small particles that fly outward and fade, used for hits, muzzle flashes, and explosions. |
| `CameraShake.cs` | Shakes the camera for impact effects. |
| `InputHelper.cs` | Reads the keyboard in a way that works on both Unity input systems. |

### How the game flows

```
Title Screen --(Enter/Space)--> Countdown --> Playing --> Round Over
                                    ^                          |
                                    |        (no one has 3 wins yet)
                                    +--------------------------+
                                                               |
                                                  (someone has 3 wins)
                                                               v
                                                          Match Over --(R)--> Countdown
```

---

## 5. Customizing the Game

Easy values to change:

| Setting | File | Default |
|---|---|---|
| Move speed | `Player.cs` -> `speed` | 6 |
| Fire rate (seconds between shots) | `Player.cs` -> `fireCooldown` | 0.3 |
| Bullet speed | `Player.cs` -> `bulletSpeed` | 15 |
| Health per round | `Player.cs` -> `maxHealth` | 5 |
| Rounds needed to win | `GameManager.cs` -> `roundsToWin` | 3 |
| Player colors | `GameBootstrap.cs` -> `Cyan`, `Magenta` | cyan / magenta |
| Controls | `GameBootstrap.cs` -> `MakePlayer(...)` calls in `Init()` | see section 3 |

---

## 6. Troubleshooting

- **Nothing happens when I press keys:** click inside the Game window once so it has focus.
- **Console errors about input:** check Edit > Project Settings > Player > Active Input Handling. "Input Manager (Old)", "Input System Package (New)", or "Both" all work.
- **Game looks cut off:** set the Game window's aspect ratio to **16:9**.
- **Two keys at once don't register:** some keyboards can't register certain key combinations when both players press many keys at the same time. This is a hardware limit called key ghosting.
