# Race for the Cure

A 4-player co-op and 4v4 versus zombie shooter where the infected coordinate -- and the other survivors might be worse than the dead.

**Working title.** Final title TBD.

## Systems

| System | Status | Doc |
|--------|--------|-----|
| SOLoader + SOConstants | Implemented | [gdd/systems/so-loader.md](gdd/systems/so-loader.md) |
| Input Channel | Implemented | [gdd/systems/input-channel.md](gdd/systems/input-channel.md) |
| Survivor Spawn Anchor | Implemented | [gdd/systems/survivor-spawn-anchor.md](gdd/systems/survivor-spawn-anchor.md) |
| Survivor Spawner | Implemented | [gdd/systems/survivor-spawner.md](gdd/systems/survivor-spawner.md) |
| Survivor Locomotion (walk / run / crouch) | Implemented | [gdd/systems/survivor-locomotion.md](gdd/systems/survivor-locomotion.md) |
| Survivor Look (first-person) | Implemented | [gdd/systems/survivor-look.md](gdd/systems/survivor-look.md) |
| Scene Restart Trigger | Implemented | [gdd/systems/restart-trigger.md](gdd/systems/restart-trigger.md) |
| Sandbox Placement (pickups + spawn markers + editor window) | Implemented | [gdd/systems/sandbox-placement.md](gdd/systems/sandbox-placement.md) |
| Sandbox Debug Triggers | Implemented | [gdd/systems/sandbox-debug-triggers.md](gdd/systems/sandbox-debug-triggers.md) |

## Architecture

| Utility | Status | Doc |
|---------|--------|-----|
| MinMax Slider Attribute | Implemented | [gdd/architecture/min-max-slider.md](gdd/architecture/min-max-slider.md) |

## Maps

| Map | Status | Doc |
|-----|--------|-----|
| Sandbox | Grey-box complete | [gdd/maps/sandbox.md](gdd/maps/sandbox.md) |

## Documentation

- **Game Design Document:** [gdd/](gdd/README.md) -- living design reference for maps, systems, and game-wide decisions
- **Product context:** [app_dev/](app_dev/) -- brand, stack, requirements backlog

## Project Structure

```
L4D2Clone/
  My project/               Unity project root
    Assets/
      Scripts/
        Runtime/            Game code
        Tests/
          EditMode/         Fast, scene-free tests
          PlayMode/         Tests that need Unity lifecycle / scenes
      Scenes/
        Test/               Dev-only scenes (sandbox, etc.)
  gdd/                      Game Design Document
  app_dev/                  Brand, stack, requirements (product phase)
  ignore/                   Gitignored scratch (test plans, etc.)
```

## Getting Started

1. Open the Unity project at `My project/` in Unity 6000.4.2f1 or later.
2. Let the project import and compile.
3. Open `Assets/Scenes/00-Sandbox.unity` to explore the test map.
4. Press Play. The survivor spawns at the scene's `SurvivorSpawnAnchor`. **WASD** to move (run by default), **LeftShift** to walk, **LeftCtrl** to crouch. Press **F5** at any time to reload the scene.

## Running Tests

**Window > General > Test Runner**

- **EditMode** tab -- fast unit tests (no Play mode needed)
- **PlayMode** tab -- integration tests that enter Play mode briefly

Click **Run All** in each tab.
