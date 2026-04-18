# Race for the Cure — Requirements Backlog (Features Pass)

**Status:** Features pass — User Stories and Tasks will be generated in a third pass after user approval.

## Summary

| Epic | # of Features | P1 Features | P2/P3 Features |
|------|---------------|-------------|----------------|
| 1 — Core Survivor Gameplay Slice | 6 | 6 | 0 |
| 2 — Common Infected & Horde Foundations | 5 | 5 | 0 |
| 3 — Health, Incap, Revive & Permadeath Spiral | 6 | 6 | 0 |
| 4 — Special Infected Roster (AI) | 5 | 5 | 0 |
| 5 — AI Director v1 | 5 | 5 | 0 |
| 6 — Infected Coordination System | 5 | 5 | 0 |
| 7 — Survivor Bot AI & Solo Play | 6 | 6 | 0 |
| 8 — Local Split-Screen Co-op & Versus | 7 | 4 | 3 |
| 9 — Networking, Lobbies & Session Lifecycle | 5 | 5 | 0 |
| 10 — Co-Op Campaign — Single Chapter (Vertical Slice) | 5 | 5 | 0 |
| 11 — Dynamic Dialogue & Survivor Banter | 5 | 5 | 0 |
| 12 — Co-Op Campaign — First Full Campaign | 6 | 6 | 0 |
| 13 — Audio & Music System | 5 | 5 | 0 |
| 14 — Versus Mode — Core Loop | 6 | 0 | 6 |
| 15 — Versus Mode — Competitive Polish | 5 | 0 | 5 |
| 16 — Hostile Human Factions | 6 | 0 | 6 |
| 17 — Account Persistence, Achievements & Cosmetics | 5 | 0 | 5 |
| 18 — UI, Settings, Input & L4D2-Parity Accessibility | 6 | 0 | 6 |
| 19 — Additional Campaign Content | 3 | 0 | 3 |
| 20 — Build, Release & Steam Depot | 5 | 0 | 5 |

**Total epics:** 20
**Total features:** 106

---

## Epic 1 — Core Survivor Gameplay Slice

### Feature 1.1: Survivor Locomotion
**Epic**: Epic 1 — Core Survivor Gameplay Slice
**Description**: Core first-person survivor movement — walking, running, crouching, jumping, and sensible ledge behavior. This is the physical foundation every other gameplay system depends on and must feel L4D2-legible from the first second.
**Done when**:
- A player can walk, run, crouch, and jump with smooth transitions and no stuck states
- Movement speed tiers match L4D2's general feel (walk / run / crouch-walk)
- Simple ledge mantling / step-up works on common geometry heights
- Collisions with world, props, and other actors are stable under combat movement
- Movement state is readable to the camera and to future animation hooks
**Priority**: P1
**Layer touched**: Gameplay

### Feature 1.2: Weapon Handling & Firing Loop
**Epic**: Epic 1 — Core Survivor Gameplay Slice
**Description**: The minute-to-minute shooting feel — firing, reloading, weapon sway, recoil pattern, and hit response. This feature owns everything the player does with their trigger finger and must be tuned to feel like an L4D2-descendant shooter.
**Done when**:
- A placeholder pistol and a placeholder rifle can fire, reload, and respect ammo counts
- Recoil and sway are present and legible without feeling floaty or punishing
- Hit detection on common infected and practice targets registers reliably
- Weapon readiness (ready, firing, reloading, empty) is reflected in visible state
- Input response feels snappy under network-free single-player conditions
**Priority**: P1
**Layer touched**: Gameplay

### Feature 1.3: Inventory & Weapon Slot System
**Epic**: Epic 1 — Core Survivor Gameplay Slice
**Description**: L4D2-parity inventory with primary, secondary, melee, throwable, and heal slots, plus swap hotkeys and pickup rules. This is the system that enforces tactical scarcity — you cannot hoard everything.
**Done when**:
- A survivor carries exactly one weapon per slot and cannot exceed the slot limit
- Swapping between slots is instant and readable
- Picking up a new weapon in an occupied slot correctly replaces or offers the swap
- Tier 1 and Tier 2 primary weapons exist as distinct categories with an upgrade feel
- Melee weapons function as a primary-slot playstyle shifter, not an addition
**Priority**: P1
**Layer touched**: Gameplay

### Feature 1.4: World Interaction & Pickups
**Epic**: Epic 1 — Core Survivor Gameplay Slice
**Description**: The contextual interaction prompt system for picking up items, using doors, triggering events, and carrying objects. It is the primary language the game uses to teach "there is a thing here you can do."
**Done when**:
- Looking at an interactable surfaces a clear prompt with the bound input
- Picking up items correctly routes them to the right inventory slot
- Doors can be opened, closed, and (later) barricaded via the same interaction grammar
- Holding-to-interact works for timed actions (revives, heals) without conflict
- Interactables respect line of sight and reasonable distance gating
**Priority**: P1
**Layer touched**: Gameplay

### Feature 1.5: Damage Model & Friendly Fire
**Epic**: Epic 1 — Core Survivor Gameplay Slice
**Description**: The rules for how survivors take and deal damage, including hit location, damage types, and friendly fire scaling by difficulty. This feature defines how punishing the game feels and underpins all survival and incap systems.
**Done when**:
- Damage applies correctly to survivors, common infected, and training dummies
- Headshot and body-shot multipliers exist and are tunable
- Friendly fire is enabled and scaled by difficulty tier
- Damage types (bullet, melee, explosive, fire, acid) are distinguished for downstream systems
- A damage event carries enough context for audio, feedback, and director consumption
**Priority**: P1
**Layer touched**: Gameplay

### Feature 1.6: Sandbox Test Map
**Epic**: Epic 1 — Core Survivor Gameplay Slice
**Description**: An internal grey-box map where every gameplay system can be exercised in isolation — open areas, choke points, verticality, item spawns, and spawn pads. Not shippable, but essential to every other P1 epic's development workflow.
**Done when**:
- The sandbox has navigable open, close, and vertical spaces for combat tuning
- Item, weapon, and ammo pickups can be placed and reset on demand
- Spawn points exist for survivors, common infected, specials, and test dummies
- Debug triggers can fire hordes, specials, crescendos, and reset state
- The map loads fast enough to support rapid iteration cycles
**Priority**: P1
**Layer touched**: Content

---

## Epic 2 — Common Infected & Horde Foundations

### Feature 2.1: Common Infected AI Behavior
**Epic**: Epic 2 — Common Infected & Horde Foundations
**Description**: The baseline AI for a single common infected — wander, alert, chase, attack, and die. This behavior is the atomic unit horde events are built from and must feel reactive and physical.
**Done when**:
- A common infected wanders idly when unaware of survivors
- It alerts and pursues on sight, sound, or damage within L4D2-feel ranges
- It attacks with readable wind-up and recovery and can be interrupted
- It dies with correct feedback and hands control back to spawn budgets
- At least two behavior variants (e.g., standing idle, crouched crawler) are supported
**Priority**: P1
**Layer touched**: AI

### Feature 2.2: Navigation & Climbing
**Epic**: Epic 2 — Common Infected & Horde Foundations
**Description**: Common infected must traverse the navigable world, climb ledges, drop from heights, and flow around obstacles without getting stuck. This is load-bearing for every horde, crescendo, and chase sequence.
**Done when**:
- Common infected pathfind around static geometry and player obstacles
- They climb short ledges, vault low obstacles, and drop from sensible heights
- They flow into open spaces without bunching against invisible walls
- Pathing survives moving obstacles (other infected, survivor bodies, props)
- Stuck-detection recovers gracefully without visible teleports in combat
**Priority**: P1
**Layer touched**: AI

### Feature 2.3: Horde Event System
**Epic**: Epic 2 — Common Infected & Horde Foundations
**Description**: The spawn and pacing system that produces a wave of common infected on demand — from ambient trickle spawns to a director-triggered full horde. Crescendos and finales are built on top of this primitive.
**Done when**:
- A debug trigger can launch a horde of configurable size
- Infected spawn from off-camera positions and flow toward the survivor pack
- Ambient wandering common infected populate the map at a target density
- Spawn budgets prevent runaway population under load
- Horde end conditions (timer, kill count, survivor movement) are configurable
**Priority**: P1
**Layer touched**: AI

### Feature 2.4: Gore, Ragdoll & Dismemberment
**Epic**: Epic 2 — Common Infected & Horde Foundations
**Description**: The campy gore feedback layer — dismemberment zones, blood sprays, ragdolls — that sells each kill and rewards headshots. Campy L4D2 tone, not torture-porn.
**Done when**:
- Common infected bodies ragdoll convincingly on death
- At least head and limb dismemberment zones exist and react to damage type
- Blood reads brown-rust under normal lighting, per brand guidelines
- Ragdoll performance under large hordes stays stable
- Gibs fade out cleanly and do not accumulate indefinitely
**Priority**: P1
**Layer touched**: Gameplay

### Feature 2.5: Infected Damage & Death Response
**Epic**: Epic 2 — Common Infected & Horde Foundations
**Description**: How common infected absorb damage, react to hits, and die — including hit reactions, knockback, ignition (for Molotov), and acid dissolution (for Spitter). This feature bridges weapons, throwables, and the AI body.
**Done when**:
- Hit reactions read clearly for bullet, melee, and explosive damage
- Knockback and stagger exist for melee strikes and close-range blasts
- Fire and acid damage apply over time with visible state changes
- Death events fire cleanly for audio, scoring, and director consumption
- Kill feed / stat hooks are wired in even if the UI is a placeholder
**Priority**: P1
**Layer touched**: Gameplay

---

## Epic 3 — Health, Incap, Revive & Permadeath Spiral

### Feature 3.1: Two-Bar Health System
**Epic**: Epic 3 — Health, Incap, Revive & Permadeath Spiral
**Description**: L4D2's permanent-plus-temporary health model — medkits restore permanent, pills and adrenaline grant temporary buffer that decays. This is the emotional heartbeat of the survivor experience and must be readable on the HUD at a glance.
**Done when**:
- Survivors have separate permanent and temporary health pools
- Temporary health decays over time at the correct L4D2-feel rate
- Damage consumes temporary health first, then permanent
- The HUD shows both pools with clear visual distinction
- The system exposes clean events for downstream audio, incap, and director systems
**Priority**: P1
**Layer touched**: Gameplay

### Feature 3.2: Incapacitation & Downed State
**Epic**: Epic 3 — Health, Incap, Revive & Permadeath Spiral
**Description**: When a survivor's health hits zero, they drop into the downed state — pistol-only, bleeding out, and needing a teammate revive. This feature owns the transition and the bleed-out timer.
**Done when**:
- Hitting zero health transitions cleanly into a downed, pistol-only state
- A bleed-out timer ticks down and kills the survivor if it expires
- Downed survivors can still fire a pistol and call for help via dialogue hooks
- Being revived restores the survivor to a fixed amount of permanent health
- Taking damage while downed accelerates the bleed-out correctly
**Priority**: P1
**Layer touched**: Gameplay

### Feature 3.3: B&W Vision Filter & Near-Death Read
**Epic**: Epic 3 — Health, Incap, Revive & Permadeath Spiral
**Description**: The grayscale near-death filter that warns players "you are about to permadeath." Per brand guidelines, Pulse Red health and Human Hostile Red markers are retained through the filter.
**Done when**:
- Once a survivor crosses the near-death health threshold, the screen desaturates
- Filter intensity scales with how close to death the survivor is
- Pulse Red health bar and Human Hostile Red markers remain visible through the filter
- The filter clears cleanly on heal, revive, or death
- The effect is legible on all difficulty tiers without being disorienting
**Priority**: P1
**Layer touched**: UI

### Feature 3.4: Revive, Closet Rescue & Defibrillator
**Epic**: Epic 3 — Health, Incap, Revive & Permadeath Spiral
**Description**: The three ways a dead or downed survivor can return to play — teammate revive while downed, closet rescue after permadeath, and defibrillator for post-death revival. Each slot has different scarcity and tactical weight.
**Done when**:
- A teammate can revive a downed survivor through a held interaction with correct timing
- Closet rescue interactions return dead survivors to play at scripted closet locations
- Defibrillators occupy a heal slot and restore a dead survivor on use
- Each revive path has correct dialogue, audio, and feedback hooks
- Revive interactions are interruptible by damage and special infected attacks
**Priority**: P1
**Layer touched**: Gameplay

### Feature 3.5: Consumables — Pills, Adrenaline, Medkit
**Epic**: Epic 3 — Health, Incap, Revive & Permadeath Spiral
**Description**: The heal-slot consumables that drive triage decisions — medkit (permanent heal, slow), pills (temp health, fast), adrenaline (temp health plus speed buff). Scarcity and slot exclusivity make these choices matter.
**Done when**:
- Medkits trigger a held heal interaction on self or ally and restore permanent health
- Pills grant temporary health on consumption with correct audio and UI feedback
- Adrenaline grants temporary health plus a movement and revive-speed buff
- All three consumables occupy the same heal slot — mutually exclusive
- Consumable usage fires correct dialogue and director pacing hooks
**Priority**: P1
**Layer touched**: Gameplay

### Feature 3.6: Permadeath Spiral & Team Wipe
**Epic**: Epic 3 — Health, Incap, Revive & Permadeath Spiral
**Description**: The rule that four incaps without a revive chain ends the run — the classic L4D2 panic spiral. Owns the transition from "we can still recover" to "we just wiped."
**Done when**:
- Counting and tracking of simultaneous incaps is correct across the team
- Reaching the wipe condition transitions the run cleanly to a failure state
- The HUD and audio telegraph the spiral as it escalates
- The wipe condition handles edge cases (revive in progress, mixed dead/downed)
- Recovery from the brink (reviving before wipe) feels earned and readable
**Priority**: P1
**Layer touched**: Gameplay

---

## Epic 4 — Special Infected Roster (AI)

### Feature 4.1: Special Infected Base Framework
**Epic**: Epic 4 — Special Infected Roster (AI)
**Description**: The shared spawn, lifecycle, ability, and recovery window scaffolding every special infected inherits from. Ensures consistent tuning surfaces and shared rules across the eight specials.
**Done when**:
- A common base defines spawn, intro, ability window, recovery, and death
- Line-of-sight spawn restrictions are enforced at the base level
- Cooldowns, ability budgets, and recovery timers are tunable per special
- Shared hooks expose ability events to audio, HUD, and director
- The framework supports both AI-controlled and (later) player-controlled specials
**Priority**: P1
**Layer touched**: AI

### Feature 4.2: Pinning Specials — Hunter, Smoker, Jockey, Charger
**Epic**: Epic 4 — Special Infected Roster (AI)
**Description**: The four specials that physically incapacitate or displace a single survivor and demand a teammate rescue. Each must read distinctly and feel fair to escape.
**Done when**:
- Hunter pounces and pins with a skill-expressive travel arc
- Smoker tongue-pulls a target over distance and can be interrupted at the source
- Jockey rides a survivor and steers them into danger
- Charger impact-grabs a target and carries / slams for momentum-break damage
- Each pin has a readable teammate rescue path (melee, shoot, break line of sight)
**Priority**: P1
**Layer touched**: AI

### Feature 4.3: Zone & Call Specials — Boomer, Spitter
**Epic**: Epic 4 — Special Infected Roster (AI)
**Description**: The two specials that shape combat space without touching the survivors directly. Boomer denies vision and calls hordes; Spitter denies ground with lingering acid.
**Done when**:
- Boomer vomit blinds survivors and aggros a targeted horde wave
- Boomer explodes on death at close range with the same bile effect
- Spitter launches a travel-arc acid pool that damages over time on foot
- Spitter acid pools persist for the correct duration and are visible at a glance
- Both specials respect line-of-sight spawn rules and cannot one-shot from stealth
**Priority**: P1
**Layer touched**: AI

### Feature 4.4: Boss Specials — Witch, Tank
**Epic**: Epic 4 — Special Infected Roster (AI)
**Description**: The two high-stakes specials that bend the usual rules. Witch is a positional puzzle that punishes noise; Tank is a finale-grade bullet sponge that demands focus fire and kiting.
**Done when**:
- Witch sits in ambient state, reacts to light and proximity, and one-shots a startled survivor on Normal
- Witch can be skill-killed with a shotgun headshot "crown" from the front
- Tank has correct health, damage resistances, and throw-rock behavior
- Tank AI chases, melees, and throws objects with readable telegraphs
- Both bosses trigger correct musical stingers and director attention hooks
**Priority**: P1
**Layer touched**: AI

### Feature 4.5: Special Infected Visual & Audio Identity
**Epic**: Epic 4 — Special Infected Roster (AI)
**Description**: The silhouette, animation, and audio identity layer that makes each special instantly recognizable at a distance. Required so testers can evaluate the rock-paper-scissors dynamic without confusion.
**Done when**:
- Each special has a unique silhouette readable at 24 px HUD icon scale
- Each special has a unique approach, alert, and attack audio signature
- Each special has at least a placeholder model distinguishable at combat range
- Audio cues are directionally placed so survivors can react from off-screen
- HUD icons and outline colors follow brand guideline rules
**Priority**: P1
**Layer touched**: Multiple

---

## Epic 5 — AI Director v1

### Feature 5.1: Per-Survivor Intensity Tracking
**Epic**: Epic 5 — AI Director v1
**Description**: The core data model for the director — a rolling emotional intensity score per survivor based on damage taken, pressure events, proximity to infected, and recent near-misses. This is the sensory input the director uses to decide what happens next.
**Done when**:
- Each survivor has a numeric intensity score updated from gameplay events
- Intensity rises with damage, pinning, near-death, and combat density
- Intensity decays during calm periods at a tunable rate
- The team-level intensity is derivable from individual scores
- Debug HUD can visualize intensity curves in real time
**Priority**: P1
**Layer touched**: AI

### Feature 5.2: Build / Peak / Relax / Rest Rhythm Engine
**Epic**: Epic 5 — AI Director v1
**Description**: The phase machine that turns intensity data into pacing — deciding when the team is allowed to catch its breath and when pressure should ramp again. This is what separates the director from a dumb spawner.
**Done when**:
- The director transitions between build, peak, relax, and rest phases based on intensity
- Each phase has distinct spawn and pacing rules
- Phase length and transition thresholds are tunable per chapter
- Two consecutive runs of the same chapter produce measurably different rhythm profiles
- Debug HUD displays the current phase and reason for transition
**Priority**: P1
**Layer touched**: AI

### Feature 5.3: Context-Aware Special Spawn Decisions
**Epic**: Epic 5 — AI Director v1
**Description**: The decision layer that picks which special infected to spawn, when, and where — based on current intensity, recent specials, survivor loadouts, and spatial context. Not a random bag.
**Done when**:
- The director picks specials based on intensity phase, not random draws
- Recently-spawned specials are weighted down to avoid repetition
- Spawn location respects line of sight, path progress, and cover
- The director can be told by content to lock or unlock specific specials per chapter
- Spawn cadence avoids L4D2's known "too many specials at once" failures
**Priority**: P1
**Layer touched**: AI

### Feature 5.4: Pinning-Special Anti-Pattern Guard
**Epic**: Epic 5 — AI Director v1
**Description**: A hard rule that prevents multiple pinning specials (Hunter, Smoker, Jockey, Charger) from being in play simultaneously, because that combo removes agency from the survivors. A named and testable guardrail.
**Done when**:
- No more than one pinning special is alive at any moment in standard play
- The guard is configurable — finales may relax it intentionally
- The guard is logged and visible in debug so playtesters can confirm it fired
- Exceptions for Tank, Witch, and crescendo events behave correctly
- Automated tests verify the guard across a range of director states
**Priority**: P1
**Layer touched**: AI

### Feature 5.5: Dynamic Horde & Path Variation
**Epic**: Epic 5 — AI Director v1
**Description**: Director-driven variation in horde timing and survivor path choices — including conditional blockers, detours, and environmental gates that change between runs. Keeps replays from feeling identical.
**Done when**:
- Horde timing varies between runs of the same chapter based on director state
- At least one content-driven path variation exists in the sandbox chapter
- Path variations are readable (the player can see which way the director opened)
- Weather or ambient modulation hooks exist even if stubbed for the vertical slice
- The variation system leaves clean room for crescendo and finale triggers
**Priority**: P1
**Layer touched**: AI

---

## Epic 6 — Infected Coordination System (Core Pillar)

### Feature 6.1: Shared Positional Awareness Model
**Epic**: Epic 6 — Infected Coordination System
**Description**: The shared data layer that every infected agent (AI or player) publishes to and reads from — positions, intents, pressure zones, recent deaths. This is the foundation for every coordination cue downstream.
**Done when**:
- Every active infected (AI or player) publishes position and intent to a shared model
- The model is queryable per-zone (who is in this alley, who is flanking)
- Stale entries are pruned on death, despawn, or timeout
- The model performs within budget under a full 4v4 Versus load
- Debug visualization shows the coordination layer in real time
**Priority**: P1
**Layer touched**: AI

### Feature 6.2: Shared Cooldown & Ready-State Awareness
**Epic**: Epic 6 — Infected Coordination System
**Description**: Every special infected knows which teammates are ready-to-attack and which are on cooldown, so AI can stage attacks and player specials can see teammate state without guessing. This is THE solution to L4D2's solo-queue Versus pain.
**Done when**:
- Each special infected publishes its current cooldown and ready state to the shared model
- AI specials weight their actions based on teammate ready state
- Player specials can see teammate ready state via the infected-team HUD
- Ready-state updates propagate with acceptable latency under P2P
- The layer functions identically whether a slot is AI or human
**Priority**: P1
**Layer touched**: Multiple

### Feature 6.3: Ghost Mode & Respawn Window Rules
**Epic**: Epic 6 — Infected Coordination System
**Description**: Player specials enter a ghost state on respawn, can fly and scout for a limited window, and must commit to a body within the timer. The rules around this window define the versus attack rhythm.
**Done when**:
- On respawn, the player enters ghost mode and is invisible to survivors
- The ghost window is approximately 30 seconds before force-spawn
- Ghost movement is fast and free-fly, but body selection respects line-of-sight rules
- Ghost state ends cleanly on commit, despawn, or timer expiry
- The rules apply in both networked Versus and split-screen Versus
**Priority**: P1
**Layer touched**: AI

### Feature 6.4: Line-of-Sight Spawn Restriction Enforcement
**Epic**: Epic 6 — Infected Coordination System
**Description**: A special infected cannot physically spawn in a place where survivors can see them. This is the L4D2 rule that prevents free-kills but is notoriously finicky — this feature owns making it correct and readable.
**Done when**:
- Spawn attempts are rejected if the spawn point is within any survivor's view cone
- Restriction accounts for occlusion, not just raw distance
- Rejected spawns surface feedback to the would-be spawner (ghost player, director)
- The rule applies consistently across all special types
- Debug view shows allowed and disallowed spawn zones in real time
**Priority**: P1
**Layer touched**: AI

### Feature 6.5: Infected-Team Coordination HUD
**Epic**: Epic 6 — Infected Coordination System
**Description**: A HUD layer visible only to the infected team that shows teammate positions, cooldowns, spawn-ready indicators, and survivor pressure zones. The visible expression of the coordination pillar.
**Done when**:
- Infected-team HUD renders teammate positions with intent labels
- Spawn-ready indicators appear for teammates off-cooldown and in valid spawn zones
- Survivor pressure zones (pack density, focus fire) surface on the HUD
- The HUD is invisible to the survivor team under all conditions
- Layout and color follow brand guidelines without overwhelming the screen
**Priority**: P1
**Layer touched**: UI

---

## Epic 7 — Survivor Bot AI & Solo Play

### Feature 7.1: Bot Navigation & Team-Follow
**Epic**: Epic 7 — Survivor Bot AI & Solo Play
**Description**: Survivor bots move through the world correctly — pathing, ledge handling, doors, and critically, staying with the human-led pack without either lagging behind or running ahead. This is the foundation for every other bot behavior.
**Done when**:
- Bots pathfind around static and dynamic obstacles reliably
- Bots handle ledges, vaults, and drops at L4D2 parity
- Bots track the team lead and rally back when separated
- Bots open doors and use interactables on the path to objectives
- Bots do not clump, block human movement, or create traffic jams
**Priority**: P1
**Layer touched**: AI

### Feature 7.2: Bot Combat & Target Selection
**Epic**: Epic 7 — Survivor Bot AI & Solo Play
**Description**: Bots engage common infected and specials with reasonable target priority, firing discipline, and weapon choice. No aimbot-tier accuracy, no wet-noodle incompetence — calibrated to L4D2 parity.
**Done when**:
- Bots prioritize immediate pinning threats over ambient commons
- Bots fire in controlled bursts with L4D2-feel accuracy
- Bots reload during safe windows rather than mid-engagement when avoidable
- Bots use their current weapon sensibly (melee in packs, rifle at range)
- Bots do not blow friendly fire on low-difficulty tiers beyond L4D2 parity
**Priority**: P1
**Layer touched**: AI

### Feature 7.3: Bot Survival & Self-Care
**Epic**: Epic 7 — Survivor Bot AI & Solo Play
**Description**: Bots use medkits, pills, adrenaline, and other consumables to keep themselves alive, and surrender resources to humans in appropriate situations. They must not hoard medkits while humans bleed out.
**Done when**:
- Bots heal themselves when below a tuned health threshold
- Bots use pills and adrenaline tactically under pressure
- Bots give medkits or pills to a lower-health human teammate when asked or contextually
- Bots do not waste heals on full-health teammates
- Bot heal decisions feel at L4D2 parity or better in playtest
**Priority**: P1
**Layer touched**: AI

### Feature 7.4: Bot Rescue & Revive Behavior
**Epic**: Epic 7 — Survivor Bot AI & Solo Play
**Description**: Bots revive downed teammates, break specials off pinned humans, and trigger closet rescues where appropriate. This is the most visible single contribution a bot makes to a run's outcome.
**Done when**:
- Bots prioritize reviving downed teammates under safe conditions
- Bots melee Hunters, Chargers, and Jockeys off pinned humans
- Bots shoot Smoker tongues holding a pulled teammate
- Bots trigger closet rescues when path-viable
- Bot rescues do not stall the pack or open them to easy deaths
**Priority**: P1
**Layer touched**: AI

### Feature 7.5: Special-Threat Recognition
**Epic**: Epic 7 — Survivor Bot AI & Solo Play
**Description**: Bots recognize each special infected type and apply the correct response pattern — not a generic "shoot at it" loop. This is what lifts them above a minimum-viable AI.
**Done when**:
- Bots scatter on Boomer approach and never shoot a Boomer at point-blank range
- Bots kite Tanks with focus fire from a distance
- Bots avoid startling the Witch unintentionally or crown her cleanly
- Bots suppress Spitter acid zones rather than standing in them
- Bots call out specials via dialogue hooks (wired for Epic 11)
**Priority**: P1
**Layer touched**: AI

### Feature 7.6: Solo Campaign Configuration & Always-On Bot Fill
**Epic**: Epic 7 — Survivor Bot AI & Solo Play
**Description**: The campaign-mode rule that empty survivor slots are always filled by bots with no user toggle. Solo play (1 human + 3 bots) is a supported first-class configuration, as are any partial-team fills.
**Done when**:
- Starting a campaign session with fewer than four humans automatically fills the remaining slots with bots
- No user-facing toggle exists for bot fill in campaign (hard rule, L4D2 parity)
- A solo human + 3 bots can complete the sandbox chapter end-to-end
- Partial fills (2 humans + 2 bots, 3 humans + 1 bot) work identically
- The configuration applies to networked campaign and split-screen campaign alike
**Priority**: P1
**Layer touched**: Gameplay

---

## Epic 8 — Local Split-Screen Co-op & Versus

### Feature 8.1: Local Multi-Controller Input Routing
**Epic**: Epic 8 — Local Split-Screen Co-op & Versus
**Description**: The system that detects up to four connected controllers, assigns each to a local player slot, and routes input cleanly per slot. Foundation for every downstream split-screen feature.
**Done when**:
- Up to four controllers can be detected and assigned to player slots
- Each controller's input is routed exclusively to its assigned player
- Input conflicts between controllers and keyboard are resolved cleanly
- Controller hot-plugging works without crashing the session
- A debug overlay shows controller-to-slot mapping at a glance
**Priority**: P1
**Layer touched**: Infra

### Feature 8.2: Split-Screen Camera & Viewport Layout
**Epic**: Epic 8 — Local Split-Screen Co-op & Versus
**Description**: The viewport layout system that supports 2-way, 3-way, and 4-way splits on a single display, with per-player cameras rendering simultaneously. This is where "rough dev harness" turns into "shippable couch play."
**Done when**:
- Two, three, and four player splits render correctly on one display
- Each viewport has its own camera tracking its assigned player
- Viewport aspect ratios degrade gracefully as player count changes
- Per-player HUD elements render inside the correct viewport
- Performance under 4-way split stays within target frame budget
**Priority**: P1
**Layer touched**: UI

### Feature 8.3: Split-Screen Campaign — Dev Harness (Phase A)
**Epic**: Epic 8 — Local Split-Screen Co-op & Versus
**Description**: A rough, internal split-screen campaign mode that lets up to four local players validate co-op mechanics before networking is ready. Always-on bot fill per L4D2 parity — no toggle.
**Done when**:
- Up to four local players can spawn into the sandbox or vertical slice chapter
- Empty survivor slots are filled with bots, no user toggle (hard rule)
- Co-op mechanics (revive, heal-ally, crescendos, specials) all function
- The mode is good enough to exercise gameplay systems but not polished for shipping
- Internal testers can use it to validate features ahead of Epic 9 networking
**Priority**: P1
**Layer touched**: Gameplay

### Feature 8.4: Split-Screen Versus — Flexible Team Configs (Phase A)
**Epic**: Epic 8 — Local Split-Screen Co-op & Versus
**Description**: A rough internal split-screen Versus mode supporting any team layout from 1v3 through 3v1 (hard rule: at least one human per side; no 4v0), with a user-facing bot on/off toggle per team. This is the ONLY place in the game where a bot toggle is exposed to the player.
**Done when**:
- Local players can freely assign themselves to either team at the lobby
- Team configs 1v3, 2v2, and 3v1 all work; 4v0 is explicitly blocked
- A bot on/off toggle is exposed per team — no toggle exists anywhere else in the game
- Player specials use the Epic 6 coordination system even in split-screen
- The mode is good enough to validate Versus mechanics ahead of networked Versus
**Priority**: P1
**Layer touched**: Gameplay

### Feature 8.5: Split-Screen HUD Scaling & Audio Routing (Phase B)
**Epic**: Epic 8 — Local Split-Screen Co-op & Versus
**Description**: The polish layer that makes split-screen feel good to ship — HUD scales correctly inside each viewport, audio is mixed so each player can still hear cues meant for them, and the overall experience reads as a real product feature.
**Done when**:
- HUD scales and remains legible at 1/2, 1/3, and 1/4 viewport sizes
- Positional audio is mixed so each player hears cues relative to their own survivor
- Voice and dialogue cues route to the correct local player
- Subtitles render per-viewport and do not overlap across splits
- Brand-guideline colors and typography survive the viewport compression
**Priority**: P3
**Layer touched**: Multiple

### Feature 8.6: Couch-Play Menu Flow & Drop-In / Drop-Out (Phase B)
**Epic**: Epic 8 — Local Split-Screen Co-op & Versus
**Description**: The menu and session flow that makes split-screen feel couch-native — no Steam friends list wrestling, support for players joining mid-session, and sensible behavior when a controller disconnects.
**Done when**:
- A local lobby menu lets players press-to-join with their controller
- Mid-session drop-in adds a new controller to an available slot without restart
- Drop-out hands the character back to bot control (campaign) or removes them (Versus with toggle respected)
- Session can be started without a Steam lobby for offline couch play
- Pause behavior is local-friendly (does not require everyone to pause)
**Priority**: P3
**Layer touched**: UI

### Feature 8.7: Split-Screen Shippable Polish Pass (Phase B)
**Epic**: Epic 8 — Local Split-Screen Co-op & Versus
**Description**: The final production-quality polish pass that takes split-screen from "works internally" to "legacy differentiator we can put on the store page." Covers edge cases, performance, and the couch-play feel.
**Done when**:
- Split-screen runs at a stable target frame rate under 4-way load
- All edge cases (controller drop, pause, death mid-split) handled gracefully
- Split-screen feature is legible and discoverable from the main menu
- Playtesters rate the split-screen experience as shippable on a 1–5 scale
- Marketing screenshots of split-screen look production-quality
**Priority**: P3
**Layer touched**: Multiple

---

## Epic 9 — Networking, Lobbies & Session Lifecycle (P2P + Steamworks)

### Feature 9.1: Steam Lobby Creation & Browsing
**Epic**: Epic 9 — Networking, Lobbies & Session Lifecycle
**Description**: Players can create a Steam lobby, invite friends, or browse public lobbies and join them. This is the entry point for every networked session.
**Done when**:
- A host can create a public, friends-only, or invite-only lobby
- Friend invites work through the standard Steam overlay
- A lobby browser lists visible public lobbies with basic metadata
- Lobby capacity respects the 8-player session ceiling
- Joining a lobby transitions the player into the pre-session waiting state
**Priority**: P1
**Layer touched**: Networking

### Feature 9.2: P2P Session Transport
**Epic**: Epic 9 — Networking, Lobbies & Session Lifecycle
**Description**: The underlying P2P connection layer that routes gameplay messages between the host and clients, using Steam relay and NAT traversal as needed. Must be stable enough for an 8-player session.
**Done when**:
- Host and clients establish P2P connections and exchange gameplay state reliably
- NAT traversal and Steam relay are used transparently when direct connection fails
- Message throughput and latency meet the target for 8-player sessions
- Connection errors surface to the UI with meaningful feedback
- Debug tooling can inspect per-client connection health
**Priority**: P1
**Layer touched**: Networking

### Feature 9.3: Host / Server Abstraction Layer
**Epic**: Epic 9 — Networking, Lobbies & Session Lifecycle
**Description**: The architectural seam that keeps "the authoritative role" separable from "the host player," so the game can be migrated to dedicated servers post-launch without a core rewrite. Product-level framing, engineering-owned implementation.
**Done when**:
- Authoritative game logic runs through a role abstraction, not a player-identity check
- Swapping the authoritative role between a listen-host and a theoretical dedicated server is architecturally possible
- No gameplay system references "host player" directly for authority decisions
- The abstraction is documented at a product level for post-launch migration planning
- Internal code review confirms the seam is preserved end-to-end
**Priority**: P1
**Layer touched**: Infra

### Feature 9.4: Session Lifecycle & Host Migration / Disconnect Handling
**Epic**: Epic 9 — Networking, Lobbies & Session Lifecycle
**Description**: Everything that happens around joining, leaving, and surviving a mid-session disconnect. The game must not crash when a player leaves, and must handle host loss gracefully even if that means ending the session cleanly.
**Done when**:
- A client disconnecting leaves the session cleanly for everyone else
- A host disconnecting either migrates or ends the session with a clear message — no crashes
- Reconnecting a dropped client is supported within a reasonable window where feasible
- The lobby correctly reflects the current membership at all times
- Edge cases (host drops mid-crescendo, all clients drop) are handled explicitly
**Priority**: P1
**Layer touched**: Networking

### Feature 9.5: Steam Presence & Friend Invites
**Epic**: Epic 9 — Networking, Lobbies & Session Lifecycle
**Description**: Rich presence strings, friend invites, and "join friend's game" behavior — all standard Steam-integrated session features that L4D2 players expect.
**Done when**:
- Steam rich presence reflects current session state (menu, lobby, in-game, mission)
- Friends can see and join via the Steam friends list where the lobby allows
- Accepting an invite routes the player into the correct lobby
- Presence strings are localizable and match brand voice
- Presence updates fire on session state transitions
**Priority**: P1
**Layer touched**: Networking

---

## Epic 10 — Co-Op Campaign — Single Chapter (Vertical Slice)

### Feature 10.1: Authored Chapter Layout & Flow
**Epic**: Epic 10 — Co-Op Campaign — Single Chapter
**Description**: The actual level design and content for the vertical slice chapter — from starting safe room to ending safe room, with landmark wayfinding and paced combat encounters. Not grey-box; this is the demo-able slice.
**Done when**:
- One complete chapter exists with starting and ending safe rooms
- Landmark-driven wayfinding guides players without objective markers
- Verticality and sightline variation support the director's pacing choices
- Chapter length hits the L4D2-feel target for one map
- Content reviewed against brand guideline environment direction (grounded-real, Firewatch grading)
**Priority**: P1
**Layer touched**: Content

### Feature 10.2: Safe Room Start & End Flow
**Epic**: Epic 10 — Co-Op Campaign — Single Chapter
**Description**: The entry safe room where the team gears up and the exit safe room where they catch their breath. Safe rooms are emotionally load-bearing and must feel like recovery moments.
**Done when**:
- Entry safe room contains weapons, heals, and throwables at L4D2-feel tier
- Exit safe room fully heals permanent health and marks chapter complete
- Door open/close behavior, lock states, and audio cues all work
- Safe rooms have correct lighting and ambient audio to read as respite
- Entering a safe room fires stat and campaign progression hooks
**Priority**: P1
**Layer touched**: Content

### Feature 10.3: Crescendo Event Design
**Epic**: Epic 10 — Co-Op Campaign — Single Chapter
**Description**: At least one button-triggered or gauntlet-style crescendo event in the chapter — a designed "hold on / run hard" moment that the director builds pressure into and pays off.
**Done when**:
- At least one crescendo event exists in the chapter with a clear trigger and payoff
- The crescendo is integrated with the director's intensity curve
- Horde wave spawns and resolution are deterministic enough to demo
- The event has diegetic signposting ("this is the thing you push")
- Completion of the crescendo audibly and visibly resolves
**Priority**: P1
**Layer touched**: Content

### Feature 10.4: Chapter Transition & Progression Hooks
**Epic**: Epic 10 — Co-Op Campaign — Single Chapter
**Description**: Reaching the exit safe room transitions the team to a next-chapter stub (for full campaign in Epic 12) and fires completion hooks. Even in the vertical slice, this pipeline must exist.
**Done when**:
- Reaching the exit safe room triggers a chapter-complete state
- A chapter summary screen displays basic stats (time, kills, deaths)
- The transition stub is structured to accept additional chapters in Epic 12
- Completion hooks fire for future persistence and achievements
- The transition is smooth enough to demo without jank
**Priority**: P1
**Layer touched**: Gameplay

### Feature 10.5: Vertical Slice Demo Readiness
**Epic**: Epic 10 — Co-Op Campaign — Single Chapter
**Description**: The integration milestone — four networked players, the authored chapter, the director, specials, bots filling empty slots, dialogue hooked in, and everything playable end-to-end for an internal demo.
**Done when**:
- Four players on separate networked PCs can launch and complete the chapter
- All P1 systems from Epics 1–9 and 11 are integrated and functional in this slice
- Bot fill seamlessly covers missing human slots per Epic 7 rules
- The full run is demo-able to stakeholders without placeholder-art blockers
- A known-issues list exists for anything deferred past the slice
**Priority**: P1
**Layer touched**: Multiple

---

## Epic 11 — Dynamic Dialogue & Survivor Banter

### Feature 11.1: Situation Concept Tagging System
**Epic**: Epic 11 — Dynamic Dialogue & Survivor Banter
**Description**: The gameplay-facing system that publishes "situation concepts" — short tags describing what is happening right now (danger near, hurt, low ammo, saw a Boomer, teammate downed) that the dialogue system can react to.
**Done when**:
- A comprehensive list of situation concepts covers combat, survival, items, relationships
- Gameplay systems publish concepts at the correct moments
- Concepts carry enough context (speaker, target, severity) for line selection
- Concept throttling prevents spam under combat pressure
- Debug overlay shows active concepts in real time
**Priority**: P1
**Layer touched**: Gameplay

### Feature 11.2: Contextual Line Selection Engine
**Epic**: Epic 11 — Dynamic Dialogue & Survivor Banter
**Description**: The Response Rules-style selection engine that turns situation concepts into chosen voice lines, respecting character, state, recency, and relationships. This is what makes banter feel alive instead of canned.
**Done when**:
- The engine picks lines based on concept, speaker, state, and relationships
- Recently-used lines are weighted down to avoid repetition
- Priorities prevent overlapping lines from talking over each other
- Lines can be locked to specific characters for signature moments
- Debug tooling shows which rule fired and why for a given line
**Priority**: P1
**Layer touched**: Gameplay

### Feature 11.3: Survivor Voice Line Authoring & Delivery
**Epic**: Epic 11 — Dynamic Dialogue & Survivor Banter
**Description**: The recorded voice line content per character — covering the full concept set — plus playback, lipsync stubs, and proximity mixing. Brand-voice-faithful, not generic.
**Done when**:
- Each survivor has a voice line set covering the core concept list
- Lines match the brand voice (campy, gallows humor, grounded)
- Playback respects proximity, priority, and speaker identity
- Basic lipsync or mouth animation plays alongside delivery
- A content pipeline exists for iterating on lines without rebuilding code
**Priority**: P1
**Layer touched**: Content

### Feature 11.4: Subtitle & Caption Rendering
**Epic**: Epic 11 — Dynamic Dialogue & Survivor Banter
**Description**: Speaker-tagged subtitles and sound-effect captions, per brand guidelines — always on by default, L4D2-parity accessibility floor. Renders ink on Soot backplate with per-character color coding.
**Done when**:
- Every voice line displays a subtitle with speaker prefix
- Sound-effect captions display for horde, special infected, and crescendo audio
- Subtitles follow brand typography rules (Barlow Medium at specified size)
- Subtitles queue correctly under overlapping dialogue
- Subtitles can be toggled off in settings, but default on
**Priority**: P1
**Layer touched**: UI

### Feature 11.5: Character Relationship & State Memory
**Epic**: Epic 11 — Dynamic Dialogue & Survivor Banter
**Description**: The lightweight memory layer that lets banter evolve — who saved whom, who is out of ammo, who has been downed recently. Creates emergent narrative across a run without cutscenes.
**Done when**:
- Relationship counters track rescues, revives, and friendly-fire incidents per pair
- Banter can reference recent events ("thanks for the save, X")
- State memory resets per campaign run — explicitly no carryover
- The system is lightweight enough to run across a full campaign without leaks
- Debug view shows current relationship scores per pair
**Priority**: P1
**Layer touched**: Gameplay

---

## Epic 12 — Co-Op Campaign — First Full Campaign

### Feature 12.1: Multi-Chapter Campaign Structure
**Epic**: Epic 12 — Co-Op Campaign — First Full Campaign
**Description**: The full campaign shape — a sequence of chapters with connective narrative, consistent environment progression, and a building sense of escalation toward the finale. Not just a list of maps.
**Done when**:
- The first campaign contains four to five chapters with narrative progression
- Environment and mood shift across chapters at brand-guideline quality
- Chapter order and flow are locked and documented
- The campaign reads as a journey, not a map rotation
- Design review confirms pacing across chapters
**Priority**: P1
**Layer touched**: Content

### Feature 12.2: Chapter Content Authoring
**Epic**: Epic 12 — Co-Op Campaign — First Full Campaign
**Description**: The individual chapter levels themselves — each authored, playtested, and polished to the vertical slice's standard. The unit of content delivery for the full campaign.
**Done when**:
- Every chapter plays end-to-end at the same quality bar as the Epic 10 slice
- Each chapter has a unique hook or landmark beat
- Chapter length varies enough to sustain engagement across a full run
- All chapters pass internal playtest at target difficulty
- Art and audio are at shippable quality per brand guidelines
**Priority**: P1
**Layer touched**: Content

### Feature 12.3: Finale Encounter Design
**Epic**: Epic 12 — Co-Op Campaign — First Full Campaign
**Description**: The climactic finale — hold-out, gauntlet, or hybrid pattern — that pays off the whole campaign. Must feature the Tank, sustained pressure, and a rescue payoff.
**Done when**:
- The finale follows one of the defined L4D2 patterns (hold-out / gauntlet / hybrid)
- Tank appears at least once during the finale
- A rescue vehicle or escape point pays off the climax
- Pacing builds and releases in the right rhythm
- Completing the finale fires campaign-complete hooks
**Priority**: P1
**Layer touched**: Content

### Feature 12.4: Director Tuning Across Chapters
**Epic**: Epic 12 — Co-Op Campaign — First Full Campaign
**Description**: Per-chapter director tuning — which specials are locked, what intensity thresholds apply, how crescendos fit. The invisible hand that keeps the campaign from feeling like a noise floor.
**Done when**:
- Each chapter has tuned director parameters reviewed in playtest
- Special lockouts and unlocks are used intentionally for story beats
- Intensity curves vary meaningfully between chapters
- No two chapters feel like the same rhythm
- Director behavior passes the anti-pattern guard across the whole campaign
**Priority**: P1
**Layer touched**: AI

### Feature 12.5: Chapter-to-Chapter Transition & Safe Room Flow
**Epic**: Epic 12 — Co-Op Campaign — First Full Campaign
**Description**: The loading, gear-persistence, and emotional transition between chapters. Players keep their weapons, lose temporary health per L4D2 rules, and read the moment as a breath between acts.
**Done when**:
- Weapons and carried items persist across chapter boundaries per L4D2 rules
- Temporary health behavior between chapters matches L4D2 parity
- Load times between chapters are acceptable for the demo bar
- Safe room art and audio clearly frame the transition
- Transition hooks fire correctly for persistence and dialogue systems
**Priority**: P1
**Layer touched**: Gameplay

### Feature 12.6: Campaign Completion & Credits Flow
**Epic**: Epic 12 — Co-Op Campaign — First Full Campaign
**Description**: Finishing the campaign pays off correctly — rescue cinematic or vehicle departure, end-of-campaign summary, and return to menu. The emotional close of the run.
**Done when**:
- Finishing the finale transitions to a payoff sequence
- A campaign summary screen displays completion stats
- Completion fires persistence hooks (for Epic 17)
- Return to menu flow is smooth
- Credits or stinger reads as earned, not abrupt
**Priority**: P1
**Layer touched**: Content

---

## Epic 13 — Audio & Music System

### Feature 13.1: Director-Driven Music System
**Epic**: Epic 13 — Audio & Music System
**Description**: The dynamic music system that the AI Director drives — tension beds, intensity stingers, crescendo swells, rest-period calm. Music is a voice of the director, not a playlist.
**Done when**:
- Music changes based on director intensity phase
- Stingers fire on special infected spawn, crescendo start, and finale beats
- Rest-phase music allows breathing room and dialogue legibility
- Music avoids L4D2's rare overlap issues (no stuck loops, no missed cues)
- Content pipeline supports iterating on music beds without code changes
**Priority**: P1
**Layer touched**: Audio

### Feature 13.2: 3D Positional Combat Audio
**Epic**: Epic 13 — Audio & Music System
**Description**: Positional audio for all combat events — weapon fire, impacts, common infected approach, special infected calls — so survivors can react to threats they cannot see yet.
**Done when**:
- Weapon and impact audio is positional with readable direction and distance
- Special infected approach audio can be located by ear from off-screen
- Horde audio communicates density and direction
- Audio mix supports headphones and speakers at L4D2 parity
- No persistent positional audio gets orphaned on death or despawn
**Priority**: P1
**Layer touched**: Audio

### Feature 13.3: Special Infected Audio Signatures
**Epic**: Epic 13 — Audio & Music System
**Description**: The unique audio identity per special — Boomer belch, Smoker cough, Hunter growl, Witch cry, Tank roar — that teaches players to fear specific sounds. L4D2-iconic by design.
**Done when**:
- Each special has a unique approach, alert, and attack audio signature
- Audio signatures are distinct enough that a player can name the special from sound alone
- Signatures scale correctly with distance and occlusion
- Signatures match the brand's campy-horror tone
- Audio cues are synchronized with AI ability events
**Priority**: P1
**Layer touched**: Audio

### Feature 13.4: Horde & Environmental Ambience
**Epic**: Epic 13 — Audio & Music System
**Description**: The background layer — distant horde, wind, environmental groans, scripted scares — that makes the world feel dangerous even in quiet moments. Essential for L4D2 atmosphere.
**Done when**:
- Ambient horde audio plays at varying distance and intensity
- Environmental audio matches the chapter's visual mood
- Scripted audio scares can be placed by level designers
- Ambience respects director pacing (quieter in rest, louder in build)
- No ambient layer drowns out dialogue or combat audio
**Priority**: P1
**Layer touched**: Audio

### Feature 13.5: Voice Chat Passthrough
**Epic**: Epic 13 — Audio & Music System
**Description**: Steam voice chat routed through the game audio mix, so teammates can hear each other at reasonable levels relative to gameplay. No custom voice stack at launch.
**Done when**:
- Steam voice chat is audible in-game at a tuned mix level
- Voice volume can be adjusted independently from other audio
- Voice chat mutes and per-player controls work
- Voice chat latency is acceptable for 8-player sessions
- Voice chat gracefully handles disconnects and rejoins
**Priority**: P1
**Layer touched**: Audio

---

## Epic 14 — Versus Mode — Core Loop

### Feature 14.1: 4v4 Match Structure & Alternating Sides
**Epic**: Epic 14 — Versus Mode — Core Loop
**Description**: The Versus round structure — two teams of four, each team plays once as survivors and once as infected, scores tallied, winner declared. L4D2-parity flow.
**Done when**:
- A Versus match consists of both teams playing the same chapter on both sides
- Side-swap between rounds is smooth and handled by the session flow
- Match wins and losses are declared based on total score across rounds
- Chapter reset between rounds does not leak state
- Rounds run cleanly over the Epic 9 networking layer
**Priority**: P2
**Layer touched**: Gameplay

### Feature 14.2: Versus Scoring System
**Epic**: Epic 14 — Versus Mode — Core Loop
**Description**: Score calculated from survivor distance traveled and health lost, per L4D2 rules. Transparent enough that players trust the outcome.
**Done when**:
- Survivor distance along the chapter path is measured and scored
- Health loss reduces score at correct L4D2-feel rates
- Team score is aggregated and visible at round end
- Edge cases (wipe before halfway, no incaps) produce sensible scores
- Scoring formula is tunable without code changes
**Priority**: P2
**Layer touched**: Gameplay

### Feature 14.3: Tank Handoff Rules
**Epic**: Epic 14 — Versus Mode — Core Loop
**Description**: How the Tank gets assigned to a human infected player, and what happens when the Tank player disconnects or underperforms. L4D2's handoff rules are the starting point, not the ceiling.
**Done when**:
- Tank can be assigned to a human infected player on spawn
- Handoff rules exist for disconnect, idle, or underperformance cases
- Handoff timing does not leave the Tank unplayed or unfairly swapped
- Handoff is visible to the infected team via HUD cues
- Handoff behaves correctly across the coordination system (Epic 6)
**Priority**: P2
**Layer touched**: Gameplay

### Feature 14.4: Species Selection & Restriction
**Epic**: Epic 14 — Versus Mode — Core Loop
**Description**: Infected players choose or are assigned a special species on respawn, with L4D2-parity restrictions preventing stacking (no 4 Hunters at once). Preserves rock-paper-scissors balance.
**Done when**:
- Infected players can select from available species on respawn
- Species restrictions prevent illegal stacking
- Restrictions respect the anti-pattern guard on pinning specials
- Selection UI is clear and responds to teammate picks in real time
- Assignment falls back to a sensible default if the player does not pick
**Priority**: P2
**Layer touched**: Gameplay

### Feature 14.5: Networked Versus Bot Fill (L4D2 Parity)
**Epic**: Epic 14 — Versus Mode — Core Loop
**Description**: Empty slots in networked Versus are filled with bots on both sides, matching L4D2 default behavior. This is NOT user-toggleable — the only bot toggle in the game is in split-screen Versus (Epic 8).
**Done when**:
- Empty survivor slots are auto-filled with survivor bots (Epic 7)
- Empty infected slots are auto-filled with AI special infected (Epic 4) under the coordination system
- No user-facing toggle exists for bot fill in networked Versus
- Bot behavior parity matches L4D2's solo-queue Versus baseline
- The fill rule applies consistently across match start, mid-match drops, and reconnects
**Priority**: P2
**Layer touched**: Gameplay

### Feature 14.6: End-of-Round Summary & Side-Swap Flow
**Epic**: Epic 14 — Versus Mode — Core Loop
**Description**: The between-rounds screen that shows scores, swaps sides, and transitions to the next round. A clean moment for players to catch their breath.
**Done when**:
- End-of-round screen displays score breakdown by team and survivor
- Side-swap animation and flow read clearly
- Players ready-up for the next round without confusion
- Disconnects during the summary are handled cleanly
- Match end correctly transitions to the results screen
**Priority**: P2
**Layer touched**: UI

---

## Epic 15 — Versus Mode — Competitive Polish

### Feature 15.1: Ghost Mode UX
**Epic**: Epic 15 — Versus Mode — Competitive Polish
**Description**: The player-facing side of the ghost respawn state — free-fly camera, scouting affordances, spawn-eligibility visualization, and the commit flow. Tuned for competitive legibility.
**Done when**:
- Ghost state is visually distinct from live infected state
- Ghost controls support fast scouting without breaking line-of-sight rules
- The 30-second window is clearly visualized to the player
- Commit-to-body flow is readable and responsive
- Force-spawn on timer expiry is fair and predictable
**Priority**: P2
**Layer touched**: UI

### Feature 15.2: Spawn-Ready Indicators & Cooldown Visibility
**Epic**: Epic 15 — Versus Mode — Competitive Polish
**Description**: HUD elements that show teammate readiness and cooldowns, driven by the Epic 6 coordination system. Polishes the core pillar into something players can actually use under pressure.
**Done when**:
- Teammate cooldowns are visible on the infected HUD with readable timers
- Spawn-ready indicators surface when a teammate can legally spawn and attack
- Indicators are glanceable under combat pressure
- Visual design honors brand guidelines (sharp edges, infection green accents)
- Indicators are hidden from the survivor team under all conditions
**Priority**: P2
**Layer touched**: UI

### Feature 15.3: Competitive Tuning Pass
**Epic**: Epic 15 — Versus Mode — Competitive Polish
**Description**: The balance sweep that takes Versus from "works" to "fair enough for a tournament." Special infected damage, cooldowns, spawn rules, and scoring all reviewed against internal playtest data.
**Done when**:
- All eight specials reviewed for competitive damage and cooldown balance
- Scoring formula adjusted based on playtest outliers
- Spawn rules hardened against exploits found in internal play
- Tuning changes are documented and reversible
- An internal Versus tournament plays cleanly under the tuned numbers
**Priority**: P2
**Layer touched**: Gameplay

### Feature 15.4: Spectator / Dead-State View
**Epic**: Epic 15 — Versus Mode — Competitive Polish
**Description**: What dead players see between respawns — teammate cameras, tactical view, or mix. Makes downtime engaging instead of punishing.
**Done when**:
- Dead or waiting players can spectate teammates cleanly
- Spectator view respects the coordination HUD on the infected side
- Spectator view does not leak information to the other team
- Camera transitions are smooth
- Rejoining play from spectator is immediate and correct
**Priority**: P2
**Layer touched**: UI

### Feature 15.5: Versus HUD Legibility Pass
**Epic**: Epic 15 — Versus Mode — Competitive Polish
**Description**: The whole-HUD polish pass specifically for Versus — making sure every coordination cue, cooldown, timer, and team indicator is legible under pressure. The visible payoff of the core pillar.
**Done when**:
- All Versus HUD elements reviewed against brand guidelines
- Playtesters on the infected side report cues are legible under pressure
- No HUD element overlaps or conflicts under 4v4 density
- Color coding is consistent with brand palette roles
- HUD reads cleanly on both 16:9 and 21:9
**Priority**: P2
**Layer touched**: UI

---

## Epic 16 — Hostile Human Factions (Campaign)

### Feature 16.1: Human Faction AI Base Behavior
**Epic**: Epic 16 — Hostile Human Factions
**Description**: The AI framework for human antagonists — cover use, flanking, suppressing fire, wounded retreat, squad coordination. Distinct from infected AI because humans are tactical, not desperate.
**Done when**:
- Human AI uses cover intelligently and rotates between positions
- Flanking and suppressing fire behaviors are distinct from common infected rushes
- Wounded humans retreat to cover or fall back rather than charging
- Squad coordination produces readable tactical moments
- Human AI performs within budget alongside infected AI
**Priority**: P2
**Layer touched**: AI

### Feature 16.2: Scripted Human Encounter Beats
**Epic**: Epic 16 — Hostile Human Factions
**Description**: Authored, scripted human encounters placed deliberately in specific campaign chapters — NOT procedural, NOT director-spawned. Think Walking Dead's Terminus and Woodbury arcs, not random bandit ambushes.
**Done when**:
- At least two scripted human encounters exist in the full campaign
- Each encounter has a defined staging, trigger, and outcome
- Encounters fit the chapter's narrative beat
- Encounters are reviewable and tunable by content authors
- No procedural or director-driven human spawns exist anywhere in the game
**Priority**: P2
**Layer touched**: Content

### Feature 16.3: Firefight-to-Horde Escalation Rule
**Epic**: Epic 16 — Hostile Human Factions
**Description**: The defining feature of the human-antagonist pillar — the noise from a human firefight audibly attracts a zombie horde, turning any human encounter into a three-way disaster. Emergent chaos from authored setups.
**Done when**:
- Sustained gunfire during a human encounter raises a noise meter
- Crossing the noise threshold triggers a horde wave
- The escalation is visible to the player through audio and environmental cues
- The horde wave is composed and paced by the director
- The escalation is the default behavior of human encounters, not an opt-in
**Priority**: P2
**Layer touched**: Gameplay

### Feature 16.4: Human vs Survivor Visual & Silhouette Differentiation
**Epic**: Epic 16 — Hostile Human Factions
**Description**: Humans must be instantly distinguishable from survivors at combat range — silhouette, clothing, color, lighting, and staging. This is a player-safety requirement to prevent friendly fire confusion.
**Done when**:
- Human antagonists have distinct silhouettes from the four survivors at combat range
- Human faction color palette matches brand guidelines (Human Hostile Red + ash)
- Staging and lighting treat humans as an "intrusion" into the survivor color space
- Playtesters do not mistake humans for teammates during combat
- Human markers remain legible through the B&W incap filter
**Priority**: P2
**Layer touched**: Content

### Feature 16.5: Human Faction Dialogue & Vocal Barks
**Epic**: Epic 16 — Hostile Human Factions
**Description**: Combat barks, orders, and ambient chatter for human antagonists — "flanking left," "he's reloading," "pull back" — that communicate tactical intent to the player through audio.
**Done when**:
- Human AI publishes tactical intent via vocal barks at correct moments
- Barks are positional and communicate flanking, reload, retreat
- Bark content fits the brand tone (grounded, not cartoonish)
- Barks do not overlap or spam under combat pressure
- Subtitle captions exist for all barks
**Priority**: P2
**Layer touched**: Content

### Feature 16.6: Versus Mode Exclusion Enforcement
**Epic**: Epic 16 — Hostile Human Factions
**Description**: A hard rule that human antagonists never appear in Versus mode under any configuration. Enforced at the content and systems level so a future bug or content drop cannot accidentally introduce humans into Versus.
**Done when**:
- Versus maps reuse campaign geometry without human encounter triggers
- Human spawn logic checks session mode and refuses to spawn in Versus
- Content pipeline flags any human encounter placed in a Versus-eligible chapter
- Documentation codifies "humans are campaign-only" as a permanent rule
- Internal review confirms no Versus code path can spawn humans
**Priority**: P2
**Layer touched**: Gameplay

---

## Epic 17 — Account Persistence, Achievements & Cosmetics

### Feature 17.1: Steam Achievements Integration
**Epic**: Epic 17 — Account Persistence, Achievements & Cosmetics
**Description**: Full Steam achievement support — a curated list of achievements wired to gameplay events and unlocked through the standard Steam flow. L4D2 parity as the bar.
**Done when**:
- An authored achievement list exists at L4D2-parity quality and quantity
- Gameplay events correctly fire achievement unlocks
- Achievements appear in the Steam overlay when unlocked
- Duplicate unlock attempts are handled gracefully
- Achievement list is reviewable in-game
**Priority**: P2
**Layer touched**: Infra

### Feature 17.2: Steam Stats Tracking
**Epic**: Epic 17 — Account Persistence, Achievements & Cosmetics
**Description**: Per-account gameplay stats — total kills, campaigns completed, Versus wins, favorite survivor, etc. — stored through Steam stats and displayed in a profile screen.
**Done when**:
- A defined stat list is wired to gameplay events
- Stats sync correctly to Steam and persist across sessions
- An in-game profile view displays current stat totals
- Edge cases (offline play, session crash) do not corrupt stats
- No stat affects in-match gameplay — cosmetic display only
**Priority**: P2
**Layer touched**: Infra

### Feature 17.3: Cosmetic Unlock System
**Epic**: Epic 17 — Account Persistence, Achievements & Cosmetics
**Description**: Character skins, weapon skins, and name tags that unlock on achievement or completion triggers. This is the ceiling of meta-progression — nothing that affects gameplay stats or balance.
**Done when**:
- A catalog of unlockable cosmetics exists with unlock triggers defined
- Unlock triggers fire correctly and persist per account
- A cosmetic selection UI lets players equip unlocked items
- Cosmetics have zero gameplay effect — purely visual
- The system architecturally blocks any stat-affecting unlock from being added
**Priority**: P2
**Layer touched**: Infra

### Feature 17.4: Campaign Completion Flags
**Epic**: Epic 17 — Account Persistence, Achievements & Cosmetics
**Description**: Persistent flags tracking which campaigns and chapters the player has completed, including difficulty tier. Used for achievement gating and cosmetic unlocks.
**Done when**:
- Completion flags are tracked per campaign and per difficulty
- Flags persist across sessions via Steam Cloud
- Main menu surfaces the player's completion state
- Flags support future campaign content without schema breaks
- Completion state cannot be manipulated to affect in-match play
**Priority**: P2
**Layer touched**: Infra

### Feature 17.5: Persistence Anti-Pattern Enforcement
**Epic**: Epic 17 — Account Persistence, Achievements & Cosmetics
**Description**: The hard architectural rule that no persistent state affects gameplay balance or loadout between runs. Must be enforced, documented, and visible in code review — the Back 4 Blood anti-pattern door stays closed.
**Done when**:
- A documented allowlist defines what can persist (stats, cosmetics, flags)
- Any new persistence field must justify membership in the allowlist
- Code structure prevents a cosmetic unlock from affecting weapon stats
- Review checklist explicitly calls out the anti-pattern at persistence touchpoints
- No stored field can modify in-match gameplay under any configuration
**Priority**: P2
**Layer touched**: Infra

---

## Epic 18 — UI, Settings, Input & L4D2-Parity Accessibility

### Feature 18.1: Main Menu & Front-End Flow
**Epic**: Epic 18 — UI, Settings, Input & L4D2-Parity Accessibility
**Description**: The main menu, mode selection, lobby entry, and front-end flow — styled to brand guidelines and built to route players into any supported mode quickly.
**Done when**:
- Main menu offers Campaign, Versus, Split-Screen, Options, and Quit
- Each entry routes into the correct mode or sub-menu cleanly
- Menu visual style matches brand guidelines (rust/ink/soot palette, Oswald headings)
- Menu supports KB/M and controller navigation equally
- Loading transitions are smooth and on-brand
**Priority**: P2
**Layer touched**: UI

### Feature 18.2: In-Game HUD Layout
**Epic**: Epic 18 — UI, Settings, Input & L4D2-Parity Accessibility
**Description**: The production HUD — health, roster, ammo, throwable slot, heal slot, objective cues — laid out L4D2-style and styled per brand guidelines.
**Done when**:
- HUD matches L4D2 placement conventions (health bottom-left, ammo bottom-right)
- All slots and status elements are legible at target resolutions
- HUD follows brand typography, color, and corner-radius rules
- HUD remains legible under combat density and damage flashes
- Per-element visibility is consistent across campaign and networked Versus
**Priority**: P2
**Layer touched**: UI

### Feature 18.3: Options & Settings Menu
**Epic**: Epic 18 — UI, Settings, Input & L4D2-Parity Accessibility
**Description**: The full settings surface — graphics, audio, gameplay, controls, accessibility — with sensible defaults and per-category organization. L4D2-parity scope, no more.
**Done when**:
- Graphics settings expose resolution, window mode, and quality presets
- Audio settings expose category mixers (music, SFX, dialogue, voice)
- Gameplay settings expose difficulty, subtitles, and gameplay toggles
- Controls settings expose KB/M and controller rebinding
- Settings persist across sessions via Steam Cloud
**Priority**: P2
**Layer touched**: UI

### Feature 18.4: Key Rebinding & Controller Support
**Epic**: Epic 18 — UI, Settings, Input & L4D2-Parity Accessibility
**Description**: Full input rebinding for KB/M and controller, with an Xbox layout reference for controller prompts. Unbound keys, conflicts, and reset-to-default all handled.
**Done when**:
- Every core action can be rebound via the settings menu
- Conflict detection surfaces warnings without blocking the player
- A reset-to-default button restores the original bindings
- Controller prompts follow the Xbox layout reference
- Rebindings persist across sessions
**Priority**: P2
**Layer touched**: UI

### Feature 18.5: Difficulty Selector (L4D2 Parity)
**Epic**: Epic 18 — UI, Settings, Input & L4D2-Parity Accessibility
**Description**: L4D2's standard difficulty tiers (Easy / Normal / Advanced / Expert) with tuning pass per tier. No tier below Easy — scope is strictly L4D2 parity.
**Done when**:
- Four difficulty tiers match L4D2's nominal difficulty curve
- Each tier has tuned damage, special frequency, and friendly-fire values
- The host's difficulty choice applies to all players in the session
- Difficulty is visible on the session screen
- Tier choice is remembered as a session default
**Priority**: P2
**Layer touched**: Gameplay

### Feature 18.6: Subtitles, Captions & L4D2-Parity Accessibility
**Epic**: Epic 18 — UI, Settings, Input & L4D2-Parity Accessibility
**Description**: The accessibility floor — subtitles with speaker tags, sound-effect captions, and the difficulty selector. Everything else (colorblind modes, aim assist tuning, motion sickness) is explicitly deferred post-MVP.
**Done when**:
- Subtitles follow brand typography and speaker-prefix rules
- Sound-effect captions fire for horde, special infected, and crescendos
- Subtitles and captions are enabled by default
- All launch-scope accessibility features are reviewable in settings
- Post-MVP accessibility scope is documented but not implemented
**Priority**: P2
**Layer touched**: UI

---

## Epic 19 — Additional Campaign Content

### Feature 19.1: Second Campaign Authoring
**Epic**: Epic 19 — Additional Campaign Content
**Description**: A second full campaign at the same content and polish quality as the Epic 12 baseline. Different environment palette, different story arc, reuses all systems.
**Done when**:
- A second full campaign plays end-to-end at Epic 12 quality
- Environment and mood are visibly distinct from the first campaign
- Chapter count and length are at launch-parity
- Director tuning is per-chapter reviewed
- All systems (dialogue, audio, specials, humans) integrated
**Priority**: P3
**Layer touched**: Content

### Feature 19.2: Third Campaign Authoring
**Epic**: Epic 19 — Additional Campaign Content
**Description**: A third full campaign at the same quality bar. Same requirements as the second, different content.
**Done when**:
- A third full campaign plays end-to-end at Epic 12 quality
- Environment and mood are visibly distinct from the first two campaigns
- Chapter count and length are at launch-parity
- Director tuning is per-chapter reviewed
- All systems integrated
**Priority**: P3
**Layer touched**: Content

### Feature 19.3: Campaign Selection & Rotation
**Epic**: Epic 19 — Additional Campaign Content
**Description**: The front-end flow to pick between shipping campaigns, with surfaced completion state per campaign. Must scale cleanly if more campaigns are added post-launch.
**Done when**:
- Main menu campaign selection lists all shipping campaigns with art
- Completion state displays per campaign and per difficulty
- Selection flow supports more than three campaigns without redesign
- Each campaign can be launched independently into a lobby
- Campaign art follows brand guidelines
**Priority**: P3
**Layer touched**: UI

---

## Epic 20 — Build, Release & Steam Depot

### Feature 20.1: Steam Depot & Release Channel Setup
**Epic**: Epic 20 — Build, Release & Steam Depot
**Description**: The Steam partner configuration — depot, branches, release candidate channel, and beta branch. Required for shipping and for external playtests.
**Done when**:
- Steam app, depot, and branches are configured
- A beta branch and a default branch exist
- Release candidate builds can be pushed to the beta branch
- Branch access can be gated by password
- Uploads are repeatable from a documented process
**Priority**: P2
**Layer touched**: Infra

### Feature 20.2: Internal Build Pipeline
**Epic**: Epic 20 — Build, Release & Steam Depot
**Description**: A repeatable internal build pipeline producing test-ready builds with correct version stamping and minimal manual steps. Engineering-owned, product-level framed.
**Done when**:
- Building a release candidate is a repeatable process
- Builds carry a version stamp visible in-game
- Build outputs are archived for rollback
- Smoke tests gate bad builds from promotion
- Pipeline runs without requiring a live operator at each step
**Priority**: P2
**Layer touched**: Infra

### Feature 20.3: Crash & Error Handling Baseline
**Epic**: Epic 20 — Build, Release & Steam Depot
**Description**: The baseline crash handling — graceful crash screens, error logs saved locally, and enough diagnostic context for a developer to triage without a live debug session.
**Done when**:
- Crashes produce a graceful exit and a saved log
- Error logs contain enough context to triage common failures
- Critical errors do not corrupt save or Steam Cloud state
- Players can be guided to attach logs to bug reports
- Crash handling is enabled in retail-configuration builds
**Priority**: P2
**Layer touched**: Infra

### Feature 20.4: Steam Store Page Content
**Epic**: Epic 20 — Build, Release & Steam Depot
**Description**: The Steam store page copy, screenshots, trailer, and feature list — all brand-aligned and legally reviewed. The game's first impression to every non-wishlisted buyer.
**Done when**:
- Store page copy matches brand voice and marketing examples
- Screenshots and trailer meet brand art direction
- Feature list accurately reflects the shipped game scope
- Legal and ESRB disclaimers are in place
- Page passes Steam partner review for launch
**Priority**: P2
**Layer touched**: Content

### Feature 20.5: Launch Readiness Checklist
**Epic**: Epic 20 — Build, Release & Steam Depot
**Description**: The gated release-day checklist covering Steam build, store page, achievements, depots, crash handling, and playtest sign-off. Single source of truth for "are we ready to ship."
**Done when**:
- A launch readiness checklist is authored and reviewed
- Every item on the list has a named owner
- All items are gated before the release candidate is promoted
- Checklist is versioned for re-use on post-launch patches
- Launch-day rollback plan is documented
**Priority**: P2
**Layer touched**: Infra

---

## Assumptions Made (Features Pass)

Items decided about feature boundaries during this pass that warrant user review before the Stories pass:

1. **Feature count: 106 across 20 epics.** Every epic has between 3 and 7 features. Epic 8 (Split-Screen) has 7 because it covers both campaign and Versus across two phases; Epic 19 (Additional Campaigns) has only 3 because the natural unit is "one more authored campaign" and padding it further would be artificial.

2. **Bot policy honored strictly.** The bot on/off toggle appears only in Feature 8.4 (Split-Screen Versus). No campaign feature anywhere in Epics 7, 8, 10, 11, 12, 14 exposes a toggle. Networked Versus bot fill (Feature 14.5) explicitly calls out "no user toggle."

3. **Hostile humans sit entirely in Epic 16** and are NOT referenced as spawn logic in any other epic. Feature 16.6 enforces this as a hard rule, including at the content pipeline level.

4. **Sandbox Test Map is Feature 1.6.** It is internal-only and not meant to ship — called out explicitly so it isn't confused with shippable content. It is load-bearing for every other P1 epic's development workflow.

5. **Host/Server Abstraction is Feature 9.3** — framed at product level, not as a specific library choice. This preserves the post-launch dedicated-server migration path without naming any engine-side tech.

6. **Dynamic Dialogue has its own 5-feature epic (Epic 11)** with concept tagging, line selection, voice line content, subtitles, and relationship memory as separate features. This is the Back 4 Blood cautionary structure — if banter is built as a single monolithic feature it will feel generic.

7. **Versus polish is split across two epics** (14 core loop + 15 competitive polish). Features 15.3 (tuning pass) and 15.5 (HUD legibility) are the "earns the marketing claim" payoff of the coordination pillar.

8. **Dev harness vs shippable polish in Epic 8.** Features 8.1–8.4 are P1 (dev harness phase), Features 8.5–8.7 are P3 (shippable polish phase). This matches the epic's split priority.

9. **Accessibility is deliberately contained to Feature 18.6** and scoped strictly to L4D2 parity. Any expansion would need a new feature and a user conversation.

10. **No localization feature.** English-only launch is assumed. If localization is in scope, a full feature (likely in Epic 18 or Epic 20) must be added.

11. **No formal tutorial feature.** Diegetic onboarding through the first safe room and Epic 11 dialogue is assumed sufficient. If a formal tutorial is wanted, it becomes a new feature in Epic 10 or Epic 12.

12. **Feature 14.5 (Networked Versus bot fill) is deliberately minimal** — it references Epics 4 and 7 rather than re-specifying bot behavior. The actual bot intelligence lives in those epics.

13. **Epic 19 has only 3 features** which is at the minimum bound. This epic is close to "too small to justify standalone" — if the user wants to fold additional campaigns into Epic 12 as post-MVP content, it's a reasonable alternative.

14. **Feature 20.4 (Steam Store Page Content)** is inside the release epic rather than a separate marketing epic. Flag if marketing and release should be split.

15. **Witch crown / skill-kill is inside Feature 4.4 (Boss Specials)** rather than being its own feature. If the user wants it called out as a signature skill moment, it can be lifted out.
