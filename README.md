# Portal Pool

**Two pool tables. Every pocket is a portal to the other one.**

A local 2-player pool game in Unity, made as my miniproject for *Programming of 3D Interactive Worlds* (Medialogy, MED3, 2026). So basically, it's pool, but doubled: two tables sit next to each other and all the pockets are connected by portals, so balls get beamed back and forth between the tables. Red vs. Blue, one PC, one mouse.

<p align="center"><img src="Docs/poster.jpg" alt="Portal Pool poster" width="420"></p>

---

## How to play

| | Red team | Blue team |
|---|---|---|
| Cue ball | White | Black |
| Balls | Red | Blue |

**Shooting:** click on your cue ball, drag the mouse **backwards** (like pulling back a cue) and let go. The further you pull, the harder the shot. The line shows where the ball is going.

**Camera:**

| Input | What it does |
|---|---|
| Hold **middle mouse** + move | Orbit around the table |
| **Scroll** | Zoom in / out |
| Hold **right mouse** + move | Slide the camera along the floor (to look at the other table) |

**The portals:**
- A ball that drops into a pocket **on its own table** gets teleported to the partner pocket on the other table.
- Get one of your balls into the **other team's** pockets on your own shot (**attack**) and you score a point. The ball leaves the game.
- If the other team knocks your ball into their pocket, it doesn't count. It gets sent straight back home (**defend**).
- Cue balls can never score; they always teleport.

The score is shown in the room on a TextMeshPro canvas.

---

## Opening the project

1. Clone the repo:
   ```
   git clone https://github.com/photosislandi-max/portal-pool.git
   ```
2. Open the folder in **Unity 6000.3.6f1** (Unity 6.3) via Unity Hub. The first import takes a minute, because Unity rebuilds the `Library` folder.
3. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

Built with the **Universal Render Pipeline (URP)** and the new **Input System** package (no old Input Manager).

---

## Project structure

| Path | What's in it |
|---|---|
| `Assets/Scripts/` | All the game code (see below) |
| `Assets/Scenes/SampleScene.unity` | The game scene: room, both tables, balls, portals, camera, score UI |
| `Assets/Materials/Shaders/` | `PortalShader.shadergraph` (the swirling portals) and `FireShader.shadergraph` (an experiment, not used) |
| `Assets/Materials/PhysicsMaterials/` | Physics materials for the balls, cloth and rails |
| `Assets/Particle System/` | The particle spray prefab used by the portals |
| `Assets/3D Models/` | The pool table and the restaurant/room assets |
| `Docs/` | The poster (for this README) |

---

## The scripts

Every script starts with a short summary, and the two maths-heavy ones explain the maths step by step in the comments.

| Script | What it does | Course topics |
|---|---|---|
| [`CueBall.cs`](Assets/Scripts/CueBall.cs) | Click, drag back and release to shoot. Draws the aim line. | Raycasting, screen → world space, ray–plane intersection, vectors, forces |
| [`PortalBall.cs`](Assets/Scripts/PortalBall.cs) | Sits on every ball and decides what happens in a portal: teleport, score, or get sent home. Does the teleport. | Collision detection & response, vectors, coordinate systems |
| [`Portal.cs`](Assets/Scripts/Portal.cs) | Sits on every pocket. Knows its table and partner, has an exit cooldown, glows and sprays particles when a ball passes. | Triggers, materials/shaders, particles, coroutines |
| [`CameraOrbit.cs`](Assets/Scripts/CameraOrbit.cs) | Orbit, zoom and pan camera. | Interactive camera, rotation around a point, quaternions |
| [`ScoreManager.cs`](Assets/Scripts/ScoreManager.cs) | Holds the Red and Blue scores. | Static data |
| [`ScoreUI.cs`](Assets/Scripts/ScoreUI.cs) | Writes the score into the TextMeshPro text every frame. | 2D UI in a 3D world |
| [`TurnManager.cs`](Assets/Scripts/TurnManager.cs) | Remembers which team shot last (used for attack vs. defend). | Game state |
| [`Team.cs`](Assets/Scripts/Team.cs) | The `Red` / `Blue` / `Cue` enum shared by balls and portals. | |

### The maths, in short

**Aiming the shot (`CueBall.cs`):**
- `Camera.ScreenPointToRay` turns the 2D mouse position into a 3D ray, with origin **o** and direction **d**. It's basically the rendering pipeline run backwards.
- The ray is intersected with a flat plane through the ball: **t = n · (p₀ − o) / (n · d)**, so the point on the table is **o + t·d**.
- The point is mirrored through the ball (**2s − p**), so you pull back to shoot forwards.
- The force is **clamp(distance · multiplier, 0, max)** along the normalized direction, applied as an impulse (**Δv = J / m**).

**The teleport (`PortalBall.cs`):**
- The ball's velocity is flattened onto the table and split into speed **|v|** and direction **v / |v|**.
- The direction is flipped (**−v̂**) and the speed is kept at a minimum "portal magic" exit speed.
- The ball is moved to the partner portal and the two are put back together as the new velocity.
- This works in world space because both tables face the same way. A freely placed or rotated portal would need `InverseTransformDirection` / `TransformDirection` to go through each portal's local space.

**The portal shader:** UVs are twirled and rotated over time, offset by gradient noise remapped to −1…1, then tinted per table with an exposed base colour and emission. `Portal.cs` boosts the emission with a lerp when a ball passes through.

---

## Not done (yet)

The core game works, but these were planned and didn't make it in:
- **Win condition:** first to 6 points.
- **Proper turns:** right now both players can shoot any time. The plan was a turn system using the observer pattern.
- **Shop:** buyable ramps, walls and extra portals.
- **Special balls:** fire, quick, wall and golden ball. The fire ball shader was started but not used.
- **Portals in local space**, so they could be placed and rotated anywhere.

---

## Credits

- **Room / restaurant assets:** [KayKit Restaurant Bits](https://kaylousberg.itch.io/restaurant-bits) by Kay Lousberg (CC0).
- **Pool table:** PS1-style pool table model, downloaded online.
- **Music & sound:** *Acid Jazz Cocktail Bar* by Alex Morgan, *Billiard Sound 02* by alex_jauk, and a cocktail bar ambience track (free sound library downloads).
- **Sky background:** evening sky cloud illustration, downloaded online.
- **Poster, game design & scene:** me.

## AI use

I used AI (Claude) as a tutor and sparring partner. For the cue ball script and the portal shader, it mostly asked me questions and pointed me to the Unity docs, and I wrote the code and built the shader graph myself. The game design and architecture were my decisions, talked through with the AI. The camera script and the portal/score scripts were written by the AI from my descriptions, and I tested, tweaked and extended them (for example the portal particles). The AI also helped with debugging, and it wrote the code comments and summaries based on my explanations. The full breakdown is in the time log handed in with the project.

---

*Willum Jans Islandi · Medialogy MED3 · 2026*
