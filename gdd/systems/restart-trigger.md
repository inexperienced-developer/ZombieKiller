# Scene Restart Trigger

**Epic:** 1 -- Core Survivor Gameplay Slice
**Story:** RFTC2-42 (1.6.1 Grey-Box Layout with Combat Spaces)
**Status:** Implemented
**Last updated:** 2026-04-18

## Design Intent

A developer/tester convenience that reloads the active scene on a configurable keypress. Used in the sandbox test map so testers can reset runtime state (player position, spawned infected, pickup state) from anywhere in the map without walking back to a specific zone or exiting Play mode.

This is explicitly a dev tool. It is not a "respawn" or "checkpoint" system -- it nukes the scene and reloads from disk. When the production game flow (campaign restart, versus round reset) needs a real reset, that will be its own system.

## How It Works

Place one `RestartTrigger` GameObject anywhere in the scene. During Play mode, pressing the configured key (default **F5**) reloads the active scene via `SceneManager.LoadScene(activeScene.buildIndex)`.

All runtime state is lost on reload -- the point is to return to a clean starting state.

## Technical Implementation

### Key Class

| Class | Responsibility | Path |
|-------|----------------|------|
| `RestartTrigger` | Poll for keypress each frame; reload the active scene when the key is pressed | `Assets/Scripts/Runtime/Sandbox/RestartTrigger.cs` |

### Configuration

| Field | Purpose | Default |
|-------|---------|---------|
| `_restartKey` | The key that triggers the reload | `KeyCode.F5` |

Exposed in the Inspector with a tooltip. Change it per-scene if F5 ever conflicts with a dev workflow.

### Public API

| Member | Type | Returns |
|--------|------|---------|
| `RestartKey` | `KeyCode` (get) | Current configured restart key |

## Integration Points

- **Depends on:** `UnityEngine.SceneManagement`.
- **Consumed by:** nothing. This is a standalone dev aid.
- **Side effect:** Reloads the scene. All GameObjects created at runtime are destroyed.

## Test Coverage

EditMode tests at `Assets/Scripts/Tests/EditMode/Sandbox/RestartTriggerTests.cs`:

- `RestartKey_Default_IsF5`
- `RestartKey_Serialized_CanBeChanged`

PlayMode tests at `Assets/Scripts/Tests/PlayMode/Sandbox/RestartTriggerIntegrationTests.cs`:

- `RestartTrigger_SceneReload_ResetsScene` -- verifies that a `SceneManager.LoadScene` call on the active scene destroys runtime-created GameObjects.

Human-verified in the editor:
- Pressing F5 during Play mode reloads the sandbox scene and returns the player to the spawn anchor.

## Open Questions / Future Work

- Uses legacy `Input.GetKeyDown`. The project uses Unity's new Input System package -- this trigger should migrate to an Input Action when a broader Input System pass happens. Acceptable for now because this is a single dev hotkey, not a gameplay binding.
- When multiplayer lands, F5 should only affect the local client (which it does by default, since it runs per-instance). Reconfirm once networking exists.
