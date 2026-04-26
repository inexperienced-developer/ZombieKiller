# Survivor Locomotion

**Epic:** 1 -- Core Survivor Gameplay Slice
**Story:** RFTC2-2 (1.1.1 Ground Locomotion -- Walk, Run, Crouch)
**Status:** Implemented
**Last updated:** 2026-04-25

## Design Intent

> The survivor can move on the ground at three speeds -- run (default), walk (held modifier), and crouch (held modifier) -- with a snappy crouch transition, headroom-aware stand-up, and a publicly readable movement state. Movement should match the L4D2 ground feel and stay accessible to non-twitch players.

Run is the **default** state. There is no sprint button -- holding Walk slows the survivor; releasing it returns them to run speed. This inversion matches L4D2's "always-on movement" feel where the player only consciously thinks about input when they want to be quiet, careful, or low.

Crouch is held (`IsPressed()`), not toggled. Crouching shrinks the capsule and lowers the camera. Releasing Crouch only stands the survivor back up if there is **headroom** -- enough vertical clearance above the head -- otherwise the survivor stays crouched until they walk out from under the obstruction. This is the rule that lets level designers place vents and crawlspaces without bespoke triggers.

State is exposed publicly so other systems (audio for footstep selection, future AI noise propagation, animation when a rigged character lands) can read it without grabbing internals or subscribing to events.

## How It Works

A `SurvivorLocomotion` component lives on the Player root next to a `CharacterController`, a [PlayerInput](input-channel.md), and a [SurvivorLook](survivor-look.md). Each `Update`:

1. Reads `Move`, `Walk`, and `Crouch` from `PlayerInput`.
2. Drives the crouch transition (`UpdateCrouch`) -- a 0..1 float interpolating capsule height, capsule center, and the camera child's local Y over `_crouchTransitionSeconds` (default 0.12 s). When Crouch is released, the transition only reverses if `HasHeadroom()` returns true.
3. Updates horizontal velocity (`UpdateHorizontalVelocity`) by picking a target speed (crouch > walk > run, in priority order), transforming the input vector into world space, and accelerating toward it via `Vector3.MoveTowards` at `_runSpeed / _accelSeconds` per second.
4. Updates vertical velocity (`UpdateVerticalVelocity`) -- a small downward clamp while grounded so the survivor sticks to slopes; otherwise gravity accumulates at `_gravityMultiplier × 9.81 m/s²`.
5. Calls `_controller.Move(motion * Time.deltaTime)` once per frame.
6. Recomputes `State` from the current input + crouch progress.

### Movement States

Five values, defined in `RaceForTheCure.MovementState`:

| State | When |
|-------|------|
| `Idle` | Crouch progress < 0.5 and no horizontal motion |
| `Walking` | Standing, moving, Walk held |
| `Running` | Standing, moving, Walk not held (default) |
| `Crouching` | Crouch progress > 0.5 and not moving |
| `CrouchMoving` | Crouch progress > 0.5 and moving |

Crouch wins over Walk: holding both yields crouch speed and a `CrouchMoving` state.

### Headroom Check

`HasHeadroom()` runs only when the survivor is at least partially crouched (skipped at standing height -- there is nothing to check). It builds a capsule the size of the **standing** capsule at the survivor's standing center, then calls `Physics.OverlapCapsuleNonAlloc` against `_ceilingMask` (defaults to bit 31, conventionally the **Ceiling** layer; see Configuration). If anything overlaps, stand-up is blocked for that frame.

The query uses `QueryTriggerInteraction.Ignore` so trigger volumes (interaction prompts, audio zones, etc.) don't accidentally pin the survivor down.

### Speed and Acceleration

Default tuning (subject to playtest):

- Walk: 2.4 m/s
- Run: 6.0 m/s (default)
- Crouch: 1.5 m/s
- Accel/decel: ~0.1 s to top speed and back to zero (`_runSpeed / _accelSeconds * Time.deltaTime` per frame, applied via `MoveTowards` so there is no overshoot)
- Crouch transition: 0.12 s (test ceiling at 0.15 s for slack)
- Gravity multiplier: 2.5x (gives the L4D2-style snappy fall instead of floaty real-world gravity)

Diagonal input is magnitude-clamped (`moveInput.normalized` when length > 1) so strafing forward at 45 degrees doesn't exceed top speed.

## Technical Implementation

### Key Class

| Class | Responsibility | Path |
|-------|----------------|------|
| `SurvivorLocomotion` | CharacterController-based ground movement, crouch with headroom check, gravity, public `State` getter | `Assets/Scripts/Runtime/Player/Locomotion/SurvivorLocomotion.cs` |
| `MovementState` (enum) | Public 5-value enum for current movement state | `Assets/Scripts/Runtime/Enums/Player/MovementState.cs` |

### Why CharacterController and not Rigidbody

- **Slope handling for free.** CharacterController treats slopes within `slopeLimit` as walkable; Rigidbody requires bespoke ground projection.
- **No rotation drift.** The controller never rotates from physics impulses. The capsule stays upright, which keeps first-person camera math simple (yaw on root, pitch on camera child).
- **No kinematic bookkeeping.** A kinematic Rigidbody would still need its own collision sweep; CharacterController bundles that into `Move`.
- **Single Move call per frame.** Combines horizontal and vertical velocity into one swept move, which keeps step offset and ground snap consistent.

The trade-off is that the controller doesn't participate in physics impulses (it can't be pushed by an explosion). When that becomes a requirement (pin from a Charger, Tank punch), we layer it on as an external velocity injection rather than swapping the controller out.

### Configuration

| Field | Default | Purpose |
|-------|---------|---------|
| `_input` | auto-resolved from sibling | The PlayerInput to read from |
| `_cameraTransform` | auto-resolved from child Camera | The transform whose local Y is lerped during crouch |
| `_walkSpeed` | 2.4 | Walking top speed (m/s) |
| `_runSpeed` | 6.0 | Running top speed (m/s) -- also drives accel/decel rate |
| `_crouchSpeed` | 1.5 | Crouched top speed (m/s) |
| `_gravityMultiplier` | 2.5 | Multiplier applied to 9.81 m/s² downward when airborne |
| `_crouchTransitionSeconds` | 0.12 | Time to fully crouch or stand (one-way) |
| `_accelSeconds` | 0.1 | Time to reach run speed from zero (and back) |
| `_ceilingMask` | bit 31 | Layers checked by the headroom OverlapCapsule |

### Locked-In Constants

These are `private const` because they are tied to the **prefab** capsule shape; changing them in code without updating the Player prefab geometry creates desync between the visual mesh, the controller, and the camera.

| Constant | Value | Purpose |
|----------|-------|---------|
| `standing_height` | 1.8 | CharacterController.height when standing |
| `crouched_height` | 0.9 | CharacterController.height when fully crouched |
| `standing_center_y` | 0.9 | CharacterController.center.y when standing (= height/2, feet at y=0) |
| `crouched_center_y` | 0.45 | CharacterController.center.y when crouched |
| `standing_camera_y` | 1.65 | Camera child local Y at standing height (eye height ~9 cm below crown) |
| `crouched_camera_y` | 0.75 | Camera child local Y at crouched height |
| `gravity_mps2` | 9.81 | Earth gravity baseline -- multiplied by `_gravityMultiplier` |
| `headroom_check_padding` | 0.05 | Extra radius added to the headroom OverlapCapsule (5 cm) |

If the prefab capsule shape ever changes, update both the prefab and these constants together.

### Public API

| Member | Type | Purpose |
|--------|------|---------|
| `State` | `MovementState` (get) | Current movement state. Read by audio, AI noise, animation, debug overlays. |

No public setters, no events. State is sampled each frame -- if a consumer needs an edge-triggered "started crouching" signal, they cache the previous frame's value themselves.

## Integration Points

- **Depends on:** `UnityEngine.CharacterController`, `UnityEngine.Physics` (for `OverlapCapsuleNonAlloc`), [Input Channel](input-channel.md) via `PlayerInput`, the prefab Camera child for crouch eye-height.
- **Consumed by:** [SurvivorLook](survivor-look.md) shares the same root, but reads no locomotion state today. Future audio (footstep selection by `State`), future AI noise (Common Infected hearing the player), and future animation (when a rigged character lands) all read `State`.
- **Sibling spawn flow:** Instantiated by [Survivor Spawner](survivor-spawner.md) at the first [Survivor Spawn Anchor](survivor-spawn-anchor.md) on scene start.

### Ceiling Layer Convention

Layer 31 is reserved as the **Ceiling** layer (added to `ProjectSettings/TagManager.asset` as part of this story). Geometry the survivor must crawl under -- vents, low overhangs, the underside of stairs -- should be placed on this layer so the headroom check picks it up. The mask is a serialized field, so designers can add additional layers per-prefab if a particular sandbox needs it.

## Prefab Assembly Checklist

The Player prefab at `Assets/Prefabs/Player/Player.prefab` must have:

1. A capsule visual mesh (placeholder until a rigged character lands).
2. `CharacterController` with height = 1.8, center.y = 0.9, radius matching the capsule visual.
3. A child GameObject named `Camera` (or any child with a `Camera` component) at local position `(0, 1.65, 0)`.
4. `PlayerInput` referencing the shared [Input Channel](input-channel.md) (or null to use the SOLoader fallback).
5. `SurvivorLocomotion` -- serialized fields default to the values above; tune per design.
6. [SurvivorLook](survivor-look.md) for first-person mouse look.

## Test Coverage

EditMode tests at `Assets/Scripts/Tests/EditMode/Player/Locomotion/MovementStateTests.cs`:

- `MovementState_HasAllFiveValues` -- enum reflection lock so future authors don't silently add unhandled cases.

PlayMode tests at `Assets/Scripts/Tests/PlayMode/Player/Locomotion/SurvivorLocomotionTests.cs`:

- Idle/run/walk/crouch state and speed targets, including diagonal magnitude clamp and walk-modifier symmetry (press and release both ramp smoothly, no snap).
- Crouch transition completes under the 150 ms acceptance ceiling.
- Stand-up blocked by ceiling collider on Layer 31; stand-up allowed when clear.
- Decel to zero on input release without overshoot.
- Gravity behavior on flat ground (no accumulation while grounded) and off an edge (falls).
- Public `State` is gettable without reflection.
- Null InputChannel logs an error and does not throw.

PlayMode integration tests at `Assets/Scripts/Tests/PlayMode/Player/Locomotion/SurvivorLocomotionIntegrationTests.cs`:

- End-to-end synthetic-input drives the spawned controller forward, walk press/release transitions through Running -> Walking -> Running, ceiling blocks stand-up after instantiation, and the camera child Y follows crouch progress on the spawned prefab.

Human-verified in the editor (subjective tuning, not automatable):

- Walk/run/crouch FEEL matches L4D2 in-game.
- Crouch transition is fast but not jarring or motion-sickness-inducing.
- Camera does not clip the floor at the bottom of the crouch.
- No visible pop/snap when Walk is pressed/released mid-run.
- Headroom blocking under angled ceilings, doorframes, and props (only the simple cube case is automated).

## Open Questions / Future Work

- **Jumping.** Separate story. The vertical velocity model has the hook (`_verticalVelocity`); a jump just needs an input-edge trigger and an upward impulse on grounded.
- **External impulses.** Charger pin, Tank punch, explosion knockback all want to push the survivor. CharacterController doesn't take physics impulses natively -- when the first such system lands, expose an internal `AddImpulse(Vector3)` that injects into `_horizontalVelocity` / `_verticalVelocity` for one frame.
- **Stairs and step offset.** Currently using CharacterController defaults. If sandbox stair geometry feels janky, tune `stepOffset` per-prefab before adding bespoke step logic.
- **Slope sliding.** Not implemented. Add when a steep ramp in the campaign demands it.
- **Sprint action cleanup.** The `.inputactions` asset still contains a legacy `Sprint` action (LeftShift + leftStickPress). Locomotion does NOT consume it. Removing it from the asset is deferred to a follow-up cleanup story so the change is isolated and doesn't risk a breaking diff in this one.
- **Animation hookup.** No rigged character yet. When one lands, the `State` getter is the natural input to an animation state machine.
