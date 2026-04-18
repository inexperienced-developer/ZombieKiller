# Race for the Cure — Requirements Backlog (Epics Pass)

**Status:** Epics pass — Features, Stories, and Tasks will be generated in a second pass after user approval.

## Design Principle — "More is better in the hands of the player"

The user's guiding philosophy for player flexibility: give players more options, not fewer. This shows up concretely in the split-screen Versus rules (flexible 1v3 / 2v2 / 3v1 team configs) and in the bot toggle carve-out for split-screen Versus. It does NOT mean adding hypothetical configurability everywhere — campaign stays true to L4D2 form.

## Bots — Policy Summary

- **Campaign (networked or split-screen)**: L4D2 parity. Empty survivor slots are **always** filled with survivor bots. No toggle. This is a hard rule — campaign experience must be true to L4D2 form regardless of player count.
- **Networked Versus**: L4D2 parity. Default-on bot fill for empty slots, matching L4D2's behavior.
- **Split-screen Versus**: The **only** place with a user-facing bot on/off toggle. Players can freely run 1v1, 2v2, 3v1, 4v0 (with all bots on the opposing side) or no bots at all. Max 4 local players total, freely assignable to either team.

## Feature Scope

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
- Boomer (area denial + horde call)
- Smoker (separation via tongue pull)
- Hunter (high-skill pounce)
- Charger (momentum break + carry)
- Spitter (zoning acid)
- Jockey (chaos ride)
- Witch (mercy-kill teacher)
- Tank (finale boss)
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
- Shared positional awareness between AI and player specials
- Shared cooldown awareness / ready-state
- Ghost mode and 30s respawn window for player specials
- Spawn-ready indicators visible only to the infected team
- Teammate position and intent HUD for infected team
- Coordination-aware director spawn decisions

### Survivor Bot AI & Solo Play
- Survivor bot navigation (pathing, ledge handling, team-follow)
- Survivor bot combat (target selection, firing discipline, ammo use)
- Survivor bot survival (heal self, heal others, revive teammates, use pills/adrenaline)
- Special-infected threat recognition and response (shoot Smoker tongue, melee Hunter off teammate, etc.)
- Team-follow and lead-player awareness (stay with pack, rally back if split)
- Always-on bot fill for empty survivor slots in campaign (no toggle)
- Solo campaign play (1 human + 3 bots) is a first-class supported configuration
- Partial team fill (e.g., 2 humans + 2 bots) in any networked or split-screen campaign
- Bot behavior parity with L4D2 — should not feel notably worse than L4D2's bots

### Local Multiplayer (Split-Screen, Campaign + Versus)
- 4-player local split-screen on one PC with up to 4 controllers
- **Campaign split-screen**: Bots always fill empty survivor slots (L4D2 parity, no toggle)
- **Versus split-screen**: Flexible team configs (1v3, 2v2, 3v1, 4v0). Bot on/off toggle per team. Max 4 total local players, team assignment is freely chosen at the lobby.
- Rough prototype as an internal dev testing harness (ahead of networking)
- Shippable polish pass as a legacy differentiator (post-MVP)
- Split-screen HUD scaling and per-player camera/audio routing
- Controller detection, join/leave, and drop-in/drop-out handling
- Couch-play friendly menu flow (lobby without Steam)

### Dynamic Dialogue System
- Situation concept tags (danger, hurt, special recognition, relationships, item calls)
- Response Rules-style contextual banter selection
- Survivor voice lines recorded per character
- Speaker-tagged subtitles with sound-effect captions

### Campaign Mode
- Single playable chapter (vertical slice)
- Crescendo event pattern (button / trigger → horde wave → payoff)
- Finale patterns (hold-out, gauntlet, hybrid)
- Chapter → safe room → next chapter transition
- Full multi-chapter campaign (first shippable campaign)
- Additional campaigns for variety (post-MVP)

### Hostile Human Factions (NEW pillar)
- Human raider / bandit AI (cover use, flanking, wounded retreat)
- Scripted human encounter beats woven into campaign chapters
- Firefight-escalation rule (human combat noise calls zombie hordes)
- Visual and silhouette differentiation from survivors (anti-friendly-fire read)
- Human faction dialogue / vocal barks
- Human antagonists explicitly excluded from Versus mode

### Versus Mode
- 4v4 core loop with alternating sides per round
- Scoring by survivor distance and health lost
- Tank handoff / assignment rules
- Species restriction on spawn selection
- Versus-only HUD cues for infected coordination
- End-of-round summary and side-swap flow
- L4D2-parity bot fill for empty slots in networked Versus (default-on, not a toggle)

### Maps & Level Design
- Test / sandbox map for systems work
- Landmark-driven wayfinding and environmental signposting
- Verticality and crescendo stage design
- Safe room blockouts at chapter boundaries
- Grounded-real environment art pass (diners, suburbs, highways)

### Audio & Music
- Director-driven musical stingers and tension beds
- 3D positional combat audio
- Horde / special infected audio cues (approach, alert, attack)
- Voice chat passthrough support

### Networking & Session
- P2P session host/join lifecycle
- Steam lobbies, friend invites, and matchmaking
- Host migration behavior or graceful disconnect handling
- Session size ceiling of 8 players
- Host/server abstraction that preserves post-launch dedicated-server migration

### Persistence & Meta
- Steam achievements
- Steam stats (kills, campaigns completed, versus wins, etc.)
- Cosmetic unlocks (character skins, weapon skins, name tags)
- Campaign completion flags
- Hard boundary against in-campaign progression carryover

### UI, Settings & Accessibility (L4D2 parity)
- Main menu, lobby, pause, end-of-round, and settings screens
- HUD (health, roster, ammo, throwable/heal slots, subtitles)
- Key rebinding for KB/M and controller
- Difficulty selector (L4D2-parity tiers)
- Subtitles with speaker tags and sound-effect captions

### Build, Test & Live
- Internal playtest build pipeline
- Crash and error handling baseline
- Debug / cheat console for internal testing
- Steam depot and release channel setup

---

## Epic Summary

| # | Epic | Goal (1 sentence) | Playable/Shippable when | Dependencies | Priority | Notes |
|---|------|-------------------|-------------------------|--------------|----------|-------|
| 1 | Core Survivor Gameplay Slice | One survivor can move, shoot, reload, swap weapons, take damage, heal, incap, and die on a test map. | A single player can run around a sandbox map, engage targets, and die in a readable loop with placeholder art. | None | P1 | Foundation epic. Everything else assumes this. Placeholder character and weapons acceptable. |
| 2 | Common Infected & Horde Foundations | Common infected spawn, pathfind, climb, attack, and die, and a horde event can be triggered on the test map. | Tester can trigger a horde on the sandbox map and fight it off or be overwhelmed with correct pacing and ragdoll feedback. | Epic 1 | P1 | Establishes the zombie-shooter feel end-to-end before specials. |
| 3 | Health, Incap, Revive & Permadeath Spiral | All survivor survival systems (two-bar health, incap, B&W, closet rescue, defib, pills, adrenaline, medkit) are implemented. | A local or co-op test team can experience the full L4D2 downed-spiral loop and recover or permadeath on the sandbox map. | Epic 1, Epic 2 | P1 | Load-bearing for the emotional read of every combat encounter. |
| 4 | Special Infected Roster (AI) | Boomer, Smoker, Hunter, Charger, Spitter, Jockey, Witch, and Tank exist as AI specials with signature abilities and recovery windows. | Director can spawn any special into the sandbox and it behaves correctly; rock-paper-scissors pressure reads for testers. | Epic 1, Epic 2, Epic 3 | P1 | AI-controlled first; player-controlled variant lives in the Versus epics. |
| 5 | AI Director v1 | Director paces a single chapter with build/peak/relax/rest rhythm, context-aware special spawns, and anti-pattern guards. | A chapter-length sandbox run shows measurably different pacing between two runs and avoids simultaneous pinning specials. | Epic 2, Epic 4 | P1 | Invisible dramatist, not a difficulty slider. Single-chapter scope only in this epic. |
| 6 | Infected Coordination System (Core Pillar) | AI and (eventually) player specials share positional and cooldown awareness, ghost mode and spawn rules exist, infected-team HUD cues are in place. | Two AI specials visibly avoid overlapping pressure, respect line-of-sight spawn rules, and an infected-team HUD cue layer renders correctly in a staged test. | Epic 4, Epic 5 | P1 | THE defining pillar of the game. Built as a standalone system epic so it can be validated before full Versus. |
| 7 | Survivor Bot AI & Solo Play | Survivor bots can navigate, fight infected, revive teammates, and use items well enough to credibly fill empty survivor slots in campaign — at L4D2 parity or better. | A solo human player plus 3 survivor bots can complete a sandbox chapter end-to-end on one machine with no other humans present, and the bots feel "no worse than L4D2". | Epic 1, Epic 2, Epic 3, Epic 4 | P1 | Load-bearing for campaign — no toggle, always-on in campaign by design. Unblocks solo campaign testing without needing split-screen, networking, or multiple humans. |
| 8 | Local Split-Screen Co-op & Versus (4-Player) | 4 players on one PC with up to 4 controllers can play the core co-op loop in campaign AND flexible team-config versus (1v3, 2v2, 3v1) with a bot on/off toggle — first as a rough internal test harness and later as a shippable legacy differentiator. | **Phase A (P1, dev harness)**: 4 local controllers can spawn into the sandbox/one chapter and play co-op with infected, specials, and incap — used internally to validate co-op mechanics BEFORE networking lands. **Phase B (P3, shippable polish)**: Campaign + Versus split-screen with HUD scaling, audio routing, couch-play menu flow, drop-in/drop-out, and the Versus bot on/off toggle are production-quality. | Epic 1, Epic 2, Epic 3, Epic 4, Epic 7 | **Phase A: P1, Phase B: P3** | Covers both campaign AND versus. Campaign uses always-on bot fill (no toggle, L4D2 parity). Versus split-screen is the ONLY mode with a user-facing bot toggle, plus flexible team configs — users can freely build any 1v3 / 2v2 / 3v1 arrangement. Legacy differentiator — almost no modern co-op shooter ships with split-screen. |
| 9 | Networking, Lobbies & Session Lifecycle (P2P + Steamworks) | Two to eight players can form a Steam lobby, launch into a session, play together over P2P, and leave cleanly. | Friends on separate PCs can invite each other through Steam, join the sandbox map together, and handle one player disconnecting without crashing the host. | Epic 1 | P1 | Must preserve host/server abstraction so dedicated-server migration stays viable post-launch. |
| 10 | Co-Op Campaign — Single Chapter (Vertical Slice) | Four players can complete one authored chapter start-to-safe-room with crescendo, director pacing, specials, and dialogue. | Internal demo: four-player team plays one chapter of authored content end-to-end on networked PCs and reaches the safe room. | Epics 1–9 | P1 | This is the first-playable milestone. The entire marketing / investor read depends on it. |
| 11 | Dynamic Dialogue & Survivor Banter | Survivors deliver contextual banter via situation concepts and Response Rules-style selection, with subtitles and captions. | During the Epic 10 vertical slice, survivors audibly react to danger, hurt, specials, and items without canned cutscenes. | Epic 1, Epic 10 | P1 | Back 4 Blood cautionary tale — banter must feel alive, not generic. Launches alongside the vertical slice. |
| 12 | Co-Op Campaign — First Full Campaign | One complete multi-chapter campaign is shippable with crescendos, finale, chapter transitions, and a full audio pass. | A four-player team plays a full campaign from chapter 1 to finale on networked PCs with authored content, music, and finale payoff. | Epic 10, Epic 11 | P1 | The MVP campaign. Quantity of campaigns grows in Epic 19. |
| 13 | Audio & Music System | Director-driven musical stingers, tension beds, 3D combat audio, and horde / special cues are wired in. | The Epic 12 campaign plays with a full dynamic music score and correct positional audio on every special and horde event. | Epic 5, Epic 12 | P1 | Audio is not cosmetic; it is load-bearing for the tension read. Can be developed in parallel with Epic 12. |
| 14 | Versus Mode — Core Loop | 4v4 Versus with alternating sides, scoring, tank handoff, and species restrictions is playable on one map, with L4D2-parity bot fill for empty slots in networked Versus. | Two teams of four can play a round of networked Versus, swap sides, and see a scored result screen. Empty slots fill with bots by default (L4D2 parity, no toggle). Player-controlled specials use the Epic 6 coordination system. | Epics 4, 6, 9, 12 | P2 | Versus reuses campaign content. Humans are explicitly NOT in Versus. Bot fill for Versus here is L4D2-default, always-on. The user-facing bot toggle only exists in split-screen Versus (Epic 8). |
| 15 | Versus Mode — Competitive Polish | Ghost mode, 30s respawn window, spawn-ready indicators, cooldown visibility, and infected-team HUD are tuned for competitive play. | An internal Versus tournament run plays cleanly and the infected team reports that coordination cues are legible and useful. | Epic 14 | P2 | This epic is where the core pillar earns its marketing claim. |
| 16 | Hostile Human Factions (Campaign) | Scripted human encounters are woven into specific campaign beats, with human AI that uses cover, flanks, retreats when wounded, and whose firefights escalate into hordes. | A playtest team hits an authored human-raider beat mid-campaign, fights through it, and the gunfire visibly triggers a horde wave as a consequence. | Epic 12 | P2 | NEW pillar. Not in Versus. P2 per the anti-bloat memory — ships after the core co-op loop is solid, not alongside it. |
| 17 | Account Persistence, Achievements & Cosmetics | Steam achievements, stats, cosmetic unlocks, and campaign completion flags work end-to-end through Steam Cloud. | Finishing a campaign fires an achievement, stat totals update across sessions, and a cosmetic unlock persists across reinstalls. | Epic 9, Epic 12 | P2 | Hard boundary: no in-campaign carryover. Cosmetic-only ceiling. |
| 18 | UI, Settings, Input & L4D2-Parity Accessibility | Main menu, pause, options, key rebinding, controller support, difficulty selector, subtitles with speaker tags and sound captions. | A new player launches the game, rebinds a key, picks difficulty, and reads subtitled banter through a full chapter. | Epic 1, Epic 12 | P2 | Accessibility scope is strictly L4D2 parity for launch; broader accessibility is deferred. |
| 19 | Additional Campaign Content | Second and third shippable campaigns for content variety. | Two additional full campaigns play end-to-end with the same quality bar as Epic 12. | Epic 12, Epic 13 | P3 | Post-MVP content depth. Reuses all systems. |
| 20 | Build, Release & Steam Depot | Steam store page, depot, branches, release candidate pipeline, and crash handling baseline are ready for launch. | A release candidate build can be pushed to a Steam beta branch, installed by testers, and crashes are reported in a diagnosable form. | Epic 9 | P2 | Required for MVP launch; not a demo blocker. |

**Epic count: 20**

---

## Scope Boundaries (explicit out-of-scope for MVP)

- **Survival mode** — Explicitly excluded by the user.
- **In-campaign progression / card system / perks / upgrade trees / battle pass** — Hard anti-pattern. Cosmetic-only unlocks are the ceiling, forever.
- **Hostile humans in Versus mode** — Humans are a campaign-only antagonist; Versus stays 4 survivors vs 4 specials.
- **Bot on/off toggle in campaign** — Campaign must be true to L4D2 form; survivor bots always fill empty slots, no user-facing toggle. The bot toggle exists exclusively in split-screen Versus.
- **Steam Workshop / mod support** — Post-launch goal. No Workshop feature work pre-launch, but the architecture must not actively prevent it.
- **Custom backend services** — No custom auth, no custom matchmaking service, no custom leaderboard, no telemetry pipeline, no player reporting backend at launch. Steam services only.
- **Dedicated server fleet** — P2P only at launch due to $0 ops budget. Host/server abstraction must preserve the option to migrate post-launch.
- **Heavier anti-cheat than VAC** — Deferred; evaluate only if post-launch player reports demand it.
- **Console and non-Windows platforms** — PC / Steam / Windows only at launch.
- **Accessibility beyond L4D2 parity** — Colorblind modes, advanced aim assist, motion-sickness reduction, etc. are all deferred post-MVP.
- **DLC / paid content pipeline** — Not committed. All launch campaigns ship inside the client.
- **Tagline / final game title** — Title "Race for the Cure" is a working title, still TBD. No launch tagline committed.

---

## Assumptions Made

Items inferred from context that warrant user review before the Features pass:

1. **20 epics total.**
2. **Infected Coordination is its own standalone epic (Epic 6)** rather than folded into AI Director or Special Infected, because the user named it THE defining product pillar. If the user prefers it folded into Epic 5, we can collapse.
3. **Survivor Bot AI is its own epic (Epic 7)** rather than a feature inside Core Survivor Gameplay. Justified because L4D2-parity bot AI is a substantial, load-bearing system that unblocks solo campaign play and all partial-team configurations. Collapsible if preferred, but the feature volume likely warrants its own epic.
4. **Split-Screen is Epic 8** with split priority (P1 dev harness + P3 shippable polish). Covers campaign AND versus (previous pass incorrectly excluded versus). Versus split-screen supports 1v3 / 2v2 / 3v1 / 4v0 team configs and is the **only** mode with a user-facing bot on/off toggle. Campaign split-screen uses always-on bot fill per L4D2 parity. The P1 phase serves as an internal test harness that unblocks co-op mechanics validation BEFORE networking (Epic 9) is ready.
5. **Vertical slice = Epic 10 (single chapter, 4-player co-op, networked).** This is the first internal networked-demo milestone and anchors P1 scope. Split-screen (Epic 8 Phase A) provides an earlier pre-network validation path.
6. **Audio (Epic 13) is P1, parallelized with Epic 12.** Tension is load-bearing for the L4D2 feel; audio is not treated as cosmetic polish.
7. **Hostile Humans (Epic 16) is P2, post-core-loop.** Per the anti-bloat / anti-pattern memory: the new pillar ships after the core co-op loop is proven solid, not alongside it. If the user wants it P1 for marketing reasons, it can be re-prioritized.
8. **Versus Core Loop (Epic 14) is P2, not P1.** Co-op is the first-playable read. Versus reuses campaign content and comes after the co-op loop is proven. If the user wants Versus in the first demo, Epic 14 moves to P1 and we pull Epic 15 closer.
9. **Networked Versus uses L4D2-default always-on bot fill** (Epic 14). It is NOT user-toggleable. The only bot-toggle surface is split-screen Versus (Epic 8). This preserves L4D2 parity while still satisfying the "more options in the hands of the player" principle where it actually matters (couch play).
10. **Persistence & Cosmetics (Epic 17) is P2.** No persistence is needed for first-playable; it is needed for launch.
11. **Build, Release & Steam Depot (Epic 20) is P2, not P1.** Internal demos can ship from local builds; Steam depot plumbing is only required for external release.
12. **Witch and Tank are included in Epic 4 (Special Infected Roster)** rather than split into their own epics. Tank in particular is arguably finale-adjacent; if the user wants finale-specific Tank tuning split out, it would land inside Epic 12.
13. **Additional Campaigns (Epic 19) is a single P3 epic** covering both a second and third campaign. If the user wants each additional campaign treated as its own epic for scheduling clarity, we can split.
14. **No dedicated "tutorial / onboarding" epic.** L4D2 parity is assumed — onboarding is handled diegetically through the first safe room and dialogue. If a formal tutorial is wanted, it becomes a new epic.
15. **No dedicated "localization" epic.** English-only launch is assumed unless the user states otherwise.
16. **No dedicated "marketing / store page" epic separate from Epic 20.** Store-page content lives inside the release epic.

Stop here for user review. Do not continue to Features until the user explicitly says "epics look good, proceed to features".
