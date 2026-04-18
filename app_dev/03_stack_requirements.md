# Stack & Deployment Requirements — Race for the Cure

## Game Summary

A 4-player co-op and 4v4 versus zombie shooter where the infected coordinate and the other survivors might be worse than the dead — L4D2's proven loop preserved, with hostile humans as a first-class threat alongside the infected.

## Deployment Target

- **Primary**: PC / Steam (Windows)
- **Input**: Keyboard + mouse and controller (Xbox layout reference) on day one
- **Stretch**: Steam Deck friendly (not a certification target at launch)
- **Deferred post-MVP**: Consoles, macOS, Linux native

## Engine & Language

- **Engine**: Unity
- **Language**: C# (Unity scripting)

## Multiplayer Model

- **Launch topology**: Peer-to-peer, L4D2 parity. One player hosts the session; Steam handles relay and NAT traversal as needed.
- **Session size ceiling**: 8 players maximum per session (4 co-op Campaign, or 4v4 Versus).
- **Forward-compatibility constraint (soft technical)**: The architecture must preserve the option to migrate to dedicated servers post-launch without a core rewrite. This is carried into the engineering phase as a requirement on the networking abstraction (host/server separation), not as a launch feature.
- **Product-level framing**: P2P at launch is mandated by the zero operational budget (see Operational Constraints). Dedicated-server migration is a post-launch possibility, not a commitment.

## Backend Services at Launch

**No custom backend at launch.** Steam's built-in services cover everything in scope:

- Friend invites and presence
- Lobby creation and browsing
- Matchmaking
- P2P relay / NAT traversal
- Achievements
- Stats
- Cloud saves (for cosmetic and settings data)

Explicitly **not** in scope for launch:

- Custom auth or player account system beyond Steam identity
- Custom matchmaking service
- Custom leaderboard service
- Server-side version gating or live config service
- Telemetry / analytics backend (see Deferred section)
- Player reporting / moderation backend
- Campaign content delivery pipeline (campaigns ship in-client)

## Persistence Scope

**Account-level persistence only, tied to the Steam account.** In scope:

- Steam achievements
- Steam stats (total kills, campaigns completed, versus wins, etc.)
- Cosmetic unlocks (character skins, weapon skins, name tags)
- Campaign completion flags ("have you finished X campaign?")

**Hard anti-pattern boundary — explicitly NOT in scope, not now, not post-launch:**

- No in-campaign progression carried between runs
- No card decks, perks, or upgrade trees earned over time
- No loadout progression that affects future matches
- No pay-to-win, no grind-to-win
- Every match starts on a level playing field, exactly like classic L4D2

> *"You will still play campaigns as desired and they are ephemeral — no items will help you differently later that you can carry over."*

This directly reinforces the "Not Back 4 Blood" pillar in the brand guidelines. The card-system progression model is an explicit avoidance pattern and must not be reintroduced through any side door (battle pass, seasonal perks, mastery unlocks that change stats, etc.). Cosmetic-only unlocks are the ceiling.

## Platform & Third-Party SDKs

- **Steamworks SDK**: Required. Covers matchmaking, lobbies, achievements, stats, rich presence, friend invites, and cloud saves for cosmetic/settings data.
- **Voice chat**: Steam voice is acceptable at launch. No custom voice stack required for MVP.
- **Anti-cheat**: VAC only at launch (ships with Steamworks). Heavier kernel-level anti-cheat is explicitly deferred — evaluate post-launch only if player reports demand it.
- **Crash reporting**: Not specified at product phase — engineering-phase decision.
- **Telemetry / analytics**: Not specified at product phase — engineering-phase decision, but the directional guidance is "keep minimal, match L4D2 parity, do not build a data pipeline the game doesn't need."

## Content Delivery & Mod Support

- **Launch**: All campaigns ship inside the client. No downloadable content pipeline in MVP. No DLC system, no content patching infrastructure beyond standard Steam client updates.
- **Post-launch DLC**: Not committed. If paid or free DLC is added later, that is a post-launch product decision.
- **Steam Workshop / mod support**: Confirmed post-launch goal, inheriting L4D2's longevity playbook. **Explicitly NOT a launch blocker.** No Workshop-specific work happens pre-launch. The architecture should not actively prevent Workshop integration (engineering phase should keep this in mind when choosing how campaigns and assets are loaded), but no Workshop feature is scoped for the initial release.

## Operational Constraints

- **Hosting budget at launch**: $0. Zero recurring operational cost.
- Any design that requires recurring per-player or per-session infrastructure cost is **out of scope until post-launch**.
- P2P + Steamworks is the only launch topology that satisfies this constraint. This is why the networking model is fixed at P2P for launch regardless of the engineering phase's preferences.
- **Hard "will not do" at launch**:
  - No paid dedicated server fleet
  - No custom backend services that carry recurring cost
  - No vendor integrations that bill per-user or per-session
  - No live-ops infrastructure

## Open Questions Deferred to Engineering

The following are explicitly product-level open — not blockers for the requirements backlog, but inputs the engineering/technical phase must resolve:

1. **Networking framework choice** — Which Unity-compatible networking solution is picked. Must support P2P at launch AND keep dedicated-server migration viable without a core rewrite. Host/server abstraction is the load-bearing requirement.
2. **Crash reporting / diagnostics vendor** — Not specified at product level. Engineering to evaluate and select.
3. **Telemetry / analytics vendor (if any)** — Not specified. Directional guidance is "minimal or none at launch." Engineering to decide whether any telemetry is worth its integration cost for MVP.
4. **Voice chat sufficiency** — Whether Steam voice meets the latency and quality bar for 8-player sessions, or whether an in-engine voice solution is justified. Defaulting to Steam voice; engineering may revisit if playtest data shows it is a problem.
5. **Cosmetic storage structure in Steam Cloud** — How cosmetic unlocks, name tags, and campaign completion flags are serialized and synced via Steam Cloud. Schema and migration story are engineering concerns.
6. **Anti-cheat escalation trigger** — VAC is the launch floor. Engineering and live-ops should define what player-report volume or cheat-pattern signal would justify evaluating heavier anti-cheat post-launch.
