# Combat slice — where it stands and what comes next

Handoff note. Written 2026-09-02, at the end of the session that built the combat
vertical slice. Read [game-vision.md](game-vision.md) first: this is a **roguelike
ARPG**, not a survivors-like, whatever the repo name says.

## Where we are

Branch `feat/combat`, cut from `feat/collisions` (which carries the circle
collision + uniform-grid broad phase). Uncommitted at the time of writing.

```bash
dotnet run --project src/DungeonSurvivors.Game          # the demo — WASD, Space
dotnet run --project tests/DungeonSurvivors.Engine.Tests # 30 tests, not in the .slnx
```

### What was added

**Engine**

- `Worlds/ECS/Commands/EntityCommandBuffer.cs` — deferred create/destroy, reached
  through `World.Commands`, played back by `EngineLoop` **after every stage**.
  Component values live in per-type lists, so recording does not box.
- `Lifetimes/` — `Lifetime` component + system. Hitboxes and projectiles die by it.
- `Rendering/Cameras/CameraFollow{,System}.cs` — exponential smoothing, framerate
  independent.
- `Tiles/` — the map as plain data. `TileMap` is one flat array of ids plus the
  grid/world translation; `TileSet` says what an id *means* (solid, colour, an
  optional sprite for when there is tile art). `TileCollisionSystem` keeps circular
  bodies out of solid cells by testing the handful of cells under each body rather
  than turning walls into entities, and ignores the surfaces a tile shares with a
  solid neighbour — otherwise a body sliding along a wall catches on every seam
  between cells. `TileMapRenderSystem` draws only what a camera can see, culling
  against the new `CameraBounds` component that `CameraBoundsSystem` fills in after
  the camera has moved. Render systems are handed the world and a command queue and
  nothing else, so the visible rectangle has to already be in the world.

**Art pipeline**

- `spriteimport` gained a third input mode: the character generator's packed sheet
  plus its sidecar `.json`. It slices the sheet, names rotation frames
  `rotation_<direction>`, builds each animation row into a clip, and repacks.
  `--rename "Full Sprint=Run"` maps the generator's prompt-derived names onto stable
  ones, and `--no-loop Attack` keeps one-shots from looping.
- `SpriteRenderer.FlipX` (threaded through `DrawSpriteCommand` -> `IRenderer` ->
  the Raylib backend, which mirrors via a negative source width). Directional art
  is authored for one side only; flipping is what covers the other.

**Game** — in `Combat/`, `Player/`, `Enemies/`

- A **shared** attack state machine (`AttackSystem`): windup → active → recovery →
  cooldown. Player and enemies run the same code; they differ only in what sets
  `AttackState.Requested` and in the layers their weapon stamps on the hitbox.
- A swing is an entity: `CircleCollider` + `Sensor` + `Lifetime` + `AttackHitbox`,
  spawned at `Facing * Reach` and left there — the swing lands where it was aimed.
- `AttackHitSystem` reads `ContactEvent`, resolves damage, knockback, i-frames and
  stagger. `DeathSystem` destroys the dead through the command buffer.
- `CombatDebugRenderSystem` — collider outlines, health bars, phase rings, and a
  preview of where a wind-up is about to land. This is a tuning instrument; keep it.
- `CharacterArt` + `CharacterAnimationSystem` — stills per facing, run cycle while
  moving (paced by actual speed), swing while committed (stretched to fit
  windup + active + recovery, so retuning a weapon re-times its animation).
- `Maps/` — `IMapGenerator` is the seam: hand-authored ASCII, a Tiled export and
  the procedural one all come out as the same `TileMap`, and nothing downstream can
  tell which was used. `RoomsAndCorridorsGenerator` is the one implementation —
  rooms placed by rejection sampling, re-chained to their nearest neighbour, joined
  by two-cell L corridors. Pure function of its seed. `CombatDemoSystem` generates a
  fresh dungeon on every restart and spawns enemies as room-sized packs away from
  the player, and `ArenaBoundsSystem` is gone: the walls are real now.

### Art coverage, and where it is thin

The two characters (`warrior` = player, `zombie` = enemy) ship 8 rotation stills,
one attack clip, and run cycles for **south, south-east and east only**. Mirroring
covers south-west and west. The three northward facings have no run art and fall
back to the east cycle — a side-on run, which reads as movement without
contradicting the direction the way a south-facing one would. The attack exists
south-only and plays whichever way the character is aiming.

Fixing either properly means more exports from the generator, not more code.

### Verified, not assumed

- Command buffer: destroying **immediately** from inside a query leaves 3 of 6
  bodies alive when 4 should have died — one corpse walks away. Buffered leaves
  exactly the right 2. This is a test now.
- Enemy → player: `100 → 88 → 64 → 52 → 40 → 16 → 4 → death`. Every hit exactly
  12, the weapon's damage. No multi-hit across the active window.
- Player → enemies: `10 → 9 → 8 → 7 → 6`, three sword hits each.
- Death → command-buffer destroy → respawn at full health with a fresh wave.
- Map: 200 seeds generated, and in every one a flood fill from the player's start
  reaches **every** carved cell. No room a pack can spawn in and the player cannot
  walk to. 9-17 rooms per map, 30-44% of it floor.
- Seams: drop the internal-surface rule and a body sliding 120 units along a flat
  wall is shoved 2.3 units off course by the cell boundaries; with it, exactly zero.
  This is a test now.

**Not verified:** `PlayerInputSystem`'s keyboard read. Automation could not drive
it (see gotchas), so the first human to press Space is the first real test of it.

## Next, in order

### 1. Play it and tune. This is a gate, not a formality

Nobody has felt this yet, and feel is the entire reason combat was built before
rooms or loot. Judge: is the enemy's 0.45s wind-up long enough to react to? Is the
player's 0.10s windup + 0.16s recovery committed or sluggish? Is 260 knockback
satisfying or floaty?

All of it is numbers in `Sword()` and `Claw()` in `Combat/CombatDemoSystem.cs`.
Retuning is editing a struct — that is exactly why timing is data and never lives
in an animation.

### 2. The dodge — the missing half of the combat conversation

**Do this before rooms.** Right now enemies telegraph but the player has no answer
to a telegraph except walking backwards, so the wind-up is not really asking a
question. An ARPG's exchange is telegraph → commit to a defensive action → punish
the recovery. The telegraph and the punish exist; the middle does not.

The machinery is already there: a phase state shaped like `AttackState`, a burst of
velocity along `Facing`, `Invulnerability` set for the duration, a cooldown. Roughly
40 lines. It also makes the enemy timings *mean* something, which feeds straight
back into step 1.

### 3. Rooms — half of it exists now

The **map** is done: a real tile dungeon with walls you cannot walk through, a new
layout every restart, packs waiting in rooms rather than scattered across a window.
What is missing is what makes it a *run* — a clear condition (last enemy dies →
exit opens) and a transition to the next floor. That is where death starts to cost
something; right now it costs a respawn and a new dungeon, which is not a price.

Worth doing at the same time: the enemies walk straight at you and let the walls
sort it out, which reads as stupid the moment one gets stuck on a corner. A room
is small enough that a flow field over the tile grid — one pass per frame from the
player, every enemy just reading the downhill direction — is cheaper than any
per-enemy pathfinding and is the natural thing to build on a grid that now exists.

It also forces **text rendering**: a room counter and a death screen are the minimum
readable state, and `IRenderer` still has no `DrawText` — only the hardcoded
`DrawFrameRate`. A `DrawTextCommand` plus a screen-space pass outside `BeginCamera`
would also let `DrawFrameRate` stop being a special case.

## Known debt, deliberately deferred

- **`Query.ForEach` arities.** Only 2 and 3 components, and it never hands you the
  `Entity`. Every combat system therefore falls back to the `EntityRef` enumerator,
  where each `.Get<T>()` costs a `Type` dictionary lookup plus an entity-location
  lookup — the slow path, throwing away the archetype layout. Correct and fast
  enough for tens of enemies; not for thousands. Add more arities plus an
  `Entity`-carrying overload before growing pack sizes.
- **No singleton support** on this lineage, so `EnemyAiSystem` finds the player with
  a query every frame.
- **~2 frames from active window to damage.** Inherent in the double-buffered event
  stream: `FixedUpdate` emits the contact, it commits at frame end, the hit system
  reads it the frame after. ~33ms, fine for melee. A contact raised in a hitbox's
  final step is dropped, because the hitbox is gone when it is read.
- **Entity creation still walks archetypes one component at a time.** The command
  buffer knows the full component set before it applies anything, so it could create
  directly in the final archetype — one insert instead of N row copies. Not done.

## Gotchas that will cost you an hour otherwise

- `DungeonSurvivors.Game.csproj` excludes `Systems/**`, `Scenes/**` and
  `Components.cs` from `Compile`. New Game code placed there **silently does not
  build** — the compiler reports a missing namespace, not a missing file. Combat
  code lives in `Combat/`, `Player/`, `Enemies/` for this reason.
- **SendKeys cannot drive the game.** Raylib polls hardware state through GLFW and
  ignores posted window messages. To exercise input from a script, force the state
  in code instead.
- Structural changes (create / destroy / add / remove component) from inside a query
  must go through `World.Commands`. Writing a value into a component the entity
  already has is *not* structural and stays direct.
- `tests/DungeonSurvivors.Engine.Tests` is not in `DungeonSurvivors.slnx`, so a
  solution build does not run it. `tests/DungeonSurvivors.Game.Tests` is an empty
  bin/obj shell — there is no Game-side test project, which is why
  `AttackHitbox.TryMarkHit` has no unit test despite being the most bug-prone logic
  in the slice.
