# Survivor Look

**Epic:** 1 -- Core Survivor Gameplay Slice
**Story:** RFTC2-2 (1.1.1 Ground Locomotion -- Walk, Run, Crouch)
**Status:** Implemented
**Last updated:** 2026-04-25

## Design Intent

First-person mouse look for the survivor. The camera should turn the player's facing left/right, tilt only the camera up/down (the body never tilts), and clamp pitch so the player can't somersault their view. Sensitivity is exposed for tuning; cursor lock is on by default in builds and toggleable for editor debugging.

Splitting yaw onto the root and pitch onto the camera child is what keeps the survivor's body upright while the camera looks up. If pitch were applied to the root, the capsule would tip and the [SurvivorLocomotion](survivor-locomotion.md) ground checks would behave unpredictably.

## How It Works

A `SurvivorLook` component lives on the Player root next to [PlayerInput](input-channel.md) and [SurvivorLocomotion](survivor-locomotion.md). On `Awake`, it auto-resolves the input source and the child camera, and (if `_lockCursor` is true) hides and locks the cursor.

Each `Update`:

1. Reads `Look` (a `Vector2` pixel delta) from `PlayerInput`.
2. Yaws the **root** transform by `look.x * _sensitivity` degrees around world up.
3. Accumulates pitch by subtracting `look.y * _sensitivity`, clamps to `_pitchRange.x .. _pitchRange.y`, and applies the result as a local rotation on the **camera child**.

Pitch is stored as a `_pitch` float (not read back from the camera transform) so the clamp is authoritative even if external systems briefly poke the camera's local rotation.

## Technical Implementation

### Key Class

| Class | Responsibility | Path |
|-------|----------------|------|
| `SurvivorLook` | Mouse-driven yaw on root + clamped pitch on camera child; cursor lock | `Assets/Scripts/Runtime/Player/Look/SurvivorLook.cs` |

### Configuration

| Field | Default | Purpose |
|-------|---------|---------|
| `_input` | auto-resolved from sibling | The PlayerInput to read from |
| `_cameraTransform` | auto-resolved from child Camera | The transform that receives pitch |
| `_sensitivity` | 0.1 | Degrees per pixel of mouse delta |
| `_lockCursor` | true | Hides + locks the cursor on Awake. Disable for editor debugging when you need the mouse free. |
| `_pitchRange` | `(-85, 85)` | Min/max pitch in degrees. Edited via the [MinMax Slider attribute](../architecture/min-max-slider.md) so designers can drag a range slider in the Inspector instead of typing two numbers. |

The `_pitchRange` field is annotated `[SerializeField, MinMaxSlider(-90f, 90f)]`. The absolute bounds (-90, 90) are the hard physical limits (looking straight up / straight down); the default current range (-85, 85) leaves a 5-degree margin so the camera never reaches a degenerate look-direction.

### Sensitivity Note

Sensitivity is in **degrees per pixel of mouse delta**, not the legacy "Mouse X" axis units. Unity's new Input System reports raw pixel delta on `<Pointer>/delta`, so 0.1 degrees/pixel is roughly comfortable on a 1080p display at default DPI. Per-player sensitivity will eventually live in the settings menu (Epic 18); for now the field is per-component.

### Cursor Lock Caveat

`Cursor.lockState = CursorLockMode.Locked` is set once on Awake. The Unity editor releases the cursor when focus leaves the Game view; this is fine for development. A pause menu will need to set `CursorLockMode.None` while open and restore the lock on resume -- that's a settings/UI concern, not a look concern.

## Integration Points

- **Depends on:** [Input Channel](input-channel.md) via `PlayerInput`, the [MinMax Slider attribute](../architecture/min-max-slider.md) for the pitch range field.
- **Sibling components:** [SurvivorLocomotion](survivor-locomotion.md) shares the same root and camera child but reads no look state.

## Open Questions / Future Work

- **Sensitivity persistence.** Belongs in the settings menu (Epic 18) with PlayerPrefs persistence. The component field stays as the prefab default; the menu writes per-user overrides on top.
- **Camera bob, sway, FOV-on-sprint.** Polish, not in this story's AC. Will hang off the same camera child when added.
- **Per-axis sensitivity.** A single scalar today. Splitting into X/Y sensitivities is a settings-menu addition, not a code change here.
- **Controller look.** Right-stick is already bound on the `Look` action; the constant-pixel-delta sensitivity model will need a separate degrees-per-second tuning for analog input when controller support is exercised.
