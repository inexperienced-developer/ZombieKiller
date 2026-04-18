# Sandbox Test Map

**Epic:** 1 -- Core Survivor Gameplay Slice
**Component:** 1.6 Sandbox Test Map
**Story:** RFTC2-42 (1.6.1 Grey-Box Layout with Combat Spaces)
**Status:** Grey-box complete
**Last updated:** 2026-04-18

## Design Intent

An internal grey-box map where every gameplay system can be exercised in isolation. This map is not shipped to players. It exists so the team can iterate on survivor movement, infected behavior, Director pacing, weapon feel, and networking without the noise of authored campaign content.

The map is deliberately undecorated -- all surfaces are flat grey primitives or ProBuilder blocks. Readability and iteration speed win over visual fidelity.

## What This Map Tests

| Movement State | Where to test it |
|----------------|------------------|
| Walk | Open arena, corridor entry hall |
| Run | Open arena, corridor entry hall, vertical section floors |
| Crouch | Corridor crouch section (ceiling drops to 1.2 m for ~5 m) |
| Jump | Arena cover blocks, platform in arena, mantle-height ledges in vertical section |

**Not in scope:** Mantling. The game does not include a mantle movement state. Jump clears geometry or it doesn't.

## Layout

```
                [ Vertical Section ]
                  (3 floors, stairs)
                        |
                   [4 m opening]
                        |
  [ Corridor ]---[ Open Arena ]
  (3 m wide)    (30 x 30 m floor)
                (cover + platform)
```

### Open Arena (center, 30 x 30 m)

The heart of the sandbox. Flat floor with mixed cover heights and one elevated position.

| Element | Size (W x H x D) | Position (X, Z from floor center) | Notes |
|---------|-------------------|----------------------------------|-------|
| Car-sized crouch cover #1 | 4 x 1.2 x 2 | (-8, -5) | Long axis runs left-right |
| Car-sized crouch cover #2 | 4 x 1.2 x 2 | (6, 3) | Long axis runs front-back |
| Low square cover | 3 x 1 x 3 | (0, -8) | Center-ish |
| Full-height wall #1 | 2 x 2.5 x 2 | (-10, 8) | Breaks sightline to corner |
| Full-height wall #2 | 2 x 2.5 x 2 | (10, -10) | Opposite corner |
| Low wall | 6 x 1 x 1 | (0, 6) | Long and thin |
| Elevated platform | 2 m high | Back edge | Access via ramp (~2 m wide) |
| Spawn anchor | -- | (0, 0) | Marked by green Gizmo in Scene view |

### Tight Corridor (branches off arena's left edge at -15, 0)

Opening: 3 m wide x 2.5 m tall cut into the arena wall.

| Section | Length | Width | Ceiling | Notes |
|---------|--------|-------|---------|-------|
| Entry hall | 10 m | 3 m | 3 m | Straight |
| Crouch section | 5 m | 3 m | 1.2 m | Forces crouch |
| Wide room | 8 x 8 m | -- | 3 m | One 2 x 2.5 x 2 cover block in center |
| Exit bend | 6 m | 3 m | 3 m | 90-degree turn, dead-ends (loop-back is a later change) |

### Vertical Section (branches off arena's right edge at 15, 0)

Opening: 4 m wide cut into the arena wall.

| Floor | Elevation | Size | Access |
|-------|-----------|------|--------|
| Ground | 0 m | 10 x 10 m | From arena; one 3 x 1 x 3 cover block |
| Second | 3.5 m | 10 x 10 m | Ramp along back wall (2 m wide). 3 x 3 m hole in floor to see ground |
| Third | 7 m | 10 x 10 m | Ramp opposite the first, along the other wall. Open railing edge for drops |

## Helper Systems

| System | GameObject Name | Doc |
|--------|-----------------|-----|
| Spawn anchor | `SpawnAnchor` | [../systems/survivor-spawn-anchor.md](../systems/survivor-spawn-anchor.md) |
| Restart trigger | `SceneManager` (or any name) | [../systems/restart-trigger.md](../systems/restart-trigger.md) |

## Tester Guide

### Opening the map
1. Open the Unity project.
2. Open `Assets/Scenes/Test/Sandbox.unity`.
3. Enter Play mode.

### Controls during a test session
- **F5** -- Reload the sandbox scene. Resets all runtime state. Works from anywhere in the map.
- **Escape** -- Exit Play mode (standard Unity).

### What to verify visually
- Spawn anchor Gizmo (green wireframe sphere + direction arrow) is visible at arena center in the Scene view when `SpawnAnchor` is selected or not.
- Opening the scene and entering Play mode completes in under 5 seconds on the iteration machine.
- No lighting artifacts or z-fighting between ProBuilder surfaces.

### What to verify with gameplay (once player controller exists)
- Crouch is required to pass through the corridor's crouch section.
- The arena platform is reachable from the ramp.
- Running jumps across arena cover gaps land cleanly.
- The vertical section can be traversed ground -> second -> third via the ramps.

## Open Questions / Future Work

- Do we want the corridor's exit bend to loop back to the arena (making the map a cycle) or stay a dead end?
- Should the second-floor hole in the vertical section be a jump-down hazard or have a safety rail?
- Navmesh baking is deferred until AI systems need it -- revisit when common infected land.

## Related Stories

- **RFTC2-43 (1.6.2):** Pickup and Spawn Placement Tools -- blocked by this story. Adds pickup markers and controlled spawn placement to the sandbox.
- **RFTC2-44 (1.6.3):** Debug Triggers for Hordes and Specials -- blocked by this story. Adds trigger volumes / hotkeys to spawn infected on demand for testing.
