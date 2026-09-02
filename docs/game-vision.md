# What this game is

## THIS IS NOT A SURVIVORS-TYPE GAME

Not Vampire Survivors, not Brotato, not a horde-survival auto-battler. No
auto-firing weapons, no "survive 20 minutes against a rising tide", no
kill-everything-on-screen power fantasy as the core loop.

The repository is named `dungeon-survivors`, which is misleading. Ignore the
name; it predates the direction.

## IT IS A ROGUELIKE ARPG

Roguelike: runs, procedural levels, permadeath, meaningful per-run variation.
ARPG: deliberate real-time combat with directed attacks, character build and
progression, gear and abilities that change how you play rather than just how
fast the numbers go up.

## Why this distinction matters to the code

The two genres pull the engine in different directions, and it is easy to build
the wrong one by accident:

- **Entity counts.** A survivors game needs thousands of trivial enemies and
  optimizes for crowd throughput. A roguelike ARPG needs tens of enemies that
  each behave well — individual AI, telegraphed attacks, positioning. Broad-phase
  scale is not the bottleneck; per-entity behaviour quality is.
- **Combat model.** Contact damage on overlap is a survivors mechanic. An ARPG
  needs attacks as first-class things: hitboxes active for a window, attack
  states, i-frames, knockback, cooldowns, telegraphs.
- **Level structure.** Not an open arena with spawn rings. Procedurally generated
  dungeons — rooms, connections, doors, encounters placed per room.
- **Progression.** Persistent character build within a run (skills, gear,
  affixes) rather than a stack of random on-pickup modifiers.

## Status

Genre is settled. Specific systems (class design, skill model, loot rules, run
structure) are not yet decided and should not be assumed from this document.
