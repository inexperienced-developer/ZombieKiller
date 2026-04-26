# Survivor Spawner

**Epic:** 1 -- Core Survivor Gameplay Slice
**Story:** RFTC2-2 (1.1.1 Ground Locomotion -- Walk, Run, Crouch)
**Status:** Implemented
**Last updated:** 2026-04-25

## Design Intent

A scene-side bridge between [Survivor Spawn Anchor](survivor-spawn-anchor.md) (the marker that says "spawn here") and the Player prefab (the thing being spawned). The anchor and the prefab don't know about each other; the spawner is what wires them together at scene start.

Single responsibility: on `Start`, find the first `SurvivorSpawnAnchor` in the active scene and `Instantiate` the assigned player prefab at that anchor's position and rotation. That's it. No pooling, no fade-in, no respawn logic, no team configuration -- those are separate stories.

The component is intentionally small because the long-term spawn flow (crescendo respawn closets, safe-room re-entry, split-screen multi-player spawns) belongs to systems that don't exist yet. This component exists so the sandbox map can have a player at all without hand-placing the prefab in every test scene.

## How It Works

Place a single `SurvivorSpawner` GameObject in the scene (it has no transform requirement -- the spawn position comes from the anchor, not from the spawner). Drag the Player prefab into the `_playerPrefab` Inspector field.

On `Start`:

1. If `_playerPrefab` is null, log an error naming the spawner GameObject and return. No throw.
2. Look up the first `SurvivorSpawnAnchor` via `FindFirstObjectByType<SurvivorSpawnAnchor>()`. If none exists, log an error and return. No throw.
3. `Instantiate(_playerPrefab, anchor.SpawnPosition, anchor.SpawnRotation)`.

`Start` runs once per scene load, so a `SceneManager.LoadScene` reload (e.g., the F5 dev hotkey from [Scene Restart Trigger](restart-trigger.md)) re-instantiates the player at the anchor cleanly.

### Why "first" anchor

Deterministic by construction (`FindFirstObjectByType` returns the first match Unity's lookup yields). The sandbox has exactly one anchor today, so "first" and "only" are the same. When co-op or split-screen lands, the spawner will need a multi-anchor selection strategy (team role tag, player index, offset pattern from a single anchor) -- that's deferred until a feature actually needs it.

### Why error-and-bail, not throw

Spawn failure is a content/setup problem, not a logic bug -- a designer forgot to drop an anchor, or hasn't wired up the prefab field yet. Throwing would halt scene execution and obscure the cause; a `Debug.LogError` lands in the console with the GameObject name so the designer can fix it without a stack trace.

## Technical Implementation

### Key Class

| Class | Responsibility | Path |
|-------|----------------|------|
| `SurvivorSpawner` | On Start, instantiate the assigned player prefab at the first SurvivorSpawnAnchor in the scene | `Assets/Scripts/Runtime/Player/SurvivorSpawner.cs` |

### Configuration

| Field | Default | Purpose |
|-------|---------|---------|
| `_playerPrefab` | null (required) | The Player prefab to instantiate. Logs an error and bails if unassigned. |

### Failure Modes

| Condition | Behavior |
|-----------|----------|
| `_playerPrefab` unassigned | `Debug.LogError`, no instantiation, no throw |
| No `SurvivorSpawnAnchor` in scene | `Debug.LogError`, no instantiation, no throw |
| Multiple anchors | First one returned by Unity's lookup is used; others ignored silently |

## Integration Points

- **Depends on:** [Survivor Spawn Anchor](survivor-spawn-anchor.md) for the spawn position/rotation.
- **Consumed by:** nothing -- standalone scene component.
- **Spawns:** the Player prefab (which carries [SurvivorLocomotion](survivor-locomotion.md), [SurvivorLook](survivor-look.md), and [PlayerInput](input-channel.md) -- see the prefab assembly checklist in the locomotion doc).
- **Plays nicely with:** F5 scene reload via [Scene Restart Trigger](restart-trigger.md). Each reload re-runs `Start`, re-spawning the player.

## Test Coverage

PlayMode tests at `Assets/Scripts/Tests/PlayMode/Player/SurvivorSpawnerTests.cs`:

- `OnStart_SpawnsPlayerAtFirstAnchorPositionAndRotation` -- happy path, exact position/rotation match.
- `MultipleAnchors_UsesFirstFound` -- deterministic single spawn even with multiple anchors present.
- `NoAnchorInScene_LogsErrorAndDoesNotSpawn` -- error log + no instantiation, no throw.
- `NullPrefab_LogsErrorAndDoesNotSpawn` -- error log + no instantiation, no throw.

Integration coverage with the spawned controller lives in `Assets/Scripts/Tests/PlayMode/Player/Locomotion/SurvivorLocomotionIntegrationTests.cs`.

Human-verified in the editor:
- Press Play in `00-Sandbox.unity`; the player appears at the anchor with the correct facing.
- Press F5; the player reloads at the anchor (scene reset path).

## Open Questions / Future Work

- **Multi-anchor selection.** When co-op (Epic 9) or split-screen (Epic 8) lands, the "first anchor" rule needs to extend to a per-player anchor lookup or a single-anchor offset pattern. Defer until a feature actually needs it -- premature generalization here would obscure the simple sandbox case.
- **Crescendo / safe-room respawn.** Long-term, respawning closets and safe-room re-entry will be their own systems with their own spawn rules. This component is for the initial scene-start spawn only.
- **Object pooling.** Single-spawn-on-Start doesn't need a pool. Crescendo respawns might.
- **Spawn fade / cinematic camera.** Out of scope for grey-box; layer on when art is in.
