# Race for the Cure -- Game Design Document

Living game design documentation. This is the authoritative reference for what each system does, why it exists, and how it fits into the game. Written for designers, new team members, and future-you.

## Index

### Maps
| Map | Purpose | Status | Doc |
|-----|---------|--------|-----|
| Sandbox | Internal grey-box for testing every gameplay system in isolation | Blocked-out | [maps/sandbox.md](maps/sandbox.md) |

### Systems
| System | Epic | Status | Doc |
|--------|------|--------|-----|
| SOLoader + SOConstants | Cross-cutting utility | Implemented | [systems/so-loader.md](systems/so-loader.md) |
| Input Channel | 1 -- Core Survivor Gameplay (pre-work for Epic 18) | Implemented | [systems/input-channel.md](systems/input-channel.md) |
| Survivor Spawn Anchor | 1 -- Core Survivor Gameplay | Implemented | [systems/survivor-spawn-anchor.md](systems/survivor-spawn-anchor.md) |
| Survivor Spawner | 1 -- Core Survivor Gameplay | Implemented | [systems/survivor-spawner.md](systems/survivor-spawner.md) |
| Survivor Locomotion (walk / run / crouch) | 1 -- Core Survivor Gameplay | Implemented | [systems/survivor-locomotion.md](systems/survivor-locomotion.md) |
| Survivor Look (first-person) | 1 -- Core Survivor Gameplay | Implemented | [systems/survivor-look.md](systems/survivor-look.md) |
| Scene Restart Trigger | 1 -- Core Survivor Gameplay | Implemented | [systems/restart-trigger.md](systems/restart-trigger.md) |
| Sandbox Placement | 1 -- Core Survivor Gameplay | Implemented | [systems/sandbox-placement.md](systems/sandbox-placement.md) |
| Sandbox Debug Triggers | 1 -- Core Survivor Gameplay | Implemented | [systems/sandbox-debug-triggers.md](systems/sandbox-debug-triggers.md) |

### Architecture
| Utility | Purpose | Status | Doc |
|---------|---------|--------|-----|
| MinMax Slider Attribute | Inspector slider for `Vector2` range fields with absolute bounds | Implemented | [architecture/min-max-slider.md](architecture/min-max-slider.md) |

---

## Context

- **Product vision & brand:** [`app_dev/02_brand_guidelines.md`](../app_dev/02_brand_guidelines.md)
- **Stack & deployment:** [`app_dev/03_stack_requirements.md`](../app_dev/03_stack_requirements.md)
- **Stack evaluation:** [`app_dev/04_stack_evaluation.md`](../app_dev/04_stack_evaluation.md)
- **Backlog (epics, features, stories):** [`app_dev/05_requirements.md`](../app_dev/05_requirements.md)

The GDD builds out alongside the code. When a system ships, its doc lands here. When a system changes, its doc updates.
