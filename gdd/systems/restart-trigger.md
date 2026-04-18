# Scene Restart Trigger

**Epic:** 1 -- Core Survivor Gameplay Slice
**Story:** RFTC2-42 (1.6.1 Grey-Box Layout with Combat Spaces)
**Status:** Implemented
**Last updated:** 2026-04-18

## Design Intent

A developer/tester convenience that reloads the active scene when the Restart input action fires. Used in the sandbox test map so testers can reset runtime state (player position, spawned infected, pickup state) from anywhere without walking back to a specific zone or exiting Play mode.

This is a dev tool, not a gameplay feature. It is not a respawn or checkpoint system -- it nukes the scene and reloads from disk. When production flows (campaign restart, versus round reset) need real resets, those will be their own systems.

The restart trigger lives on the map, not the player. It works whether or not a player exists -- useful during early development when the player controller hasn't been built yet, or when the player is dead/between rounds.

## How It Works

Place one `RestartTrigger` GameObject anywhere in the scene. At Awake, the trigger resolves its `InputChannel` reference:

1. If a designer dragged an `InputChannel` SO into the Inspector field, that one is used.
2. Otherwise, it falls back to `SOLoader.TryGetSO(SOConstants.INPUT_CHANNEL)` -- the singleton asset from Resources.
3. If neither source produces a channel, `Debug.LogError` fires once and the Update loop short-circuits.

Each frame (when input is available), the trigger polls `InputChannel.Player.Restart.triggered`. When the action fires, it calls `SceneManager.LoadScene(activeScene.buildIndex)` and the scene reloads from disk.

All runtime-created GameObjects are destroyed. Any state that should survive a restart must live outside the scene (ScriptableObjects, PlayerPrefs, persistent singletons).

## Technical Implementation

### Key Class

| Class | Responsibility | Path |
|-------|----------------|------|
| `RestartTrigger` | Resolve the shared `InputChannel`, poll the Restart action, reload the active scene when it fires | `Assets/Scripts/Runtime/Sandbox/RestartTrigger.cs` |

### Inspector Fields

| Field | Purpose |
|-------|---------|
| `_inputChannel` | Optional reference to a specific `InputChannel` SO. If null, falls back to `SOLoader` lookup. |

### Input Binding

The Restart action lives in the Player action map of `Assets/Scripts/Runtime/InputSystem/PlayerInputActions.inputactions`. Default binding is `<Keyboard>/f5`. Rebind via the settings menu when Epic 18 lands; consumers don't need to know or change.

### Polling vs events

RestartTrigger polls via `triggered` in Update rather than subscribing to `performed`. Polling is simpler for a single always-on input check, avoids OnEnable/OnDisable subscription bookkeeping, and matches the pattern used by `PlayerInput`. Event subscription would only pay off if multiple systems needed to react or if the trigger were reactive by nature (UI, menus) -- neither applies here.

## Integration Points

- **Depends on:** `UnityEngine.SceneManagement`, `UnityEngine.InputSystem`, [InputChannel](input-channel.md), [SOLoader](so-loader.md).
- **Consumed by:** nothing. Standalone dev aid.
- **Side effect:** Reloads the scene. All runtime GameObjects destroyed.

## Test Coverage

EditMode tests at `Assets/Scripts/Tests/EditMode/Sandbox/RestartTriggerTests.cs`:

- `Awake_WithChannelSet_LeavesInputEnabled` -- serialized channel keeps input active.
- `InputChannel_WithSerializedField_ReturnsThatInstance` -- confirms the serialized field wins over the SOLoader fallback.

PlayMode tests at `Assets/Scripts/Tests/PlayMode/Sandbox/RestartTriggerIntegrationTests.cs`:

- `RestartTrigger_SceneReload_ResetsScene` -- verifies `SceneManager.LoadScene` destroys runtime-created GameObjects.

Human-verified in the editor:
- Pressing F5 during Play mode reloads the sandbox scene.
- After rebinding Restart in a settings menu (when built), the new key triggers a reload.

## Open Questions / Future Work

- **Action map placement.** Restart currently lives in the Player action map. Long-term it belongs in a separate Dev map so player-visible rebinds don't surface this dev hotkey in the settings menu.
- **Multiplayer scope.** When networking lands, restart should be client-local only. It currently is (each instance polls its own input), but worth reconfirming.
