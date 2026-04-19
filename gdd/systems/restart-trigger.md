# Scene Restart Trigger

**Epic:** 1 -- Core Survivor Gameplay Slice
**Story:** RFTC2-42 (1.6.1 Grey-Box Layout with Combat Spaces); extended in RFTC2-43 (ResetPickups) and RFTC2-44 (gate widening)
**Status:** Implemented
**Last updated:** 2026-04-18

## Design Intent

A developer/tester convenience that reloads the active scene, or respawns pickups in place, when the matching dev input action fires. Used in the sandbox test map so testers can reset runtime state (player position, spawned infected, pickup state) from anywhere without walking back to a specific zone or exiting Play mode.

This is a dev tool, not a gameplay feature. It is not a respawn or checkpoint system -- it nukes the scene and reloads from disk. When production flows (campaign restart, versus round reset) need real resets, those will be their own systems.

The restart trigger lives on the map, not the player. It works whether or not a player exists -- useful during early development when the player controller hasn't been built yet, or when the player is dead/between rounds.

## How It Works

Place one `RestartTrigger` GameObject anywhere in the scene. It has a `[RequireComponent(typeof(PickupSpawner))]` attribute, so the component co-locates with the sandbox `PickupSpawner`. At Awake, the trigger caches the sibling spawner and resolves its `InputChannel` reference:

1. If a designer dragged an `InputChannel` SO into the Inspector field, that one is used.
2. Otherwise, it falls back to `SOLoader.TryGetSO(SOConstants.INPUT_CHANNEL)` -- the singleton asset from Resources.
3. If neither source produces a channel, `Debug.LogError` fires once and the Update loop short-circuits.

Each frame (when input is available), the trigger polls two developer actions:

- `InputChannel.Developer.RestartScene.triggered` -> `SceneManager.LoadScene(activeScene.buildIndex)` reloads the scene from disk.
- `InputChannel.Developer.ResetPickups.triggered` -> the sibling `PickupSpawner.Respawn()` destroys and re-instantiates tracked pickups in place without nuking the whole scene.

All runtime-created GameObjects are destroyed on scene reload. Any state that should survive a restart must live outside the scene (ScriptableObjects, PlayerPrefs, persistent singletons).

## Technical Implementation

### Key Class

| Class | Responsibility | Path |
|-------|----------------|------|
| `RestartTrigger` | Resolve the shared `InputChannel`, poll the `RestartScene` and `ResetPickups` dev actions, reload the active scene or respawn pickups in place when they fire | `Assets/Scripts/Runtime/Sandbox/RestartTrigger.cs` |

### Inspector Fields

| Field | Purpose |
|-------|---------|
| `_inputChannel` | Optional reference to a specific `InputChannel` SO. If null, falls back to `SOLoader` lookup. |

The sibling `PickupSpawner` is resolved automatically via `GetComponent` in Awake (`[RequireComponent]` enforces its presence).

### Input Bindings

Both actions live in the Developer action map of `Assets/Scripts/Runtime/InputSystem/PlayerInputActions.inputactions`:

- `Developer.RestartScene` -- default `<Keyboard>/f5`.
- `Developer.ResetPickups` -- added in RFTC2-43.

Rebind via the settings menu when Epic 18 lands; consumers don't need to know or change.

### Build Gating

The `Update` loop is wrapped in `#if UNITY_EDITOR || DEVELOPMENT_BUILD`. It was `#if UNITY_EDITOR` only until RFTC2-44 widened the gate so Development Player builds could still drive these dev hotkeys. Release builds compile an `Update`-less `RestartTrigger` and the component is effectively inert -- the `InputChannel.Developer` accessor is likewise absent in release (see [Input Channel](input-channel.md)).

### Polling vs events

RestartTrigger polls via `triggered` in Update rather than subscribing to `performed`. Polling is simpler for a couple of always-on input checks, avoids OnEnable/OnDisable subscription bookkeeping, and matches the pattern used by `PlayerInput`. Event subscription would only pay off if multiple systems needed to react or if the trigger were reactive by nature (UI, menus) -- neither applies here.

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
