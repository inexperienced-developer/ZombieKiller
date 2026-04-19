# Sandbox Debug Triggers

**Epic:** 1 -- Core Survivor Gameplay Slice
**Feature:** 1.6 Sandbox Test Map
**Story:** RFTC2-44 (1.6.3 Debug Triggers for Hordes and Specials)
**Status:** Implemented (scaffold-only -- real spawn behavior lands in Epic 2 / Epic 4 / future Director)
**Last updated:** 2026-04-18

## Design Intent

QA and playtester tooling for the sandbox map. Lets a tester fire horde events, specific special-infected spawns, and crescendo start/end stingers on demand without writing code or editing the scene.

The AI, horde, and Director systems that actually consume these signals don't exist yet. This story ships only the **event surface**: a ScriptableObject event channel plus a debug-build IMGUI overlay that raises those events. Future Epic 2 (Common Infected & Horde Foundations), Epic 4 (Special Infected Roster), and a future Director system will subscribe to the same channel and turn button clicks into actual gameplay.

Every click also writes a timestamped `[SandboxDebug ...]` log line so QA has a diagnosis trail even before any consumer exists. The entire feature is gated to `UNITY_EDITOR || DEVELOPMENT_BUILD` so none of it ships in release.

## How It Works

QA / tester workflow:

1. Open the sandbox scene at `Assets/Scenes/00-Sandbox.unity`.
2. Press the key bound to `Developer.ToggleSandboxDebug` (recommended F1) to show the overlay.
3. From the overlay, do any of:
   - Type a horde size into the field and click **Spawn Horde**.
   - Click any of the 10 `InfectedKind` buttons (Common, Dummy, Puker, Strangler, Pouncer, Bulldozer, Acidic, Rider, Wailer, Juggernaut).
   - Click **Start Crescendo** or **End Crescendo**.
4. Each click writes a `[SandboxDebug <Time.time:F2>] <message>` line to the console and raises the matching event on `SandboxDebugChannel`.
5. Any system that subscribed to that event (none today) reacts and spawns / runs its behavior.

Press the toggle key again to hide the overlay. The overlay does not persist its horde-size input across scene reloads -- that's fine for a debug tool.

## Technical Implementation

### Key Classes

| Class | Responsibility | Path |
|-------|----------------|------|
| `SandboxDebugChannel` | ScriptableObject event channel. Four events (`OnHordeRequested(int)`, `OnSpecialRequested(InfectedKind)`, `OnCrescendoStart`, `OnCrescendoEnd`) plus matching `Raise*` methods. Each `Raise` emits a timestamped `Debug.Log` and invokes subscribers with null-conditional invoke. | `Assets/Scripts/Runtime/ScriptableObjects/Sandbox/SandboxDebugChannel.cs` |
| `SandboxDebugOverlay` | Debug-build-only IMGUI overlay `MonoBehaviour`. The whole file (including the namespace body) is wrapped in `#if UNITY_EDITOR || DEVELOPMENT_BUILD ... #endif`. Toggles visibility on `Developer.ToggleSandboxDebug.triggered`. Draws horde, specials, and crescendo sections in `OnGUI`. | `Assets/Scripts/Runtime/Sandbox/SandboxDebugOverlay.cs` |

### Why These Seams

- **Logging inside the channel's `Raise*` methods** means the log format is one source of truth. The overlay, a future right-click menu item, or a test that calls `RaiseHorde` directly all produce the same `[SandboxDebug ...]` line with no duplication.
- **Null-conditional event invoke** (`OnHordeRequested?.Invoke(size)`) means `Raise*` never throws when no consumer is subscribed -- which is the default state today.
- **Hybrid SO resolution on the overlay** (`[SerializeField]` first, `SOLoader.TryGetSO` fallback) matches `RestartTrigger`. Designers can override in the Inspector; production defaults to the singleton asset with zero wiring.

### Configuration

| SO / Field | Purpose | Default |
|------------|---------|---------|
| `SandboxDebugChannel` asset | The shared event hub. Created via `Create > RFTC > Sandbox > Debug Channel`. | `Assets/Resources/ScriptableObjects/Sandbox/SandboxDebugChannel.asset` -- one instance project-wide |
| `SOConstants.SANDBOX_DEBUG_CHANNEL` | Resources-relative path `"ScriptableObjects/Sandbox/SandboxDebugChannel"` consumed by `SOLoader.TryGetSO`. | Constant |
| `SandboxDebugOverlay._hordeSize` | Horde size sent on **Spawn Horde**. Driven by the text field. | `25` |
| `SandboxDebugOverlay._inputChannel` | Optional per-instance override. Falls back to `SOConstants.INPUT_CHANNEL` via SOLoader when null. | Unset (use fallback) |
| `SandboxDebugOverlay._channel` | Optional per-instance override. Falls back to `SOConstants.SANDBOX_DEBUG_CHANNEL` via SOLoader when null. | Unset (use fallback) |

## Integration Points

- **Requires** a `Developer.ToggleSandboxDebug` action in `Assets/Scripts/Runtime/InputSystem/PlayerInputActions.inputactions`, bound to a key (recommended F1). A designer must add this action manually in the Input Actions editor.
- **Requires** an `InputChannel` SO at `Resources/ScriptableObjects/Input/InputChannel.asset`. See [Input Channel](input-channel.md).
- **Requires** a `SandboxDebugChannel` asset at `Resources/ScriptableObjects/Sandbox/SandboxDebugChannel.asset`. Created once by `Create > RFTC > Sandbox > Debug Channel`.
- **Depends on:** [SOLoader](so-loader.md) for the hybrid fallback, `RaceForTheCure.Sandbox.Spawning.InfectedKind` for the specials enum.
- **Future consumers:**
  - Epic 2 (Common Infected & Horde Foundations) subscribes to `OnHordeRequested`.
  - Epic 4 (Special Infected Roster) subscribes to `OnSpecialRequested`.
  - Future Director system subscribes to `OnCrescendoStart` / `OnCrescendoEnd`.

## Build Gating

`SandboxDebugOverlay.cs` wraps the entire file body in:

```csharp
#if UNITY_EDITOR || DEVELOPMENT_BUILD
// ... namespace, class, and all logic ...
#endif
```

In a non-Development Player, the file compiles to nothing -- no type, no `Update`, no `OnGUI`, no log calls. Pressing F1 in a release build is a no-op and no `[SandboxDebug]` lines can ever appear in a shipped binary.

Two other touch points were widened to the same gate to keep behavior symmetric:

- `InputChannel.Developer` accessor went from `#if UNITY_EDITOR` to `#if UNITY_EDITOR || DEVELOPMENT_BUILD` so a Development Player can read the `Developer` action map.
- `RestartTrigger.Update` went from `#if UNITY_EDITOR` to `#if UNITY_EDITOR || DEVELOPMENT_BUILD` for the same reason -- Development Players should still be able to F5-reload and `ResetPickups`.

Verify release-build behavior by building a non-Development Player: F1 does nothing, no overlay appears, no `[SandboxDebug]` lines ever log.

## Test Coverage

### EditMode

`Assets/Scripts/Tests/EditMode/Sandbox/SandboxDebugChannelTests.cs` -- 9 unit tests on the channel:

- Fresh instance has no subscribers; raising any event doesn't throw.
- `RaiseHorde(25)` delivers `25` to an `OnHordeRequested` handler.
- `RaiseSpecial(Pouncer)` delivers `Pouncer` to an `OnSpecialRequested` handler.
- `RaiseCrescendoStart` / `RaiseCrescendoEnd` each invoke their handler exactly once.
- No-subscriber `RaiseHorde` does not throw (null-conditional invoke).
- Negative horde size is forwarded unchanged (channel does not validate).
- Unsubscribe via `-=` stops further deliveries.
- `RaiseHorde` emits a log matching `[SandboxDebug ...]` with `horde` and the size.

### PlayMode

`Assets/Scripts/Tests/PlayMode/Sandbox/SandboxDebugOverlayTests.cs` -- 7 integration tests on the overlay:

- Serialized-channel injection path is used when assigned -- `RequestHorde` delivers the size to the injected channel.
- With `_enabled` flipped to false, `Update` and `OnGUI` are safe no-ops (the missing-SO branch in `OnEnable` logs an error and flips `_enabled`; subsequent frames must not throw).
- `RequestHorde` raises `OnHordeRequested` with the current field value exactly once.
- `RequestSpecial(Bulldozer)` raises `OnSpecialRequested(Bulldozer)`.
- `RequestCrescendoStart` raises `OnCrescendoStart` exactly once; end is not raised.
- `RequestCrescendoEnd` raises `OnCrescendoEnd` exactly once; start is not raised.
- Release-build class-emptiness check is marked `[Explicit]` -- manual verification via a non-Development Player build.

### Test Plan

[`ignore/tests/1.6.3_DebugTriggers-test-plan.json`](../../ignore/tests/1.6.3_DebugTriggers-test-plan.json)

### Manual Verification

- With the overlay visible, the horde size field accepts numeric input and **Spawn Horde** emits a `[SandboxDebug ...]` log containing the entered size.
- Each of the 10 `InfectedKind` buttons individually emits a log line naming the kind.
- **Start Crescendo** and **End Crescendo** emit distinct log lines.
- In a non-Development Player build, F1 does nothing, no overlay appears, and no `[SandboxDebug]` lines appear in any log source. Confirms the `#if` gate compiles the class body out of release.
- In a Development Player build, F1 toggles the overlay and buttons log as in the editor. Confirms the `DEVELOPMENT_BUILD` path.

## Open Questions / Future Work

- **`Developer.ToggleSandboxDebug` action.** Not yet added to `PlayerInputActions.inputactions`. A designer adds it manually (recommended F1) before playtesting. Tracked alongside other dev-map bindings.
- **`SandboxDebugChannel` asset.** Manual one-time create. Future automated project setup could generate it.
- **No real consumers.** Until Epic 2 / Epic 4 / the Director land, every event raises into the void. Buttons are stubs that log and raise -- nothing else.
- **IMGUI styling.** The overlay uses the default `GUI.skin.window` with no custom styling. Intentional for a debug tool; real UI belongs in Epic 18 (UI, Settings, Input).
- **Toggle key rebinding.** The toggle follows whatever `Developer.ToggleSandboxDebug` binds to. Rebinding flows through Unity's input system normally -- the overlay does not cache the key itself.
- **Dev action map split.** `Developer` actions live alongside `Player` in the same `.inputactions` asset. Long-term (per [Input Channel](input-channel.md) future work), dev bindings want their own map so a player-facing settings menu won't surface them.
