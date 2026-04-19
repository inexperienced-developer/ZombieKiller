# Sandbox Placement (Pickups + Spawn Markers + Editor Window)

**Epic:** 1 -- Core Survivor Gameplay Slice
**Feature:** 1.6 Sandbox Test Map
**Story:** RFTC2-43 (1.6.2 Pickup and Spawn Placement Tools)
**Status:** Implemented
**Last updated:** 2026-04-18

## Design Intent

This is sandbox / QA tooling, not shipped gameplay. It exists so designers and testers can drop pickup locations and spawn points into the internal grey-box test map and iterate on combat scenarios without waiting for finished infected AI, finished pickup behavior, or a finished content pipeline.

Feature 1.6 (Sandbox Test Map) in [`app_dev/05_requirements_epics.md`](../../app_dev/05_requirements_epics.md) calls for "open areas, choke points, verticality, item spawns, and spawn pads." This story delivers the placement layer of that requirement: a data-driven way to declare where a pickup, common infected, special infected, or survivor spawns, plus a click-to-place editor surface so non-programmer designers don't need to hand-edit scene files.

Everything here is intentionally throwaway-shaped. Pickup prefabs are primitive cubes. Special-infected codenames are placeholders. The reset hotkey is editor-only. When the real systems ship (Epic 2 common infected, Epic 4 specials, Epic 1 weapon pickups), they consume these markers as input and the placeholder content gets swapped out via ScriptableObjects — no marker churn required.

## How It Works

Designer / QA workflow:

1. Open the sandbox scene at `Assets/Scenes/00-Sandbox.unity`.
2. Open the placement window at `Window > RFTC > Sandbox Placement`.
3. Arm a palette entry on the left-hand panel. Palette rows are grouped by type: one row per `PickupDefinition` asset in the project, one row per `InfectedKind` enum value, plus one "Survivor Spawn" row.
4. Click anywhere on the top-down map canvas to drop a marker at that world XZ. The corresponding `PickupMarker`, `InfectedSpawnMarker`, or `SurvivorSpawnAnchor` is created in the scene root with `Undo.RegisterCreatedObjectUndo` — `Ctrl+Z` removes it.
5. Enter Play mode. The `PickupSpawner` MonoBehaviour on the scene scans all `PickupMarker` instances in `Start`, and instantiates one prefab per marker at the marker's pose. Infected and survivor markers are inert in this story — they exist as data only, waiting for their consumer systems.
6. Press `F5` to reload the scene entirely, or the `ResetPickups` developer key to destroy and re-instantiate just the tracked pickup instances in place. Both are routed through the same `RestartTrigger` component.

Drag-to-reposition, delete, zoom, and pan are not supported in the placement window. Use the Scene View and Hierarchy for those — this window only places.

## Technical Implementation

### Runtime — Pickup Pipeline

| Class | Responsibility | Path |
|-------|----------------|------|
| `PickupKind` | Enum: `Weapon`, `Ammo`, `HealItem`. | `Assets/Scripts/Runtime/Sandbox/Pickups/PickupKind.cs` |
| `PickupDefinition` | ScriptableObject with display name, prefab, gizmo color, and `PickupKind`. Create via `Create > RFTC > Sandbox > Pickup Definition`. | `Assets/Scripts/Runtime/Sandbox/Pickups/PickupDefinition.cs` |
| `PickupMarker` | Scene marker referencing one `PickupDefinition`. Draws a colored gizmo (wire sphere + vertical tick + small cube on top) so it reads differently from spawn-marker gizmos. | `Assets/Scripts/Runtime/Sandbox/Pickups/PickupMarker.cs` |
| `PickupSpawner` | Scene-resident spawner. On `Start`, calls `Respawn`. `Respawn` destroys tracked instances then re-instantiates one prefab per `PickupMarker` in the scene. Destroy-and-reinstantiate semantics — no pooling. Null markers and null prefabs are skipped with a warning. | `Assets/Scripts/Runtime/Sandbox/Pickups/PickupSpawner.cs` |

### Runtime — Spawn Markers

| Class | Responsibility | Path |
|-------|----------------|------|
| `InfectedKind` | Enum: `Common`, `Dummy`, plus 8 placeholder codenames for the special infected roster (`Puker`, `Strangler`, `Pouncer`, `Bulldozer`, `Acidic`, `Rider`, `Wailer`, `Juggernaut`). Names are placeholders pending brand sign-off. | `Assets/Scripts/Runtime/Sandbox/Spawning/InfectedKind.cs` |
| `InfectedKindPalette` | ScriptableObject with one serialized `Color` per `InfectedKind`. Resolver method `ColorFor(kind)` returns the color. Create via `Create > RFTC > Sandbox > Infected Kind Palette`. | `Assets/Scripts/Runtime/Sandbox/Spawning/InfectedKindPalette.cs` |
| `InfectedSpawnMarker` | Scene marker with a serialized `InfectedKind` and an optional `InfectedKindPalette` reference. Draws a colored wire sphere plus a forward-facing arrow so facing direction is visible in Scene view. Missing palette falls back to magenta as a loud warning color. | `Assets/Scripts/Runtime/Sandbox/Spawning/InfectedSpawnMarker.cs` |
| `SurvivorSpawnAnchor` | Multi-instance survivor spawn point (from RFTC2-42; now explicitly multi-instance, with the old single-instance `SurvivorSpawnMarker` removed). Wire sphere + forward arrow gizmo. | `Assets/Scripts/Runtime/Sandbox/SurvivorSpawnAnchor.cs` |

### Runtime — Developer Input

| Class | Responsibility | Path |
|-------|----------------|------|
| `RestartTrigger` | Editor-only developer input host. Listens to `Developer.RestartScene` (→ `SceneManager.LoadScene` on the active scene, preserves the RFTC2-42 F5 behavior) AND `Developer.ResetPickups` (→ `PickupSpawner.Respawn`). Requires a `PickupSpawner` on the same GameObject via `[RequireComponent]`. | `Assets/Scripts/Runtime/Sandbox/RestartTrigger.cs` |

### Editor Tooling

| Class | Responsibility | Path |
|-------|----------------|------|
| `SandboxPlacementEditorWindow` | Custom `EditorWindow` at `Window > RFTC > Sandbox Placement`. Renders a top-down `RenderTexture` of the sandbox scene, draws a palette on the left, handles click-to-place, and overlays a live dot per marker so designers can see what is already placed. | `Assets/Scripts/Editor/Sandbox/SandboxPlacementEditorWindow.cs` |
| `PaletteEntry`, `PaletteEntryKind` | Data struct describing one armable row (pickup / infected / survivor), plus the discriminator enum. | `Assets/Scripts/Editor/Sandbox/PaletteEntry.cs` |
| `PaletteState` | Holds the currently-armed `PaletteEntry` (nullable). Pure data, trivially testable. | `Assets/Scripts/Editor/Sandbox/PaletteState.cs` |
| `MapCoordinateTransform` | Pure-math converter between canvas-rect pixel coordinates and world XZ at a fixed Y plane. Clamps off-canvas screen positions to the canvas edge before converting. No Unity lifecycle dependency — fully unit-testable. | `Assets/Scripts/Editor/Sandbox/MapCoordinateTransform.cs` |
| `PlaceMarkerCommand` | Static helper. Given a `PaletteEntry` and a world position, instantiates the correct marker type, wires up its serialized fields via `SerializedObject`, and registers the new GameObject with `Undo.RegisterCreatedObjectUndo("Place Sandbox Marker")`. | `Assets/Scripts/Editor/Sandbox/PlaceMarkerCommand.cs` |

### Why These Seams

- **Pure-math `MapCoordinateTransform`** keeps canvas↔world math out of the `EditorWindow` so it can be tested in EditMode with a trivial `Rect`.
- **`PlaceMarkerCommand` as a static** means the placement operation (which touches `SerializedObject` and `Undo`) is reachable from tests without spinning up the window.
- **`PaletteState` as a plain class** keeps armed-entry bookkeeping out of the window's OnGUI.
- **`PickupSpawner.Respawn` as a public method** is what `RestartTrigger` calls on `ResetPickups`; it is also the hook the tests drive.

## Configuration

| SO / Field | Purpose | Default |
|------------|---------|---------|
| `PickupDefinition` assets | One per placeable pickup type. Designers create via `Create > RFTC > Sandbox > Pickup Definition` and fill in display name, prefab, gizmo color, and `PickupKind`. | N/A -- created per pickup |
| `InfectedKindPalette` asset | Gizmo colors per `InfectedKind`. Designers create one via `Create > RFTC > Sandbox > Infected Kind Palette` and reference it from each `InfectedSpawnMarker`. | Each field ships with a sane default color |
| Window toolbar -- Min / Max (Vector2) | Map bounds the top-down view renders, and the XZ range `ScreenToWorld` maps into. | `(-25, -25) → (25, 25)` |
| Window toolbar -- Y (float) | World Y plane that placed markers land on. | `0` |
| Window -- Refresh button | Rebuilds the palette from `AssetDatabase` and re-renders the top-down `RenderTexture`. | -- |

Tunable values live on ScriptableObjects or on the window toolbar. Don't hunt for them in code.

## Integration Points

- **Requires** `Developer.RestartScene` and `Developer.ResetPickups` actions in `Assets/Scripts/Runtime/InputSystem/PlayerInputActions.inputactions`. Both were added in RFTC2-42.
- **Requires** an `InputChannel` SO at `Resources/ScriptableObjects/Input/InputChannel.asset`, accessed through `SOLoader.TryGetSO(SOConstants.INPUT_CHANNEL)` when the Inspector field isn't set. See [Input Channel](../../gdd/systems/input-channel.md) and [SOLoader](../../gdd/systems/so-loader.md).
- **Editor-only:** `RestartTrigger.Update` is wrapped in `#if UNITY_EDITOR` because `InputChannel.Developer` is editor-only. Player builds compile a class with no `Update` -- harmless.
- **Supersedes** the previous single-instance `SurvivorSpawnMarker` pattern. `SurvivorSpawnAnchor` is now the one survivor-spawn type, and multi-instance.
- **Upstream consumers (future):** real pickup systems (weapon / ammo / heal) consume `PickupMarker.Position` + `PickupDefinition.Prefab`. Real infected AI (Epic 2, Epic 4) will consume `InfectedSpawnMarker.Position` and `InfectedSpawnMarker.Kind`. Survivor loadout / spawn logic will consume `SurvivorSpawnAnchor.SpawnPosition` / `SpawnRotation`.

## Test Coverage

### Runtime (Sub-task A)

EditMode tests at `Assets/Scripts/Tests/EditMode/Sandbox/`:

- `PickupDefinitionTests` -- field exposure, prefab retention, default `PickupKind`, null-prefab detection.
- `PickupKindTests` -- enum contains `Weapon`, `Ammo`, `HealItem`.
- `InfectedKindTests` -- enum contains all 10 placeholder codenames.
- `InfectedKindPaletteTests` -- every kind resolves to a distinct color.
- `InfectedSpawnMarkerTests` -- default `Kind`, serialized assignment, position, gizmo color differs between `Common` and `Dummy`.
- `PickupMarkerTests` -- position/rotation getters, null-definition default, assigned-definition retention, transform-movement reflection.
- `SurvivorSpawnAnchorTests` -- position/rotation getters, multi-instance query, coexistence with unrelated types.
- `RestartTriggerTests` -- serialized-channel path, SOLoader-fallback path.

PlayMode tests at `Assets/Scripts/Tests/PlayMode/Sandbox/`:

- `PickupSpawnerTests` -- Start spawns one instance per marker, positions match markers, `Respawn` refreshes tracked instances, no orphans, 20-marker `Respawn` under 1 second, empty-scene no-throw, null-definition warning, null-prefab warning, stable count across repeated `Respawn`.
- `PickupFullFlowTests` -- mixed `PickupKind` scene end-to-end, `Respawn` recovers after manual `Destroy`.
- `RestartTriggerIntegrationTests` -- scene reload still destroys runtime-created objects (RFTC2-42 behavior preserved).

Roughly 36 automated tests across EditMode + PlayMode.

### Editor (Sub-task B)

EditMode tests at `Assets/Scripts/Tests/EditMode/Sandbox/`:

- `MapCoordinateTransformTests` -- center round-trips, top-left corner returns `(minX, originY, maxZ)`, out-of-bounds screen is clamped before converting.
- `PaletteStateTests` -- default is not armed, `Arm` sets the value and flips `IsArmed`.
- `PlaceMarkerCommandTests` -- `Pickup` entry creates a `PickupMarker` GameObject with the definition wired and positioned; `Infected` entry creates an `InfectedSpawnMarker` GameObject whose `Kind` matches the entry.

8 editor-side tests in total.

### Test Plans

- [`ignore/tests/1.6.2_PickupAndSpawnPlacementTools-test-plan.json`](../../ignore/tests/1.6.2_PickupAndSpawnPlacementTools-test-plan.json)
- [`ignore/tests/1.6.2b_PickupPlacementEditorWindow-test-plan.json`](../../ignore/tests/1.6.2b_PickupPlacementEditorWindow-test-plan.json)

### Manual Verification

From the two test plans' `humanVerification` blocks:

- `PickupMarker` gizmos are visible in Scene view without entering Play mode, colored per `PickupDefinition.GizmoColor`.
- `InfectedSpawnMarker` gizmos show distinct colors for Common vs. Dummy (and the 8 placeholder specials).
- `SurvivorSpawnAnchor` gizmos are distinguishable from pickup and infected gizmos.
- Moving a marker in Scene view updates its gizmo immediately (no Play-mode required).
- Pressing the `ResetPickups` developer key during Play mode destroys current pickup instances and respawns fresh ones; reset feels instant.
- Existing `F5` scene-reload via `RestartTrigger` still works.
- Placeholder primitives appear at each `PickupMarker` position when entering Play mode.
- `PickupDefinition` SO assets can be created via the right-click menu and edited in the Inspector.
- `Window > RFTC > Sandbox Placement` menu item exists and opens the window.
- Top-down render of the active sandbox scene is visible in the window; `Refresh` re-renders it.
- Clicking a palette entry visually indicates it is armed (yellow bold label).
- Clicking the rendered map with an entry armed creates the correct marker in the Hierarchy at the correct world position.
- `Ctrl+Z` removes the just-placed marker.
- Live overlay updates when markers are added, moved, or deleted in the scene (driven by `EditorApplication.hierarchyChanged` + `OnInspectorUpdate` repaint).

## Open Questions / Future Work

- **Infected codenames.** `InfectedKind` uses placeholders (Puker, Strangler, Pouncer, Bulldozer, Acidic, Rider, Wailer, Juggernaut). Swap to brand-approved names when Epic 4 (Special Infected Roster) lands.
- **Placement window features.** Drag-to-reposition, delete, zoom, and pan are deferred. Scene View and Hierarchy cover these today.
- **Pickup prefabs.** All pickup prefabs are placeholder primitives. Real art swaps in via `PickupDefinition.Prefab` when weapon / ammo / heal systems ship.
- **`InputChannel.OnDisable` dispose bug.** The pre-existing `InputChannel.OnDisable` unconditionally calls `_actions.Dispose()`, which can throw during EditMode test teardown. Proposed fix: guard with `Application.isPlaying`. Not applied yet -- tracked separately.
- **Orphan prefab.** `Assets/Prefabs/Sandbox/SpawnMarkers/SurvivorSpawnMarker.prefab` was left behind when the old single-instance `SurvivorSpawnMarker` component was replaced by multi-instance `SurvivorSpawnAnchor`. User to delete the prefab.
- **Multi-scene placement.** The window assumes one active scene. Multi-scene authoring is out of scope.
