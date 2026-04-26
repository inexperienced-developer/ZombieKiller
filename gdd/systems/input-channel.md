# Input Channel

**Epic:** 1 -- Core Survivor Gameplay Slice (pre-work for Epic 18 -- UI, Settings, Input)
**Status:** Implemented
**Last updated:** 2026-04-25

## Design Intent

A single shared source of truth for input. Systems that need input reference an `InputChannel` ScriptableObject asset rather than instantiating their own `PlayerInputActions`. This means:

- **Rebindings propagate.** When the settings menu rebinds Restart to F6, every consumer (RestartTrigger, PlayerInput, future debug tools) sees F6 immediately because they all read from the same instance.
- **Persistence is centralized.** The channel loads binding overrides from `PlayerPrefs` on first use and saves them on demand. Consumers don't know or care that persistence exists.
- **No coupling between consumers.** The map's RestartTrigger doesn't need to find the player's PlayerInput -- both reference the same SO asset. This is the whole point of the ScriptableObject-as-channel pattern.

## How It Works

There is exactly one `InputChannel` asset in the project, located under `Assets/Resources/ScriptableObjects/Input/InputChannel.asset`. It lives in a `Resources/` folder so [SOLoader](so-loader.md) can find it by path.

Consumers typically use the **hybrid pattern**: a `[SerializeField] private InputChannel _inputChannel;` that falls back to `SOLoader.TryGetSO(SOConstants.INPUT_CHANNEL)` when null. This lets designers override per-instance in the Inspector (useful for tests or scene-local stubs) while production defaults to the singleton with zero wiring required.

On first access, the channel:
1. Instantiates a `PlayerInputActions` (the generated class from the `.inputactions` asset)
2. Loads any persisted binding overrides from `PlayerPrefs`
3. Enables the action maps

The channel stays alive for the lifetime of the play session and disposes itself when unloaded.

### Public API

| Member | Purpose |
|--------|---------|
| `Player` | Access to the Player action map (Move, Look, Jump, Crouch, Walk, Attack, Interact, Previous, Next, etc.) |
| `Developer` | Access to the Developer action map (RestartScene, ResetPickups, ToggleSandboxDebug, etc.). Gated to `#if UNITY_EDITOR \|\| DEVELOPMENT_BUILD` -- the accessor does not exist in release builds. |
| `Asset` | The underlying `InputActionAsset` (for settings menus that need to enumerate bindings) |
| `SaveBindingOverrides()` | Persist current overrides to PlayerPrefs. Call from settings menu after a rebind. |
| `ResetBindings()` | Clear all runtime overrides and delete the persisted record. Returns to asset defaults. |

The `Developer` accessor was widened from `#if UNITY_EDITOR` to `#if UNITY_EDITOR || DEVELOPMENT_BUILD` in RFTC2-44 so Development Player builds can still drive debug hotkeys (F5 restart, ResetPickups, the sandbox debug overlay toggle). Release builds still have no Developer map, no dev hotkeys, and no dev logs.

### Consumer Pattern (recommended hybrid)

```csharp
[SerializeField] private InputChannel _inputChannel;

private InputChannel InputChannel
{
    get
    {
        if (_inputChannel == null)
            _inputChannel = SOLoader.TryGetSO(SOConstants.INPUT_CHANNEL) as InputChannel;
        return _inputChannel;
    }
}

// Edge-triggered (one frame on press) -- e.g., Jump
private void Update()
{
    if (InputChannel.Player.Jump.triggered) { /* ... */ }
}

// Held bool (true every frame the key is down) -- e.g., Walk, Crouch
public bool Walk => InputChannel.Player.Walk.IsPressed();
public bool Crouch => InputChannel.Player.Crouch.IsPressed();

// Or polling an analog axis
public Vector2 Move => InputChannel.Player.Move.ReadValue<Vector2>();
```

### PlayerInput Wrapper

The shared `PlayerInput` MonoBehaviour at `Assets/Scripts/Runtime/Player/Input/PlayerInput.cs` exposes per-frame snapshots of the most-used Player actions: `Move`, `Look`, `Jump`, `Crouch`, `Walk`. As of RFTC2-2:

- `Walk` was added (held bool, default key LeftShift on K&M).
- `Crouch` migrated from `.triggered` (one-frame edge) to `.IsPressed()` (held bool) so [SurvivorLocomotion](survivor-locomotion.md) can read it as "is the survivor currently crouched?" each frame instead of latching state itself.
- All input properties are `virtual` so test fixtures can subclass `PlayerInput` and return synthetic values without driving the real Input System -- enables PlayMode locomotion tests to assert behavior under controlled inputs.

The `Sprint` action is also defined in the `.inputactions` asset (LeftShift on K&M, leftStickPress on gamepad) but is **not** consumed by any code. It predates the run-default / walk-modifier design. Removal is deferred to a follow-up cleanup so the change is isolated.

## Technical Implementation

### Key Class

| Class | Responsibility | Path |
|-------|----------------|------|
| `InputChannel` | ScriptableObject wrapping `PlayerInputActions`, owns binding persistence and lifecycle | `Assets/Scripts/Runtime/Input/InputChannel.cs` |

### PlayerPrefs Key

`RFTC_InputBindingOverrides` -- JSON blob produced by `InputActionAsset.SaveBindingOverridesAsJson()`.

### Asset Location

`Assets/Resources/ScriptableObjects/Input/InputChannel.asset`

The `Resources/` prefix is required for [SOLoader](so-loader.md) to resolve the asset via `Resources.Load`. Do not move it out of that tree without updating `SOConstants.INPUT_CHANNEL`.

## Integration Points

- **Consumed by:** `RestartTrigger`, `PlayerInput` (which in turn feeds [SurvivorLocomotion](survivor-locomotion.md) and [SurvivorLook](survivor-look.md)), and future systems that need input.
- **Depends on:** `UnityEngine.InputSystem`, the `PlayerInputActions` generated class, `PlayerPrefs`, [SOLoader](so-loader.md) (for the hybrid fallback pattern).

## Settings Menu (Future Work)

When Epic 18 (UI, Settings, Input) lands, the settings menu will:

1. Read `_inputChannel.Asset` to enumerate current bindings and display them
2. Call `action.PerformInteractiveRebinding()` to prompt the player for a new key
3. Call `_inputChannel.SaveBindingOverrides()` to persist the change
4. Offer a "Reset to Defaults" button that calls `_inputChannel.ResetBindings()`

No changes to any consumer code needed -- they all pick up the new binding automatically.

## Open Questions / Future Work

- **Split-screen.** When Epic 8 (split-screen) lands, each local player needs its own input source tied to a specific device. The channel pattern will need to extend to per-player channels, probably one `InputChannel` per local player. Not a blocker now.
- **Input Actions in separate maps.** Dev hotkeys (Restart, spawn horde, etc.) currently live in the Player map. When we build out more dev tools (RFTC2-44), consider splitting into a Dev action map so player bindings and dev bindings are managed independently.
