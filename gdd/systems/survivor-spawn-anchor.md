# Survivor Spawn Anchor

**Epic:** 1 -- Core Survivor Gameplay Slice
**Story:** RFTC2-42 (1.6.1 Grey-Box Layout with Combat Spaces)
**Status:** Implemented
**Last updated:** 2026-04-18

## Design Intent

A lightweight marker component that declares "the survivor spawns here." It holds no spawn logic -- it only exposes its transform as a spawn position and rotation. The player controller (when it exists) or any future spawning system reads from this component to know where to place survivors when a scene loads or restarts.

Separating "where does the survivor spawn" from "what spawns the survivor" keeps scenes authoring-friendly: a level designer drops the anchor where they want, and the spawning system doesn't need scene-specific configuration.

## How It Works

Place a single `SurvivorSpawnAnchor` GameObject in the scene at the desired spawn location, rotated to face the direction the survivor should look on spawn. In the Scene view, it renders a green wireframe sphere with a forward-facing arrow so designers can see exactly where and which way survivors will spawn.

When the player controller or a scene-load flow needs the spawn point, it calls `FindFirstObjectByType<SurvivorSpawnAnchor>()` and reads `SpawnPosition` and `SpawnRotation`.

### Gizmo

- Green wireframe sphere (radius 0.5 m) at the anchor's position
- A line + arrowhead extending 1.5 m along the anchor's forward vector
- Visible in Scene view whether or not the anchor is selected (uses `OnDrawGizmos`, not `OnDrawGizmosSelected`)

## Technical Implementation

### Key Class

| Class | Responsibility | Path |
|-------|----------------|------|
| `SurvivorSpawnAnchor` | Expose the GameObject's transform as spawn position and rotation; render a Gizmo | `Assets/Scripts/Runtime/Sandbox/SurvivorSpawnAnchor.cs` |

### Public API

| Member | Type | Returns |
|--------|------|---------|
| `SpawnPosition` | `Vector3` (get) | `transform.position` |
| `SpawnRotation` | `Quaternion` (get) | `transform.rotation` |

### Usage Pattern

```csharp
SurvivorSpawnAnchor anchor = Object.FindFirstObjectByType<SurvivorSpawnAnchor>();
if (anchor != null)
{
    playerController.transform.SetPositionAndRotation(anchor.SpawnPosition, anchor.SpawnRotation);
}
```

## Integration Points

- **Consumed by:** (future) player controller on scene start, (future) team spawn system for multi-survivor placement.
- **Depends on:** nothing.

## Test Coverage

EditMode tests at `Assets/Scripts/Tests/EditMode/Sandbox/SurvivorSpawnAnchorTests.cs`:

- `SpawnPosition_Default_ReturnsTransformPosition`
- `SpawnRotation_Default_ReturnsTransformRotation`
- `SpawnPosition_AfterMove_ReflectsNewPosition`
- `FindSpawnAnchor_NoneInScene_ReturnsNull`

Human-verified in the editor:
- Gizmo visibility (selected and deselected)
- Gizmo orientation matches the GameObject's forward vector

## Open Questions / Future Work

- **Multi-survivor placement.** A single anchor only places one survivor. When 4-player co-op is wired up, the spawn system will need either multiple anchors (with a team role tag) or an offset pattern from a single anchor. Defer until the player controller lands.
- **Checkpoint anchors.** When safe rooms exist, they will use the same pattern -- we may rename or generalize this class to `SurvivorSpawnPoint` with a role enum.
