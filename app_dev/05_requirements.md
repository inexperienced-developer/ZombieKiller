# Race for the Cure — Product Requirements Backlog

**Status:** Final backlog (Epics + Features + User Stories). Tasks are deferred to sprint planning. Pending user review before JIRA push.

## Design Principle — "More is better in the hands of the player"

The user's guiding philosophy for player flexibility: give players more options, not fewer. This shows up concretely in the split-screen Versus rules (flexible 1v3 / 2v2 / 3v1 team configs) and in the bot toggle carve-out for split-screen Versus. It does NOT mean adding hypothetical configurability everywhere — campaign stays true to L4D2 form.

## Bot Policy Summary

- **Campaign (networked or split-screen)**: L4D2 parity. Empty survivor slots are **always** filled with survivor bots. No toggle. This is a hard rule — campaign experience must be true to L4D2 form regardless of player count.
- **Networked Versus**: L4D2 parity. Default-on bot fill for empty slots, matching L4D2's behavior.
- **Split-screen Versus**: The **only** place with a user-facing bot on/off toggle. Players can freely run 1v1, 2v2, 3v1 (with bots filling), or no bots at all. 4v0 is explicitly blocked — at least one human per team. Max 4 local players total, freely assignable to either team.

| Mode | Bot Fill | User-Facing Toggle |
|------|----------|---------------------|
| Networked Campaign | Always-on | No |
| Split-Screen Campaign | Always-on | No |
| Networked Versus | Default-on (L4D2 parity) | No |
| Split-Screen Versus | Configurable per team | **Yes (only here)** |

## Feature Scope Overview

### Core Survivor Gameplay
- Survivor movement (walk, run, crouch, jump, ledge behavior)
- Shooting, reloading, weapon sway, recoil
- Weapon slots and swapping (primary, secondary, melee, throwable, heal)
- Tier 1 and Tier 2 weapon progression
- Melee weapons as playstyle shifters
- Pickups, interaction prompts, and carry rules
- Damage model, friendly fire, and temporary health

### Survivor Survival Systems
- Two-bar health system (permanent + temporary)
- Incapacitation, downed state, and B&W vision filter
- 4-incap permadeath spiral
- Closet / rescue mechanic
- Defibrillator revive
- Pills, adrenaline, and medkit triage
- Safe rooms (enter, heal, resupply, load next chapter)

### Common Infected
- Common infected spawning, pathfinding, climbing, and attacks
- Horde events (ambient + director-triggered)
- Ragdolls, dismemberment, and campy gore response
- Idle / wandering common infected behavior

### Special Infected
- Boomer, Smoker, Hunter, Charger, Spitter, Jockey, Witch, Tank
- Signature abilities, cooldowns, and recovery windows
- Line-of-sight spawn restrictions

### AI Director
- Per-survivor emotional intensity tracking
- Build / peak / relax / rest rhythm pacing
- Context-aware special infected spawn decisions
- Anti-pattern guard (no simultaneous pinning specials)
- Dynamic horde timing and path variation
- Weather / ambient state modulation

### Infected Coordination Pillar (AI + Player parity)
- Shared positional and cooldown awareness
- Ghost mode and 30s respawn window
- Spawn-ready indicators visible only to the infected team
- Line-of-sight spawn restriction enforcement
- Infected-team HUD

### Survivor Bot AI & Solo Play
- Bot navigation, team-follow, combat, survival, rescue, threat recognition
- Always-on bot fill in campaign (no toggle)
- Solo campaign (1 human + 3 bots) as a first-class configuration

### Local Multiplayer (Split-Screen, Campaign + Versus)
- Up to 4 local players on one PC
- Campaign split-screen with always-on bot fill
- Versus split-screen with flexible team configs and bot on/off toggle
- Split-screen HUD, audio routing, couch-play menu flow

### Dynamic Dialogue System
- Situation concepts, contextual line selection, character relationships
- Per-character voice lines, subtitles with captions

### Campaign Mode
- Vertical slice chapter, full multi-chapter campaign, additional campaigns

### Hostile Human Factions (NEW pillar)
- Human raider AI with cover and flanking
- Scripted encounter beats (campaign-only)
- Firefight-to-horde escalation
- Visual differentiation from survivors
- Versus exclusion enforcement

### Versus Mode
- 4v4 core loop, scoring, Tank handoff, species restriction
- Ghost mode, cooldown indicators, spectator view, competitive tuning

### Maps & Level Design
- Sandbox test map
- Landmark-driven wayfinding, verticality, safe room blockouts

### Audio & Music
- Director-driven music, 3D positional combat audio, special signatures
- Horde ambience, voice chat passthrough

### Networking & Session
- Steam lobbies, P2P transport, host/server abstraction
- Session lifecycle, disconnect handling, rich presence

### Persistence & Meta
- Steam achievements, stats, cosmetic unlocks, completion flags
- Hard anti-pattern wall against gameplay carryover

### UI, Settings & Accessibility (L4D2 parity)
- Main menu, HUD, options, rebinding, difficulty, subtitles

### Build, Test & Live
- Steam depot, build pipeline, crash handling, store page, launch checklist

## Epic Summary Table

| # | Epic | Goal (1 sentence) | Playable/Shippable when | Dependencies | Priority |
|---|------|-------------------|-------------------------|--------------|----------|
| 1 | Core Survivor Gameplay Slice | One survivor can move, shoot, reload, swap weapons, take damage, heal, incap, and die on a test map. | A single player can run around a sandbox map, engage targets, and die in a readable loop with placeholder art. | None | P1 |
| 2 | Common Infected & Horde Foundations | Common infected spawn, pathfind, climb, attack, and die, and a horde event can be triggered on the test map. | Tester can trigger a horde on the sandbox map and fight it off or be overwhelmed with correct pacing and ragdoll feedback. | Epic 1 | P1 |
| 3 | Health, Incap, Revive & Permadeath Spiral | All survivor survival systems are implemented. | A local or co-op test team can experience the full L4D2 downed-spiral loop and recover or permadeath on the sandbox map. | Epic 1, Epic 2 | P1 |
| 4 | Special Infected Roster (AI) | All 8 specials exist as AI with signature abilities and recovery windows. | Director can spawn any special into the sandbox and it behaves correctly. | Epic 1, Epic 2, Epic 3 | P1 |
| 5 | AI Director v1 | Director paces a single chapter with build/peak/relax/rest rhythm. | A chapter-length sandbox run shows measurably different pacing between two runs and avoids simultaneous pinning specials. | Epic 2, Epic 4 | P1 |
| 6 | Infected Coordination System | AI and player specials share positional and cooldown awareness; ghost mode and spawn rules exist. | Two AI specials visibly avoid overlapping pressure and an infected-team HUD cue layer renders correctly in a staged test. | Epic 4, Epic 5 | P1 |
| 7 | Survivor Bot AI & Solo Play | Bots fill empty survivor slots in campaign at L4D2 parity or better. | A solo human + 3 bots can complete a sandbox chapter end-to-end. | Epic 1–4 | P1 |
| 8 | Local Split-Screen Co-op & Versus | 4 local players can play co-op and flexible-team Versus. | Phase A (P1): 4 local controllers can spawn into a chapter. Phase B (P3): Shippable polish. | Epic 1–4, Epic 7 | P1 / P3 |
| 9 | Networking, Lobbies & Session Lifecycle | 2–8 players can form a Steam lobby and play together over P2P. | Friends on separate PCs can invite each other, join together, and handle disconnects cleanly. | Epic 1 | P1 |
| 10 | Co-Op Campaign — Single Chapter (Vertical Slice) | 4 players can complete one authored chapter end-to-end. | Internal demo: 4-player team completes one authored chapter on networked PCs. | Epic 1–9 | P1 |
| 11 | Dynamic Dialogue & Survivor Banter | Contextual banter with subtitles and captions. | During the vertical slice, survivors audibly react to danger, hurt, specials, and items. | Epic 1, Epic 10 | P1 |
| 12 | Co-Op Campaign — First Full Campaign | One complete multi-chapter campaign is shippable. | 4-player team plays a full campaign chapter 1 to finale. | Epic 10, Epic 11 | P1 |
| 13 | Audio & Music System | Director-driven music, 3D combat audio, horde cues. | The Epic 12 campaign plays with a full dynamic music score. | Epic 5, Epic 12 | P1 |
| 14 | Versus Mode — Core Loop | 4v4 Versus playable on one map with L4D2-parity bot fill. | Two teams of four play a round, swap sides, and see a scored result screen. | Epic 4, 6, 9, 12 | P2 |
| 15 | Versus Mode — Competitive Polish | Ghost mode, spawn-ready indicators, and infected HUD tuned for competitive. | Internal Versus tournament plays cleanly and infected team reports cues are legible. | Epic 14 | P2 |
| 16 | Hostile Human Factions (Campaign) | Scripted human encounters with firefight-to-horde escalation. | A playtest team hits an authored human-raider beat and the gunfire visibly triggers a horde wave. | Epic 12 | P2 |
| 17 | Account Persistence, Achievements & Cosmetics | Steam achievements, stats, cosmetics, completion flags. | Finishing a campaign fires an achievement, stats update across sessions, cosmetic persists across reinstalls. | Epic 9, Epic 12 | P2 |
| 18 | UI, Settings, Input & L4D2-Parity Accessibility | Menus, HUD, options, rebinding, difficulty, subtitles. | New player launches the game, rebinds a key, picks difficulty, and reads subtitled banter. | Epic 1, Epic 12 | P2 |
| 19 | Additional Campaign Content | Second and third shippable campaigns. | Two additional full campaigns play end-to-end at Epic 12 quality. | Epic 12, Epic 13 | P3 |
| 20 | Build, Release & Steam Depot | Depot, branches, RC pipeline, crash handling, launch checklist. | A release candidate can be pushed to a beta branch, installed by testers, and crashes are diagnosable. | Epic 9 | P2 |

**Epic count: 20**

## Scope Boundaries (out of MVP)

- **Survival mode** — Explicitly excluded.
- **In-campaign progression / card system / perks / upgrade trees / battle pass** — Hard anti-pattern. Cosmetic-only ceiling forever.
- **Hostile humans in Versus mode** — Campaign-only antagonist.
- **Bot on/off toggle in campaign** — Never. Campaign is L4D2-faithful always-on bot fill. Toggle exists only in split-screen Versus.
- **Steam Workshop / mod support** — Post-launch goal, not a launch blocker.
- **Custom backend services** — Steam services only. No custom auth, matchmaking, leaderboards, telemetry, or reporting.
- **Dedicated server fleet** — P2P only at launch. Architecture preserves migration path.
- **Heavier anti-cheat than VAC** — Deferred.
- **Console / non-Windows platforms** — PC/Steam/Windows only.
- **Accessibility beyond L4D2 parity** — Colorblind modes, aim assist, motion sickness deferred.
- **DLC pipeline** — Not committed. All launch campaigns ship in-client.
- **Localization** — English-only launch.
- **Formal tutorial** — Onboarding is diegetic through first safe room and banter.
- **4v0 split-screen Versus** — Blocked. At least one human per team required.

## Aggregate Counts

| Level | Count |
|-------|-------|
| Epics | 20 |
| Features | 106 |
| User Stories | 346 |
| Tasks | Deferred to sprint planning (not generated at backlog time) |

---

# Epic 1 — Core Survivor Gameplay Slice

**Goal**: One survivor can move, shoot, reload, swap weapons, take damage, heal, incap, and die on a test map.
**Done when**: A single player can run around a sandbox map, engage targets, and die in a readable loop with placeholder art.
**Dependencies**: None
**Priority**: P1
**Notes**: Foundation epic. Everything else assumes this. Placeholder character and weapons acceptable.

## Feature 1.1: Survivor Locomotion
**Description**: Core first-person survivor movement — walking, running, crouching, jumping, and sensible ledge behavior. This is the physical foundation every other gameplay system depends on and must feel L4D2-legible from the first second.
**Done when**: Walk/run/crouch/jump transition smoothly; speed tiers match L4D2 feel; ledge mantling works on common geometry; collisions stable under combat movement; movement state readable to camera and animation hooks.
**Priority**: P1
**Layer**: Gameplay

#### Story 1.1.1: Ground Locomotion (Walk, Run, Crouch)
**As a** Player
**I want** to walk, run, and crouch with smooth transitions
**So that** I can traverse combat spaces without fighting the controls

**Acceptance Criteria**:
- [ ] Walk and run speeds are separately tuned and match L4D2 feel within playtest tolerance
- [ ] Crouch state reduces movement speed and camera height with a smooth transition under 150ms
- [ ] Standing back up from crouch is blocked when headroom is insufficient and reports a failed interaction
- [ ] All three states expose a readable movement-state enum for animation and audio hooks
- [ ] No desync between input release and character deceleration at any speed tier

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 1.1.2: Jump and Air Control
**As a** Player
**I want** to jump with limited air control
**So that** I can clear gaps and repositioning feels responsive

**Acceptance Criteria**:
- [ ] Jump height and forward velocity match L4D2 feel within playtest tolerance
- [ ] Air control allows minor directional adjustment but cannot double jump distance
- [ ] Landing recovery is tuned so rapid jump spamming is not a movement exploit
- [ ] Falling beyond a safe threshold applies fall damage via the damage model
- [ ] Jump state is exposed to animation and audio hooks with takeoff and landing events

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 1.1.3: Ledge Mantling and Step-Up
**As a** Player
**I want** the character to automatically step up low obstacles and mantle short ledges
**So that** I do not get stuck on terrain in combat

**Acceptance Criteria**:
- [ ] Obstacles under a defined step-up height are traversed without a jump input
- [ ] Ledges between step-up height and mantle-max trigger a mantle animation stub
- [ ] Mantling cannot be triggered above a threshold where a jump is required
- [ ] Mantle is interruptible by damage and cancels cleanly to a falling state
- [ ] No stuck states observed during a full lap of the sandbox map obstacle course

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 1.1.4: Collision Stability Under Combat Movement
**As a** QA / Playtester
**I want** character collision to stay stable while strafing, shooting, and brushing props
**So that** combat does not produce visible penetration or launch bugs

**Acceptance Criteria**:
- [ ] Character cannot be pushed through static geometry at any tested movement speed
- [ ] Prop collisions under a defined mass cap respond plausibly without launching the player
- [ ] Actor vs actor collisions resolve without one pushing another through a wall
- [ ] A tester can strafe the sandbox perimeter for 60 seconds without a collision glitch
- [ ] Collision edge cases are logged to a known-issues list for tracking

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

## Feature 1.2: Weapon Handling & Firing Loop
**Description**: The minute-to-minute shooting feel — firing, reloading, weapon sway, recoil pattern, and hit response. This feature owns everything the player does with their trigger finger and must be tuned to feel like an L4D2-descendant shooter.
**Done when**: Placeholder pistol and rifle fire/reload/respect ammo; recoil and sway legible; hit detection reliable; weapon readiness state visible; input response snappy.
**Priority**: P1
**Layer**: Gameplay

#### Story 1.2.1: Placeholder Pistol Firing Loop
**As a** Player
**I want** to fire a placeholder pistol with ammo count enforcement
**So that** I can engage targets in the sandbox and feel the base trigger response

**Acceptance Criteria**:
- [ ] Pistol fires on input with a tuned fire rate and respects a clip-size counter
- [ ] Muzzle flash, fire audio, and camera kick placeholder are wired even if art is stub
- [ ] Empty clip produces a distinct dry-fire feedback and blocks further shots until reload
- [ ] Fire events publish to a damage pipeline that targets in the sandbox receive
- [ ] Input-to-shot latency under 50ms on a local single-player test

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 1.2.2: Placeholder Rifle with Recoil Pattern
**As a** Player
**I want** a placeholder rifle with recoil that feels legible
**So that** sustained fire rewards controlled bursts over full-auto spray

**Acceptance Criteria**:
- [ ] Rifle has a tuned fire rate, clip size, and automatic fire mode
- [ ] Recoil rises on sustained fire and recovers during release
- [ ] Recoil pattern is authored, not purely random, and can be tuned by a designer
- [ ] Burst-fire at target range produces measurably tighter groupings than full-auto
- [ ] Recoil kick exposes a stance modifier hook so crouch can later reduce it

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 1.2.3: Reload Flow and Weapon Readiness State
**As a** Player
**I want** to reload with clear visible state and interruption behavior
**So that** I can plan reloads around combat windows

**Acceptance Criteria**:
- [ ] Reload input triggers a timed reload action with audio and anim stub
- [ ] Reload can be cancelled by weapon swap and restarts next time the weapon is drawn
- [ ] Ammo reserve decreases by the correct amount on reload completion
- [ ] A readiness enum (Ready, Firing, Reloading, Empty) drives HUD state
- [ ] Interrupting a reload via damage handoff is wired as an event hook for Epic 3

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 1.2.4: Weapon Sway and Bloom
**As a** Player
**I want** weapon sway and bloom that telegraph movement versus accuracy tradeoffs
**So that** standing still and aiming feels different from running and gunning

**Acceptance Criteria**:
- [ ] Sway intensity scales with movement speed and crouch state
- [ ] Bloom increases on sustained fire and decays during cooldown
- [ ] Sway does not feel floaty or overwhelm player aim per playtest
- [ ] Hip-fire accuracy is measurably worse than stationary-aim accuracy
- [ ] Sway and bloom parameters are exposed for designer tuning

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 1.2.5: Hit Detection and Damage Routing
**As a** Player
**I want** my shots to register reliably on common infected and training dummies
**So that** damage feels faithful and missing feels like a missed shot

**Acceptance Criteria**:
- [ ] Hitscan hits apply damage with hit-location context (head vs body)
- [ ] Headshot multiplier applies correctly and is distinguishable in logs
- [ ] Rapid-fire shots at a stationary dummy all register when crosshair is on target
- [ ] Hit feedback (impact sound, blood decal stub) plays at the correct world position
- [ ] Damage events pass through the Feature 1.5 damage model for downstream consumers

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

## Feature 1.3: Inventory & Weapon Slot System
**Description**: L4D2-parity inventory with primary, secondary, melee, throwable, and heal slots, plus swap hotkeys and pickup rules. This is the system that enforces tactical scarcity — you cannot hoard everything.
**Done when**: One weapon per slot; instant swapping; pickup replaces occupied slot; Tier 1/2 primaries exist; melee is a primary-slot playstyle shifter.
**Priority**: P1
**Layer**: Gameplay

#### Story 1.3.1: Slot Model and Swap Hotkeys
**As a** Player
**I want** a fixed inventory of primary, secondary, melee, throwable, and heal slots with instant swapping
**So that** I can change weapons without a menu and respect tactical scarcity

**Acceptance Criteria**:
- [ ] A survivor cannot hold more than one item per slot at any time
- [ ] Each slot has a dedicated swap hotkey for KB/M and a corresponding controller binding
- [ ] Swap completes within a single frame of input and updates the first-person view
- [ ] Active-slot state publishes to a HUD hook for Epic 18 consumption
- [ ] Attempting to swap to an empty slot plays a failed-interaction cue but does not crash

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 1.3.2: Pickup Rules and Slot Replacement
**As a** Player
**I want** picking up a weapon to replace my current item in the same slot
**So that** trading up is legible and I cannot hoard multiple primaries

**Acceptance Criteria**:
- [ ] Picking up a new weapon in an occupied slot drops the previous item where the survivor stands
- [ ] Pickup prompt clearly labels which slot is affected
- [ ] Dropped weapons can be re-picked and retain their ammo count
- [ ] Heal-slot pickups correctly swap between medkit, pills, and adrenaline without duping
- [ ] Swap-on-pickup is cancellable by moving away before the hold timer ends

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 1.3.3: Tier 1 vs Tier 2 Primary Categories
**As a** Player
**I want** Tier 1 and Tier 2 primaries to feel like a clear upgrade path
**So that** finding a Tier 2 weapon is a minor power-up moment

**Acceptance Criteria**:
- [ ] At least one Tier 1 and one Tier 2 primary exist as placeholders
- [ ] Tier 2 has measurably better damage, reserve ammo, or fire characteristics than Tier 1
- [ ] Tier metadata is exposed so content can spawn tier-gated pickups
- [ ] Picking up a same-tier weapon swaps without extra friction
- [ ] Tier data drives dialogue hooks wired for Epic 11

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 1.3.4: Melee Weapons as Primary-Slot Playstyle Shifter
**As a** Player
**I want** a melee weapon to occupy the primary slot instead of supplementing it
**So that** choosing melee is a commitment rather than a free upgrade

**Acceptance Criteria**:
- [ ] Melee weapons pick up into the primary slot, replacing any gun there
- [ ] At least one placeholder melee weapon (e.g., fire axe) swings with timing and range
- [ ] Melee damage model distinguishes swing from stun/shove for Epic 4 pinning specials
- [ ] Melee stamina or swing pacing is tuned so it is not a free win against hordes
- [ ] Melee active state is visible to HUD and dialogue hooks

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

## Feature 1.4: World Interaction & Pickups
**Description**: The contextual interaction prompt system for picking up items, using doors, triggering events, and carrying objects.
**Done when**: Interact prompts surface on look; pickups route to correct slots; doors open/close/barricade; hold-to-interact works; line-of-sight gating works.
**Priority**: P1
**Layer**: Gameplay

#### Story 1.4.1: Look-Targeted Interaction Prompts
**As a** Player
**I want** a prompt on screen when I look at something I can interact with
**So that** the game teaches me what I can do without a tutorial

**Acceptance Criteria**:
- [ ] Interactables within range and line of sight raise a prompt showing the bound input
- [ ] Prompt disappears immediately when the player looks away or moves out of range
- [ ] Prompt respects occlusion — hidden items do not surface a prompt
- [ ] Multiple nearby interactables resolve to the one closest to crosshair
- [ ] Prompt uses brand typography and palette

**Layer**: UI
**Estimate**: S
**Priority**: P1

#### Story 1.4.2: Pickup Routing to Correct Slot
**As a** Player
**I want** picked-up items to land in their correct slot automatically
**So that** I do not micromanage inventory mid-combat

**Acceptance Criteria**:
- [ ] Primary, secondary, melee, throwable, and heal items each route to their slot category
- [ ] Attempting to pick up an item whose slot is occupied triggers the swap flow
- [ ] Pickup plays correct audio and updates HUD immediately
- [ ] Picking up a stack (e.g., ammo pile) merges quantities correctly
- [ ] Invalid pickups (wrong hand state) are handled gracefully

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 1.4.3: Door Open, Close, and Barricade Grammar
**As a** Player
**I want** doors to follow the same interaction grammar as pickups
**So that** I do not relearn controls for every world object

**Acceptance Criteria**:
- [ ] Doors can be opened and closed via the standard interact input
- [ ] Closed doors block common infected pathing and require AI climb or smash to bypass
- [ ] A stub hook exists for barricading doors, ready for later content
- [ ] Door state is synced across hosts (hook-level) for Epic 9 networking
- [ ] Door sounds and animations play in the correct order

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 1.4.4: Hold-to-Interact for Timed Actions
**As a** Player
**I want** a hold-to-interact timer for actions like reviving and healing
**So that** I cannot revive instantly and must commit time in combat

**Acceptance Criteria**:
- [ ] Hold-to-interact shows a radial or bar progress indicator in brand style
- [ ] Releasing the input before completion cancels the action cleanly
- [ ] Taking damage interrupts the action and emits a cancelled-interaction event
- [ ] Held actions can be locked to specific contexts (revive, heal, door)
- [ ] Multiple simultaneous holds are handled without deadlock

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

## Feature 1.5: Damage Model & Friendly Fire
**Description**: The rules for how survivors take and deal damage, including hit location, damage types, and friendly fire scaling by difficulty.
**Done when**: Damage applies to survivors/infected/dummies; headshot multipliers exist; friendly fire scales by difficulty; damage types distinguished; events carry enough context.
**Priority**: P1
**Layer**: Gameplay

#### Story 1.5.1: Damage Event Pipeline and Types
**As a** Campaign Designer
**I want** a damage event carrying type, source, target, and location data
**So that** downstream systems can react to specific damage

**Acceptance Criteria**:
- [ ] Damage events carry type (bullet, melee, explosive, fire, acid)
- [ ] Events carry source, target, and hit-location context
- [ ] Subscribers can filter events by type without parsing payloads
- [ ] Event pipeline runs under 4v4 combat load without frame hitches
- [ ] Debug overlay prints recent damage events for playtest inspection

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 1.5.2: Headshot and Body-Shot Multipliers
**As a** Player
**I want** headshots to reward precise aim with extra damage
**So that** skill expression is preserved on common and special infected

**Acceptance Criteria**:
- [ ] Hit-location hitboxes distinguish head from body on at least common infected
- [ ] Headshot multiplier is tunable and applied in the damage pipeline
- [ ] Instant-kill headshots on common infected work at expected weapon tiers
- [ ] Multiplier respects damage type
- [ ] Hit feedback differs visibly between head and body hits

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 1.5.3: Friendly Fire Scaling by Difficulty
**As a** Co-op Team Member
**I want** friendly fire damage to scale with difficulty tier
**So that** higher difficulties punish careless aim and lower tiers forgive me

**Acceptance Criteria**:
- [ ] A difficulty-tier value is read by the damage pipeline at session start
- [ ] Friendly fire scalar matches L4D2-parity values per tier
- [ ] Friendly fire fires a distinct dialogue and audio hook from infected damage
- [ ] Scalar is hot-swappable for playtest without restarting a session
- [ ] Self-damage from explosives and fire is handled as a separate scalar

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 1.5.4: Damage Type Variants (Fire, Acid, Explosive)
**As a** Campaign Designer
**I want** fire, acid, and explosive damage to apply with their own rules
**So that** Molotov, Spitter, and grenade feedback systems work downstream

**Acceptance Criteria**:
- [ ] Fire damage ticks over time and flags the target as burning
- [ ] Acid damage ticks and flags the zone, not the target
- [ ] Explosive damage applies radius falloff correctly
- [ ] Each variant fires a distinct hit feedback cue
- [ ] Variants feed into gore, audio, and dialogue hooks cleanly

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

## Feature 1.6: Sandbox Test Map
**Description**: An internal grey-box map where every gameplay system can be exercised in isolation.
**Done when**: Navigable open/close/vertical spaces; resettable pickups; survivor/infected/dummy spawn points; debug triggers; fast iteration loads.
**Priority**: P1
**Layer**: Content

#### Story 1.6.1: Grey-Box Layout with Combat Spaces
**As a** Level Designer
**I want** a grey-box sandbox with open, tight, and vertical combat spaces
**So that** gameplay systems can be tested against varied terrain

**Acceptance Criteria**:
- [ ] Map includes at least one open arena, one tight corridor, and one vertical section
- [ ] Navigable geometry covers every movement state (walk, run, crouch, jump, mantle)
- [ ] Map has a defined survivor spawn anchor and a restart trigger
- [ ] Map loads in under 5 seconds on the target iteration machine
- [ ] Layout is documented for future testers

**Layer**: Content
**Estimate**: M
**Priority**: P1

#### Story 1.6.2: Pickup and Spawn Placement Tools
**As a** QA / Playtester
**I want** resettable item, ammo, and spawn points on the sandbox
**So that** I can re-run a scenario without a full map reload

**Acceptance Criteria**:
- [ ] Weapons, ammo piles, and heal items can be placed via map markers
- [ ] A debug reset trigger restores all pickups to their initial state
- [ ] Survivor, common infected, and dummy spawn points are all supported
- [ ] Placement is visible in editor without requiring a rebuild
- [ ] Reset completes in under 1 second and does not leak entities

**Layer**: Content
**Estimate**: S
**Priority**: P1

#### Story 1.6.3: Debug Triggers for Hordes and Specials
**As a** QA / Playtester
**I want** sandbox triggers that fire hordes, specific specials, and crescendos
**So that** I can exercise director-triggered content without scripting

**Acceptance Criteria**:
- [ ] Debug buttons exist to spawn a horde of configurable size
- [ ] Per-special spawn buttons exist for all 8 specials once Epic 4 is ready
- [ ] A crescendo trigger can be fired and then reset
- [ ] Trigger actions are logged with a timestamp for diagnosis
- [ ] Triggers are gated behind a debug-build flag and do not ship

**Layer**: Content
**Estimate**: S
**Priority**: P1

---

# Epic 2 — Common Infected & Horde Foundations

**Goal**: Common infected spawn, pathfind, climb, attack, and die, and a horde event can be triggered on the test map.
**Done when**: Tester can trigger a horde on the sandbox map and fight it off with correct pacing and ragdoll feedback.
**Dependencies**: Epic 1
**Priority**: P1
**Notes**: Establishes the zombie-shooter feel end-to-end before specials.

## Feature 2.1: Common Infected AI Behavior
**Description**: The baseline AI for a single common infected — wander, alert, chase, attack, and die.
**Done when**: Idles, alerts on stimuli, attacks with readable wind-up, dies cleanly, and supports at least two variants.
**Priority**: P1
**Layer**: AI

#### Story 2.1.1: Wander and Idle State
**As a** Player
**I want** idle common infected to wander and stand ambiently
**So that** the world feels populated before combat begins

**Acceptance Criteria**:
- [ ] Idle infected wander within a small radius of their spawn
- [ ] Ambient animations (standing, leaning, slumping) play without looking identical
- [ ] Wandering respects nav mesh and does not clip geometry
- [ ] Idle CPU cost stays within budget at target density
- [ ] At least two idle variants (standing, crouched crawler) are supported

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 2.1.2: Alert and Pursue on Stimuli
**As a** Player
**I want** common infected to react to sight, sound, and damage
**So that** stealth and noise management matter in combat

**Acceptance Criteria**:
- [ ] Infected alert on sight cone within tuned distance
- [ ] Loud actions (gunfire, running) alert infected within a noise radius
- [ ] Taking damage instantly alerts an infected and its nearby cohort
- [ ] Alerted infected transition to pursue state with correct animation
- [ ] Alert range and reaction time are designer-tunable

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 2.1.3: Attack and Death Response
**As a** Player
**I want** common infected attacks to telegraph and die cleanly
**So that** combat reads and spawn budgets recover

**Acceptance Criteria**:
- [ ] Melee attack has a readable wind-up and can be interrupted by stagger
- [ ] Hit-on-target fires damage and dialogue hooks
- [ ] Death releases the infected from spawn budget bookkeeping
- [ ] Death animation and ragdoll handoff work as expected
- [ ] Attack cooldown prevents a single infected from spamming hits

**Layer**: AI
**Estimate**: M
**Priority**: P1

## Feature 2.2: Navigation & Climbing
**Description**: Common infected must traverse the navigable world, climb ledges, drop from heights, and flow around obstacles.
**Done when**: Pathfinds around geometry, climbs/vaults/drops, survives moving obstacles, recovers from stuck states.
**Priority**: P1
**Layer**: AI

#### Story 2.2.1: Nav Mesh Pathfinding
**As a** Level Designer
**I want** common infected to pathfind around static geometry and dynamic obstacles
**So that** hordes flow to survivors without getting stuck

**Acceptance Criteria**:
- [ ] Infected pathfind on the sandbox nav mesh to moving survivor targets
- [ ] Dynamic obstacles (other infected, bodies) do not permanently block paths
- [ ] Path recomputation runs on a throttled schedule to stay in budget
- [ ] Path failures fall back to a reasonable default behavior
- [ ] Debug overlay shows current paths for inspection

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 2.2.2: Climbing, Vaulting, and Dropping
**As a** Level Designer
**I want** common infected to climb ledges, vault obstacles, and drop from heights
**So that** hordes use vertical terrain like L4D2

**Acceptance Criteria**:
- [ ] Infected climb ledges up to a defined max height
- [ ] Infected vault low obstacles using a readable animation
- [ ] Infected drop from heights without taking damage under a safe threshold
- [ ] Traversal actions hand back to pathfinding cleanly
- [ ] Traversal does not produce visible teleports

**Layer**: AI
**Estimate**: L
**Priority**: P1

#### Story 2.2.3: Stuck Detection and Recovery
**As a** QA / Playtester
**I want** infected that get stuck to recover gracefully
**So that** hordes do not collapse into a stuck pile

**Acceptance Criteria**:
- [ ] A stuck-detection heuristic identifies infected that have not moved for N seconds
- [ ] Recovery attempts a local repath before escalating
- [ ] Escalation despawns the infected off-camera if recovery fails
- [ ] Stuck events are logged for triage
- [ ] No visible teleport occurs during combat

**Layer**: AI
**Estimate**: M
**Priority**: P1

## Feature 2.3: Horde Event System
**Description**: The spawn and pacing system that produces a wave of common infected on demand.
**Done when**: Debug horde trigger works; spawn budgets enforced; ambient population renders; end conditions configurable.
**Priority**: P1
**Layer**: AI

#### Story 2.3.1: Debug Horde Trigger
**As a** QA / Playtester
**I want** a debug trigger that spawns a configurable horde
**So that** I can test horde feel on demand

**Acceptance Criteria**:
- [ ] Trigger accepts a horde size parameter
- [ ] Horde spawns from off-camera positions, not in front of survivors
- [ ] Horde flows toward the survivor pack using navigation
- [ ] Trigger completes without orphaning entities
- [ ] Trigger is gated behind a debug flag

**Layer**: AI
**Estimate**: S
**Priority**: P1

#### Story 2.3.2: Ambient Wandering Population
**As a** Player
**I want** scattered common infected to populate the map ambient-density
**So that** the world feels haunted between hordes

**Acceptance Criteria**:
- [ ] Ambient infected spawn at a target density per map zone
- [ ] Density is designer-tunable per zone
- [ ] Ambient spawns respect line-of-sight restrictions
- [ ] Ambient count decreases as the horde count rises to stay in budget
- [ ] Ambient population refills after kills over a tuned interval

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 2.3.3: Spawn Budget and End Conditions
**As a** Campaign Designer
**I want** horde events to respect a spawn budget and end on a condition
**So that** hordes do not run away and can be authored as encounters

**Acceptance Criteria**:
- [ ] A spawn budget caps simultaneous infected per horde event
- [ ] End conditions support timer, kill count, and survivor-moved-past triggers
- [ ] End conditions can be combined
- [ ] Budget and conditions are exposed in content
- [ ] Runaway population is prevented under stress test

**Layer**: AI
**Estimate**: M
**Priority**: P1

## Feature 2.4: Gore, Ragdoll & Dismemberment
**Description**: The campy gore feedback layer — dismemberment zones, blood sprays, ragdolls.
**Done when**: Bodies ragdoll; head/limb dismemberment zones exist; brown-rust blood; stable under load; gibs fade.
**Priority**: P1
**Layer**: Gameplay

#### Story 2.4.1: Ragdoll on Death
**As a** Player
**I want** common infected to ragdoll when killed
**So that** kills feel physical and satisfying

**Acceptance Criteria**:
- [ ] Death transitions from animation to ragdoll cleanly
- [ ] Ragdoll inherits momentum from the killing blow
- [ ] Ragdolls settle without twitching infinitely
- [ ] Ragdoll count is capped and older ragdolls fade out
- [ ] Ragdoll performance stays in frame budget at horde density

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 2.4.2: Head and Limb Dismemberment
**As a** Player
**I want** headshots and heavy hits to blow off limbs
**So that** campy gore rewards precise aim

**Acceptance Criteria**:
- [ ] Head and at least two limb zones detach on sufficient damage
- [ ] Dismemberment respects damage type (explosive > bullet for limbs)
- [ ] Detached parts ragdoll briefly and clean up
- [ ] Dismembered infected continue their death animation or ragdoll sensibly
- [ ] Blood spray placeholder fires on dismember events

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 2.4.3: Blood Color Grade and Cleanup
**As a** Audio Designer
**I want** blood to read brown-rust under normal lighting and clean up over time
**So that** gore matches brand direction without accumulating forever

**Acceptance Criteria**:
- [ ] Blood decal and spray color match brand brown-rust direction
- [ ] Blood respects lighting (no neon blood in shadowed zones)
- [ ] Decals fade out over a tuned duration
- [ ] Decal count is capped per map zone
- [ ] Cleanup does not visibly pop on screen

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

## Feature 2.5: Infected Damage & Death Response
**Description**: How common infected absorb damage, react to hits, and die.
**Done when**: Hit reactions read per damage type; knockback works; fire and acid apply over time; death events fire cleanly.
**Priority**: P1
**Layer**: Gameplay

#### Story 2.5.1: Per-Damage-Type Hit Reactions
**As a** Player
**I want** infected hit reactions to differ by damage type
**So that** I can read what is hitting them

**Acceptance Criteria**:
- [ ] Bullet, melee, and explosive hits each produce a distinct reaction
- [ ] Reactions play without interrupting the hit registration
- [ ] Reaction intensity scales with damage magnitude
- [ ] Reactions do not stack to visual chaos under sustained fire
- [ ] Reactions respect stagger immunity on bosses

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 2.5.2: Knockback and Melee Stagger
**As a** Player
**I want** melee strikes and close explosives to knock back infected
**So that** melee playstyle has physical impact

**Acceptance Criteria**:
- [ ] Melee swings stagger infected for a tuned window
- [ ] Heavy hits knock infected back a short distance
- [ ] Staggered infected cannot attack during the stagger window
- [ ] Multiple simultaneous staggers do not stack indefinitely
- [ ] Stagger is exposed to AI for Epic 7 bot combat

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 2.5.3: Fire and Acid Damage-Over-Time States
**As a** Player
**I want** burning and acid-afflicted infected to take damage over time
**So that** Molotov and Spitter hooks work downstream

**Acceptance Criteria**:
- [ ] Burning state applies fire damage over time for a tuned duration
- [ ] Burning infected play a visual fire effect stub
- [ ] Acid zones apply acid damage to infected standing in them
- [ ] Multiple DOT states stack without crashing
- [ ] DOT states end cleanly on death

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 2.5.4: Kill Feed and Stat Hooks
**As a** Campaign Designer
**I want** death events to publish to kill feed and stat hooks
**So that** downstream systems can react without scraping AI internals

**Acceptance Criteria**:
- [ ] Death event carries killer, victim, weapon, and damage type
- [ ] Kill feed stub consumes the events
- [ ] Stat hook stub consumes the events for Epic 17
- [ ] Events fire regardless of how the infected died (damage, drop, despawn)
- [ ] No events are dropped under stress test

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

---

# Epic 3 — Health, Incap, Revive & Permadeath Spiral

**Goal**: All survivor survival systems (two-bar health, incap, B&W, closet rescue, defib, pills, adrenaline, medkit) are implemented.
**Done when**: Local/co-op test team can experience the full L4D2 downed-spiral loop and recover or permadeath on the sandbox.
**Dependencies**: Epic 1, Epic 2
**Priority**: P1
**Notes**: Load-bearing for the emotional read of every combat encounter.

## Feature 3.1: Two-Bar Health System
**Description**: L4D2's permanent-plus-temporary health model.
**Done when**: Separate pools; temp health decays; damage consumes temp first; HUD shows both; events expose for downstream.
**Priority**: P1
**Layer**: Gameplay

#### Story 3.1.1: Permanent and Temporary Health Pools
**As a** Co-op Team Member
**I want** separate permanent and temporary health pools
**So that** medkit and pills feel distinct

**Acceptance Criteria**:
- [ ] Each survivor tracks permanent and temporary health separately
- [ ] Temporary health is capped to a max per-survivor value
- [ ] Total effective health is queryable for HUD and AI
- [ ] Healing correctly targets the right pool
- [ ] Death at zero total health fires the incap transition

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 3.1.2: Temporary Health Decay Over Time
**As a** Player
**I want** temporary health from pills and adrenaline to decay
**So that** I cannot hoard it indefinitely

**Acceptance Criteria**:
- [ ] Temporary health decays at an L4D2-feel rate while above zero
- [ ] Decay pauses during incap
- [ ] Decay rate is designer-tunable
- [ ] Decay stops at zero temporary health without affecting permanent
- [ ] Decay respects difficulty tier

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 3.1.3: Damage Consumes Temporary Then Permanent
**As a** Co-op Team Member
**I want** damage to eat temporary health first
**So that** pills and adrenaline feel like a real buffer

**Acceptance Criteria**:
- [ ] Incoming damage applies to temporary health until it reaches zero
- [ ] Overflow damage applies to permanent health
- [ ] Damage events carry which pools were affected
- [ ] HUD pulses the correct pool on hit
- [ ] Edge cases (exactly-zero temp, simultaneous hits) behave correctly

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 3.1.4: HUD Visual for Two-Bar Health
**As a** Player
**I want** the HUD to show both health pools clearly
**So that** I can make triage decisions at a glance

**Acceptance Criteria**:
- [ ] Permanent and temporary pools are rendered with distinct visual treatment
- [ ] Pool values update in real time without stutter
- [ ] HUD matches brand palette (Pulse Red permanent, Warning Amber temp)
- [ ] HUD survives resolution and split-screen scaling
- [ ] HUD fires correct accessibility events for subtitles stub

**Layer**: UI
**Estimate**: S
**Priority**: P1

## Feature 3.2: Incapacitation & Downed State
**Description**: When a survivor hits zero, they drop into the downed state.
**Done when**: Clean downed transition; bleed-out timer; pistol-only fire; revive restores to fixed amount; downed damage accelerates bleed.
**Priority**: P1
**Layer**: Gameplay

#### Story 3.2.1: Incap Transition at Zero Health
**As a** Co-op Team Member
**I want** to drop cleanly into a downed state at zero health
**So that** death feels like a spiral, not an abrupt wall

**Acceptance Criteria**:
- [ ] Reaching zero total health transitions the survivor to downed state
- [ ] Active item drops and primary weapon is holstered
- [ ] Downed state disables movement except turning and prone crawl
- [ ] Transition fires audio and dialogue hooks
- [ ] Transition is networked cleanly in later epics

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 3.2.2: Bleed-Out Timer and Pistol Fire
**As a** Co-op Team Member
**I want** a bleed-out timer and the ability to fire a pistol while downed
**So that** I can defend myself while waiting for rescue

**Acceptance Criteria**:
- [ ] Bleed-out timer ticks down and kills the survivor at zero
- [ ] Downed survivors can fire a pistol in a reduced arc
- [ ] Pistol ammo is infinite during downed state (L4D2 parity)
- [ ] Timer HUD element is visible to the downed player and teammates
- [ ] Pause/unpause behaves correctly on the timer

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 3.2.3: Damage While Downed Accelerates Bleed
**As a** Campaign Designer
**I want** damage taken while downed to accelerate bleed-out
**So that** downed survivors cannot tank indefinitely

**Acceptance Criteria**:
- [ ] Taking damage while downed reduces the bleed-out timer by a tuned amount
- [ ] Acceleration respects damage type and magnitude
- [ ] Timer cannot go negative before death triggers
- [ ] Acceleration is visible on the HUD timer
- [ ] Downed survivors are still valid targets for specials

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 3.2.4: Revive Restores Fixed Permanent Health
**As a** Co-op Team Member
**I want** being revived to restore a fixed amount of permanent health
**So that** I know what I am getting back and can plan

**Acceptance Criteria**:
- [ ] Completing a revive restores a tuned permanent health value
- [ ] Revived survivor loses all temporary health
- [ ] Revived survivor re-equips their weapons
- [ ] Revive count per survivor is tracked for the 3-incap rule
- [ ] Revive fires the correct dialogue hook

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

## Feature 3.3: B&W Vision Filter & Near-Death Read
**Description**: Grayscale near-death filter per brand guidelines (Pulse Red and Human Hostile Red retained).
**Done when**: Filter scales with near-death; retains red channels; clears cleanly; legible on all tiers.
**Priority**: P1
**Layer**: UI

#### Story 3.3.1: Grayscale Filter at Near-Death Threshold
**As a** Co-op Team Member
**I want** my screen to desaturate as I approach near-death
**So that** I feel the escalation and know to retreat

**Acceptance Criteria**:
- [ ] Filter activates when health crosses the near-death threshold
- [ ] Filter intensity scales continuously with remaining health
- [ ] Filter matches brand B&W treatment
- [ ] Filter respects difficulty tier thresholds
- [ ] Filter is clean on resolution changes and split-screen viewports

**Layer**: UI
**Estimate**: M
**Priority**: P1

#### Story 3.3.2: Retained Red Channels (Pulse Red, Human Hostile Red)
**As a** Co-op Team Member
**I want** the health bar and human hostile markers to remain red through the filter
**So that** critical signals stay legible

**Acceptance Criteria**:
- [ ] Pulse Red health bar renders in color through the filter
- [ ] Human Hostile Red markers render in color through the filter
- [ ] All other color channels desaturate as expected
- [ ] Filter composition is correct on both KB/M and controller
- [ ] Filter is documented for later content review

**Layer**: UI
**Estimate**: S
**Priority**: P1

#### Story 3.3.3: Filter Clearing on Heal, Revive, or Death
**As a** Co-op Team Member
**I want** the filter to clear cleanly when I recover or die
**So that** transitions do not feel glitchy

**Acceptance Criteria**:
- [ ] Healing past the threshold clears the filter smoothly
- [ ] Revive transitions out of the filter with the revive event
- [ ] Death transition fades the filter to a death screen
- [ ] No flicker or pop on rapid health fluctuations
- [ ] Filter state is reset on safe room entry

**Layer**: UI
**Estimate**: S
**Priority**: P1

## Feature 3.4: Revive, Closet Rescue & Defibrillator
**Description**: Teammate revive while downed, closet rescue after permadeath, defib for post-death revival.
**Done when**: Held revive works; closets return dead to play; defib restores dead; each has correct feedback; interruptible.
**Priority**: P1
**Layer**: Gameplay

#### Story 3.4.1: Teammate Revive Held Interaction
**As a** Co-op Team Member
**I want** to revive a downed teammate via a held interaction
**So that** rescue commits time and is interruptible

**Acceptance Criteria**:
- [ ] Held interaction begins on valid target within range
- [ ] Progress bar matches brand style
- [ ] Interaction cancels on reviver damage or movement interruption
- [ ] Completion triggers the downed-to-restored transition
- [ ] Revive count is incremented per revived survivor

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 3.4.2: Closet Rescue for Dead Survivors
**As a** Survivor Team Lead
**I want** to rescue permanently-dead teammates from scripted closets
**So that** a wipe is not guaranteed after one bad sequence

**Acceptance Criteria**:
- [ ] Closets can be placed as scripted rescue points in content
- [ ] Interacting with a closet releases all dead survivors at that point
- [ ] Rescued survivors spawn with default loadout and full permanent health
- [ ] Closet use fires dialogue and audio hooks
- [ ] Closet is single-use per instance

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 3.4.3: Defibrillator Post-Death Revive
**As a** Co-op Team Member
**I want** to use a defibrillator to bring back a dead teammate
**So that** heal slot choice has tactical weight

**Acceptance Criteria**:
- [ ] Defibrillator occupies the heal slot, mutually exclusive with medkit/pills/adrenaline
- [ ] Use is a held interaction on a dead teammate body
- [ ] On success, the dead survivor returns with a tuned permanent health value
- [ ] Defib is consumed on use
- [ ] Defib use fires brand-voice dialogue hooks

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 3.4.4: Rescue Interruption and Special Interaction
**As a** Campaign Designer
**I want** rescues to be interruptible by damage and specials
**So that** rescue is a real-time commitment, not a guaranteed safe action

**Acceptance Criteria**:
- [ ] Taking damage during a rescue cancels the action cleanly
- [ ] Being pinned by a special cancels the rescue
- [ ] Cancellation does not consume the heal item
- [ ] Cancellation fires audio and dialogue cues
- [ ] Resumption requires restarting the interaction

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

## Feature 3.5: Consumables — Pills, Adrenaline, Medkit
**Description**: Heal-slot consumables driving triage decisions.
**Done when**: Medkit permanent heal; pills temp health fast; adrenaline temp+speed buff; mutually exclusive slot; dialogue hooks fire.
**Priority**: P1
**Layer**: Gameplay

#### Story 3.5.1: Medkit Permanent Heal Interaction
**As a** Player
**I want** a medkit to restore permanent health on self or ally
**So that** I can fully recover after a rough sequence

**Acceptance Criteria**:
- [ ] Medkit is a held interaction on self or ally
- [ ] Duration matches L4D2 feel
- [ ] Completion restores a tuned permanent health value
- [ ] Interaction is interruptible by damage
- [ ] Medkit is consumed on completion

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 3.5.2: Pills for Temporary Health
**As a** Player
**I want** to pop pills for instant temporary health
**So that** I can keep fighting through a push

**Acceptance Criteria**:
- [ ] Pills apply instant temporary health on consumption
- [ ] Consumption audio and dialogue hooks fire
- [ ] Pills cannot stack beyond the temp health cap
- [ ] Pills can be shared with an ally via a separate hold interaction
- [ ] Pills are consumed on use

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 3.5.3: Adrenaline with Movement and Revive Buff
**As a** Player
**I want** adrenaline to give temporary health plus a speed and revive-speed buff
**So that** it is a distinct tactical choice versus pills

**Acceptance Criteria**:
- [ ] Adrenaline grants temporary health like pills but lower amount
- [ ] Adrenaline buffs movement speed for a tuned duration
- [ ] Adrenaline buffs revive speed while active
- [ ] Buff decays cleanly with a visible HUD indicator
- [ ] Adrenaline is consumed on use

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 3.5.4: Heal-Slot Mutual Exclusion
**As a** Player
**I want** medkit, pills, adrenaline, and defib to share a single slot
**So that** triage choices have permanent consequences

**Acceptance Criteria**:
- [ ] Only one heal-slot item can be held at a time
- [ ] Picking up a new heal item swaps with the current
- [ ] Swap drops the previous item into the world
- [ ] Heal-slot swap fires the correct audio and dialogue
- [ ] Slot respects networking rules for later epics

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

## Feature 3.6: Permadeath Spiral & Team Wipe
**Description**: Four incaps without revive chain ends the run.
**Done when**: Incap counting correct; wipe transition clean; HUD telegraphs spiral; edge cases handled; brink recovery feels earned.
**Priority**: P1
**Layer**: Gameplay

#### Story 3.6.1: Third-Incap Permadeath Rule
**As a** Co-op Team Member
**I want** my third incap to kill me instead of downing me
**So that** pushing my luck has permanent consequences

**Acceptance Criteria**:
- [ ] Per-survivor incap counter tracks incaps for the current run
- [ ] Third incap transitions directly to dead state
- [ ] Dead state requires closet or defib to recover
- [ ] Counter resets on safe room entry
- [ ] HUD indicator shows incap count to self and teammates

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 3.6.2: Team Wipe Detection and Failure State
**As a** Co-op Team Member
**I want** the run to end when all four survivors are dead or downed with no revivers
**So that** failure is definitive and clean

**Acceptance Criteria**:
- [ ] A wipe-detection loop monitors survivor state per tick
- [ ] Wipe triggers when no survivor can act and no revive is in progress
- [ ] Wipe transitions to a failure screen cleanly
- [ ] Edge case: final survivor downed but pistol-fighting does not trigger wipe
- [ ] Edge case: revive in progress blocks wipe detection

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 3.6.3: HUD and Audio Telegraph for Spiral
**As a** Co-op Team Member
**I want** the game to audibly and visibly tell me we are about to wipe
**So that** the stress of near-wipe reads as L4D2 panic

**Acceptance Criteria**:
- [ ] Multiple simultaneous incaps raise a team-wide HUD pulse
- [ ] Audio layer escalates on near-wipe conditions
- [ ] Dialogue hooks fire panic barks
- [ ] Telegraphs clear on recovery
- [ ] Telegraphs honor brand palette and audio tone

**Layer**: UI
**Estimate**: S
**Priority**: P1

#### Story 3.6.4: Brink Recovery Feels Earned
**As a** Survivor Team Lead
**I want** successful recovery from near-wipe to feel readable
**So that** brink saves are a hero moment

**Acceptance Criteria**:
- [ ] Recovery from three-down state fires a dedicated dialogue and audio cue
- [ ] HUD spiral telegraphs clear smoothly on recovery
- [ ] Recovery does not double-fire on multi-revive combos
- [ ] A playtest confirms the moment reads as earned
- [ ] Recovery integrates with Epic 11 relationship memory

**Layer**: Multiple
**Estimate**: S
**Priority**: P1

---

# Epic 4 — Special Infected Roster (AI)

**Goal**: All 8 specials exist as AI with signature abilities and recovery windows.
**Done when**: Director can spawn any special into the sandbox and it behaves correctly; rock-paper-scissors pressure reads for testers.
**Dependencies**: Epic 1, Epic 2, Epic 3
**Priority**: P1

## Feature 4.1: Special Infected Base Framework
**Description**: Shared spawn, lifecycle, ability, and recovery window scaffolding for all specials.
**Done when**: Shared base defines spawn/intro/ability/recovery/death; LOS spawn enforced; cooldowns tunable; ability events exposed; supports AI and player control.
**Priority**: P1
**Layer**: AI

#### Story 4.1.1: Shared Lifecycle State Machine
**As a** Campaign Designer
**I want** every special to share a common lifecycle state machine
**So that** tuning surfaces are consistent across the roster

**Acceptance Criteria**:
- [ ] States cover spawn, intro, ready, ability, recovery, and death
- [ ] State transitions are event-driven and loggable
- [ ] Lifecycle is usable by both AI and player-controlled specials
- [ ] Invalid transitions log a warning and recover to a safe state
- [ ] Debug overlay shows current lifecycle state per special

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 4.1.2: Line-of-Sight Spawn Gate (Base Enforcement)
**As a** Campaign Designer
**I want** specials to refuse to spawn in survivor line of sight
**So that** free-kill spawns are structurally impossible

**Acceptance Criteria**:
- [ ] Spawn attempts check survivor view cones and occlusion
- [ ] Rejected spawns return a reason code to the spawner
- [ ] Gate respects per-special range requirements
- [ ] Debug view shows allowed and disallowed spawn zones
- [ ] Gate is the single source of truth used by both director and player-spawn paths

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 4.1.3: Cooldown, Ability Budget, and Recovery Timers
**As a** Campaign Designer
**I want** cooldown and recovery timers per special
**So that** ability pacing can be tuned centrally

**Acceptance Criteria**:
- [ ] Each special exposes ability cooldown, budget, and recovery as tunables
- [ ] Timers run regardless of AI or player control
- [ ] Timer state publishes to HUD and coordination hooks
- [ ] Pausing the game pauses the timers correctly
- [ ] Timers reset on death and respawn

**Layer**: AI
**Estimate**: S
**Priority**: P1

#### Story 4.1.4: Shared Ability Event Hooks
**As a** Audio Designer
**I want** ability events to publish to audio, HUD, and director hooks
**So that** every special feeds downstream systems consistently

**Acceptance Criteria**:
- [ ] Ability start, hit, end, and recovery all fire named events
- [ ] Events carry special type, target, and severity
- [ ] Hook registration is type-safe
- [ ] Hook overhead stays in frame budget
- [ ] Debug overlay prints recent ability events

**Layer**: AI
**Estimate**: S
**Priority**: P1

## Feature 4.2: Pinning Specials — Hunter, Smoker, Jockey, Charger
**Description**: Four specials that physically incap or displace a single survivor.
**Done when**: Each pins with signature; rescue paths readable; skill expression preserved.
**Priority**: P1
**Layer**: AI

#### Story 4.2.1: Hunter Pounce and Pin
**As a** Player
**I want** the Hunter to pounce from distance and pin a survivor
**So that** Hunter reads as the skill-expressive pin-dealer

**Acceptance Criteria**:
- [ ] Hunter pounces with a visible travel arc and readable wind-up
- [ ] Pounce pins target on landing and applies damage-over-time
- [ ] Melee or shove knocks the Hunter off a pinned survivor
- [ ] Hunter cannot chain-pounce without returning to ready state
- [ ] Pounce audio and signature cues fire correctly

**Layer**: AI
**Estimate**: L
**Priority**: P1

#### Story 4.2.2: Smoker Tongue Pull and Rescue
**As a** Co-op Team Member
**I want** the Smoker to tongue-pull distant survivors
**So that** separation pressure becomes a team problem

**Acceptance Criteria**:
- [ ] Smoker fires a tongue at a valid target and reels them in
- [ ] Shooting the tongue mid-pull breaks it
- [ ] Tongue breaks on line-of-sight loss or distance cap
- [ ] Pulled survivor is immobilized until tongue breaks or Smoker dies
- [ ] Death puff effect plays with brand-appropriate tone

**Layer**: AI
**Estimate**: L
**Priority**: P1

#### Story 4.2.3: Jockey Ride and Steering
**As a** Co-op Team Member
**I want** the Jockey to ride a survivor and steer them
**So that** the team must actively break the chaos

**Acceptance Criteria**:
- [ ] Jockey mounts a target via a leap and takes control of their movement
- [ ] Steering can force the survivor into hazards
- [ ] Melee from a teammate dislodges the Jockey
- [ ] Rider cannot control camera fully (fight-back window preserved)
- [ ] Ride damage applies over time

**Layer**: AI
**Estimate**: L
**Priority**: P1

#### Story 4.2.4: Charger Impact, Carry, and Slam
**As a** Co-op Team Member
**I want** the Charger to impact-grab and slam a target
**So that** momentum-break reads as a signature threat

**Acceptance Criteria**:
- [ ] Charge produces a forward sprint that damages and knocks back group targets
- [ ] Impact-grabbing a target carries them until collision or end of charge
- [ ] Slam damages the carried target repeatedly
- [ ] Charger can be killed mid-carry to release the target
- [ ] Charger turn-rate is low enough that skill-dodging is viable

**Layer**: AI
**Estimate**: L
**Priority**: P1

## Feature 4.3: Zone & Call Specials — Boomer, Spitter
**Description**: Specials that shape combat space without pinning.
**Done when**: Boomer vomit blinds and calls horde; explodes on close-range death; Spitter lobs acid; pools persist; LOS spawn enforced.
**Priority**: P1
**Layer**: AI

#### Story 4.3.1: Boomer Vomit Blind and Horde Call
**As a** Player
**I want** the Boomer to vomit on survivors, blinding them and calling a horde
**So that** Boomer reads as a zone-denial threat

**Acceptance Criteria**:
- [ ] Vomit attack covers a cone area
- [ ] Bile-covered survivors have vision obscured for a tuned duration
- [ ] Bile triggers a targeted horde wave toward the bilers
- [ ] Vomit audio and visual match brand campy tone
- [ ] Bile state clears cleanly when duration ends

**Layer**: AI
**Estimate**: L
**Priority**: P1

#### Story 4.3.2: Boomer Death Explosion
**As a** Player
**I want** the Boomer to explode on death near survivors
**So that** killing Boomers at range is a meaningful skill check

**Acceptance Criteria**:
- [ ] Close-range death triggers a bile explosion
- [ ] Explosion bile triggers the same horde-call as a vomit hit
- [ ] Headshot-at-distance kills do not explode in a punishing way
- [ ] Explosion respects line of sight
- [ ] Explosion audio differs from vomit audio

**Layer**: AI
**Estimate**: S
**Priority**: P1

#### Story 4.3.3: Spitter Acid Arc Attack
**As a** Player
**I want** the Spitter to launch acid that creates a lingering ground pool
**So that** Spitter reads as a kiting and displacement threat

**Acceptance Criteria**:
- [ ] Spit attack travels in an arc and lands at the target
- [ ] Landing creates a persistent acid pool for a tuned duration
- [ ] Pool applies acid damage over time to any survivor standing in it
- [ ] Pool visual is legible at combat range
- [ ] Spit audio signature fires correctly

**Layer**: AI
**Estimate**: L
**Priority**: P1

#### Story 4.3.4: Boomer and Spitter Spawn Restrictions
**As a** Campaign Designer
**I want** Boomer and Spitter to respect LOS spawn rules
**So that** they cannot stealth-kill without survivor reaction time

**Acceptance Criteria**:
- [ ] Both use the Feature 4.1 spawn gate
- [ ] Neither can one-shot from stealth
- [ ] Spawn cadence respects director intensity
- [ ] Rejected spawns log a reason code
- [ ] Debug view shows allowed spawn zones

**Layer**: AI
**Estimate**: S
**Priority**: P1

## Feature 4.4: Boss Specials — Witch, Tank
**Description**: High-stakes specials that bend rules.
**Done when**: Witch reacts to noise/light, one-shots on startle; crown kill works; Tank health/resistances/throw correct; stingers and director hooks fire.
**Priority**: P1
**Layer**: AI

#### Story 4.4.1: Witch Ambient State and Startle Response
**As a** Player
**I want** the Witch to sit in an ambient state and react to noise and light
**So that** she reads as a stealth puzzle, not a combat mob

**Acceptance Criteria**:
- [ ] Witch animates in an ambient sobbing state
- [ ] Flashlight, proximity, or gunfire raises her aggression meter
- [ ] Crossing the startle threshold transitions her to attack state
- [ ] Ambient state and attack state are visually distinct
- [ ] Witch audio signature matches brand horror tone

**Layer**: AI
**Estimate**: L
**Priority**: P1

#### Story 4.4.2: Witch One-Shot and Crown Kill
**As a** Player
**I want** the Witch to one-shot a startled survivor and reward a shotgun crown
**So that** she teaches mercy-kill discipline

**Acceptance Criteria**:
- [ ] Startled Witch charges and one-shots her trigger on Normal
- [ ] A close-range shotgun headshot kills her before she strikes (crown)
- [ ] Crown requires hitting her from the front
- [ ] Crown reward fires dialogue and audio cues
- [ ] Witch damage scales with difficulty tier

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 4.4.3: Tank Health, Resistances, and Melee
**As a** Co-op Team Member
**I want** the Tank to be a bullet sponge with melee power
**So that** finale encounters feel like a boss fight

**Acceptance Criteria**:
- [ ] Tank has tuned high health and damage resistances
- [ ] Tank melee swings stagger and damage at close range
- [ ] Tank chase uses direct pathing, not finesse
- [ ] Focus fire reduces Tank effective hit chance on moving targets
- [ ] Tank death fires stinger and dialogue hooks

**Layer**: AI
**Estimate**: L
**Priority**: P1

#### Story 4.4.4: Tank Rock Throw and Object Interaction
**As a** Player
**I want** the Tank to throw rocks and smash debris
**So that** the Tank encounter has ranged and environmental threats

**Acceptance Criteria**:
- [ ] Tank telegraphs a rock throw with visible wind-up
- [ ] Thrown rocks damage and knock back survivors on hit
- [ ] Tank can break through some environmental debris
- [ ] Rock throw cooldown is tuned for readability
- [ ] Rock audio signature fires correctly

**Layer**: AI
**Estimate**: M
**Priority**: P1

## Feature 4.5: Special Infected Visual & Audio Identity
**Description**: Silhouette, animation, audio identity layer so specials read at distance.
**Done when**: Unique silhouettes at 24 px; unique approach/alert/attack audio; placeholder models distinguishable; directional audio; brand palette.
**Priority**: P1
**Layer**: Multiple

#### Story 4.5.1: Silhouette and Placeholder Models
**As a** Player
**I want** each special to have a distinct silhouette at combat range
**So that** I can identify the threat by shape

**Acceptance Criteria**:
- [ ] Each special has a unique silhouette readable at combat range
- [ ] HUD icon at 24 px is visually distinct per special
- [ ] Placeholder models match the intended proportion for each class
- [ ] Silhouettes pass a blind-test playtest
- [ ] Art direction honors brand guidelines

**Layer**: Content
**Estimate**: M
**Priority**: P1

#### Story 4.5.2: Per-Special Approach and Alert Audio
**As a** Player
**I want** to hear an incoming Boomer, Smoker, Hunter, etc., from off-screen
**So that** I can react before seeing the threat

**Acceptance Criteria**:
- [ ] Each special has a distinct approach audio loop
- [ ] Alert cue fires on aggro transition
- [ ] Cues are directional and distance-attenuated
- [ ] Audio signatures are named and documented
- [ ] Cues match brand campy-horror tone

**Layer**: Audio
**Estimate**: M
**Priority**: P1

#### Story 4.5.3: HUD Icon and Outline Rules
**As a** Campaign Designer
**I want** HUD icons and outlines to follow brand rules
**So that** Infection Green and palette tokens are applied consistently

**Acceptance Criteria**:
- [ ] HUD icons use brand palette colors per role
- [ ] Targeting outline uses Infection Green for the targeted player
- [ ] Icon sizing and spacing match the HUD system
- [ ] Icons are legible in split-screen viewports
- [ ] Icon set is exported and documented

**Layer**: UI
**Estimate**: S
**Priority**: P1

---

# Epic 5 — AI Director v1

**Goal**: Director paces a single chapter with build/peak/relax/rest rhythm, context-aware spawns, and anti-pattern guards.
**Done when**: Chapter-length sandbox run shows measurably different pacing between two runs and avoids simultaneous pinning specials.
**Dependencies**: Epic 2, Epic 4
**Priority**: P1

## Feature 5.1: Per-Survivor Intensity Tracking
**Description**: Rolling emotional intensity score per survivor based on damage, pressure, proximity, near-misses.
**Done when**: Numeric score per survivor; rises with pressure; decays; team aggregate derivable; debug HUD visualizes.
**Priority**: P1
**Layer**: AI

#### Story 5.1.1: Intensity Score Accumulation
**As a** Campaign Designer
**I want** each survivor to accumulate intensity from pressure events
**So that** the director has real input about how the team is doing

**Acceptance Criteria**:
- [ ] Damage, pinning, near-death, and combat density contribute to the score
- [ ] Contributions are tunable per event type
- [ ] Score has a maximum cap
- [ ] Score updates are cheap enough for continuous use
- [ ] Debug view prints per-survivor scores

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 5.1.2: Intensity Decay During Calm
**As a** Campaign Designer
**I want** intensity to decay during calm moments
**So that** recovery windows have meaning

**Acceptance Criteria**:
- [ ] Score decays at a tuned rate when no pressure events fire
- [ ] Decay rate is tunable per phase
- [ ] Decay cannot reduce score below zero
- [ ] Decay pauses during a defined rest phase if required
- [ ] Decay is visible in debug HUD

**Layer**: AI
**Estimate**: S
**Priority**: P1

#### Story 5.1.3: Team-Level Intensity Aggregate
**As a** Campaign Designer
**I want** a team-level intensity derived from individual scores
**So that** the director can reason about the whole pack

**Acceptance Criteria**:
- [ ] Team score is derivable from per-survivor scores
- [ ] Aggregation method is documented (max, mean, or weighted)
- [ ] Team score is queryable by the rhythm engine
- [ ] Aggregation handles dead or downed survivors sensibly
- [ ] Debug HUD shows team aggregate alongside individuals

**Layer**: AI
**Estimate**: S
**Priority**: P1

## Feature 5.2: Build / Peak / Relax / Rest Rhythm Engine
**Description**: Phase machine that turns intensity into pacing.
**Done when**: Four phases with distinct spawn rules; tunable thresholds; two consecutive runs differ; debug HUD shows phase.
**Priority**: P1
**Layer**: AI

#### Story 5.2.1: Four-Phase State Machine
**As a** Campaign Designer
**I want** the director to transition through build, peak, relax, and rest phases
**So that** pacing has structure beyond random spawns

**Acceptance Criteria**:
- [ ] Phase state machine is implemented with documented transitions
- [ ] Transitions fire on intensity thresholds and elapsed time
- [ ] Each phase runs a distinct pacing rule
- [ ] Invalid transitions are logged and recovered
- [ ] Debug HUD shows current phase

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 5.2.2: Per-Phase Spawn Rules
**As a** Campaign Designer
**I want** each phase to use distinct spawn rules
**So that** rest phases actually feel restful and peaks feel peak

**Acceptance Criteria**:
- [ ] Build phase allows ramping common and occasional specials
- [ ] Peak phase allows heavy pressure and special combinations
- [ ] Relax phase tapers pressure cleanly
- [ ] Rest phase blocks new specials and throttles commons
- [ ] Rules are exposed for per-chapter tuning

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 5.2.3: Measurable Run-to-Run Variation
**As a** QA / Playtester
**I want** two runs of the same chapter to feel measurably different
**So that** replays are not identical

**Acceptance Criteria**:
- [ ] Phase transitions depend on intensity, not just elapsed time
- [ ] Two recorded runs on the same chapter produce different phase timelines
- [ ] Variation is verifiable in the debug log
- [ ] Variation does not produce broken or unfair outcomes
- [ ] Variation is within a bounded range (no zero-pressure runs)

**Layer**: AI
**Estimate**: S
**Priority**: P1

## Feature 5.3: Context-Aware Special Spawn Decisions
**Description**: Decision layer that picks which special to spawn, when, and where.
**Done when**: Not random; recent weights down; spatial context respected; content can lock/unlock; avoids too-many-at-once.
**Priority**: P1
**Layer**: AI

#### Story 5.3.1: Phase-Weighted Special Selection
**As a** Campaign Designer
**I want** the director to pick specials based on phase and recency
**So that** repetition is suppressed and pacing stays varied

**Acceptance Criteria**:
- [ ] Selection weights specials by current phase
- [ ] Recently spawned specials are weighted down
- [ ] A random fallback is disabled — all spawns are weighted
- [ ] Selection respects content-locked specials
- [ ] Debug log shows the chosen special and reason

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 5.3.2: Spatial Spawn Decision
**As a** Campaign Designer
**I want** spawn location to respect LOS, path progress, and cover
**So that** specials do not spawn in absurd places

**Acceptance Criteria**:
- [ ] Candidate zones are precomputed per chapter
- [ ] Zones are filtered by line of sight and progress distance
- [ ] Final spawn location honors the Feature 4.1 gate
- [ ] Debug view shows candidate zones
- [ ] Spatial decision stays in frame budget

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 5.3.3: Content-Driven Lock/Unlock
**As a** Campaign Designer
**I want** content to lock or unlock specific specials per chapter
**So that** story beats can enforce species choices

**Acceptance Criteria**:
- [ ] Content can declare allowed and blocked specials per zone
- [ ] Locks apply to both director and coordination spawns
- [ ] Unlocks are validated against the available roster
- [ ] Lock changes take effect without a restart
- [ ] Debug log prints active locks

**Layer**: AI
**Estimate**: S
**Priority**: P1

## Feature 5.4: Pinning-Special Anti-Pattern Guard
**Description**: Hard rule preventing multiple pinning specials simultaneously.
**Done when**: No more than one pinning special alive; configurable; logged; exceptions for Tank/Witch/crescendos; automated tests.
**Priority**: P1
**Layer**: AI

#### Story 5.4.1: Single-Pinning-Special Invariant
**As a** Player
**I want** only one pinning special alive at a time in normal play
**So that** I am never pinned with no rescue path

**Acceptance Criteria**:
- [ ] Director tracks active pinning specials
- [ ] A new pinning spawn is blocked while one is alive
- [ ] Invariant holds across AI and player spawns
- [ ] Invariant is disabled only for explicit exception events
- [ ] Violations fire a loud debug warning

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 5.4.2: Crescendo and Finale Exceptions
**As a** Campaign Designer
**I want** the guard to relax during crescendos and finales
**So that** authored moments can intentionally overwhelm

**Acceptance Criteria**:
- [ ] Exception mode is controlled by content triggers
- [ ] Exception mode is logged visibly
- [ ] Exception mode auto-ends with the trigger
- [ ] Tank and Witch are exempt from the pinning count
- [ ] Exception does not leak into normal play

**Layer**: AI
**Estimate**: S
**Priority**: P1

#### Story 5.4.3: Automated Regression Tests
**As a** QA / Playtester
**I want** automated tests that verify the guard
**So that** regressions are caught before playtest

**Acceptance Criteria**:
- [ ] Test harness spawns specials in rapid sequence
- [ ] Tests assert the invariant across director states
- [ ] Tests cover exception mode entry and exit
- [ ] Tests run as part of the build pipeline
- [ ] Failures produce a clear diagnostic

**Layer**: Infra
**Estimate**: S
**Priority**: P1

## Feature 5.5: Dynamic Horde & Path Variation
**Description**: Director-driven variation in horde timing and path choices.
**Done when**: Timing varies; at least one path variation in sandbox; variations readable; weather/ambient hooks exist; crescendo room preserved.
**Priority**: P1
**Layer**: AI

#### Story 5.5.1: Variable Horde Timing
**As a** Player
**I want** horde timing to vary between runs
**So that** I cannot memorize when the next wave hits

**Acceptance Criteria**:
- [ ] Horde trigger timers use a randomized range per phase
- [ ] Triggers avoid bursting back-to-back
- [ ] Timing respects content-defined minimum rest windows
- [ ] Debug log prints horde timings
- [ ] Variation is bounded and testable

**Layer**: AI
**Estimate**: S
**Priority**: P1

#### Story 5.5.2: Path Variation Primitive
**As a** Level Designer
**I want** the sandbox chapter to have at least one path variation
**So that** replay feels different

**Acceptance Criteria**:
- [ ] At least one content-driven path toggle exists
- [ ] Toggle is readable to players (door, block, light)
- [ ] Toggle selection is director-driven
- [ ] Toggle state is networked for later epics
- [ ] Toggle supports crescendo authoring

**Layer**: Content
**Estimate**: M
**Priority**: P1

#### Story 5.5.3: Weather and Ambient Modulation Hooks
**As a** Audio Designer
**I want** director-driven hooks for weather and ambient
**So that** pacing can modulate atmosphere

**Acceptance Criteria**:
- [ ] Director publishes ambient-mood events per phase
- [ ] Weather hook is stubbed but callable
- [ ] Ambient audio layer subscribes and reacts
- [ ] Hook overhead is negligible
- [ ] Stubs are documented for later content

**Layer**: Audio
**Estimate**: S
**Priority**: P1

---

# Epic 6 — Infected Coordination System (Core Pillar)

**Goal**: AI and player specials share positional and cooldown awareness; ghost mode and spawn rules exist; infected-team HUD cues in place.
**Done when**: Two AI specials visibly avoid overlapping pressure and an infected-team HUD cue layer renders correctly in a staged test.
**Dependencies**: Epic 4, Epic 5
**Priority**: P1

## Feature 6.1: Shared Positional Awareness Model
**Description**: Shared data layer for position and intent per infected agent.
**Done when**: Every infected publishes; per-zone queryable; pruned on death; performs under 4v4; debug visualized.
**Priority**: P1
**Layer**: AI

#### Story 6.1.1: Publish Position and Intent Per Infected
**As a** Campaign Designer
**I want** every infected to publish position and intent to a shared model
**So that** coordination decisions have real data

**Acceptance Criteria**:
- [ ] Every active infected publishes position, velocity, and intent
- [ ] Publishing is the same for AI and player specials
- [ ] Updates are throttled to stay in budget
- [ ] Model is thread-safe under concurrent queries
- [ ] Debug overlay visualizes the model in real time

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 6.1.2: Zone-Based Queries
**As a** Campaign Designer
**I want** the model to support per-zone queries
**So that** AI can ask "who is flanking this alley"

**Acceptance Criteria**:
- [ ] Zone queries return all infected within a defined volume
- [ ] Queries can filter by intent or class
- [ ] Query results are consistent under concurrent updates
- [ ] Query cost stays within budget at 4v4 density
- [ ] Debug tools expose query result inspection

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 6.1.3: Pruning on Death and Timeout
**As a** QA / Playtester
**I want** stale entries to prune automatically
**So that** the model does not bloat over a match

**Acceptance Criteria**:
- [ ] Death event removes the entry immediately
- [ ] Despawn removes the entry
- [ ] Timeout prunes entries that have not updated in N seconds
- [ ] Pruning does not race with queries
- [ ] Model size stays bounded under long sessions

**Layer**: AI
**Estimate**: S
**Priority**: P1

## Feature 6.2: Shared Cooldown & Ready-State Awareness
**Description**: Specials know which teammates are ready vs on cooldown.
**Done when**: Each special publishes cooldown/ready; AI weights decisions; players see it via HUD; networked latency acceptable; AI/human parity.
**Priority**: P1
**Layer**: Multiple

#### Story 6.2.1: Cooldown and Ready-State Publishing
**As a** Infected Player
**I want** my cooldown and ready state published to teammates
**So that** coordination uses real state, not guesses

**Acceptance Criteria**:
- [ ] Each special publishes cooldown remaining and ready boolean
- [ ] Updates fire on state changes
- [ ] Publishing works identically for AI and human
- [ ] Stale state is detected and flagged
- [ ] Debug view lists team readiness

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 6.2.2: AI Attack Weighting by Teammate State
**As a** Campaign Designer
**I want** AI specials to weight attacks based on teammate readiness
**So that** AI stages attacks instead of firing solo

**Acceptance Criteria**:
- [ ] AI attack selection considers teammate ready state
- [ ] AI waits for a ready teammate when staging is beneficial
- [ ] AI does not wait indefinitely if no teammate will be ready soon
- [ ] Weighting is tunable per special
- [ ] Debug log shows the chosen decision and reason

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 6.2.3: Player-Facing Readiness Latency Target
**As a** Infected Player
**I want** teammate readiness to update within an acceptable latency
**So that** I can plan coordinated attacks

**Acceptance Criteria**:
- [ ] Latency target is documented
- [ ] P2P updates meet the target under normal conditions
- [ ] Degraded latency triggers a HUD indicator
- [ ] Updates do not break under reconnect
- [ ] Latency is measured and logged for playtest

**Layer**: Networking
**Estimate**: M
**Priority**: P1

## Feature 6.3: Ghost Mode & Respawn Window Rules
**Description**: Player specials enter ghost state on respawn, fly scout, commit within 30s.
**Done when**: Ghost invisible to survivors; ~30s window; free-fly but LOS honored; clean transitions; applies networked and split-screen.
**Priority**: P1
**Layer**: AI

#### Story 6.3.1: Ghost Invisibility and Free-Fly
**As a** Infected Player
**I want** to enter ghost mode on respawn with free-fly camera
**So that** I can scout before committing to a body

**Acceptance Criteria**:
- [ ] Ghost is invisible to survivors
- [ ] Ghost free-flies at a tuned speed
- [ ] Ghost cannot damage or interact with survivors
- [ ] Ghost visuals are distinct from live infected
- [ ] Ghost state is networked correctly

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 6.3.2: 30-Second Respawn Window Timer
**As a** Infected Player
**I want** a 30-second window to commit to a body before force-spawn
**So that** I cannot stall the match

**Acceptance Criteria**:
- [ ] Timer starts on ghost entry
- [ ] Timer is visible to the player
- [ ] Expiration forces a spawn at a valid location
- [ ] Force-spawn respects LOS rules
- [ ] Timer can be extended only by defined exceptions

**Layer**: AI
**Estimate**: S
**Priority**: P1

#### Story 6.3.3: Commit-to-Body Flow
**As a** Infected Player
**I want** to commit to a body by confirming a valid spawn point
**So that** I control when my attack window begins

**Acceptance Criteria**:
- [ ] Commit input at a valid location spawns the special
- [ ] Invalid locations surface a reason and block commit
- [ ] Commit transitions out of ghost cleanly
- [ ] Commit applies the shared cooldown model
- [ ] Commit fires audio and HUD hooks

**Layer**: AI
**Estimate**: M
**Priority**: P1

## Feature 6.4: Line-of-Sight Spawn Restriction Enforcement
**Description**: Specials cannot spawn where survivors see them.
**Done when**: Rejects in-LOS; respects occlusion; feedback to spawner; applies to all specials; debug view.
**Priority**: P1
**Layer**: AI

#### Story 6.4.1: View-Cone and Occlusion Gate
**As a** Campaign Designer
**I want** spawn attempts to honor survivor view cones and occlusion
**So that** no free-kill spawn can happen

**Acceptance Criteria**:
- [ ] View cone per survivor is queryable
- [ ] Occlusion is tested via raycast, not raw distance
- [ ] Gate returns accept/reject with a reason
- [ ] Gate is the single source of truth for all spawn paths
- [ ] Debug view shows allowed and disallowed spawn zones

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 6.4.2: Spawner Feedback on Rejection
**As a** Infected Player
**I want** to see why a spawn attempt was rejected
**So that** I can pick a better location

**Acceptance Criteria**:
- [ ] Rejections surface a visible reason to the ghost player
- [ ] AI spawners log the reason
- [ ] Reasons distinguish LOS, distance, and zone lock
- [ ] Feedback is glanceable and not spammy
- [ ] Feedback matches brand UI style

**Layer**: UI
**Estimate**: S
**Priority**: P1

#### Story 6.4.3: Coverage Across All Special Types
**As a** QA / Playtester
**I want** the gate to apply consistently to every special
**So that** there is no bypass path

**Acceptance Criteria**:
- [ ] All 8 specials pass through the gate on spawn
- [ ] Automated tests cover each special
- [ ] Tank and Witch scripted spawns still pass the gate
- [ ] Any exception requires an explicit content flag
- [ ] Tests run in the build pipeline

**Layer**: Infra
**Estimate**: S
**Priority**: P1

## Feature 6.5: Infected-Team Coordination HUD
**Description**: Infected-only HUD showing teammate positions, cooldowns, spawn-ready, pressure zones.
**Done when**: Renders teammates; ready indicators; pressure zones; hidden from survivors; brand-compliant layout.
**Priority**: P1
**Layer**: UI

#### Story 6.5.1: Teammate Position and Intent Display
**As a** Infected Player
**I want** to see teammate positions and intents on my HUD
**So that** I can coordinate without voice chat

**Acceptance Criteria**:
- [ ] HUD shows teammate icons with intent labels
- [ ] Icons update in real time
- [ ] HUD respects Infection Green palette rules
- [ ] HUD stays glanceable under combat pressure
- [ ] HUD is only visible to infected team

**Layer**: UI
**Estimate**: M
**Priority**: P1

#### Story 6.5.2: Spawn-Ready Indicators
**As a** Infected Player
**I want** to see which teammates are ready to attack
**So that** I can time my strike with theirs

**Acceptance Criteria**:
- [ ] Indicator appears when a teammate is off-cooldown and in a valid spawn zone
- [ ] Indicator clears when they commit or move out of valid zone
- [ ] Indicator is distinct from generic ready state
- [ ] Indicator is hidden from survivor HUD under all conditions
- [ ] Indicator honors brand guidelines

**Layer**: UI
**Estimate**: S
**Priority**: P1

#### Story 6.5.3: Survivor Pressure Zone Overlay
**As a** Infected Player
**I want** a pressure zone overlay showing survivor pack density and focus fire
**So that** I can find flanking opportunities

**Acceptance Criteria**:
- [ ] Pressure zones are derived from survivor positions and recent fire events
- [ ] Overlay is readable at combat speed
- [ ] Overlay respects performance budget
- [ ] Overlay hides on survivor team
- [ ] Overlay palette matches brand danger tokens

**Layer**: UI
**Estimate**: M
**Priority**: P1

#### Story 6.5.4: Visibility Invariant (Infected Only)
**As a** QA / Playtester
**I want** automated checks that the infected HUD never renders on the survivor side
**So that** accidental leaks cannot happen

**Acceptance Criteria**:
- [ ] Automated tests assert visibility based on team role
- [ ] Tests cover split-screen, networked, and campaign-Versus-crossover edge cases
- [ ] Failures produce a clear diagnostic
- [ ] Tests run in the build pipeline
- [ ] Invariant is documented for content authors

**Layer**: Infra
**Estimate**: S
**Priority**: P1

---

# Epic 7 — Survivor Bot AI & Solo Play

**Goal**: Survivor bots can navigate, fight, revive, and use items well enough to credibly fill empty survivor slots in campaign at L4D2 parity or better.
**Done when**: A solo human + 3 bots can complete a sandbox chapter end-to-end on one machine, and the bots feel "no worse than L4D2".
**Dependencies**: Epic 1, Epic 2, Epic 3, Epic 4
**Priority**: P1
**Notes**: Load-bearing for campaign. Always-on in campaign by design.

## Feature 7.1: Bot Navigation & Team-Follow
**Description**: Pathing, ledges, doors, team-follow with the human pack.
**Done when**: Pathfinds reliably; handles traversals; tracks team lead; opens doors; no clumping.
**Priority**: P1
**Layer**: AI

#### Story 7.1.1: Path to Team Lead and Rally Back
**As a** Solo Player
**I want** bots to stick with me and rally back if separated
**So that** the team stays together without babysitting

**Acceptance Criteria**:
- [ ] Bots follow the team lead within a tuned radius
- [ ] Separation beyond the radius triggers rally behavior
- [ ] Rally prioritizes path over raw distance
- [ ] Team lead is the furthest-forward human by default
- [ ] Rally does not override combat engagement when pinned

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 7.1.2: Traversal Handling (Ledges, Vaults, Drops)
**As a** Solo Player
**I want** bots to handle ledges, vaults, and drops at L4D2 parity
**So that** they do not get stuck on terrain

**Acceptance Criteria**:
- [ ] Bots climb ledges and mantle at player parity
- [ ] Bots drop from safe heights and take fall damage correctly
- [ ] Bots use doors along the path
- [ ] Traversal failures log and recover
- [ ] Traversal plays correct animations

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 7.1.3: Anti-Clumping and Spacing
**As a** Solo Player
**I want** bots to spread out and not block my movement
**So that** I do not trip over them in tight spaces

**Acceptance Criteria**:
- [ ] Bots maintain a tuned minimum spacing from each other
- [ ] Bots yield when a human is pushing through
- [ ] Bots avoid standing in doorways when idle
- [ ] Spacing adapts to tight corridors sensibly
- [ ] Collision with human does not push them into walls

**Layer**: AI
**Estimate**: M
**Priority**: P1

## Feature 7.2: Bot Combat & Target Selection
**Description**: Bots engage commons and specials with reasonable priority and discipline.
**Done when**: Prioritizes pinning threats; controlled bursts; reloads safely; uses right weapon; no FF beyond L4D2 parity.
**Priority**: P1
**Layer**: AI

#### Story 7.2.1: Threat Priority System
**As a** Solo Player
**I want** bots to prioritize immediate pinning threats over commons
**So that** they act like real teammates under pressure

**Acceptance Criteria**:
- [ ] Pinning specials are top priority
- [ ] Target on pinned teammate is priority one
- [ ] Tank and Witch have explicit rules
- [ ] Commons engage secondary to specials
- [ ] Debug log shows chosen target and reason

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 7.2.2: Fire Discipline and Burst Control
**As a** Solo Player
**I want** bots to fire in controlled bursts at L4D2-feel accuracy
**So that** they do not waste ammo or feel like aimbots

**Acceptance Criteria**:
- [ ] Bots burst-fire rifles rather than holding the trigger
- [ ] Burst length scales with weapon tier
- [ ] Accuracy is tuned to L4D2 parity
- [ ] Bots do not aim-snap instantly between targets
- [ ] Accuracy scales sensibly with difficulty tier

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 7.2.3: Weapon Choice by Context
**As a** Solo Player
**I want** bots to use melee in packs and ranged at range
**So that** their weapon choice feels situational

**Acceptance Criteria**:
- [ ] Close-quarters packs trigger melee swings if equipped
- [ ] Ranged engagements favor primary weapon
- [ ] Bots swap weapons based on context where allowed
- [ ] Pistol use as fallback works
- [ ] Weapon choice is debug-visible

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 7.2.4: Friendly-Fire Discipline by Difficulty
**As a** Co-op Team Member
**I want** bot friendly fire to match L4D2 parity per tier
**So that** bots do not shred me on Easy or ignore FF on Expert

**Acceptance Criteria**:
- [ ] Bot FF rate follows L4D2 parity per tier
- [ ] Bots cease fire when humans cross the firing line
- [ ] Bots track melee swing arcs to avoid humans
- [ ] Tier tuning is hot-reloadable
- [ ] FF incidents log for playtest review

**Layer**: AI
**Estimate**: S
**Priority**: P1

## Feature 7.3: Bot Survival & Self-Care
**Description**: Bots heal themselves and surrender resources when appropriate.
**Done when**: Heals self when low; uses pills/adrenaline tactically; gives medkits to lower-HP humans; no hoarding; L4D2 parity.
**Priority**: P1
**Layer**: AI

#### Story 7.3.1: Self-Heal Threshold
**As a** Solo Player
**I want** bots to heal themselves when below a threshold
**So that** they do not die holding a full medkit

**Acceptance Criteria**:
- [ ] Bots heal when permanent health drops below threshold
- [ ] Threshold is tunable and difficulty-aware
- [ ] Bots avoid healing mid-combat if unsafe
- [ ] Bots fire dialogue hooks when healing
- [ ] Heal choice respects pills vs adrenaline context

**Layer**: AI
**Estimate**: S
**Priority**: P1

#### Story 7.3.2: Tactical Pill and Adrenaline Use
**As a** Solo Player
**I want** bots to use pills and adrenaline under pressure
**So that** they keep fighting through tough pushes

**Acceptance Criteria**:
- [ ] Bots pop pills when temp buffer would prevent incap
- [ ] Bots use adrenaline in pursuit or escape contexts
- [ ] Usage logs for review
- [ ] Bots do not waste consumables when full
- [ ] Decisions honor team status

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 7.3.3: Resource Sharing with Humans
**As a** Co-op Team Member
**I want** bots to give me their medkit when I am lower-HP
**So that** humans have priority on scarce resources

**Acceptance Criteria**:
- [ ] Bot offers medkit to a lower-HP human in safe windows
- [ ] Transfer is a held interaction
- [ ] Bot does not hand over if doing so would kill it
- [ ] Bots respond to a "heal me" request hook
- [ ] Transfer fires dialogue

**Layer**: AI
**Estimate**: M
**Priority**: P1

## Feature 7.4: Bot Rescue & Revive Behavior
**Description**: Bots revive, break pins, trigger closet rescues.
**Done when**: Prioritizes revives in safe windows; melees pins; shoots Smoker tongues; closet rescues; does not stall pack.
**Priority**: P1
**Layer**: AI

#### Story 7.4.1: Prioritized Revive Behavior
**As a** Co-op Team Member
**I want** bots to revive me under safe conditions
**So that** I am not left to bleed out

**Acceptance Criteria**:
- [ ] Bots prioritize revives within the safe-zone check
- [ ] Multiple downed teammates resolve by proximity and severity
- [ ] Revive interruption is handled gracefully
- [ ] Bot pauses other behaviors during revive
- [ ] Revive fires dialogue

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 7.4.2: Pin Break and Rescue
**As a** Co-op Team Member
**I want** bots to break specials off me
**So that** pins have a rescue path even with no human nearby

**Acceptance Criteria**:
- [ ] Bots melee Hunter, Jockey, and Charger off pinned humans
- [ ] Bots shoot Smoker tongues holding a pulled human
- [ ] Rescue prioritizes pinned humans above commons
- [ ] Rescue respects friendly-fire discipline
- [ ] Rescue fires correct dialogue hooks

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 7.4.3: Closet Rescue Trigger
**As a** Solo Player
**I want** bots to trigger closet rescues when path-viable
**So that** my dead team returns without my intervention

**Acceptance Criteria**:
- [ ] Bots path to a closet when a teammate is dead and safe
- [ ] Interaction respects the closet single-use rule
- [ ] Bots do not path to a closet during active combat
- [ ] Rescue fires dialogue
- [ ] Bots return to the pack after rescue

**Layer**: AI
**Estimate**: S
**Priority**: P1

## Feature 7.5: Special-Threat Recognition
**Description**: Bots apply correct response per special type.
**Done when**: Scatters on Boomer; kites Tank; avoids startling Witch; suppresses Spitter; calls out specials.
**Priority**: P1
**Layer**: AI

#### Story 7.5.1: Boomer Evasion
**As a** Solo Player
**I want** bots to scatter on Boomer approach
**So that** we do not get bile-bombed as a group

**Acceptance Criteria**:
- [ ] Bots detect incoming Boomer at tuned range
- [ ] Bots scatter to break the cone of fire
- [ ] Bots never shoot a Boomer at point-blank range
- [ ] Response fires dialogue
- [ ] Response does not break revive priority

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 7.5.2: Tank Kiting and Focus Fire
**As a** Solo Player
**I want** bots to kite the Tank with focus fire
**So that** Tank encounters do not become melee traps

**Acceptance Criteria**:
- [ ] Bots maintain range from the Tank
- [ ] Bots focus fire on the Tank
- [ ] Bots break away when Tank closes
- [ ] Bots use throwables when available
- [ ] Kiting respects chapter geometry

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 7.5.3: Witch Avoidance and Crown Attempts
**As a** Solo Player
**I want** bots to avoid startling the Witch and crown her cleanly when possible
**So that** Witch encounters are survivable

**Acceptance Criteria**:
- [ ] Bots detect a Witch and avoid her path
- [ ] Bots do not fire weapons in her proximity unintentionally
- [ ] Bot can attempt a shotgun crown if safe
- [ ] Bots warn dialogue-side on detection
- [ ] Startles do not occur in normal walk-by scenarios

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 7.5.4: Spitter Acid Zone Avoidance
**As a** Solo Player
**I want** bots to step out of Spitter acid pools
**So that** they do not melt themselves

**Acceptance Criteria**:
- [ ] Bots detect acid pools and move out
- [ ] Bots avoid pathing through pools
- [ ] Bots prioritize killing the Spitter when visible
- [ ] Bots dialogue-tag the zone for teammates
- [ ] Avoidance does not break pack cohesion

**Layer**: AI
**Estimate**: S
**Priority**: P1

## Feature 7.6: Solo Campaign Configuration & Always-On Bot Fill
**Description**: Empty campaign slots filled with bots, no toggle.
**Done when**: Partial teams auto-fill; no toggle exists; solo chapter completable; all partial fills work; applies networked and split-screen.
**Priority**: P1
**Layer**: Gameplay

#### Story 7.6.1: Auto-Fill Empty Campaign Slots
**As a** Solo Player
**I want** empty slots to auto-fill with bots on session start
**So that** I can play campaign alone or with any team size

**Acceptance Criteria**:
- [ ] Session start fills all empty survivor slots with bots
- [ ] Fill uses Epic 7 bot behaviors
- [ ] No UI exposes a toggle for this behavior
- [ ] Fill applies to networked campaign and split-screen campaign
- [ ] Fill respects the 4-survivor ceiling

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 7.6.2: Mid-Session Join and Bot Swap
**As a** Co-op Team Member
**I want** a joining human to take over a bot slot cleanly
**So that** mid-session joins work without restart

**Acceptance Criteria**:
- [ ] A joining human replaces a bot slot
- [ ] Replaced bot drops items to the human
- [ ] Human inherits current health state
- [ ] Swap fires dialogue
- [ ] Swap works in campaign and split-screen campaign

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 7.6.3: No-Toggle Invariant Tests
**As a** QA / Playtester
**I want** automated assurance that no UI exposes a bot toggle in campaign
**So that** the hard rule cannot regress

**Acceptance Criteria**:
- [ ] Automated test scans main menu and lobby for a bot toggle
- [ ] Test runs in the build pipeline
- [ ] Failure produces a clear diagnostic
- [ ] Test documents the permitted location (split-screen Versus only)
- [ ] Test fails on any campaign UI surface

**Layer**: Infra
**Estimate**: S
**Priority**: P1

#### Story 7.6.4: Solo Chapter End-to-End Playability
**As a** Solo Player
**I want** to complete the sandbox chapter with 1 human + 3 bots
**So that** solo play is a first-class supported configuration

**Acceptance Criteria**:
- [ ] Solo + 3 bots start in the sandbox chapter
- [ ] Run can be completed under normal difficulty
- [ ] Bots revive, heal, and engage correctly
- [ ] No dialogue or system is dependent on multiple humans
- [ ] A recorded playthrough exists for regression

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

---

# Epic 8 — Local Split-Screen Co-op & Versus (4-Player)

**Goal**: 4 local players on one PC can play co-op campaign and flexible-team Versus.
**Done when**: Phase A (P1): 4 local controllers can spawn into the sandbox. Phase B (P3): Shippable polish for couch play.
**Dependencies**: Epic 1–4, Epic 7
**Priority**: P1 Phase A, P3 Phase B
**Notes**: Only mode with a bot on/off toggle (Versus only). Campaign always-on bot fill.

## Feature 8.1: Local Multi-Controller Input Routing
**Description**: Detect up to 4 controllers, assign to slots, route input per slot.
**Done when**: 4 controllers detected; exclusive routing; conflict resolution; hot-plug safe; debug overlay.
**Priority**: P1
**Layer**: Infra

#### Story 8.1.1: Controller Detection and Slot Assignment
**As a** Split-Screen Host
**I want** up to 4 controllers to be detected and assigned to slots
**So that** each couch player has a seat

**Acceptance Criteria**:
- [ ] Up to 4 controllers are detected at startup
- [ ] A press-to-join flow assigns a controller to a free slot
- [ ] Slots are capped at 4 total local players
- [ ] Assignment persists through the session
- [ ] Debug overlay shows controller-to-slot mapping

**Layer**: Infra
**Estimate**: M
**Priority**: P1

#### Story 8.1.2: Exclusive Input Routing Per Slot
**As a** Local Player 2
**I want** my controller input to affect only my survivor
**So that** I do not ghost-press other players' controls

**Acceptance Criteria**:
- [ ] Input events are routed by controller ID to the assigned slot
- [ ] Keyboard and mouse routing coexists with controller slots
- [ ] No input bleeds across slots under stress
- [ ] Cross-routing is logged as an error if detected
- [ ] Routing is documented for bug triage

**Layer**: Infra
**Estimate**: M
**Priority**: P1

#### Story 8.1.3: Hot-Plug and Disconnect Handling
**As a** Split-Screen Host
**I want** controllers to be safely hot-plugged or removed
**So that** a dropped cable does not crash the session

**Acceptance Criteria**:
- [ ] Hot-plugging a new controller triggers the join flow
- [ ] Disconnecting a controller pauses its slot gracefully
- [ ] Reconnecting restores the previous slot
- [ ] Crash-free under rapid plug/unplug
- [ ] Events fire dialogue and audio cues

**Layer**: Infra
**Estimate**: M
**Priority**: P1

## Feature 8.2: Split-Screen Camera & Viewport Layout
**Description**: 2/3/4-way splits on one display with per-player cameras.
**Done when**: Splits render; per-player cameras; graceful aspect degradation; per-viewport HUD; 4-way in budget.
**Priority**: P1
**Layer**: UI

#### Story 8.2.1: Two-, Three-, and Four-Way Split Layouts
**As a** Split-Screen Host
**I want** 2/3/4-way split layouts
**So that** any local player count has a sensible viewport

**Acceptance Criteria**:
- [ ] 2-way split uses horizontal layout
- [ ] 3-way split uses a defined layout (e.g., top + bottom two)
- [ ] 4-way split uses quadrant layout
- [ ] Layout switches on local-player count changes
- [ ] Layout is documented

**Layer**: UI
**Estimate**: M
**Priority**: P1

#### Story 8.2.2: Per-Viewport Camera and HUD
**As a** Local Player 3
**I want** my own camera and HUD inside my viewport
**So that** I can play without reading someone else's screen

**Acceptance Criteria**:
- [ ] Each viewport renders its own camera
- [ ] Each viewport renders its own HUD
- [ ] HUD is clipped to viewport bounds
- [ ] Camera tracks the assigned survivor
- [ ] Viewports do not share focus

**Layer**: UI
**Estimate**: M
**Priority**: P1

#### Story 8.2.3: 4-Way Split Performance Budget
**As a** QA / Playtester
**I want** 4-way split to stay within the target frame budget
**So that** couch play does not chug

**Acceptance Criteria**:
- [ ] 4-way split hits a documented frame target on the reference machine
- [ ] Budget includes combat density and specials
- [ ] Performance is profiled and documented
- [ ] Optimization passes are tracked
- [ ] Degradation path is defined if budget is missed

**Layer**: Infra
**Estimate**: M
**Priority**: P1

## Feature 8.3: Split-Screen Campaign — Dev Harness (Phase A)
**Description**: Rough internal split-screen campaign before networking.
**Done when**: 4 local players spawn; always-on bot fill; co-op mechanics function; pre-polish quality.
**Priority**: P1
**Layer**: Gameplay

#### Story 8.3.1: Four Local Survivors Spawn into Sandbox
**As a** Split-Screen Host
**I want** up to 4 local players to spawn into the sandbox chapter
**So that** I can validate co-op ahead of networking

**Acceptance Criteria**:
- [ ] 4 local players start in the sandbox chapter
- [ ] Empty slots fill with bots (no toggle)
- [ ] All co-op mechanics (revive, heal-ally, incap) work
- [ ] Dev harness is gated behind a debug flag
- [ ] Session can be restarted from the menu

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 8.3.2: Campaign No-Toggle Invariant
**As a** QA / Playtester
**I want** split-screen campaign to expose no bot toggle
**So that** the rule holds across local and networked campaign alike

**Acceptance Criteria**:
- [ ] Automated test asserts no toggle in split-screen campaign UI
- [ ] Test runs in build pipeline
- [ ] Test documents the permitted exception (Versus only)
- [ ] Failure produces a clear diagnostic
- [ ] Test covers Phase A and Phase B menus

**Layer**: Infra
**Estimate**: S
**Priority**: P1

#### Story 8.3.3: Pre-Network Co-Op Validation Suite
**As a** QA / Playtester
**I want** a validation checklist for co-op mechanics on split-screen
**So that** we catch bugs before networking lands

**Acceptance Criteria**:
- [ ] Checklist covers revive, heal-ally, pin rescue, incap, and wipe
- [ ] Checklist is used in internal playtest
- [ ] Results are logged
- [ ] Gaps are tracked for fix
- [ ] Checklist is reusable for networked validation

**Layer**: Infra
**Estimate**: S
**Priority**: P1

## Feature 8.4: Split-Screen Versus — Flexible Team Configs (Phase A)
**Description**: 1v3/2v2/3v1 configs with bot on/off toggle per team. Only place the toggle exists.
**Done when**: Free team assignment; configs work; 4v0 blocked; bot toggle exists; specials use coordination system.
**Priority**: P1
**Layer**: Gameplay

#### Story 8.4.1: Team Assignment Lobby
**As a** Split-Screen Host
**I want** a lobby screen where local players pick their team
**So that** we can freely build any 1v3/2v2/3v1 config

**Acceptance Criteria**:
- [ ] Lobby shows survivor team and infected team
- [ ] Players press-to-join either team
- [ ] Ready-up state starts the match
- [ ] Team assignment is visible at a glance
- [ ] Lobby matches brand UI style

**Layer**: UI
**Estimate**: M
**Priority**: P1

#### Story 8.4.2: 4v0 Block and At-Least-One-Human Rule
**As a** QA / Playtester
**I want** the lobby to block 4v0 team configs
**So that** at least one human is always on each side

**Acceptance Criteria**:
- [ ] Lobby refuses to start a 4v0 config
- [ ] Blocked state surfaces a clear reason to the host
- [ ] Rule holds even with bots enabled on both sides
- [ ] Rule is enforced in automated tests
- [ ] Rule is documented

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 8.4.3: Per-Team Bot On/Off Toggle
**As a** Split-Screen Host
**I want** a bot on/off toggle per team in split-screen Versus
**So that** I can customize couch Versus to my group

**Acceptance Criteria**:
- [ ] Toggle exists per team in the lobby
- [ ] Toggle respects the at-least-one-human rule
- [ ] Toggle state publishes to the match start
- [ ] Toggle is the only bot toggle in the entire game
- [ ] Toggle is visible to all local players

**Layer**: UI
**Estimate**: S
**Priority**: P1

#### Story 8.4.4: Coordination System in Split-Screen Versus
**As a** Local Player 2
**I want** the Epic 6 coordination system to work in split-screen Versus
**So that** split-screen is not a second-class Versus mode

**Acceptance Criteria**:
- [ ] Infected HUD renders in local player viewports
- [ ] Shared positional awareness runs identically to networked Versus
- [ ] Ghost mode and LOS rules apply
- [ ] Tests confirm parity with networked Versus
- [ ] Performance stays in 4-way budget

**Layer**: Multiple
**Estimate**: M
**Priority**: P1

## Feature 8.5: Split-Screen HUD Scaling & Audio Routing (Phase B)
**Description**: Polish layer for HUD and audio in split-screen.
**Done when**: HUD scales; per-player audio mix; voice routing; per-viewport subtitles; brand colors preserved.
**Priority**: P3
**Layer**: Multiple

#### Story 8.5.1: HUD Scales for 2/3/4-Way Splits
**As a** Local Player 4
**I want** my HUD to scale sensibly in a quadrant viewport
**So that** I can still read health, ammo, and cues

**Acceptance Criteria**:
- [ ] HUD elements scale by viewport size
- [ ] Text remains legible at quadrant scale
- [ ] Layout does not clip critical elements
- [ ] Scaling honors brand typography
- [ ] Per-viewport HUD is visually distinct enough to avoid confusion

**Layer**: UI
**Estimate**: M
**Priority**: P3

#### Story 8.5.2: Per-Player Audio Mix
**As a** Split-Screen Host
**I want** each local player to hear audio relative to their survivor
**So that** couch players get their own spatial read

**Acceptance Criteria**:
- [ ] Positional audio mixes per local player
- [ ] Voice lines route to the correct speaker
- [ ] Dialogue cues play for the intended player
- [ ] Mix does not exceed CPU budget
- [ ] Documentation describes the mix strategy

**Layer**: Audio
**Estimate**: L
**Priority**: P3

#### Story 8.5.3: Per-Viewport Subtitles
**As a** Local Player 3
**I want** subtitles to render inside my viewport
**So that** I can read my player's dialogue without cross-reading

**Acceptance Criteria**:
- [ ] Subtitles attach to the correct viewport
- [ ] Subtitles do not overlap across splits
- [ ] Speaker tags follow brand rules
- [ ] Overflow is handled with queueing
- [ ] Default-on with an option to disable

**Layer**: UI
**Estimate**: M
**Priority**: P3

## Feature 8.6: Couch-Play Menu Flow & Drop-In/Drop-Out (Phase B)
**Description**: Couch-native menu and session flow.
**Done when**: Press-to-join lobby; drop-in works; drop-out hands to bot/removes; offline session support; local-friendly pause.
**Priority**: P3
**Layer**: UI

#### Story 8.6.1: Press-to-Join Local Lobby
**As a** Split-Screen Host
**I want** a local lobby where new players press-to-join with their controller
**So that** no Steam friends list is required

**Acceptance Criteria**:
- [ ] Lobby prompts press-to-join with controller
- [ ] Join adds a local player to the session
- [ ] Lobby works without internet
- [ ] Lobby matches brand style
- [ ] Keyboard can also join

**Layer**: UI
**Estimate**: M
**Priority**: P3

#### Story 8.6.2: Drop-In / Drop-Out Mid-Session
**As a** Local Player 2
**I want** to drop in or out mid-session
**So that** couch players can come and go

**Acceptance Criteria**:
- [ ] Drop-in adds a new local player to an available slot
- [ ] Drop-out hands the character to bot control in campaign
- [ ] Drop-out removes the character in Versus respecting the toggle
- [ ] No restart required for either
- [ ] Transition fires dialogue and audio

**Layer**: Gameplay
**Estimate**: M
**Priority**: P3

#### Story 8.6.3: Local-Friendly Pause Behavior
**As a** Split-Screen Host
**I want** pause to be local-friendly
**So that** one person taking a break does not halt everyone

**Acceptance Criteria**:
- [ ] Pause defaults to an in-session menu that does not freeze play
- [ ] An explicit global pause is still available
- [ ] Pause is discoverable in the UI
- [ ] Pause behavior is documented
- [ ] Pause respects accessibility defaults

**Layer**: UI
**Estimate**: S
**Priority**: P3

## Feature 8.7: Split-Screen Shippable Polish Pass (Phase B)
**Description**: Final production polish for split-screen.
**Done when**: Stable frame rate; edge cases handled; discoverable from menu; playtest-rated shippable; marketing-quality screenshots.
**Priority**: P3
**Layer**: Multiple

#### Story 8.7.1: Edge-Case Handling (Drop, Pause, Death)
**As a** QA / Playtester
**I want** split-screen edge cases to resolve cleanly
**So that** couch play does not crash or lock up

**Acceptance Criteria**:
- [ ] Controller drop mid-combat is graceful
- [ ] Pause-while-dead behaves correctly
- [ ] Death mid-split does not break viewports
- [ ] Recovery from errors is logged
- [ ] All edge cases are covered by playtest scripts

**Layer**: Multiple
**Estimate**: M
**Priority**: P3

#### Story 8.7.2: Main Menu Discoverability
**As a** Split-Screen Host
**I want** split-screen to be discoverable from the main menu
**So that** buyers find it without a wiki

**Acceptance Criteria**:
- [ ] Main menu features a split-screen entry point
- [ ] Entry routes directly to the couch-play lobby
- [ ] Entry is visually distinct from online modes
- [ ] Copy matches brand voice
- [ ] Entry is reachable with KB/M and controller

**Layer**: UI
**Estimate**: S
**Priority**: P3

#### Story 8.7.3: Playtest Sign-Off on Ship Quality
**As a** Release Engineer
**I want** playtesters to rate split-screen as shippable
**So that** we can put it on the store page

**Acceptance Criteria**:
- [ ] Playtest survey rates split-screen on a 1–5 scale
- [ ] Target score defined for shippable
- [ ] Results logged and actioned
- [ ] Blockers tracked to fix
- [ ] Final sign-off stored with release notes

**Layer**: Infra
**Estimate**: S
**Priority**: P3

---

# Epic 9 — Networking, Lobbies & Session Lifecycle (P2P + Steamworks)

**Goal**: 2–8 players can form a Steam lobby, launch into a session, play together over P2P, and leave cleanly.
**Done when**: Friends on separate PCs invite, join, play, and handle disconnect without crashing.
**Dependencies**: Epic 1
**Priority**: P1

## Feature 9.1: Steam Lobby Creation & Browsing
**Description**: Create, invite, browse, and join lobbies via Steam.
**Done when**: Host creates public/friends/invite lobby; invites work; browser lists lobbies; capacity enforced; join transitions cleanly.
**Priority**: P1
**Layer**: Networking

#### Story 9.1.1: Host Lobby Creation
**As a** Co-op Team Member
**I want** to create a Steam lobby with visibility options
**So that** I can control who joins my session

**Acceptance Criteria**:
- [ ] Host can create public, friends-only, or invite-only lobbies
- [ ] Lobby metadata includes mode, map, and player count
- [ ] Capacity respects the 8-player ceiling
- [ ] Creation fires rich presence update
- [ ] Errors surface to the UI

**Layer**: Networking
**Estimate**: M
**Priority**: P1

#### Story 9.1.2: Friend Invite via Steam Overlay
**As a** Co-op Team Member
**I want** to invite a friend through the Steam overlay
**So that** I can use the standard Steam flow

**Acceptance Criteria**:
- [ ] Steam overlay invite works for visible lobbies
- [ ] Accepted invite routes into the lobby
- [ ] Declined invite is handled silently
- [ ] Invites respect lobby visibility
- [ ] Invite flow matches L4D2 expectations

**Layer**: Networking
**Estimate**: S
**Priority**: P1

#### Story 9.1.3: Public Lobby Browser
**As a** Co-op Team Member
**I want** to browse visible public lobbies
**So that** I can join a session without friends online

**Acceptance Criteria**:
- [ ] Browser lists public lobbies with basic metadata
- [ ] Join attempt transitions into the waiting state
- [ ] Browser refreshes without blocking the UI
- [ ] Full lobbies are not joinable
- [ ] Empty result state is readable

**Layer**: UI
**Estimate**: M
**Priority**: P1

## Feature 9.2: P2P Session Transport
**Description**: P2P connection layer for gameplay messages with relay/NAT traversal.
**Done when**: Connections established; relay/traversal transparent; throughput/latency target met; errors surfaced; debug inspection.
**Priority**: P1
**Layer**: Networking

#### Story 9.2.1: Connection Establishment
**As a** Co-op Team Member
**I want** my client to connect to the host reliably
**So that** I can play without manual setup

**Acceptance Criteria**:
- [ ] Host and client exchange handshake messages
- [ ] Direct connection is preferred when possible
- [ ] Fallback to relay is transparent
- [ ] Connection errors surface to the UI
- [ ] Reconnection attempts are time-bounded

**Layer**: Networking
**Estimate**: M
**Priority**: P1

#### Story 9.2.2: Gameplay State Sync
**As a** Co-op Team Member
**I want** gameplay state to sync with acceptable latency
**So that** combat feels responsive

**Acceptance Criteria**:
- [ ] Player position and action updates meet a documented latency target
- [ ] Message throughput scales to 8 players
- [ ] Lost packets are handled without visible hitches
- [ ] Sync is authoritative per the host/server abstraction
- [ ] Debug tooling shows per-client latency

**Layer**: Networking
**Estimate**: L
**Priority**: P1

#### Story 9.2.3: Connection Health Diagnostics
**As a** QA / Playtester
**I want** to inspect per-client connection health
**So that** I can diagnose playtest issues

**Acceptance Criteria**:
- [ ] Debug overlay shows ping, loss, and jitter per client
- [ ] Diagnostics are gated behind a debug flag
- [ ] Diagnostics do not affect gameplay
- [ ] Data is logged for post-session analysis
- [ ] Docs describe how to read the output

**Layer**: Infra
**Estimate**: S
**Priority**: P1

## Feature 9.3: Host / Server Abstraction Layer
**Description**: Authoritative role separable from host player, for future dedicated servers.
**Done when**: Authoritative role abstracted; swap is architecturally possible; no direct host-player checks; documented; review confirms.
**Priority**: P1
**Layer**: Infra

#### Story 9.3.1: Authoritative Role Abstraction
**As a** Release Engineer
**I want** an abstraction for the authoritative role
**So that** we can later migrate to dedicated servers

**Acceptance Criteria**:
- [ ] An abstraction layer separates authoritative role from player identity
- [ ] Gameplay systems query the role, not a specific player
- [ ] Role swap is architecturally possible in tests
- [ ] Abstraction is documented at the product level
- [ ] Review confirms no bypasses in gameplay code

**Layer**: Infra
**Estimate**: L
**Priority**: P1

#### Story 9.3.2: Code Review and Anti-Bypass Audit
**As a** Release Engineer
**I want** a code review pass that confirms no gameplay system hardcodes host player
**So that** the abstraction holds

**Acceptance Criteria**:
- [ ] Code review is scheduled as a gate
- [ ] Findings are tracked to fix
- [ ] Re-review is required after fixes
- [ ] Review checklist is reusable post-launch
- [ ] Review outcome is stored with the release notes

**Layer**: Infra
**Estimate**: S
**Priority**: P1

#### Story 9.3.3: Test Harness for Role Swap
**As a** QA / Playtester
**I want** a test harness that exercises role swap
**So that** the abstraction is verified automatically

**Acceptance Criteria**:
- [ ] Harness simulates a role swap in isolation
- [ ] Harness asserts invariants after swap
- [ ] Harness runs in the build pipeline
- [ ] Failures produce diagnostics
- [ ] Harness covers representative gameplay events

**Layer**: Infra
**Estimate**: M
**Priority**: P1

## Feature 9.4: Session Lifecycle & Host Migration / Disconnect Handling
**Description**: Joining, leaving, and mid-session disconnect handling.
**Done when**: Client drop clean; host drop migrates or ends cleanly; reconnect supported; lobby reflects truth; edge cases handled.
**Priority**: P1
**Layer**: Networking

#### Story 9.4.1: Clean Client Disconnect
**As a** Co-op Team Member
**I want** a leaving client to disconnect cleanly
**So that** the rest of the team keeps playing

**Acceptance Criteria**:
- [ ] Client disconnect is detected within a timeout
- [ ] Remaining players continue without crashing
- [ ] Disconnected slot hands to a bot in campaign
- [ ] Lobby updates membership
- [ ] Dialogue fires a disconnect cue

**Layer**: Networking
**Estimate**: M
**Priority**: P1

#### Story 9.4.2: Host Disconnect Handling
**As a** Co-op Team Member
**I want** host disconnect to migrate or end the session cleanly
**So that** the team does not crash

**Acceptance Criteria**:
- [ ] Host drop is detected quickly
- [ ] Migration path is attempted when feasible
- [ ] If migration fails, the session ends with a clear message
- [ ] No crashes occur during host drop
- [ ] Results are saved where possible

**Layer**: Networking
**Estimate**: L
**Priority**: P1

#### Story 9.4.3: Reconnect Window for Dropped Clients
**As a** Co-op Team Member
**I want** a reconnect window if I lose connection briefly
**So that** a blip does not kill my run

**Acceptance Criteria**:
- [ ] A reconnect window is supported within a tuned duration
- [ ] Reconnected client restores session state
- [ ] Bot takes over during the gap
- [ ] Reconnect is logged
- [ ] Window is documented

**Layer**: Networking
**Estimate**: M
**Priority**: P1

## Feature 9.5: Steam Presence & Friend Invites
**Description**: Rich presence, friend invites, join friend's game.
**Done when**: Presence reflects state; friends can join; invite routes correctly; presence matches brand voice; updates on transitions.
**Priority**: P1
**Layer**: Networking

#### Story 9.5.1: Rich Presence Strings
**As a** Co-op Team Member
**I want** my rich presence to reflect my current state
**So that** friends see what I am doing

**Acceptance Criteria**:
- [ ] Presence string covers menu, lobby, in-mission, and finale states
- [ ] Strings match brand voice
- [ ] Updates fire on state transitions
- [ ] No PII is leaked through presence
- [ ] Strings are English-only at launch

**Layer**: Networking
**Estimate**: S
**Priority**: P1

#### Story 9.5.2: Join Friend's Game
**As a** Co-op Team Member
**I want** to join a friend's session from the Steam friends list
**So that** I can drop in fast

**Acceptance Criteria**:
- [ ] Join-from-friends-list works when the lobby allows
- [ ] Join transitions into the correct lobby
- [ ] Blocked joins surface a reason
- [ ] Flow respects visibility settings
- [ ] Flow is tested with real Steam accounts

**Layer**: Networking
**Estimate**: M
**Priority**: P1

#### Story 9.5.3: Presence on State Transitions
**As a** Release Engineer
**I want** presence to update on every relevant session transition
**So that** friend UI stays fresh

**Acceptance Criteria**:
- [ ] Transitions to lobby, match, and menu update presence
- [ ] Updates are throttled to avoid churn
- [ ] Updates survive host migration
- [ ] Updates are logged for diagnosis
- [ ] Failure to update degrades gracefully

**Layer**: Networking
**Estimate**: S
**Priority**: P1

---

# Epic 10 — Co-Op Campaign — Single Chapter (Vertical Slice)

**Goal**: Four players can complete one authored chapter start-to-safe-room with crescendo, director pacing, specials, and dialogue.
**Done when**: Four-player team plays one chapter of authored content end-to-end on networked PCs and reaches the safe room.
**Dependencies**: Epics 1–9
**Priority**: P1
**Notes**: First-playable milestone.

## Feature 10.1: Authored Chapter Layout & Flow
**Description**: Level design and content for the vertical slice chapter.
**Done when**: One chapter with start/end safe rooms; landmark wayfinding; verticality; length hits target; brand-aligned art.
**Priority**: P1
**Layer**: Content

#### Story 10.1.1: Chapter Blockout and Combat Flow
**As a** Level Designer
**I want** a blockout of the vertical slice chapter
**So that** the team can evaluate pacing before final art

**Acceptance Criteria**:
- [ ] Blockout has start and end safe rooms
- [ ] Blockout includes open, tight, and vertical spaces
- [ ] Blockout plays end-to-end on the sandbox rules
- [ ] Pacing holds a target runtime within tolerance
- [ ] Blockout is documented for review

**Layer**: Content
**Estimate**: L
**Priority**: P1

#### Story 10.1.2: Landmark Wayfinding
**As a** Co-op Team Member
**I want** landmarks to guide me without objective markers
**So that** the chapter feels environmental

**Acceptance Criteria**:
- [ ] At least three distinct landmarks anchor the chapter path
- [ ] Landmark silhouettes are readable from the last safe spot
- [ ] Wayfinding passes a no-marker playtest
- [ ] Landmark art aligns with brand direction
- [ ] Blocked paths are obvious

**Layer**: Content
**Estimate**: M
**Priority**: P1

#### Story 10.1.3: Environment Art Pass to Brand Standard
**As a** Level Designer
**I want** an art pass aligned with brand environment direction
**So that** the vertical slice is demo-able

**Acceptance Criteria**:
- [ ] Chapter uses brand palette and Firewatch-style lighting
- [ ] Clutter density is grounded-real, not fantasy
- [ ] Placeholders are flagged for replacement
- [ ] Review confirms brand alignment
- [ ] Performance stays in budget

**Layer**: Content
**Estimate**: L
**Priority**: P1

#### Story 10.1.4: Verticality and Sightline Variation
**As a** Level Designer
**I want** verticality and sightline variation that supports the director
**So that** the director has spatial variety to leverage

**Acceptance Criteria**:
- [ ] At least two vertical sections exist
- [ ] Sightlines support long and short combat ranges
- [ ] Choke points are authored intentionally
- [ ] Variation is documented for director tuning
- [ ] Nav mesh supports all traversal

**Layer**: Content
**Estimate**: M
**Priority**: P1

## Feature 10.2: Safe Room Start & End Flow
**Description**: Entry gear-up safe room and exit breather safe room.
**Done when**: Entry has gear; exit heals fully; door behavior; lighting/audio reads as respite; stat hooks fire.
**Priority**: P1
**Layer**: Content

#### Story 10.2.1: Entry Safe Room with Gear
**As a** Co-op Team Member
**I want** the entry safe room to stock weapons, heals, and throwables
**So that** we gear up before stepping out

**Acceptance Criteria**:
- [ ] Entry stocks tier-appropriate loadout
- [ ] Loadout refreshes on session start
- [ ] Door opens on team-ready input
- [ ] Dialogue hooks fire on entry
- [ ] Art reads as respite

**Layer**: Content
**Estimate**: M
**Priority**: P1

#### Story 10.2.2: Exit Safe Room Heal-to-Full and Chapter Mark
**As a** Co-op Team Member
**I want** the exit safe room to heal me to full and mark the chapter complete
**So that** I feel the breather moment

**Acceptance Criteria**:
- [ ] Entering the exit heals permanent health to full
- [ ] Temp health is cleared
- [ ] Chapter-complete state fires
- [ ] Door locks behind the team after a delay
- [ ] Audio and lighting treat the moment as earned

**Layer**: Content
**Estimate**: M
**Priority**: P1

#### Story 10.2.3: Safe Room Ambience and Respite Cues
**As a** Audio Designer
**I want** safe rooms to have respite audio and lighting
**So that** the emotional read is unambiguous

**Acceptance Criteria**:
- [ ] Ambient audio shifts to calm on safe room entry
- [ ] Lighting uses warm key tones per brand
- [ ] Combat music stops on entry
- [ ] Dialogue hooks fire relief barks
- [ ] Effect matches brand north-star sentence

**Layer**: Audio
**Estimate**: S
**Priority**: P1

## Feature 10.3: Crescendo Event Design
**Description**: At least one authored crescendo event.
**Done when**: Clear trigger and payoff; integrated with director intensity; horde deterministic; diegetic signposting; clean resolution.
**Priority**: P1
**Layer**: Content

#### Story 10.3.1: Button-Triggered Crescendo
**As a** Campaign Designer
**I want** a button-triggered crescendo in the vertical slice
**So that** players experience the classic hold-out beat

**Acceptance Criteria**:
- [ ] A button or lever triggers the event
- [ ] Triggering escalates director pressure
- [ ] Horde waves fire from authored directions
- [ ] Event ends on a defined condition
- [ ] Payoff is legible (door opens, ride departs)

**Layer**: Content
**Estimate**: M
**Priority**: P1

#### Story 10.3.2: Director Integration for Crescendo
**As a** Campaign Designer
**I want** the director to integrate with the crescendo
**So that** intensity ramps and resolves around the event

**Acceptance Criteria**:
- [ ] Director enters an exception mode during the event
- [ ] Rhythm engine pauses normal phases for the duration
- [ ] Anti-pattern guard relaxes per content flag
- [ ] Exit transitions back to normal rhythm cleanly
- [ ] Crescendo state is visible in debug

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 10.3.3: Diegetic Signposting and Payoff
**As a** Campaign Designer
**I want** the crescendo to be signposted environmentally
**So that** players understand "this is the thing"

**Acceptance Criteria**:
- [ ] Environmental cues point at the trigger (signs, lights)
- [ ] Payoff visuals are on-brand
- [ ] Audio cues escalate and resolve
- [ ] Dialogue hooks fire before and after
- [ ] No HUD marker is required

**Layer**: Content
**Estimate**: M
**Priority**: P1

## Feature 10.4: Chapter Transition & Progression Hooks
**Description**: Transition stub for Epic 12 full campaign; summary screen; persistence hooks.
**Done when**: Complete state fires; summary shows stats; stub ready for more chapters; hooks fire; smooth transition.
**Priority**: P1
**Layer**: Gameplay

#### Story 10.4.1: Chapter Complete Event
**As a** Campaign Designer
**I want** reaching the exit safe room to fire a chapter-complete event
**So that** downstream systems can react

**Acceptance Criteria**:
- [ ] Event fires exactly once per session
- [ ] Event carries chapter ID, time, and basic stats
- [ ] Subscribers include summary UI and persistence hooks
- [ ] Event survives host migration
- [ ] Event is logged

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 10.4.2: Summary Screen with Basic Stats
**As a** Co-op Team Member
**I want** a chapter summary screen showing time, kills, and deaths
**So that** I see my run outcome

**Acceptance Criteria**:
- [ ] Summary shows time, kills, and deaths per player
- [ ] Summary respects brand typography
- [ ] Summary can be dismissed with input
- [ ] Summary renders on split-screen and networked sessions
- [ ] Summary is paused-safe

**Layer**: UI
**Estimate**: M
**Priority**: P1

#### Story 10.4.3: Next-Chapter Stub
**As a** Campaign Designer
**I want** a stub that loads the next chapter
**So that** Epic 12 can extend to a full campaign

**Acceptance Criteria**:
- [ ] Stub accepts a chapter ID
- [ ] Stub reloads the session into the next chapter
- [ ] Stub preserves player loadout per L4D2 rules
- [ ] Stub is documented for content authors
- [ ] Stub handles failure gracefully

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

## Feature 10.5: Vertical Slice Demo Readiness
**Description**: Integration milestone — 4 networked players, chapter, director, specials, bots, dialogue, end-to-end.
**Done when**: 4 networked players complete the chapter; all P1 systems integrated; bot fill works; no placeholder blockers; known-issues list.
**Priority**: P1
**Layer**: Multiple

#### Story 10.5.1: End-to-End Networked Four-Player Run
**As a** Release Engineer
**I want** four networked players to complete the chapter
**So that** the first-playable milestone is real

**Acceptance Criteria**:
- [ ] Four networked clients finish the chapter start to safe room
- [ ] Run is recorded for reference
- [ ] All P1 systems activate during the run
- [ ] No unresolved crashes in the run
- [ ] Known-issues list is produced

**Layer**: Multiple
**Estimate**: L
**Priority**: P1

#### Story 10.5.2: Bot Fill Covers Missing Humans
**As a** Release Engineer
**I want** bot fill to cover missing humans in the slice
**So that** partial teams still demo

**Acceptance Criteria**:
- [ ] Partial teams complete the chapter with bot fill
- [ ] Bots use Epic 7 behaviors
- [ ] No toggle surfaces anywhere
- [ ] Bot handoff mid-session works
- [ ] Recorded partial-team run exists

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 10.5.3: Stakeholder Demo Dry Run
**As a** Release Engineer
**I want** a stakeholder demo dry run
**So that** we can validate presentation quality

**Acceptance Criteria**:
- [ ] Dry run uses final networked build
- [ ] Dry run covers all signature beats
- [ ] Observed blockers go to a triage list
- [ ] Sign-off is recorded
- [ ] Slide deck or talking points accompany the demo

**Layer**: Infra
**Estimate**: S
**Priority**: P1

---

# Epic 11 — Dynamic Dialogue & Survivor Banter

**Goal**: Survivors deliver contextual banter via situation concepts and Response Rules-style selection, with subtitles and captions.
**Done when**: During the slice, survivors audibly react to danger, hurt, specials, and items without canned cutscenes.
**Dependencies**: Epic 1, Epic 10
**Priority**: P1

## Feature 11.1: Situation Concept Tagging System
**Description**: Gameplay publishes situation concepts.
**Done when**: Concept list covers combat/survival/items/relationships; systems publish at right moments; severity/context carried; throttled; debug overlay.
**Priority**: P1
**Layer**: Gameplay

#### Story 11.1.1: Concept Catalog Definition
**As a** Narrative Designer
**I want** a comprehensive concept catalog
**So that** dialogue authors have a stable vocabulary

**Acceptance Criteria**:
- [ ] Catalog covers combat, survival, item, and relationship concepts
- [ ] Each concept has a documented firing condition
- [ ] Catalog is versioned
- [ ] Catalog is reviewable without rebuilding
- [ ] Changes are logged

**Layer**: Content
**Estimate**: M
**Priority**: P1

#### Story 11.1.2: Gameplay Publishers for Core Concepts
**As a** Campaign Designer
**I want** gameplay systems to publish concepts at correct moments
**So that** banter reacts to real events

**Acceptance Criteria**:
- [ ] Damage, special sightings, heals, and rescues publish concepts
- [ ] Publishers carry speaker, target, and severity
- [ ] Publishers do not spam under rapid events
- [ ] Publishers are covered by tests
- [ ] Failures log and recover

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 11.1.3: Concept Throttling
**As a** Narrative Designer
**I want** concepts to throttle to avoid spam
**So that** banter is not wall-to-wall noise

**Acceptance Criteria**:
- [ ] Throttling caps concept publishing per time window
- [ ] Priority concepts bypass throttling
- [ ] Throttle state is tunable
- [ ] Debug overlay shows throttle state
- [ ] Throttling honors dialogue priority

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

## Feature 11.2: Contextual Line Selection Engine
**Description**: Response Rules-style engine turning concepts into lines.
**Done when**: Picks based on concept/speaker/state/relationships; recency weighted; priorities prevent overlap; character locks; debug shows chosen rule.
**Priority**: P1
**Layer**: Gameplay

#### Story 11.2.1: Rule-Matching Engine
**As a** Narrative Designer
**I want** a rule-matching engine for concept-to-line selection
**So that** dialogue selection is explicit, not random

**Acceptance Criteria**:
- [ ] Rules match concept and context
- [ ] Multiple matches are resolved by priority and recency
- [ ] Engine runs in frame budget
- [ ] Engine state is inspectable in debug
- [ ] Engine covers single-speaker and multi-speaker rules

**Layer**: Gameplay
**Estimate**: L
**Priority**: P1

#### Story 11.2.2: Recency Weighting
**As a** Narrative Designer
**I want** recently used lines to be weighted down
**So that** repetition does not kill immersion

**Acceptance Criteria**:
- [ ] Recency weight reduces recently chosen lines
- [ ] Weighting is tunable per line
- [ ] Weight decays over time
- [ ] Debug shows per-line recency
- [ ] Engine can still pick recent lines if no alternatives exist

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

#### Story 11.2.3: Character-Locked Signature Lines
**As a** Narrative Designer
**I want** specific lines locked to specific characters
**So that** signature moments read as authored

**Acceptance Criteria**:
- [ ] Rules can require a specific speaker
- [ ] Lockout is validated in content tooling
- [ ] Failed lock raises a clear warning
- [ ] Locks honor priority
- [ ] Docs describe the authoring pattern

**Layer**: Gameplay
**Estimate**: S
**Priority**: P1

## Feature 11.3: Survivor Voice Line Authoring & Delivery
**Description**: Per-character recorded voice line content with delivery and lipsync.
**Done when**: Each survivor covers core concepts; brand-voice faithful; playback respects proximity/priority/identity; lipsync stub; iteration pipeline.
**Priority**: P1
**Layer**: Content

#### Story 11.3.1: Concept Coverage Per Character
**As a** Narrative Designer
**I want** each survivor to cover the core concept list
**So that** banter is balanced across the team

**Acceptance Criteria**:
- [ ] Every character has lines for every core concept
- [ ] Lines respect character voice per brand
- [ ] Coverage is tracked in a content sheet
- [ ] Missing lines produce a warning in content validation
- [ ] Additions are documented

**Layer**: Content
**Estimate**: L
**Priority**: P1

#### Story 11.3.2: Proximity and Priority Playback
**As a** Audio Designer
**I want** playback to respect proximity and priority
**So that** the right line plays at the right time

**Acceptance Criteria**:
- [ ] Proximity is factored into playback volume
- [ ] Priority prevents overlapping lines
- [ ] Priority is tunable per concept
- [ ] Interruption mid-line is supported for high-priority events
- [ ] Playback fires events for subtitle rendering

**Layer**: Audio
**Estimate**: M
**Priority**: P1

#### Story 11.3.3: Lipsync Stub and Facial Hook
**As a** Audio Designer
**I want** a lipsync stub that plays during delivery
**So that** characters do not look silent on screen

**Acceptance Criteria**:
- [ ] Basic mouth animation plays during line delivery
- [ ] Hook exists for later facial animation
- [ ] Hook is cheap enough for 4 simultaneous speakers
- [ ] Stub is documented as placeholder
- [ ] Stub honors split-screen viewports

**Layer**: Content
**Estimate**: S
**Priority**: P1

#### Story 11.3.4: Line Iteration Pipeline
**As a** Narrative Designer
**I want** a content pipeline for iterating voice lines without rebuilding code
**So that** writers can change lines fast

**Acceptance Criteria**:
- [ ] Content format supports adding and editing lines
- [ ] Reload happens without restarting the game
- [ ] Content errors produce clear diagnostics
- [ ] Pipeline is documented
- [ ] Pipeline integrates with source control

**Layer**: Infra
**Estimate**: M
**Priority**: P1

## Feature 11.4: Subtitle & Caption Rendering
**Description**: Speaker-tagged subtitles and sound-effect captions per brand guidelines.
**Done when**: Every line shows a subtitle with speaker prefix; caption for horde/special/crescendo; brand typography; queueing; default-on.
**Priority**: P1
**Layer**: UI

#### Story 11.4.1: Speaker-Tagged Subtitles
**As a** Player
**I want** subtitles with speaker prefix for every voice line
**So that** I know who is talking

**Acceptance Criteria**:
- [ ] Every delivered line produces a subtitle
- [ ] Speaker prefix is present and follows brand rules
- [ ] Typography uses Barlow Medium per brand
- [ ] Ink on 60% Soot backplate matches brand
- [ ] Subtitle dismisses on line end or interruption

**Layer**: UI
**Estimate**: M
**Priority**: P1

#### Story 11.4.2: Sound-Effect Captions
**As a** Player
**I want** captions for horde, special, and crescendo audio
**So that** I can read environmental danger

**Acceptance Criteria**:
- [ ] Captions fire on horde, special, and crescendo events
- [ ] Captions use distinct styling from dialogue subtitles
- [ ] Captions respect direction hints when possible
- [ ] Captions are default-on
- [ ] Captions match brand caption rules

**Layer**: UI
**Estimate**: S
**Priority**: P1

#### Story 11.4.3: Subtitle Queueing Under Overlap
**As a** Player
**I want** subtitles to queue under overlapping dialogue
**So that** multiple speakers do not turn into a wall of text

**Acceptance Criteria**:
- [ ] Max visible subtitles at once is capped
- [ ] Oldest subtitles fade when queue exceeds cap
- [ ] Highest priority line is preserved under overflow
- [ ] Queueing is testable in playtest
- [ ] Queue state is inspectable in debug

**Layer**: UI
**Estimate**: S
**Priority**: P1

## Feature 11.5: Character Relationship & State Memory
**Description**: Lightweight memory for relationships within a run.
**Done when**: Counters track rescues/revives/FF; banter references recent events; resets per run; lightweight; debug view.
**Priority**: P1
**Layer**: Gameplay

#### Story 11.5.1: Per-Pair Relationship Counters
**As a** Narrative Designer
**I want** relationship counters between every survivor pair
**So that** banter can evolve mid-run

**Acceptance Criteria**:
- [ ] Counters exist for rescues, revives, and friendly-fire incidents
- [ ] Counters update on the correct events
- [ ] Counters are queryable by the line selector
- [ ] Counters reset on safe room entry or run restart (per design)
- [ ] Debug view shows counters

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 11.5.2: Contextual References in Banter
**As a** Co-op Team Member
**I want** banter to reference recent events ("thanks for the save")
**So that** dialogue feels situationally aware

**Acceptance Criteria**:
- [ ] Rules can condition on relationship counters
- [ ] Lines reference specific events without sounding templated
- [ ] Debug view shows which rule fired
- [ ] References respect character voice
- [ ] Feature is tested in the vertical slice

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 11.5.3: Per-Run Reset and No-Carryover
**As a** Campaign Designer
**I want** relationship state to reset per run
**So that** no carryover progression exists

**Acceptance Criteria**:
- [ ] State resets at run start
- [ ] State is never persisted across sessions
- [ ] Tests assert no carryover
- [ ] Docs call out the rule
- [ ] Any new counter must declare scope

**Layer**: Infra
**Estimate**: S
**Priority**: P1

---

# Epic 12 — Co-Op Campaign — First Full Campaign

**Goal**: One complete multi-chapter campaign is shippable with crescendos, finale, chapter transitions, and a full audio pass.
**Done when**: Four-player team plays a full campaign from chapter 1 to finale on networked PCs.
**Dependencies**: Epic 10, Epic 11
**Priority**: P1

## Feature 12.1: Multi-Chapter Campaign Structure
**Description**: Full campaign shape — sequence of chapters with narrative progression.
**Done when**: 4–5 chapters; environment/mood shifts; order documented; reads as journey; pacing review passes.
**Priority**: P1
**Layer**: Content

#### Story 12.1.1: Chapter Sequence and Narrative Arc
**As a** Campaign Designer
**I want** a sequence of 4–5 chapters with a narrative arc
**So that** the campaign reads as a journey

**Acceptance Criteria**:
- [ ] Chapter sequence is authored and documented
- [ ] Each chapter advances the arc
- [ ] Sequence supports a finale payoff
- [ ] Review confirms arc coherence
- [ ] Sequence can be reordered in tooling

**Layer**: Content
**Estimate**: M
**Priority**: P1

#### Story 12.1.2: Environment and Mood Progression
**As a** Level Designer
**I want** environment and mood to shift across chapters
**So that** the campaign does not feel like a map rotation

**Acceptance Criteria**:
- [ ] Each chapter has a distinct environmental palette
- [ ] Mood shifts align with the arc
- [ ] Art review confirms brand alignment
- [ ] Lighting and audio match mood per chapter
- [ ] Documentation captures the shift plan

**Layer**: Content
**Estimate**: L
**Priority**: P1

#### Story 12.1.3: Pacing Review Across Chapters
**As a** Campaign Designer
**I want** a pacing review across all chapters
**So that** no two chapters feel the same

**Acceptance Criteria**:
- [ ] Pacing chart exists per chapter
- [ ] Review flags repetition
- [ ] Fixes are tracked
- [ ] Review is repeatable after changes
- [ ] Review outcome is logged with release notes

**Layer**: Content
**Estimate**: S
**Priority**: P1

## Feature 12.2: Chapter Content Authoring
**Description**: Individual chapter levels authored and polished.
**Done when**: Every chapter plays at slice quality; each has a hook; length varies; playtest passes; shippable art and audio.
**Priority**: P1
**Layer**: Content

#### Story 12.2.1: Per-Chapter Blockout and Playtest
**As a** Level Designer
**I want** each chapter blocked out and playtested
**So that** we catch pacing issues early

**Acceptance Criteria**:
- [ ] Each chapter has a blockout that plays end-to-end
- [ ] Blockout uses Epic 10 flow primitives
- [ ] Playtest feedback is collected per chapter
- [ ] Blockout is locked before art pass
- [ ] Blockouts are documented

**Layer**: Content
**Estimate**: L
**Priority**: P1

#### Story 12.2.2: Signature Hook Per Chapter
**As a** Campaign Designer
**I want** each chapter to have a signature hook
**So that** players remember it

**Acceptance Criteria**:
- [ ] Each chapter has a named hook or landmark beat
- [ ] Hooks are distinct from each other
- [ ] Hooks are reviewable in marketing
- [ ] Hooks align with brand voice
- [ ] Hooks are revisited in finale references

**Layer**: Content
**Estimate**: M
**Priority**: P1

#### Story 12.2.3: Shippable Art and Audio Pass
**As a** Level Designer
**I want** each chapter to reach shippable art and audio quality
**So that** the campaign can go to branch

**Acceptance Criteria**:
- [ ] Art pass meets brand guidelines
- [ ] Audio pass covers ambient and combat layers
- [ ] Performance stays in budget
- [ ] Placeholder assets are removed
- [ ] Sign-off is recorded per chapter

**Layer**: Content
**Estimate**: L
**Priority**: P1

## Feature 12.3: Finale Encounter Design
**Description**: Climactic finale (hold-out/gauntlet/hybrid) with Tank and rescue payoff.
**Done when**: Defined pattern; Tank appears; rescue vehicle pays off; pacing right; campaign-complete hooks fire.
**Priority**: P1
**Layer**: Content

#### Story 12.3.1: Finale Pattern Selection and Layout
**As a** Campaign Designer
**I want** a defined finale pattern and layout
**So that** the climax is deliberate, not emergent

**Acceptance Criteria**:
- [ ] Pattern is documented (hold-out, gauntlet, or hybrid)
- [ ] Layout supports the pattern
- [ ] Layout is playable with 4 humans
- [ ] Layout is playable with bot fill
- [ ] Layout is documented

**Layer**: Content
**Estimate**: L
**Priority**: P1

#### Story 12.3.2: Tank in Finale
**As a** Player
**I want** the Tank to appear at least once in the finale
**So that** the finale has a boss read

**Acceptance Criteria**:
- [ ] Tank spawns during the finale
- [ ] Tank fight is survivable on Normal
- [ ] Tank fits the layout's pressure curve
- [ ] Tank death fires stingers
- [ ] Tank does not softlock the finale

**Layer**: Content
**Estimate**: M
**Priority**: P1

#### Story 12.3.3: Rescue Vehicle Payoff
**As a** Co-op Team Member
**I want** a rescue vehicle or escape point to cap the finale
**So that** I get the climactic payoff

**Acceptance Criteria**:
- [ ] Payoff vehicle or point spawns at the correct moment
- [ ] Payoff triggers campaign-complete hooks
- [ ] Payoff cutscene or animation reads as earned
- [ ] Payoff respects brand voice
- [ ] Payoff is testable from a debug trigger

**Layer**: Content
**Estimate**: M
**Priority**: P1

## Feature 12.4: Director Tuning Across Chapters
**Description**: Per-chapter director tuning.
**Done when**: Parameters tuned per chapter; lockouts used intentionally; intensity varies; no two chapters feel same; anti-pattern guard holds.
**Priority**: P1
**Layer**: AI

#### Story 12.4.1: Per-Chapter Director Parameter Tuning
**As a** Campaign Designer
**I want** director parameters tuned per chapter
**So that** pacing is authored, not default

**Acceptance Criteria**:
- [ ] Each chapter has reviewed director parameters
- [ ] Tuning is stored with content, not code
- [ ] Tuning changes are hot-reloadable
- [ ] Documentation describes intent per chapter
- [ ] Review signs off

**Layer**: AI
**Estimate**: M
**Priority**: P1

#### Story 12.4.2: Intentional Special Lockouts
**As a** Campaign Designer
**I want** lockouts used intentionally for story beats
**So that** certain specials are reserved for their moment

**Acceptance Criteria**:
- [ ] Lockout uses the Feature 5.3 mechanism
- [ ] Lockouts align with narrative beats
- [ ] Lockouts are documented
- [ ] Lockouts are validated against the anti-pattern guard
- [ ] Lockouts are reviewable in playtest

**Layer**: AI
**Estimate**: S
**Priority**: P1

#### Story 12.4.3: Anti-Pattern Guard Holds Campaign-Wide
**As a** QA / Playtester
**I want** the anti-pattern guard to hold across the full campaign
**So that** no chapter sneaks in bad behavior

**Acceptance Criteria**:
- [ ] Guard tests run across every chapter
- [ ] Results are logged
- [ ] Violations block ship
- [ ] Crescendo exceptions are validated
- [ ] Test suite is reusable

**Layer**: Infra
**Estimate**: S
**Priority**: P1

## Feature 12.5: Chapter-to-Chapter Transition & Safe Room Flow
**Description**: Loading, gear persistence, emotional transition between chapters.
**Done when**: Weapons persist per L4D2; temp health behavior matches; loads acceptable; safe room frames transition; hooks fire.
**Priority**: P1
**Layer**: Gameplay

#### Story 12.5.1: Weapon and Item Persistence Across Chapters
**As a** Co-op Team Member
**I want** my weapons to carry over between chapters
**So that** I keep what I earned

**Acceptance Criteria**:
- [ ] Weapons carry over per L4D2 rules
- [ ] Throwables and heals carry over
- [ ] Heal slot state persists correctly
- [ ] Permanent health persists per L4D2 rules
- [ ] Temp health behaves per L4D2 rules

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 12.5.2: Chapter Load Times in Budget
**As a** Release Engineer
**I want** chapter load times to fit the demo budget
**So that** transitions do not kill momentum

**Acceptance Criteria**:
- [ ] Load times on reference hardware meet the target
- [ ] Loading screen matches brand style
- [ ] Loading handles errors gracefully
- [ ] Background streaming reduces stalls where feasible
- [ ] Load times are logged for regression

**Layer**: Infra
**Estimate**: M
**Priority**: P1

#### Story 12.5.3: Transition Art and Audio Frames the Moment
**As a** Audio Designer
**I want** transitions to read as a breath between acts
**So that** the campaign feels paced

**Acceptance Criteria**:
- [ ] Safe room audio sets the mood
- [ ] Transition visuals align with brand
- [ ] Dialogue fires transitional barks
- [ ] Transition is fun to replay
- [ ] Review sign-off recorded

**Layer**: Content
**Estimate**: S
**Priority**: P1

## Feature 12.6: Campaign Completion & Credits Flow
**Description**: Finale pays off with rescue, summary, and return to menu.
**Done when**: Finale transitions to payoff; summary shows stats; hooks fire; return flow smooth; credits stinger reads earned.
**Priority**: P1
**Layer**: Content

#### Story 12.6.1: Finale-to-Payoff Transition
**As a** Co-op Team Member
**I want** the finale to transition to a payoff sequence
**So that** I feel the campaign end

**Acceptance Criteria**:
- [ ] Transition fires on finale completion
- [ ] Payoff animation plays uninterrupted by spawns
- [ ] Payoff is skippable for replays
- [ ] Transition respects split-screen
- [ ] Transition is networked

**Layer**: Gameplay
**Estimate**: M
**Priority**: P1

#### Story 12.6.2: Campaign Summary Screen
**As a** Co-op Team Member
**I want** a campaign summary screen
**So that** I see my run totals

**Acceptance Criteria**:
- [ ] Summary shows per-player totals
- [ ] Summary matches brand typography
- [ ] Summary can be dismissed
- [ ] Summary fires persistence hooks
- [ ] Summary works with bot fill

**Layer**: UI
**Estimate**: M
**Priority**: P1

#### Story 12.6.3: Credits Stinger and Return to Menu
**As a** Co-op Team Member
**I want** a credits stinger and smooth return to menu
**So that** the campaign end is not abrupt

**Acceptance Criteria**:
- [ ] Stinger reads as earned with brand audio
- [ ] Return to menu is smooth
- [ ] Stinger is skippable
- [ ] Stinger fires persistence hooks
- [ ] Stinger is network-safe

**Layer**: Content
**Estimate**: S
**Priority**: P1

---

# Epic 13 — Audio & Music System

**Goal**: Director-driven music, 3D combat audio, horde cues wired in.
**Done when**: The Epic 12 campaign plays with a full dynamic music score and correct positional audio on every special and horde event.
**Dependencies**: Epic 5, Epic 12
**Priority**: P1

## Feature 13.1: Director-Driven Music System
**Description**: Dynamic music system the director drives.
**Done when**: Music changes per phase; stingers on specials/crescendo/finale; rest allows breathing; no overlap issues; iteration pipeline.
**Priority**: P1
**Layer**: Audio

#### Story 13.1.1: Phase-Driven Music Beds
**As a** Audio Designer
**I want** music beds to change with director phase
**So that** music tracks the tension curve

**Acceptance Criteria**:
- [ ] Beds exist for build, peak, relax, and rest phases
- [ ] Transitions cross-fade cleanly
- [ ] Transitions do not clip or double-trigger
- [ ] Beds honor brand tone
- [ ] Debug log shows current bed

**Layer**: Audio
**Estimate**: M
**Priority**: P1

#### Story 13.1.2: Event Stingers (Specials, Crescendos, Finale)
**As a** Audio Designer
**I want** stingers to fire on specific events
**So that** the player feels pressure peaks

**Acceptance Criteria**:
- [ ] Stingers exist for each special infected spawn
- [ ] Stingers exist for crescendo start and end
- [ ] Stingers exist for finale beats
- [ ] Stingers do not stack unpleasantly
- [ ] Stingers respect brand audio tone

**Layer**: Audio
**Estimate**: M
**Priority**: P1

#### Story 13.1.3: Music Iteration Pipeline
**As a** Audio Designer
**I want** a pipeline for iterating music without code changes
**So that** composers can iterate fast

**Acceptance Criteria**:
- [ ] Content format supports adding and editing beds
- [ ] Hot reload works in-engine
- [ ] Errors produce clear diagnostics
- [ ] Pipeline is documented
- [ ] Pipeline integrates with source control

**Layer**: Infra
**Estimate**: M
**Priority**: P1

## Feature 13.2: 3D Positional Combat Audio
**Description**: Positional audio for weapons, impacts, approach, special calls.
**Done when**: Weapon audio positional; approach locatable; horde communicates density; supports headphones/speakers; no orphans.
**Priority**: P1
**Layer**: Audio

#### Story 13.2.1: Weapon and Impact Positional Audio
**As a** Player
**I want** weapon fire and impacts to be positional
**So that** I can locate combatants by ear

**Acceptance Criteria**:
- [ ] Weapon fire uses 3D positional audio
- [ ] Impacts use 3D positional audio
- [ ] Distance attenuation matches L4D2 feel
- [ ] Audio supports headphones and speakers
- [ ] Orphan-source leaks are prevented on despawn

**Layer**: Audio
**Estimate**: M
**Priority**: P1

#### Story 13.2.2: Special Approach Audio From Off-Screen
**As a** Player
**I want** to hear special approach audio from off-screen
**So that** I can react before seeing the threat

**Acceptance Criteria**:
- [ ] Approach audio fires per special class
- [ ] Audio is directional and distance-attenuated
- [ ] Audio respects occlusion
- [ ] Audio does not stack with another special of the same class
- [ ] Audio fades out cleanly on death

**Layer**: Audio
**Estimate**: M
**Priority**: P1

#### Story 13.2.3: Horde Density and Direction Cues
**As a** Player
**I want** horde audio to communicate density and direction
**So that** I can prepare before the wave hits

**Acceptance Criteria**:
- [ ] Horde audio scales with density
- [ ] Direction is legible
- [ ] Audio mixes with music without drowning dialogue
- [ ] Audio respects phase
- [ ] Audio is tested at horde max

**Layer**: Audio
**Estimate**: M
**Priority**: P1

## Feature 13.3: Special Infected Audio Signatures
**Description**: Unique audio identity per special.
**Done when**: Distinct signatures per class; name-from-sound passes; distance/occlusion scaling; brand tone; synced with ability events.
**Priority**: P1
**Layer**: Audio

#### Story 13.3.1: Signature Authoring Per Special
**As a** Audio Designer
**I want** unique approach, alert, and attack audio per special
**So that** each special is audibly recognizable

**Acceptance Criteria**:
- [ ] Each special has a distinct signature set
- [ ] Signatures pass a name-from-sound blind test
- [ ] Signatures match brand campy tone
- [ ] Signatures are synced with ability events
- [ ] Signatures are documented

**Layer**: Audio
**Estimate**: L
**Priority**: P1

#### Story 13.3.2: Distance and Occlusion Handling
**As a** Player
**I want** special audio to scale with distance and occlusion
**So that** I can judge distance by sound

**Acceptance Criteria**:
- [ ] Distance attenuation is tuned per class
- [ ] Occlusion dampens audio behind walls
- [ ] Scaling does not clip or pop
- [ ] Scaling is tested under stress
- [ ] Scaling is documented

**Layer**: Audio
**Estimate**: M
**Priority**: P1

## Feature 13.4: Horde & Environmental Ambience
**Description**: Background layer for ambience.
**Done when**: Ambient horde at varying intensity; matches chapter mood; scripted scares; respects pacing; does not drown dialogue.
**Priority**: P1
**Layer**: Audio

#### Story 13.4.1: Ambient Horde Layer
**As a** Player
**I want** ambient horde audio playing in the distance
**So that** the world feels dangerous between waves

**Acceptance Criteria**:
- [ ] Layer runs at varying intensity per phase
- [ ] Layer is distance-dependent
- [ ] Layer respects director rest phase
- [ ] Layer does not drown dialogue
- [ ] Layer is tunable per chapter

**Layer**: Audio
**Estimate**: M
**Priority**: P1

#### Story 13.4.2: Scripted Audio Scares
**As a** Level Designer
**I want** to place scripted audio scares
**So that** quiet moments still tension players

**Acceptance Criteria**:
- [ ] Content tools support placement
- [ ] Scares fire once per play unless looped
- [ ] Scares are tested in playtest
- [ ] Scares align with brand tone
- [ ] Scares are auditable

**Layer**: Content
**Estimate**: S
**Priority**: P1

#### Story 13.4.3: Chapter-Mood-Matched Environmental Audio
**As a** Audio Designer
**I want** environmental audio to match each chapter's visual mood
**So that** sound and art align

**Acceptance Criteria**:
- [ ] Each chapter has an ambient layer that matches its palette
- [ ] Transitions between chapters cross-fade
- [ ] Review confirms alignment
- [ ] Performance stays in budget
- [ ] Changes reload without restart

**Layer**: Audio
**Estimate**: M
**Priority**: P1

## Feature 13.5: Voice Chat Passthrough
**Description**: Steam voice chat through the game mix.
**Done when**: Audible at tuned level; volume adjustable; mute/per-player controls; latency acceptable; disconnect handling.
**Priority**: P1
**Layer**: Audio

#### Story 13.5.1: Steam Voice Integration
**As a** Co-op Team Member
**I want** Steam voice chat audible in-game at a tuned mix
**So that** I can talk with my team

**Acceptance Criteria**:
- [ ] Steam voice input plays through the game mix
- [ ] Volume is adjustable in settings
- [ ] Per-player mute works
- [ ] Disconnect handles gracefully
- [ ] Feature is documented

**Layer**: Audio
**Estimate**: M
**Priority**: P1

#### Story 13.5.2: Voice Mix Controls
**As a** Player
**I want** voice chat volume controls separate from other audio
**So that** I can balance teammates and game audio

**Acceptance Criteria**:
- [ ] Settings expose a voice volume slider
- [ ] Mute toggle works at session and per-player level
- [ ] Controls persist via Steam Cloud
- [ ] Controls are keyboard and controller accessible
- [ ] Controls honor brand UI

**Layer**: UI
**Estimate**: S
**Priority**: P1

#### Story 13.5.3: Voice Chat Latency Check
**As a** QA / Playtester
**I want** voice latency validated at 8-player sessions
**So that** we know Steam voice is sufficient

**Acceptance Criteria**:
- [ ] Latency is measured at 8-player load
- [ ] Results compared against target
- [ ] Failures trigger engineering review
- [ ] Measurements are logged
- [ ] Docs describe the test setup

**Layer**: Infra
**Estimate**: S
**Priority**: P1

---

# Epic 14 — Versus Mode — Core Loop

**Goal**: 4v4 Versus with alternating sides, scoring, tank handoff, and species restrictions playable on one map.
**Done when**: Two teams of four play a round, swap sides, and see a scored result screen.
**Dependencies**: Epics 4, 6, 9, 12
**Priority**: P2

## Feature 14.1: 4v4 Match Structure & Alternating Sides
**Description**: Versus round structure with side swap.
**Done when**: Match has both teams on both sides; side swap smooth; wins declared; chapter reset clean; runs over networking.
**Priority**: P2
**Layer**: Gameplay

#### Story 14.1.1: Two-Round Match Setup
**As a** Co-op Team Member
**I want** a two-round match where each team plays both sides
**So that** the match is symmetric

**Acceptance Criteria**:
- [ ] Match runs exactly two rounds on the same chapter
- [ ] Each team plays once as survivor and once as infected
- [ ] Round state is tracked per team
- [ ] Match winner is declared at the end
- [ ] Round data is network-synced

**Layer**: Gameplay
**Estimate**: M
**Priority**: P2

#### Story 14.1.2: Side-Swap Flow Between Rounds
**As a** Co-op Team Member
**I want** smooth side swap between rounds
**So that** the handoff feels fair

**Acceptance Criteria**:
- [ ] Side swap UI is clear
- [ ] Player roles swap cleanly
- [ ] Team scoring carries over
- [ ] Swap handles late joiners
- [ ] Swap is network-safe

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 14.1.3: Chapter State Reset Between Rounds
**As a** QA / Playtester
**I want** chapter state to reset cleanly between rounds
**So that** no leaked state affects scoring

**Acceptance Criteria**:
- [ ] Pickups respawn
- [ ] Doors reset
- [ ] Ragdolls clean up
- [ ] Director state resets
- [ ] Reset is network-synced

**Layer**: Gameplay
**Estimate**: M
**Priority**: P2

## Feature 14.2: Versus Scoring System
**Description**: Score from survivor distance and health lost.
**Done when**: Distance measured; health loss reduces score; team score aggregated; edge cases handled; formula tunable.
**Priority**: P2
**Layer**: Gameplay

#### Story 14.2.1: Survivor Distance Scoring
**As a** Co-op Team Member
**I want** my team to score based on survivor distance
**So that** progress has tangible value

**Acceptance Criteria**:
- [ ] Distance is measured along the chapter path
- [ ] Score updates in real time
- [ ] Distance respects shortcuts
- [ ] Score is visible on the scoreboard
- [ ] Formula is tunable without code changes

**Layer**: Gameplay
**Estimate**: M
**Priority**: P2

#### Story 14.2.2: Health-Loss Deduction
**As a** Co-op Team Member
**I want** health loss to reduce my team score
**So that** surviving cleanly is rewarded

**Acceptance Criteria**:
- [ ] Health loss deducts from score at L4D2-feel rate
- [ ] Deductions respect damage type
- [ ] Deductions stop at zero
- [ ] Deductions are network-synced
- [ ] Formula is tunable

**Layer**: Gameplay
**Estimate**: S
**Priority**: P2

#### Story 14.2.3: End-of-Round Score Display
**As a** Co-op Team Member
**I want** the end-of-round screen to show the score breakdown
**So that** I trust the outcome

**Acceptance Criteria**:
- [ ] Screen shows team totals and per-player contributions
- [ ] Screen matches brand typography
- [ ] Screen is dismissable
- [ ] Screen is network-synced
- [ ] Screen respects split-screen

**Layer**: UI
**Estimate**: M
**Priority**: P2

## Feature 14.3: Tank Handoff Rules
**Description**: Tank assigned to a human infected player with disconnect/idle/underperformance handoff rules.
**Done when**: Tank assigned on spawn; handoff rules for disconnect/idle/underperform; visible to infected; coordination-correct.
**Priority**: P2
**Layer**: Gameplay

#### Story 14.3.1: Initial Tank Assignment
**As a** Infected Player
**I want** Tank assignment to feel fair
**So that** not the same player always gets Tank

**Acceptance Criteria**:
- [ ] Assignment follows a fair rule (rotation or weighted)
- [ ] Assignment respects player willingness where possible
- [ ] Assignment is network-synced
- [ ] Assignment is visible on the infected HUD
- [ ] Assignment logs for review

**Layer**: Gameplay
**Estimate**: M
**Priority**: P2

#### Story 14.3.2: Handoff on Disconnect or Idle
**As a** Infected Player
**I want** Tank to hand off when the assigned player disconnects or idles
**So that** a lost Tank does not waste the round

**Acceptance Criteria**:
- [ ] Disconnect triggers immediate handoff
- [ ] Idle timer triggers handoff after a threshold
- [ ] Handoff chooses the next eligible player
- [ ] Handoff fires HUD and audio cues
- [ ] Handoff is tested in playtest

**Layer**: Gameplay
**Estimate**: M
**Priority**: P2

#### Story 14.3.3: Handoff Interaction with Coordination System
**As a** Infected Player
**I want** handoff to update the shared coordination model
**So that** teammates see the new Tank state

**Acceptance Criteria**:
- [ ] Handoff updates the Epic 6 model
- [ ] Update is network-synced
- [ ] Update does not leak to survivors
- [ ] Update is reflected in the infected HUD
- [ ] Update is logged for audit

**Layer**: Networking
**Estimate**: S
**Priority**: P2

## Feature 14.4: Species Selection & Restriction
**Description**: Respawn species selection with stacking restrictions.
**Done when**: Players select on respawn; restrictions prevent stacking; anti-pattern guard respected; UI clear; default fallback.
**Priority**: P2
**Layer**: Gameplay

#### Story 14.4.1: Species Selection UI on Respawn
**As a** Infected Player
**I want** to pick a species on respawn
**So that** I can match the team composition

**Acceptance Criteria**:
- [ ] UI lists available species
- [ ] Unavailable species are greyed out
- [ ] Selection applies on commit
- [ ] UI respects brand style
- [ ] UI works with KB/M and controller

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 14.4.2: Stacking Restriction Rules
**As a** Campaign Designer
**I want** species stacking restrictions
**So that** 4-Hunter teams are impossible

**Acceptance Criteria**:
- [ ] Max per class is enforced at the selection layer
- [ ] Rules respect the anti-pattern guard
- [ ] Rules are tunable
- [ ] Rules apply to AI fill as well
- [ ] Rules are documented

**Layer**: Gameplay
**Estimate**: M
**Priority**: P2

#### Story 14.4.3: Default Fallback Assignment
**As a** Infected Player
**I want** a default species if I do not pick in time
**So that** I cannot stall the respawn flow

**Acceptance Criteria**:
- [ ] Timeout triggers default assignment
- [ ] Default respects restrictions
- [ ] Assignment fires a dialogue cue
- [ ] Timeout is tunable
- [ ] Assignment is network-synced

**Layer**: Gameplay
**Estimate**: S
**Priority**: P2

## Feature 14.5: Networked Versus Bot Fill (L4D2 Parity)
**Description**: Empty slots fill with bots, no user toggle.
**Done when**: Empty survivor slots fill with Epic 7 bots; empty infected slots fill with Epic 4 specials under coordination; no toggle; L4D2 parity; consistent at start/mid-match.
**Priority**: P2
**Layer**: Gameplay

#### Story 14.5.1: Survivor Bot Fill on Networked Versus
**As a** Co-op Team Member
**I want** empty survivor slots filled with bots
**So that** partial teams still play

**Acceptance Criteria**:
- [ ] Empty slots auto-fill at match start
- [ ] Bots use Epic 7 behaviors
- [ ] No toggle UI exists
- [ ] Fill applies on mid-match drops
- [ ] Fill respects the 4-per-side cap

**Layer**: Gameplay
**Estimate**: M
**Priority**: P2

#### Story 14.5.2: Infected Bot Fill Under Coordination System
**As a** Infected Player
**I want** empty infected slots filled with AI specials sharing the coordination model
**So that** the AI is not a second-class teammate

**Acceptance Criteria**:
- [ ] AI specials use the Epic 6 shared model
- [ ] AI respects species restrictions
- [ ] AI fill responds to mid-match drops
- [ ] AI fill is logged
- [ ] AI fill is testable via debug

**Layer**: AI
**Estimate**: M
**Priority**: P2

#### Story 14.5.3: No-Toggle Invariant for Networked Versus
**As a** QA / Playtester
**I want** automated checks that networked Versus has no bot toggle
**So that** the rule cannot regress

**Acceptance Criteria**:
- [ ] Automated tests scan networked Versus UI for a toggle
- [ ] Tests fail on any violation
- [ ] Tests cover lobby and in-match UI
- [ ] Tests run in pipeline
- [ ] Rule is documented

**Layer**: Infra
**Estimate**: S
**Priority**: P2

## Feature 14.6: End-of-Round Summary & Side-Swap Flow
**Description**: Between-round screen with scores and side swap.
**Done when**: Score breakdown displayed; side-swap clear; ready-up works; disconnects handled; match end transitions.
**Priority**: P2
**Layer**: UI

#### Story 14.6.1: Round Summary Screen
**As a** Co-op Team Member
**I want** a between-round summary with score breakdown
**So that** I see how I performed

**Acceptance Criteria**:
- [ ] Screen shows per-team and per-player scores
- [ ] Screen matches brand typography
- [ ] Screen runs network-synced
- [ ] Screen respects split-screen
- [ ] Screen is dismissable

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 14.6.2: Ready-Up Flow for Next Round
**As a** Co-op Team Member
**I want** a ready-up flow for the next round
**So that** players control pacing

**Acceptance Criteria**:
- [ ] Players ready with input
- [ ] Ready count is visible
- [ ] Timeout force-starts next round
- [ ] Flow handles disconnects
- [ ] Flow is network-synced

**Layer**: UI
**Estimate**: S
**Priority**: P2

#### Story 14.6.3: Match Results Transition
**As a** Co-op Team Member
**I want** match end to transition to a results screen
**So that** the match wraps cleanly

**Acceptance Criteria**:
- [ ] Results screen shows the match winner
- [ ] Return to lobby flow is smooth
- [ ] Results persist to stats hooks for Epic 17
- [ ] Results screen matches brand
- [ ] Results handle disconnects

**Layer**: UI
**Estimate**: M
**Priority**: P2

---

# Epic 15 — Versus Mode — Competitive Polish

**Goal**: Ghost mode, 30s respawn window, spawn-ready indicators, cooldown visibility, and infected-team HUD tuned for competitive play.
**Done when**: Internal Versus tournament plays cleanly and the infected team reports that coordination cues are legible.
**Dependencies**: Epic 14
**Priority**: P2

## Feature 15.1: Ghost Mode UX
**Description**: Player-facing side of ghost respawn with scouting and commit flow.
**Done when**: Visually distinct; scouting without breaking LOS; 30s window visualized; commit readable; force-spawn fair.
**Priority**: P2
**Layer**: UI

#### Story 15.1.1: Ghost Visual State
**As a** Infected Player
**I want** ghost state to be visually distinct from live infected
**So that** I know where I am in the respawn flow

**Acceptance Criteria**:
- [ ] Ghost camera has a distinct visual treatment
- [ ] Live infected visuals differ from ghost
- [ ] Transition between states is smooth
- [ ] Visual respects brand palette
- [ ] Visual respects split-screen

**Layer**: UI
**Estimate**: S
**Priority**: P2

#### Story 15.1.2: Respawn Window Timer Visualization
**As a** Infected Player
**I want** to see the 30-second window clearly
**So that** I pace my scouting

**Acceptance Criteria**:
- [ ] Timer is visible throughout ghost state
- [ ] Timer uses brand Warning Amber at low values
- [ ] Timer is glanceable
- [ ] Timer updates network-synced
- [ ] Timer is legible in split-screen

**Layer**: UI
**Estimate**: S
**Priority**: P2

#### Story 15.1.3: Commit Flow Feedback
**As a** Infected Player
**I want** commit feedback when I pick a body
**So that** I know my spawn is valid

**Acceptance Criteria**:
- [ ] Valid spawn highlights
- [ ] Invalid spawn shows a rejection reason
- [ ] Commit input is responsive
- [ ] Feedback respects brand style
- [ ] Feedback is testable in playtest

**Layer**: UI
**Estimate**: M
**Priority**: P2

## Feature 15.2: Spawn-Ready Indicators & Cooldown Visibility
**Description**: HUD for teammate readiness and cooldowns.
**Done when**: Cooldowns visible; ready indicators surface; glanceable; brand-honored; hidden from survivors.
**Priority**: P2
**Layer**: UI

#### Story 15.2.1: Teammate Cooldown Timers
**As a** Infected Player
**I want** teammate cooldown timers on my HUD
**So that** I can time team plays

**Acceptance Criteria**:
- [ ] Cooldown timers render per teammate
- [ ] Timers are glanceable
- [ ] Timers respect brand palette
- [ ] Timers are network-synced
- [ ] Timers are hidden from survivors

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 15.2.2: Spawn-Ready Indicator Layer
**As a** Infected Player
**I want** spawn-ready indicators for teammates
**So that** I can see who can attack right now

**Acceptance Criteria**:
- [ ] Indicator fires when teammate is ready and in valid zone
- [ ] Indicator clears on commit or invalidation
- [ ] Indicator is distinct from cooldown timer
- [ ] Indicator respects brand style
- [ ] Indicator is network-synced

**Layer**: UI
**Estimate**: S
**Priority**: P2

#### Story 15.2.3: Pressure Under Combat Legibility Test
**As a** QA / Playtester
**I want** indicators tested under 4v4 density
**So that** legibility holds under stress

**Acceptance Criteria**:
- [ ] Playtest under 4v4 combat is recorded
- [ ] Legibility feedback is collected
- [ ] Fixes are tracked
- [ ] Tests are repeatable
- [ ] Results are documented

**Layer**: Infra
**Estimate**: S
**Priority**: P2

## Feature 15.3: Competitive Tuning Pass
**Description**: Balance sweep for tournament readiness.
**Done when**: All 8 specials reviewed; scoring adjusted; spawn rules hardened; changes documented; internal tournament plays cleanly.
**Priority**: P2
**Layer**: Gameplay

#### Story 15.3.1: Per-Special Damage and Cooldown Review
**As a** Campaign Designer
**I want** each special reviewed for competitive damage and cooldown
**So that** Versus balance is deliberate

**Acceptance Criteria**:
- [ ] Each special has reviewed values
- [ ] Review includes playtest data
- [ ] Changes are logged
- [ ] Changes are reversible
- [ ] Changes are documented for patch notes

**Layer**: Gameplay
**Estimate**: M
**Priority**: P2

#### Story 15.3.2: Scoring Formula Outlier Adjustment
**As a** Campaign Designer
**I want** scoring outliers addressed
**So that** outcomes are fair

**Acceptance Criteria**:
- [ ] Outliers are identified from playtest data
- [ ] Formula is adjusted with documentation
- [ ] Changes are playtest-verified
- [ ] Changes are reversible
- [ ] Changes are logged

**Layer**: Gameplay
**Estimate**: S
**Priority**: P2

#### Story 15.3.3: Spawn Rule Hardening
**As a** QA / Playtester
**I want** spawn rules hardened against exploits
**So that** cheese tactics are closed

**Acceptance Criteria**:
- [ ] Known exploits are cataloged
- [ ] Fixes are tested
- [ ] Regressions are guarded
- [ ] Rule changes are documented
- [ ] Tests run in the pipeline

**Layer**: AI
**Estimate**: M
**Priority**: P2

#### Story 15.3.4: Internal Tournament Dry Run
**As a** Release Engineer
**I want** an internal tournament dry run
**So that** we validate the tuning holds

**Acceptance Criteria**:
- [ ] Tournament runs with tuned values
- [ ] Feedback is collected
- [ ] Blockers are tracked
- [ ] Results are documented
- [ ] Sign-off is recorded

**Layer**: Infra
**Estimate**: M
**Priority**: P2

## Feature 15.4: Spectator / Dead-State View
**Description**: Spectator view for dead players.
**Done when**: Spectate teammates cleanly; HUD respects coordination rules; no info leak; smooth camera; rejoin immediate.
**Priority**: P2
**Layer**: UI

#### Story 15.4.1: Teammate Spectator Camera
**As a** Infected Player
**I want** to spectate teammates between respawns
**So that** downtime stays engaging

**Acceptance Criteria**:
- [ ] Camera follows teammates on demand
- [ ] Switch between teammates works
- [ ] Camera respects network bandwidth
- [ ] Camera matches brand style
- [ ] Camera rejoin is immediate

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 15.4.2: Team-Role Information Isolation
**As a** QA / Playtester
**I want** spectator view to never leak info to the other team
**So that** no metagame leaks occur

**Acceptance Criteria**:
- [ ] Tests assert isolation per team role
- [ ] Infected HUD is hidden from survivor spectator
- [ ] Survivor HUD is hidden from infected spectator
- [ ] Tests run in pipeline
- [ ] Violations block ship

**Layer**: Infra
**Estimate**: S
**Priority**: P2

#### Story 15.4.3: Rejoin Flow from Spectator
**As a** Infected Player
**I want** rejoin from spectator to be immediate
**So that** I do not lose respawn time

**Acceptance Criteria**:
- [ ] Rejoin triggers when a respawn slot opens
- [ ] Rejoin does not linger on spectator
- [ ] Rejoin is network-safe
- [ ] Rejoin respects ghost mode rules
- [ ] Rejoin is documented

**Layer**: Gameplay
**Estimate**: S
**Priority**: P2

## Feature 15.5: Versus HUD Legibility Pass
**Description**: Full HUD polish pass for Versus.
**Done when**: Reviewed against brand; playtesters report legibility; no overlaps under density; palette consistent; renders 16:9 and 21:9.
**Priority**: P2
**Layer**: UI

#### Story 15.5.1: Full HUD Brand Review
**As a** Level Designer
**I want** a full HUD review against brand guidelines
**So that** nothing drifts from the style

**Acceptance Criteria**:
- [ ] Every HUD element is reviewed
- [ ] Palette and typography compliance is documented
- [ ] Non-compliant elements are fixed
- [ ] Review is repeatable
- [ ] Review outcome is logged

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 15.5.2: Overlap and Density Stress Test
**As a** QA / Playtester
**I want** HUD tested under 4v4 density
**So that** elements do not stack into a mess

**Acceptance Criteria**:
- [ ] Density tests produce captures
- [ ] Overlap defects are logged and fixed
- [ ] Tests are repeatable
- [ ] Brand conformance is preserved
- [ ] Results are documented

**Layer**: Infra
**Estimate**: S
**Priority**: P2

#### Story 15.5.3: Aspect Ratio Support (16:9 and 21:9)
**As a** Player
**I want** the HUD to render correctly on 16:9 and 21:9
**So that** ultrawide players are not punished

**Acceptance Criteria**:
- [ ] HUD renders correctly on 16:9
- [ ] HUD renders correctly on 21:9
- [ ] Critical elements stay on-screen
- [ ] Review confirms brand alignment
- [ ] Issues are tracked to fix

**Layer**: UI
**Estimate**: M
**Priority**: P2

---

# Epic 16 — Hostile Human Factions (Campaign)

**Goal**: Scripted human encounters woven into campaign beats, with firefight-to-horde escalation.
**Done when**: A playtest team hits an authored human-raider beat and the gunfire visibly triggers a horde wave.
**Dependencies**: Epic 12
**Priority**: P2
**Notes**: NEW pillar. Not in Versus.

## Feature 16.1: Human Faction AI Base Behavior
**Description**: Cover, flanking, suppressing, wounded retreat.
**Done when**: Uses cover; flanks/suppresses distinct from commons; wounded retreat; squad coordination; within budget alongside infected.
**Priority**: P2
**Layer**: AI

#### Story 16.1.1: Cover Usage and Rotation
**As a** Player
**I want** human AI to use cover intelligently
**So that** they read as tactical, not desperate

**Acceptance Criteria**:
- [ ] Cover points are identified on content maps
- [ ] AI selects cover based on threat direction
- [ ] AI rotates between cover points
- [ ] Cover use is testable in sandbox
- [ ] Cover system is documented

**Layer**: AI
**Estimate**: L
**Priority**: P2

#### Story 16.1.2: Flanking and Suppressing Fire
**As a** Player
**I want** human AI to flank and suppress
**So that** encounters require tactical response

**Acceptance Criteria**:
- [ ] AI flanking paths are authored per encounter
- [ ] Suppressing fire keeps survivors pinned
- [ ] Behaviors are distinct from common rushes
- [ ] Behaviors respect squad coordination
- [ ] Behaviors are tunable

**Layer**: AI
**Estimate**: L
**Priority**: P2

#### Story 16.1.3: Wounded Retreat
**As a** Player
**I want** wounded humans to retreat to cover
**So that** they feel human, not zombie-like

**Acceptance Criteria**:
- [ ] Wounded state triggers retreat behavior
- [ ] Retreat uses cover path
- [ ] Retreat can become surrender or flee
- [ ] Retreat fires dialogue
- [ ] Retreat is tunable

**Layer**: AI
**Estimate**: M
**Priority**: P2

#### Story 16.1.4: Performance Under Mixed Encounters
**As a** QA / Playtester
**I want** human AI to perform alongside infected AI
**So that** encounters stay in frame budget

**Acceptance Criteria**:
- [ ] Performance tested under mixed encounters
- [ ] Budget documented
- [ ] Optimization passes tracked
- [ ] Degradation path defined
- [ ] Results logged

**Layer**: Infra
**Estimate**: M
**Priority**: P2

## Feature 16.2: Scripted Human Encounter Beats
**Description**: Authored, not procedural.
**Done when**: At least 2 scripted encounters; defined staging/trigger/outcome; narrative-fit; authorable; NO procedural spawns.
**Priority**: P2
**Layer**: Content

#### Story 16.2.1: Encounter Authoring Tooling
**As a** Campaign Designer
**I want** tooling to author human encounter beats
**So that** scripting is fast and clear

**Acceptance Criteria**:
- [ ] Tooling defines staging, trigger, and outcome
- [ ] Tooling lives in content, not code
- [ ] Tooling is documented
- [ ] Encounters reviewable without rebuilding
- [ ] Tooling prevents procedural spawns by construction

**Layer**: Content
**Estimate**: M
**Priority**: P2

#### Story 16.2.2: At Least Two Authored Encounters in Campaign
**As a** Campaign Designer
**I want** at least two authored encounters in the first campaign
**So that** the pillar ships

**Acceptance Criteria**:
- [ ] Two encounters exist in distinct chapters
- [ ] Each has a clear narrative hook
- [ ] Each is tested in playtest
- [ ] Each fires the escalation rule
- [ ] Each is documented

**Layer**: Content
**Estimate**: L
**Priority**: P2

#### Story 16.2.3: No Procedural Human Spawns Audit
**As a** QA / Playtester
**I want** automated audit blocking procedural human spawns
**So that** the rule cannot regress

**Acceptance Criteria**:
- [ ] Audit runs in the build pipeline
- [ ] Audit flags any director-spawn reference to humans
- [ ] Failure blocks merge
- [ ] Audit is documented
- [ ] Audit covers all chapters

**Layer**: Infra
**Estimate**: S
**Priority**: P2

## Feature 16.3: Firefight-to-Horde Escalation Rule
**Description**: Sustained gunfire attracts hordes.
**Done when**: Noise meter tracks fire; crossing threshold triggers horde; escalation is default; visible cues; director paces.
**Priority**: P2
**Layer**: Gameplay

#### Story 16.3.1: Noise Meter During Encounters
**As a** Campaign Designer
**I want** a noise meter that tracks sustained gunfire
**So that** escalation has a deterministic basis

**Acceptance Criteria**:
- [ ] Meter accumulates from gunfire and explosives
- [ ] Meter decays during silence
- [ ] Meter is tunable per encounter
- [ ] Debug overlay shows the meter
- [ ] Meter fires the horde threshold event

**Layer**: Gameplay
**Estimate**: M
**Priority**: P2

#### Story 16.3.2: Horde Escalation Trigger
**As a** Player
**I want** the horde to trigger when the noise threshold is crossed
**So that** fights have consequences

**Acceptance Criteria**:
- [ ] Threshold crossing fires a horde wave
- [ ] Wave is paced by the director
- [ ] Wave respects anti-pattern guard
- [ ] Wave is tested in playtest
- [ ] Wave fires dialogue

**Layer**: AI
**Estimate**: M
**Priority**: P2

#### Story 16.3.3: Visible and Audible Escalation Cues
**As a** Co-op Team Member
**I want** the escalation to be visible and audible
**So that** I can react in the moment

**Acceptance Criteria**:
- [ ] Audio escalation layer fires
- [ ] Environmental cues (distant groans, flocks) play
- [ ] Dialogue barks fire
- [ ] Cues honor brand tone
- [ ] Cues are tested for legibility

**Layer**: Audio
**Estimate**: S
**Priority**: P2

## Feature 16.4: Human vs Survivor Visual & Silhouette Differentiation
**Description**: Humans distinct from survivors at combat range.
**Done when**: Distinct silhouettes; brand color palette; staging as intrusion; playtesters do not confuse; legible through B&W filter.
**Priority**: P2
**Layer**: Content

#### Story 16.4.1: Silhouette Contrast Pass
**As a** Level Designer
**I want** humans to have contrasting silhouettes
**So that** friendly fire is not a design problem

**Acceptance Criteria**:
- [ ] Silhouettes differ at combat range
- [ ] Silhouettes pass a blind ID test
- [ ] Failures are tracked to fix
- [ ] Review outcome is logged
- [ ] Silhouettes honor brand direction

**Layer**: Content
**Estimate**: M
**Priority**: P2

#### Story 16.4.2: Brand Palette Application
**As a** Level Designer
**I want** humans to use Human Hostile Red and ash palette
**So that** they read as an intrusion

**Acceptance Criteria**:
- [ ] Clothing uses palette tokens
- [ ] Lighting treats humans as cold intrusion
- [ ] Review confirms alignment
- [ ] Palette survives in varied lighting
- [ ] Palette is documented

**Layer**: Content
**Estimate**: S
**Priority**: P2

#### Story 16.4.3: B&W Incap Filter Legibility
**As a** Co-op Team Member
**I want** humans to stay legible through the B&W filter
**So that** I can still tell them from teammates when downed

**Acceptance Criteria**:
- [ ] Human markers retain Human Hostile Red through the filter
- [ ] Survivor markers remain clearly distinct
- [ ] Test confirms no confusion
- [ ] Review outcome is logged
- [ ] Filter behavior matches brand rules

**Layer**: UI
**Estimate**: S
**Priority**: P2

## Feature 16.5: Human Faction Dialogue & Vocal Barks
**Description**: Tactical barks and ambient chatter for humans.
**Done when**: Publishes intent via barks; positional; brand tone; no spam; captions exist.
**Priority**: P2
**Layer**: Content

#### Story 16.5.1: Tactical Bark Set
**As a** Narrative Designer
**I want** a tactical bark set for human AI
**So that** players read intent through audio

**Acceptance Criteria**:
- [ ] Bark set covers flank, reload, retreat, and pin
- [ ] Barks are positional
- [ ] Barks match brand grounded tone
- [ ] Barks throttle to avoid spam
- [ ] Bark assets are documented

**Layer**: Content
**Estimate**: M
**Priority**: P2

#### Story 16.5.2: Bark Firing at Correct Moments
**As a** Player
**I want** barks to fire at the right moments
**So that** they match what I see

**Acceptance Criteria**:
- [ ] Barks fire on behavior transitions
- [ ] Barks fire on damage events
- [ ] Barks respect priority
- [ ] Barks do not stack unpleasantly
- [ ] Barks are playtest-verified

**Layer**: AI
**Estimate**: S
**Priority**: P2

#### Story 16.5.3: Captions for Barks
**As a** Player
**I want** captions for barks
**So that** I can read them

**Acceptance Criteria**:
- [ ] Every bark has a caption
- [ ] Captions follow brand caption rules
- [ ] Captions are default-on
- [ ] Captions queue under overlap
- [ ] Captions are tested in playtest

**Layer**: UI
**Estimate**: S
**Priority**: P2

## Feature 16.6: Versus Mode Exclusion Enforcement
**Description**: Humans never appear in Versus.
**Done when**: Versus reuses geometry without human triggers; spawn refuses Versus; content pipeline flags offenders; rule documented.
**Priority**: P2
**Layer**: Gameplay

#### Story 16.6.1: Session-Mode Spawn Gate
**As a** Campaign Designer
**I want** human spawn logic to refuse Versus sessions
**So that** accidental spawns cannot happen

**Acceptance Criteria**:
- [ ] Spawn gate checks session mode
- [ ] Gate refuses Versus mode
- [ ] Gate logs refusals
- [ ] Gate is the single source of truth
- [ ] Gate is documented

**Layer**: Gameplay
**Estimate**: S
**Priority**: P2

#### Story 16.6.2: Content Pipeline Flag on Versus-Eligible Chapters
**As a** QA / Playtester
**I want** the content pipeline to flag human triggers on Versus chapters
**So that** authoring mistakes are caught early

**Acceptance Criteria**:
- [ ] Pipeline validates chapter content
- [ ] Flagged content blocks merge
- [ ] Flags surface a clear reason
- [ ] Flags run in CI
- [ ] Documentation describes the rule

**Layer**: Infra
**Estimate**: S
**Priority**: P2

#### Story 16.6.3: Documentation and Review Gate
**As a** Release Engineer
**I want** the humans-only-in-campaign rule to be documented
**So that** future content respects it

**Acceptance Criteria**:
- [ ] Rule is documented in the release docs
- [ ] Rule is reviewed as part of content sign-off
- [ ] Docs include rationale
- [ ] Docs are versioned
- [ ] Docs are accessible to the team

**Layer**: Infra
**Estimate**: S
**Priority**: P2

---

# Epic 17 — Account Persistence, Achievements & Cosmetics

**Goal**: Steam achievements, stats, cosmetic unlocks, and campaign completion flags work end-to-end.
**Done when**: Finishing a campaign fires an achievement, stat totals update across sessions, and a cosmetic unlock persists across reinstalls.
**Dependencies**: Epic 9, Epic 12
**Priority**: P2
**Notes**: Hard boundary: no in-campaign carryover. Cosmetic-only ceiling.

## Feature 17.1: Steam Achievements Integration
**Description**: Full Steam achievement support at L4D2 parity.
**Done when**: Achievement list authored; events fire unlocks; overlay shows unlocks; duplicates handled; in-game list.
**Priority**: P2
**Layer**: Infra

#### Story 17.1.1: Achievement List Authoring
**As a** Campaign Designer
**I want** a curated achievement list at L4D2 parity
**So that** we have a target catalog

**Acceptance Criteria**:
- [ ] List matches L4D2-parity count
- [ ] List covers gameplay milestones
- [ ] List is stored in content, not code
- [ ] List is reviewable without rebuilding
- [ ] List is documented

**Layer**: Content
**Estimate**: M
**Priority**: P2

#### Story 17.1.2: Gameplay-Event Unlocks
**As a** Co-op Team Member
**I want** achievements to unlock on the correct events
**So that** I feel rewarded

**Acceptance Criteria**:
- [ ] Events map to achievements
- [ ] Unlocks fire reliably
- [ ] Duplicate unlocks are handled silently
- [ ] Unlocks propagate to the Steam overlay
- [ ] Unlocks are logged for audit

**Layer**: Infra
**Estimate**: M
**Priority**: P2

#### Story 17.1.3: In-Game Achievement List View
**As a** Player
**I want** to review achievements in-game
**So that** I do not need to open the overlay

**Acceptance Criteria**:
- [ ] In-game list shows every achievement
- [ ] Unlock state matches Steam
- [ ] List matches brand typography
- [ ] List scrolls legibly
- [ ] List works on controller

**Layer**: UI
**Estimate**: S
**Priority**: P2

## Feature 17.2: Steam Stats Tracking
**Description**: Per-account stats via Steam stats.
**Done when**: Stat list wired; stats sync; in-game profile; edge cases handled; no gameplay effect.
**Priority**: P2
**Layer**: Infra

#### Story 17.2.1: Stat List Definition and Wiring
**As a** Release Engineer
**I want** a defined stat list wired to gameplay events
**So that** persistent stats work

**Acceptance Criteria**:
- [ ] Stat list is authored
- [ ] Gameplay events update stats
- [ ] Updates sync to Steam
- [ ] List is documented
- [ ] List is versioned

**Layer**: Infra
**Estimate**: M
**Priority**: P2

#### Story 17.2.2: In-Game Profile Stat View
**As a** Player
**I want** to see my stats in-game
**So that** I can track my totals

**Acceptance Criteria**:
- [ ] Profile view displays key stats
- [ ] View matches brand style
- [ ] View updates on stat changes
- [ ] View handles offline state
- [ ] View works on controller

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 17.2.3: Crash and Offline Resilience
**As a** QA / Playtester
**I want** stat tracking to survive crashes and offline play
**So that** players do not lose stats

**Acceptance Criteria**:
- [ ] Crash mid-session does not corrupt stats
- [ ] Offline play queues stat updates
- [ ] Queue syncs on next online session
- [ ] Edge cases are tested
- [ ] Results are logged

**Layer**: Infra
**Estimate**: M
**Priority**: P2

## Feature 17.3: Cosmetic Unlock System
**Description**: Character skins, weapon skins, and name tags — cosmetic ceiling.
**Done when**: Catalog with triggers; unlocks persist; selection UI; zero gameplay effect; blocks stat-affecting unlocks.
**Priority**: P2
**Layer**: Infra

#### Story 17.3.1: Cosmetic Catalog and Unlock Triggers
**As a** Campaign Designer
**I want** a cosmetic catalog with unlock triggers
**So that** players earn visuals through play

**Acceptance Criteria**:
- [ ] Catalog lists skins, weapon skins, and name tags
- [ ] Each has defined unlock triggers
- [ ] Triggers fire on the correct events
- [ ] Catalog is stored in content
- [ ] Catalog is documented

**Layer**: Content
**Estimate**: M
**Priority**: P2

#### Story 17.3.2: Cosmetic Selection UI
**As a** Player
**I want** to equip unlocked cosmetics
**So that** I can personalize my survivor

**Acceptance Criteria**:
- [ ] Selection UI shows unlocked items
- [ ] Locked items are visible but un-equippable
- [ ] Equipped state persists via Steam Cloud
- [ ] UI matches brand style
- [ ] UI works on controller

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 17.3.3: Zero-Gameplay-Effect Guarantee
**As a** QA / Playtester
**I want** cosmetics to have zero gameplay effect
**So that** the anti-pattern wall holds

**Acceptance Criteria**:
- [ ] Cosmetics cannot modify stats or loadout
- [ ] Architecture blocks stat-affecting unlocks structurally
- [ ] Tests assert invariant
- [ ] Review gate enforces rule
- [ ] Rule is documented

**Layer**: Infra
**Estimate**: S
**Priority**: P2

## Feature 17.4: Campaign Completion Flags
**Description**: Persistent completion flags per campaign and difficulty.
**Done when**: Flags tracked per campaign/difficulty; persist via Cloud; menu surfaces state; future-content safe; cannot affect play.
**Priority**: P2
**Layer**: Infra

#### Story 17.4.1: Per-Campaign Per-Difficulty Flags
**As a** Release Engineer
**I want** completion flags per campaign and difficulty
**So that** players see their progress

**Acceptance Criteria**:
- [ ] Flags track per campaign
- [ ] Flags track per difficulty
- [ ] Flags persist via Steam Cloud
- [ ] Flags survive schema additions
- [ ] Flags are documented

**Layer**: Infra
**Estimate**: S
**Priority**: P2

#### Story 17.4.2: Main Menu Completion Display
**As a** Player
**I want** my completion state visible on the main menu
**So that** I see what I have done

**Acceptance Criteria**:
- [ ] Menu shows completed campaigns
- [ ] Menu shows completed difficulties
- [ ] Display matches brand style
- [ ] Display handles zero-completion state
- [ ] Display works on controller

**Layer**: UI
**Estimate**: S
**Priority**: P2

#### Story 17.4.3: Tamper-Resistance Check
**As a** QA / Playtester
**I want** completion state to be tamper-resistant against in-match gameplay
**So that** no cheese path can affect play

**Acceptance Criteria**:
- [ ] Flags are read-only in gameplay code
- [ ] Tests assert invariant
- [ ] Review gate enforces rule
- [ ] Violations block merge
- [ ] Rule is documented

**Layer**: Infra
**Estimate**: S
**Priority**: P2

## Feature 17.5: Persistence Anti-Pattern Enforcement
**Description**: Hard architectural rule that no persistent state affects gameplay balance.
**Done when**: Allowlist documented; justification required; code structure enforces; review checklist; no field modifies in-match play.
**Priority**: P2
**Layer**: Infra

#### Story 17.5.1: Persistence Allowlist Definition
**As a** Release Engineer
**I want** an allowlist of persistable fields
**So that** additions are deliberate

**Acceptance Criteria**:
- [ ] Allowlist is authored and versioned
- [ ] Allowlist covers stats, cosmetics, and flags only
- [ ] New fields require documented justification
- [ ] Allowlist is documented
- [ ] Allowlist is the single source of truth

**Layer**: Infra
**Estimate**: S
**Priority**: P2

#### Story 17.5.2: Review Checklist Gate
**As a** Release Engineer
**I want** a review checklist called out at persistence touchpoints
**So that** the anti-pattern is surfaced on every change

**Acceptance Criteria**:
- [ ] Checklist is referenced in PR template
- [ ] Checklist asks "does this affect gameplay?"
- [ ] Reviewer signs off on the check
- [ ] Checklist is documented
- [ ] Violations block merge

**Layer**: Infra
**Estimate**: S
**Priority**: P2

#### Story 17.5.3: Automated Persistence Field Scanner
**As a** Release Engineer
**I want** an automated scanner for new persistence fields
**So that** nothing slips in

**Acceptance Criteria**:
- [ ] Scanner runs in the pipeline
- [ ] Scanner flags new fields
- [ ] Scanner reports to PR reviewers
- [ ] Scanner is documented
- [ ] Scanner handles false positives gracefully

**Layer**: Infra
**Estimate**: M
**Priority**: P2

---

# Epic 18 — UI, Settings, Input & L4D2-Parity Accessibility

**Goal**: Main menu, pause, options, key rebinding, controller support, difficulty selector, subtitles with speaker tags and sound captions.
**Done when**: A new player launches the game, rebinds a key, picks difficulty, and reads subtitled banter through a full chapter.
**Dependencies**: Epic 1, Epic 12
**Priority**: P2

## Feature 18.1: Main Menu & Front-End Flow
**Description**: Main menu, mode selection, lobby entry, front-end flow.
**Done when**: Campaign/Versus/Split-Screen/Options/Quit entries; clean routing; brand style; KB/M and controller parity; smooth transitions.
**Priority**: P2
**Layer**: UI

#### Story 18.1.1: Main Menu Layout and Entries
**As a** Player
**I want** a main menu with clear entries
**So that** I can get into the game fast

**Acceptance Criteria**:
- [ ] Menu lists Campaign, Versus, Split-Screen, Options, Quit
- [ ] Each entry routes correctly
- [ ] Layout matches brand guidelines
- [ ] Layout is the same on KB/M and controller
- [ ] Menu passes a new-player usability test

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 18.1.2: Mode Routing and Lobby Transitions
**As a** Player
**I want** each entry to route me into the correct flow
**So that** I do not get lost

**Acceptance Criteria**:
- [ ] Campaign routes into campaign selection
- [ ] Versus routes into Versus lobby
- [ ] Split-Screen routes into local lobby
- [ ] Transitions are smooth
- [ ] Back navigation is consistent

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 18.1.3: Brand Style Compliance
**As a** Level Designer
**I want** the menu to match brand style end-to-end
**So that** first impression is on-brand

**Acceptance Criteria**:
- [ ] Palette compliance verified
- [ ] Typography compliance verified
- [ ] Motion and loading visuals match brand
- [ ] Review outcome is logged
- [ ] Non-compliance is tracked to fix

**Layer**: UI
**Estimate**: S
**Priority**: P2

## Feature 18.2: In-Game HUD Layout
**Description**: Production HUD per L4D2 placement and brand.
**Done when**: Matches L4D2 placement; legible at target resolutions; brand rules; legible under combat density; consistent campaign vs Versus.
**Priority**: P2
**Layer**: UI

#### Story 18.2.1: L4D2-Parity HUD Placement
**As a** Player
**I want** HUD elements in L4D2-familiar positions
**So that** I do not relearn the layout

**Acceptance Criteria**:
- [ ] Health bottom-left
- [ ] Ammo bottom-right
- [ ] Throwable and heal slots visible
- [ ] Roster visible
- [ ] Placement is documented

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 18.2.2: HUD Legibility Under Damage Flashes
**As a** Player
**I want** HUD to stay legible during damage flashes
**So that** I can still read state

**Acceptance Criteria**:
- [ ] Damage vignette does not obscure health
- [ ] Critical elements keep contrast
- [ ] Flash duration is tuned
- [ ] Flash is tested in playtest
- [ ] Flash honors brand palette

**Layer**: UI
**Estimate**: S
**Priority**: P2

#### Story 18.2.3: Campaign vs Versus Consistency Check
**As a** QA / Playtester
**I want** HUD consistency between campaign and Versus modes
**So that** players do not relearn per mode

**Acceptance Criteria**:
- [ ] Shared elements render identically
- [ ] Mode-specific elements are clearly additive
- [ ] Consistency is playtest-verified
- [ ] Review outcome is logged
- [ ] Exceptions are documented

**Layer**: UI
**Estimate**: S
**Priority**: P2

## Feature 18.3: Options & Settings Menu
**Description**: Full settings with sensible defaults and categories.
**Done when**: Graphics/audio/gameplay/controls/accessibility tabs; presets; session persistence.
**Priority**: P2
**Layer**: UI

#### Story 18.3.1: Graphics Settings Tab
**As a** Player
**I want** a graphics tab with resolution, window, and presets
**So that** I can dial in performance

**Acceptance Criteria**:
- [ ] Resolution selector works
- [ ] Window mode toggles work
- [ ] Quality presets apply
- [ ] Settings persist via Steam Cloud
- [ ] Tab matches brand style

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 18.3.2: Audio Settings Tab
**As a** Player
**I want** an audio tab with category mixers
**So that** I can balance the mix

**Acceptance Criteria**:
- [ ] Music, SFX, dialogue, and voice sliders exist
- [ ] Sliders update live
- [ ] Settings persist
- [ ] Tab matches brand style
- [ ] Tab handles edge cases (no device)

**Layer**: UI
**Estimate**: S
**Priority**: P2

#### Story 18.3.3: Gameplay Settings Tab
**As a** Player
**I want** a gameplay tab with difficulty, subtitles, and toggles
**So that** I can adjust to taste

**Acceptance Criteria**:
- [ ] Difficulty selector exists
- [ ] Subtitles toggle exists
- [ ] Gameplay toggles follow L4D2 parity
- [ ] Settings persist
- [ ] Tab matches brand style

**Layer**: UI
**Estimate**: S
**Priority**: P2

## Feature 18.4: Key Rebinding & Controller Support
**Description**: Full rebinding for KB/M and controller.
**Done when**: Core actions rebindable; conflict detection; reset-to-default; Xbox prompts; persistence.
**Priority**: P2
**Layer**: UI

#### Story 18.4.1: Per-Action Rebinding UI
**As a** Player
**I want** to rebind every core action
**So that** I can play how I want

**Acceptance Criteria**:
- [ ] Every core action is rebindable
- [ ] Rebind UI accepts input capture
- [ ] Cancellation does not stick a bad binding
- [ ] Bindings persist via Steam Cloud
- [ ] UI matches brand style

**Layer**: UI
**Estimate**: M
**Priority**: P2

#### Story 18.4.2: Conflict Detection and Warnings
**As a** Player
**I want** conflict warnings without blocking me
**So that** I can still take deliberate risks

**Acceptance Criteria**:
- [ ] Conflicts surface a warning
- [ ] Warning is dismissible
- [ ] Warning does not block the rebind
- [ ] Warning is documented
- [ ] Warning respects brand UI

**Layer**: UI
**Estimate**: S
**Priority**: P2

#### Story 18.4.3: Reset-to-Default Button
**As a** Player
**I want** to reset bindings to default
**So that** I can recover from a bad config

**Acceptance Criteria**:
- [ ] Reset button is discoverable
- [ ] Reset confirms before applying
- [ ] Reset applies to KB/M and controller separately
- [ ] Reset does not affect other settings
- [ ] Reset is logged for diagnostics

**Layer**: UI
**Estimate**: S
**Priority**: P2

#### Story 18.4.4: Xbox Layout Controller Prompts
**As a** Player
**I want** controller prompts in Xbox layout
**So that** prompts match my controller

**Acceptance Criteria**:
- [ ] Prompts use Xbox button naming
- [ ] Prompts appear in all gameplay contexts
- [ ] Prompts respect rebinds
- [ ] Prompts match brand typography
- [ ] Prompts are documented

**Layer**: UI
**Estimate**: S
**Priority**: P2

## Feature 18.5: Difficulty Selector (L4D2 Parity)
**Description**: Easy/Normal/Advanced/Expert with per-tier tuning.
**Done when**: Four tiers; tuned damage/special frequency/FF; host difficulty applies to session; visible on session screen; remembered.
**Priority**: P2
**Layer**: Gameplay

#### Story 18.5.1: Four L4D2-Parity Tiers
**As a** Survivor Team Lead
**I want** four difficulty tiers
**So that** the team can pick a challenge level

**Acceptance Criteria**:
- [ ] Easy, Normal, Advanced, Expert are selectable
- [ ] Per-tier values are tuned
- [ ] Tiers match L4D2-parity feel
- [ ] Tiers are documented
- [ ] Tiers are hot-reloadable

**Layer**: Gameplay
**Estimate**: M
**Priority**: P2

#### Story 18.5.2: Host Difficulty Applies to Session
**As a** Survivor Team Lead
**I want** my chosen difficulty to apply to the whole session
**So that** the team is synced

**Acceptance Criteria**:
- [ ] Host choice applies to all players
- [ ] Clients see the tier on the session screen
- [ ] Change requires session restart
- [ ] Choice persists across the session
- [ ] Choice is logged for stats

**Layer**: Gameplay
**Estimate**: S
**Priority**: P2

#### Story 18.5.3: Remembered Default
**As a** Player
**I want** my last difficulty choice remembered
**So that** I do not re-pick every session

**Acceptance Criteria**:
- [ ] Default is stored per player
- [ ] Default persists via Steam Cloud
- [ ] Default can be overridden per session
- [ ] Default is documented
- [ ] Default honors first-run state

**Layer**: Infra
**Estimate**: S
**Priority**: P2

## Feature 18.6: Subtitles, Captions & L4D2-Parity Accessibility
**Description**: Subtitles, sound captions, difficulty selector. Strictly L4D2 parity.
**Done when**: Brand typography/speaker rules; captions for horde/specials/crescendos; default-on; reviewable in settings; post-MVP scope documented.
**Priority**: P2
**Layer**: UI

#### Story 18.6.1: Subtitle and Caption Defaults-On
**As a** Player
**I want** subtitles and captions on by default
**So that** accessibility floor is met

**Acceptance Criteria**:
- [ ] Subtitles default to on
- [ ] Captions default to on
- [ ] Defaults are documented
- [ ] Defaults survive Cloud sync
- [ ] Defaults are logged on first run

**Layer**: UI
**Estimate**: S
**Priority**: P2

#### Story 18.6.2: Settings Review Screen for Accessibility
**As a** Player
**I want** to review launch-scope accessibility settings
**So that** I can enable or disable them

**Acceptance Criteria**:
- [ ] Accessibility tab lists launch-scope features
- [ ] Tab matches brand style
- [ ] Tab works on KB/M and controller
- [ ] Tab documents what is deferred
- [ ] Tab fires persistence hooks

**Layer**: UI
**Estimate**: S
**Priority**: P2

#### Story 18.6.3: Post-MVP Accessibility Scope Documentation
**As a** Release Engineer
**I want** post-MVP accessibility scope documented
**So that** we know what is deferred

**Acceptance Criteria**:
- [ ] Deferred items are listed
- [ ] Rationale is captured
- [ ] Document is versioned
- [ ] Document is discoverable
- [ ] Document is reviewable post-MVP

**Layer**: Infra
**Estimate**: S
**Priority**: P2

---

# Epic 19 — Additional Campaign Content

**Goal**: Second and third shippable campaigns for content variety.
**Done when**: Two additional full campaigns play end-to-end with the same quality bar as Epic 12.
**Dependencies**: Epic 12, Epic 13
**Priority**: P3

## Feature 19.1: Second Campaign Authoring
**Description**: Second full campaign at Epic 12 quality.
**Done when**: Plays end-to-end at Epic 12 quality; distinct environment; launch-parity length; director tuning; systems integrated.
**Priority**: P3
**Layer**: Content

#### Story 19.1.1: Second Campaign Arc and Blockout
**As a** Campaign Designer
**I want** an arc and blockout for the second campaign
**So that** we have a clear target

**Acceptance Criteria**:
- [ ] Arc is authored and documented
- [ ] Blockout plays end-to-end
- [ ] Blockout is distinct from the first campaign
- [ ] Playtest passes
- [ ] Blockout is locked before art

**Layer**: Content
**Estimate**: L
**Priority**: P3

#### Story 19.1.2: Second Campaign Chapters and Finale
**As a** Campaign Designer
**I want** all chapters and the finale for the second campaign at shippable quality
**So that** the content ships

**Acceptance Criteria**:
- [ ] All chapters play at Epic 12 quality
- [ ] Finale follows a defined pattern
- [ ] Art and audio pass signed off
- [ ] Director tuning is per-chapter reviewed
- [ ] All systems integrated

**Layer**: Content
**Estimate**: L
**Priority**: P3

#### Story 19.1.3: Second Campaign Playtest Sign-Off
**As a** Release Engineer
**I want** sign-off on the second campaign
**So that** we can ship it

**Acceptance Criteria**:
- [ ] Playtest covers full campaign
- [ ] Sign-off recorded
- [ ] Blockers tracked
- [ ] Fixes verified
- [ ] Documentation updated

**Layer**: Infra
**Estimate**: M
**Priority**: P3

## Feature 19.2: Third Campaign Authoring
**Description**: Third full campaign at Epic 12 quality.
**Done when**: Plays end-to-end at Epic 12 quality; distinct from first two; launch-parity length; director tuning; systems integrated.
**Priority**: P3
**Layer**: Content

#### Story 19.2.1: Third Campaign Arc and Blockout
**As a** Campaign Designer
**I want** an arc and blockout for the third campaign
**So that** we have a clear target

**Acceptance Criteria**:
- [ ] Arc is authored and documented
- [ ] Blockout plays end-to-end
- [ ] Blockout is distinct from the first two campaigns
- [ ] Playtest passes
- [ ] Blockout is locked before art

**Layer**: Content
**Estimate**: L
**Priority**: P3

#### Story 19.2.2: Third Campaign Chapters and Finale
**As a** Campaign Designer
**I want** all chapters and the finale for the third campaign at shippable quality
**So that** the content ships

**Acceptance Criteria**:
- [ ] All chapters play at Epic 12 quality
- [ ] Finale follows a defined pattern
- [ ] Art and audio pass signed off
- [ ] Director tuning is per-chapter reviewed
- [ ] All systems integrated

**Layer**: Content
**Estimate**: L
**Priority**: P3

#### Story 19.2.3: Third Campaign Playtest Sign-Off
**As a** Release Engineer
**I want** sign-off on the third campaign
**So that** we can ship it

**Acceptance Criteria**:
- [ ] Playtest covers full campaign
- [ ] Sign-off recorded
- [ ] Blockers tracked
- [ ] Fixes verified
- [ ] Documentation updated

**Layer**: Infra
**Estimate**: M
**Priority**: P3

## Feature 19.3: Campaign Selection & Rotation
**Description**: Front-end flow to pick between shipping campaigns.
**Done when**: Lists all campaigns with art; completion state shown; scales beyond three; launches independently; brand-aligned.
**Priority**: P3
**Layer**: UI

#### Story 19.3.1: Campaign Selection Screen
**As a** Player
**I want** a selection screen listing all shipping campaigns
**So that** I can choose what to play

**Acceptance Criteria**:
- [ ] Screen lists all campaigns with art
- [ ] Screen shows completion state per difficulty
- [ ] Screen matches brand style
- [ ] Screen works on controller
- [ ] Screen handles zero-completion state

**Layer**: UI
**Estimate**: M
**Priority**: P3

#### Story 19.3.2: Launch Flow Per Campaign
**As a** Player
**I want** to launch any campaign directly into a lobby
**So that** selection is one step

**Acceptance Criteria**:
- [ ] Launch routes into the correct lobby
- [ ] Launch carries campaign metadata
- [ ] Launch handles missing content gracefully
- [ ] Launch fires presence hooks
- [ ] Launch is testable

**Layer**: UI
**Estimate**: S
**Priority**: P3

#### Story 19.3.3: Scale Beyond Three Campaigns
**As a** Release Engineer
**I want** the selection screen to scale beyond three campaigns
**So that** post-launch content does not require a redesign

**Acceptance Criteria**:
- [ ] Layout supports N campaigns via scrolling or pagination
- [ ] Layout stays legible with one campaign
- [ ] Layout stays legible with ten
- [ ] Layout is documented
- [ ] Layout is testable in debug

**Layer**: UI
**Estimate**: S
**Priority**: P3

---

# Epic 20 — Build, Release & Steam Depot

**Goal**: Steam store page, depot, branches, release candidate pipeline, and crash handling baseline ready for launch.
**Done when**: A release candidate build can be pushed to a Steam beta branch, installed by testers, and crashes are reported in a diagnosable form.
**Dependencies**: Epic 9
**Priority**: P2

## Feature 20.1: Steam Depot & Release Channel Setup
**Description**: Steam partner configuration — depot, branches, release candidate channel.
**Done when**: App/depot/branches configured; beta and default branches exist; RC builds pushable; password gating; repeatable uploads.
**Priority**: P2
**Layer**: Infra

#### Story 20.1.1: Steam App and Depot Configuration
**As a** Release Engineer
**I want** the Steam app and depot configured
**So that** we have a publish target

**Acceptance Criteria**:
- [ ] Steam app exists in partner console
- [ ] Depots are configured per platform
- [ ] Branch setup includes default and beta
- [ ] Configuration is documented
- [ ] Configuration is reviewed

**Layer**: Infra
**Estimate**: M
**Priority**: P2

#### Story 20.1.2: Beta Branch with Password Gating
**As a** Release Engineer
**I want** a password-gated beta branch
**So that** external testers can access RC builds

**Acceptance Criteria**:
- [ ] Beta branch exists
- [ ] Password gating is configured
- [ ] Access is tested with a non-dev Steam account
- [ ] Rotation process is documented
- [ ] Branch is auditable

**Layer**: Infra
**Estimate**: S
**Priority**: P2

#### Story 20.1.3: Repeatable Upload Process
**As a** Release Engineer
**I want** uploads to be repeatable from a documented process
**So that** anyone can push an RC

**Acceptance Criteria**:
- [ ] Upload steps are documented
- [ ] Process is runnable by a second team member
- [ ] Process handles failure modes
- [ ] Process logs outcomes
- [ ] Process is versioned

**Layer**: Infra
**Estimate**: S
**Priority**: P2

## Feature 20.2: Internal Build Pipeline
**Description**: Repeatable build pipeline producing test-ready builds.
**Done when**: Repeatable RC; version stamp; archived outputs; smoke tests; runs without manual steps.
**Priority**: P2
**Layer**: Infra

#### Story 20.2.1: Version Stamping and Archive
**As a** Release Engineer
**I want** builds stamped with version and archived
**So that** we can roll back

**Acceptance Criteria**:
- [ ] Every build carries a version stamp visible in-game
- [ ] Version is written to logs
- [ ] Archive stores N recent builds
- [ ] Archive is documented
- [ ] Rollback from archive is tested

**Layer**: Infra
**Estimate**: M
**Priority**: P2

#### Story 20.2.2: Smoke Test Gate Before Promotion
**As a** QA / Playtester
**I want** smoke tests to gate bad builds from promotion
**So that** no broken build reaches testers

**Acceptance Criteria**:
- [ ] Smoke tests run on every build
- [ ] Failures block promotion
- [ ] Test outcomes are logged
- [ ] Tests are maintainable
- [ ] Tests are documented

**Layer**: Infra
**Estimate**: M
**Priority**: P2

#### Story 20.2.3: Hands-Off Pipeline Execution
**As a** Release Engineer
**I want** the pipeline to run without a live operator per step
**So that** building does not require babysitting

**Acceptance Criteria**:
- [ ] Pipeline runs end-to-end on a trigger
- [ ] Failures surface notifications
- [ ] Pipeline state is visible
- [ ] Pipeline is documented
- [ ] Pipeline handles parallel jobs

**Layer**: Infra
**Estimate**: M
**Priority**: P2

## Feature 20.3: Crash & Error Handling Baseline
**Description**: Graceful crash screens, saved error logs, triage context.
**Done when**: Graceful crash with log; context for triage; no save/Cloud corruption; attach-to-bug guidance; enabled in retail.
**Priority**: P2
**Layer**: Infra

#### Story 20.3.1: Graceful Crash Screen with Log
**As a** Player
**I want** a graceful crash screen with a saved log
**So that** I can report issues

**Acceptance Criteria**:
- [ ] Crash produces a graceful exit
- [ ] Log is saved locally with context
- [ ] Crash screen matches brand style
- [ ] Player is told where the log is
- [ ] Log does not contain PII

**Layer**: Infra
**Estimate**: M
**Priority**: P2

#### Story 20.3.2: Save and Cloud State Protection
**As a** Release Engineer
**I want** crashes to never corrupt save or Cloud state
**So that** players do not lose progress

**Acceptance Criteria**:
- [ ] Write operations are atomic
- [ ] Cloud sync skips corrupted writes
- [ ] Tests verify protection under injected failure
- [ ] Review outcome is logged
- [ ] Protection is documented

**Layer**: Infra
**Estimate**: M
**Priority**: P2

#### Story 20.3.3: Retail-Config Enablement
**As a** Release Engineer
**I want** crash handling active in retail configuration
**So that** shipped builds report usefully

**Acceptance Criteria**:
- [ ] Retail builds enable crash handling by default
- [ ] Dev-only debug features stay off
- [ ] Config is verified pre-promotion
- [ ] Config is documented
- [ ] Config is testable

**Layer**: Infra
**Estimate**: S
**Priority**: P2

## Feature 20.4: Steam Store Page Content
**Description**: Store page copy, screenshots, trailer, feature list.
**Done when**: Copy matches brand voice; screenshots/trailer match art direction; feature list accurate; legal/ESRB in place; partner review passes.
**Priority**: P2
**Layer**: Content

#### Story 20.4.1: Store Copy Aligned to Brand Voice
**As a** Release Engineer
**I want** store copy aligned to brand voice
**So that** first impression is on-tone

**Acceptance Criteria**:
- [ ] Copy matches brand marketing samples
- [ ] Copy is reviewed and signed off
- [ ] Copy fits Steam store limits
- [ ] Copy is versioned
- [ ] Copy handles launch-day edits

**Layer**: Content
**Estimate**: M
**Priority**: P2

#### Story 20.4.2: Screenshots and Trailer to Art Direction
**As a** Level Designer
**I want** screenshots and a trailer that match brand art direction
**So that** marketing visuals read as on-brand

**Acceptance Criteria**:
- [ ] Screenshots match brand palette and mood
- [ ] Trailer follows brand tone
- [ ] Assets are reviewed and signed off
- [ ] Assets meet Steam partner specs
- [ ] Assets are versioned

**Layer**: Content
**Estimate**: L
**Priority**: P2

#### Story 20.4.3: Legal, ESRB, and Partner Review
**As a** Release Engineer
**I want** legal, ESRB, and partner review completed
**So that** the store page can go live

**Acceptance Criteria**:
- [ ] Legal disclaimers in place
- [ ] ESRB or age rating is assigned
- [ ] Partner review is submitted
- [ ] Feedback is tracked
- [ ] Sign-off is recorded

**Layer**: Infra
**Estimate**: M
**Priority**: P2

## Feature 20.5: Launch Readiness Checklist
**Description**: Gated release-day checklist.
**Done when**: Authored; owners named; gates all items; versioned for patches; rollback plan documented.
**Priority**: P2
**Layer**: Infra

#### Story 20.5.1: Checklist Authoring with Named Owners
**As a** Release Engineer
**I want** a launch checklist with named owners
**So that** nothing falls through the cracks

**Acceptance Criteria**:
- [ ] Every line has a named owner
- [ ] Checklist covers build, store, achievements, crash, playtest
- [ ] Checklist is versioned
- [ ] Checklist is reviewed
- [ ] Checklist is discoverable

**Layer**: Infra
**Estimate**: S
**Priority**: P2

#### Story 20.5.2: Gate Before RC Promotion
**As a** Release Engineer
**I want** checklist items gated before RC promotion
**So that** promotion requires sign-off

**Acceptance Criteria**:
- [ ] Gate process documented
- [ ] Promotion blocked on unchecked items
- [ ] Gate is auditable
- [ ] Gate is automated where feasible
- [ ] Gate is testable

**Layer**: Infra
**Estimate**: S
**Priority**: P2

#### Story 20.5.3: Rollback Plan Documentation
**As a** Release Engineer
**I want** a documented rollback plan
**So that** launch day failures have a recovery path

**Acceptance Criteria**:
- [ ] Plan covers build, store, and branches
- [ ] Plan is runnable by the release owner
- [ ] Plan is reviewed
- [ ] Plan is versioned
- [ ] Plan is tested in a dry run

**Layer**: Infra
**Estimate**: S
**Priority**: P2

---

## Assumptions Made (Stories Pass)

Items decided about story granularity and role choice during this pass that warrant user review before JIRA push:

1. **Total story count: 346** across 106 features. Every feature has between 3 and 4 stories. This lands at the low end of the 3–6 target — deliberately so, because tighter granularity will let sprint planning batch sensibly rather than churn on over-split stories.

2. **Acceptance Criteria density: 3–5 items per story.** The instruction floor was 3–6; we stayed at the readable end so sprint planning can derive tasks without scanning a wall of checkboxes.

3. **Role choice.** We used "Player" as the default for anything a solo survivor experiences, "Co-op Team Member" when the story explicitly depends on teammates, "Survivor Team Lead" for captain-flavored decisions (difficulty, rally), "Infected Player" for Versus-infected experiences, "Split-Screen Host" and "Local Player 2/3/4" for couch-play specifics, and internal-discipline roles (Campaign Designer, Level Designer, Audio Designer, Narrative Designer, QA / Playtester, Release Engineer) where the beneficiary is actually internal (tooling, review gates, tests). This is a judgment call — if the user wants every story flattened to "Player", we can do a pass.

4. **Estimate distribution.** Heavy S/M, with L reserved for genuinely load-bearing or content-authoring stories (chapter blockout, full art pass, full signature authoring, networked session transport). No XL — anything bigger was split.

5. **No tasks generated.** Per the hard rule in the instructions, this file stops at stories. Tasks are deferred to sprint planning as JIRA Sub-tasks.

6. **Epic 8 (Split-Screen) story count reflects its split priority.** Phase A features (8.1–8.4) carry P1 stories; Phase B features (8.5–8.7) carry P3 stories. This mirrors the feature pass intentionally.

7. **Feature 14.5 (Networked Versus Bot Fill) stories are deliberately minimal** — they reference Epic 4 and Epic 7 instead of re-specifying bot intelligence. This matches the feature pass framing.

8. **Hostile humans are fully confined to Epic 16.** No story in Epic 14 or Epic 15 references human antagonists. Feature 16.6 carries the exclusion-enforcement stories.

9. **Bot toggle stories appear only inside Feature 8.4** (Split-Screen Versus — Flexible Team Configs). Story 7.6.3 and Story 8.3.2 both add no-toggle invariant tests for the campaign side of the bot policy so the hard rule is enforced by automation, not just convention.

10. **Tank-specific stories** are split across Feature 4.4 (base AI), Feature 12.3 (finale appearance), and Feature 14.3 (Versus handoff). We considered a standalone Tank epic but the feature pass kept Tank inside Epic 4, and we honored that framing.

11. **No stories reference specific Unity packages, networking libraries, or C# class names** beyond generic role labels like "SurvivorController" (which appears nowhere in this file — we kept the story layer fully product-level).

12. **Persistence anti-pattern stories (17.5.1–17.5.3)** include an automated scanner story (17.5.3) that is arguably infrastructure scope-creep. We kept it because the Back 4 Blood anti-pattern is explicit in both brand and stack files — a scanner is the only way to prevent sideways regression.

13. **The 10.1.1 "Chapter Blockout" and 12.2.1 "Per-Chapter Blockout and Playtest" stories are marked L** because authoring an authored chapter simply is not a 1-day task regardless of how we split it. If sprint planning wants to sub-split those into blockout vs playtest vs review, that is the right place to do it.

## Stories Considered but Dropped (Scope Discipline)

The following stories were drafted internally and then dropped to prevent scope drift before reaching the backlog:

1. **"Colorblind mode" stories** — dropped from Epic 18. Explicitly deferred post-MVP per brand guidelines; bringing them in would violate the L4D2-parity accessibility ceiling.

2. **"Tutorial onboarding flow"** — dropped from Epic 10 and Epic 18. Scope boundary explicitly excludes formal tutorial; onboarding is diegetic through the first safe room.

3. **"Localized subtitles"** — dropped from Epic 11 and Epic 18. English-only launch is assumed; localization would be a new feature and a user conversation.

4. **"Loadout selection before mission"** — dropped from Epic 1 and Epic 10. This is the Back 4 Blood anti-pattern door. Every run starts on a level playing field.

5. **"Cosmetic store / paid unlocks"** — dropped from Epic 17. Hard boundary: cosmetic unlocks are earned only, no paid cosmetics at launch.

6. **"Steam Workshop mod upload flow"** — dropped from Epic 20. Workshop is a post-launch goal; architecture must not prevent it but no feature work ships pre-launch.

7. **"Telemetry dashboard / data pipeline"** — dropped from Epic 20. Scope boundary: no custom backend, no telemetry pipeline the game does not need. Directional guidance is "minimal or none."

8. **"In-game friend list / chat UI beyond Steam"** — dropped from Epic 9 and Epic 18. Steam services are the launch floor; in-game friend UI would duplicate the Steam overlay.

9. **"Player reporting / moderation UI"** — dropped from Epic 17 and Epic 20. No custom moderation backend at launch.

10. **"Dedicated server admin tools"** — dropped from Epic 9 and Epic 20. P2P is the launch topology; dedicated server migration is post-launch.

11. **"Versus season / ranking system"** — dropped from Epic 15. Cosmetic-only progression ceiling blocks anything that gates cosmetics behind competitive rank.

12. **"Campaign leaderboard"** — dropped from Epic 17 and Epic 19. No custom leaderboard service at launch; Steam stats are the ceiling.

13. **"Difficulty below L4D2 Easy"** — dropped from Epic 18. Scope boundary: strictly L4D2 parity, no tier below Easy.

14. **"Human antagonist Versus mode"** — dropped from Epic 14, Epic 15, and Epic 16. Humans are campaign-only; Feature 16.6 enforces exclusion.

15. **"Campaign bot toggle in a hidden menu"** — dropped from Epic 7, Epic 8, and Epic 10. The bot toggle lives exclusively in Feature 8.4 (Split-Screen Versus). Any other surface is a rule violation.
