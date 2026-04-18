# Stack Evaluation — Race for the Cure

## Evaluation Context

This is a 4-player co-op / 4v4 versus zombie FPS targeting PC/Steam with a hard $0 operational budget at launch. The stack must support real-time multiplayer FPS gameplay (8 players, P2P), an AI Director system, 8 distinct special infected types, hostile human faction AI, split-screen for up to 4 local players, and a mid-poly art style — all within Unity/C#. Speed to first-playable matters (vertical slice is the P1 gate), but the architecture must not paint the team into a corner on dedicated-server migration, Workshop mod support, or console ports post-launch. The team is small (assumed solo or very small), so operational simplicity and ecosystem maturity weigh heavily.

---

## Technology Assessments

### Unity (Game Engine)
- **Fit**: Good
- **Pros**:
  - Mature FPS tooling: physics, animation, input system, lighting, post-processing all ship out of the box and are well-documented for this genre.
  - C# scripting is productive for rapid iteration on gameplay systems (Director, bot AI, infected abilities).
  - Large asset store ecosystem — placeholder and production art, VFX, audio middleware integrations are readily available.
  - Split-screen is achievable with multi-camera setups and the new Input System's multi-device support, which directly serves the Epic 8 dev-harness and shippable split-screen goals.
  - Steam deployment is a solved, well-documented path.
  - Mid-poly art constraint fits Unity's rendering sweet spot — no need to push into Nanite-class geometry streaming.
  - URP (Universal Render Pipeline) handles the Firewatch-inspired color grading and warm/cool lighting contrast well within the performance envelope.
- **Cons**:
  - Unity's networking story is fragmented. Unity's own Netcode for GameObjects (NGO) exists but has historically lagged behind community solutions in maturity and flexibility. The choice of networking framework (see below) is the single highest-risk decision in the stack.
  - Runtime performance ceiling is lower than Unreal for large open environments — not a problem for L4D2-style linear campaign maps, but worth noting if level scope creeps.
  - Unity's recent pricing and licensing turbulence (2023 runtime fee controversy, subsequent walkbacks) introduced trust risk. The current licensing terms are acceptable, but the team should pin to an LTS release and monitor.
  - IL2CPP builds for Windows are slower to iterate on than Mono, but Mono is fine for development and IL2CPP only needed for release builds.
  - DOTS/ECS is still maturing and not recommended for this project — traditional MonoBehaviour architecture is the safe path, which means some performance-sensitive systems (horde spawning, ragdoll pooling) will need manual optimization.
- **Verdict**: **Keep**

---

### C# (Language)
- **Fit**: Excellent
- **Pros**:
  - First-class Unity citizen — no interop friction, full engine API access, mature debugging and profiling toolchain.
  - Strong typing and IDE support (Rider, VS) make large gameplay codebases manageable for a small team.
  - Garbage collection is manageable with known patterns (object pooling for projectiles, infected, VFX — critical for horde spawns).
  - Modern C# features (pattern matching, spans, records) are available in recent Unity versions and improve code clarity without runtime cost.
- **Cons**:
  - GC pauses are the primary runtime risk for a real-time FPS. Must be mitigated with disciplined allocation patterns, object pooling, and incremental GC settings. This is a known-and-solved problem in Unity FPS development, but it requires discipline from day one.
  - No native SIMD or manual memory control without unsafe blocks — relevant only if horde AI pathfinding hits CPU limits at scale (50+ common infected simultaneously).
- **Verdict**: **Keep**

---

### Peer-to-Peer Networking (Topology)
- **Fit**: Good (for launch constraints)
- **Pros**:
  - $0 operational cost — the only topology that satisfies the hard budget constraint.
  - L4D2 parity — the audience expects this model and understands its tradeoffs (host advantage, session ends if host leaves).
  - Steamworks P2P relay handles NAT traversal, reducing the "it just works" burden on the dev team.
  - 8-player ceiling is well within P2P's comfort zone — this is not a 64-player battle royale.
- **Cons**:
  - Host advantage is real in an FPS. The host has zero latency to the game state; other players have the host's upload latency. For co-op this is tolerable; for competitive Versus it can feel unfair.
  - Host disconnection kills the session unless host migration is implemented. Host migration in a stateful FPS is non-trivial (serializing full game state mid-session). The stack requirements doc correctly flags this as an engineering concern.
  - Cheat resistance is weaker — the host machine runs the authoritative simulation, so a cheating host has full control. VAC provides some deterrent but is not a silver bullet for host-side cheats.
  - The "forward-compatibility constraint" (must preserve dedicated-server migration path) adds architectural tax: the networking layer must abstract host vs. dedicated-server authority cleanly. This is achievable but must be designed in from day one, not bolted on.
- **Verdict**: **Keep** — the $0 budget makes this non-negotiable for launch. The architectural risk is in the abstraction layer, not the topology itself.

---

### Networking Framework — Riptide (Custom Game Netcode on Lightweight UDP Transport)
- **Fit**: Good
- **Assessment**: This is the single most consequential technical decision in the stack. The user's direction is to build custom FPS networking on top of **Riptide** — a lightweight, MIT-licensed C# UDP networking library that handles transport (reliable/unreliable channels, connection management, message serialization) and gets out of the way. The game networking layer (tick-based state sync, client-side prediction, server reconciliation, authority model) is built on top by the team, with AI-assisted development making the boilerplate tractable.
- **Why Riptide over a full framework (Fish-Net, Mirror, NGO)**:

  | Concern | Full Framework (Fish-Net/Mirror) | Riptide + Custom Layer |
  |---------|--------------------------------|----------------------|
  | FPS netcode feel | Must work within the framework's sync model; often fight abstractions for tick-aligned updates, prediction, reconciliation | Full control over tick rate, interpolation, prediction, packet priority — you design the authority model the game needs |
  | Host/server abstraction | Framework provides one, but it's their opinion, not yours | You own the abstraction — dedicated-server migration path is cleaner because it's your design |
  | Framework lock-in | Dependent on maintainer(s) — Mirror slowing, Fish-Net single-maintainer, NGO carries Unity's track record | Riptide is small, MIT, easy to fork; your game logic has zero framework coupling |
  | Engineering cost | Lower upfront — spawn sync, NetworkTransform, RPCs come free | Higher upfront — you build spawn lifecycle, state sync, RPCs yourself. But this is well-understood work, not research, and AI handles the boilerplate well |
  | Debugging | Framework internals can be opaque when things go wrong at the transport level | You own every layer; nothing is a black box |

- **Forking vs. using as-is**: Riptide's transport layer is solid and well-scoped. Forking is only justified if you need to modify the transport itself (custom congestion control, packet encryption, etc.). For most needs, building on top of unmodified Riptide is the cleaner path — fork only when a specific transport-level need arises.
- **Pros**:
  - Full control over the networking protocol — packet structure, tick rate, interpolation, prediction, authority model are all yours to design for FPS-specific needs.
  - Small, readable codebase (~3k lines) — easy to understand, audit, and fork if needed.
  - MIT licensed, no vendor risk, no framework politics.
  - The host/server abstraction becomes a first-class design decision, not something you adapt from a framework's opinion.
  - AI-assisted development in 2026 makes the boilerplate (packet serialization, connection state machines, reliable message queuing) tractable for a small team.
  - No unused abstractions — you don't pay for NetworkAnimator, interest management, or other features that don't apply to an 8-player linear FPS.
- **Cons**:
  - Higher upfront engineering cost — everything Fish-Net/Mirror give for free (NetworkObject lifecycle, spawn/despawn sync, RPCs via attributes) you build yourself. This is the main tradeoff.
  - You own every networking bug. No framework community to fall back on for game-networking-layer issues (Riptide's transport community still applies).
  - Testing burden is higher — you must validate the full stack, not just game logic on top of a proven framework.
  - Requires networking design discipline from the start — the authority model, tick rate, and state serialization must be designed before code is written, not discovered incrementally.
- **Verdict**: **Keep** — the user's direction. For an FPS where netcode feel is load-bearing, custom networking on a lightweight transport is defensible and arguably preferable to adapting a general-purpose framework. The engineering cost is real but tractable with AI assistance and a well-scoped 8-player ceiling.

---

### Steamworks SDK (Platform Services)
- **Fit**: Excellent
- **Pros**:
  - Covers every backend need at launch: lobbies, matchmaking, friend invites, P2P relay, achievements, stats, cloud saves, rich presence. Zero recurring cost.
  - Steam voice chat is included — adequate for launch, can be replaced later if quality is insufficient.
  - VAC anti-cheat ships for free.
  - The audience (PC co-op shooter fans) lives on Steam. There is no distribution platform question here.
  - Steamworks SDK has mature Unity integration via Steamworks.NET (community wrapper) or Facepunch.Steamworks (lighter, more modern wrapper).
- **Cons**:
  - Steam voice quality and latency in 8-player sessions is unproven for this use case. Most players will use Discord regardless, but in-game voice should still function acceptably for matchmade strangers.
  - Steam Cloud save has size limits (per-user, per-game) — cosmetic unlock storage must be designed with this in mind. Not a blocker, but the serialization schema needs to be compact.
  - Platform lock-in: if consoles are ever pursued post-launch, every Steamworks dependency needs an abstraction layer or platform-specific backend. This is a post-MVP concern but worth noting architecturally.
  - Steamworks.NET vs Facepunch.Steamworks is a minor decision — Facepunch is lighter and more idiomatic C#, but Steamworks.NET has more community examples. Either works.
- **Verdict**: **Keep**

---

### VAC (Anti-Cheat)
- **Fit**: Acceptable
- **Pros**:
  - Free, ships with Steamworks, zero integration cost beyond enabling it.
  - Deters casual cheating (known cheat engines, memory editors).
  - L4D2 parity — the original game shipped with VAC only.
- **Cons**:
  - VAC is reactive, not proactive — it bans based on known signatures, not behavioral analysis. Sophisticated cheats (especially host-side) can go undetected.
  - In a P2P game, the host runs the authoritative simulation. VAC cannot protect against a cheating host manipulating game state server-side. This is inherent to P2P, not a VAC-specific failure.
  - No reporting/moderation backend means player reports go nowhere at launch. If cheating becomes a visible problem, there is no tooling to investigate or respond.
- **Verdict**: **Keep for launch** — correct per the stack requirements. The escalation trigger (stack doc Open Question #6) should be defined: what volume of player complaints or cheat-pattern signals would justify evaluating EAC or BattlEye post-launch?

---

### URP — Universal Render Pipeline (Rendering)
- **Fit**: Good
- **Pros**:
  - Handles the mid-poly, Firewatch-inspired art direction well — post-processing stack includes color grading, bloom, vignette, and film grain out of the box.
  - Performance headroom for split-screen (4 cameras rendering simultaneously) is achievable with URP's forward renderer at mid-poly density.
  - Shader Graph for custom effects (B&W incap filter, infection green outlines, damage vignette) without writing raw HLSL.
  - Light enough for Steam Deck friendliness without dedicated optimization work.
- **Cons**:
  - URP's deferred rendering path is less mature than HDRP's — if the art direction later demands many dynamic lights (e.g., dozens of flashlights, fire effects in a dark interior), forward rendering may hit a light-count wall. Manageable with baked lighting and light probes.
  - Some advanced effects (volumetric fog, screen-space reflections) are available but more limited than HDRP. Acceptable for this art style.
  - HDRP would offer better visual fidelity ceiling but at a performance cost that conflicts with split-screen and Steam Deck goals. URP is the correct call.
- **Verdict**: **Keep**

---

### Crash Reporting / Diagnostics (UNRESOLVED)
- **Fit**: **Cannot evaluate — no vendor selected**
- **Assessment**: Stack doc Open Question #2. Not a launch blocker for first-playable, but must be resolved before any external playtesting or Steam beta branch.
- **Options**:
  - **Unity Cloud Diagnostics** — Free tier available, zero-setup integration, but limited analysis tooling and data retention.
  - **Backtrace (by Sauce Labs)** — Purpose-built for games, Unity plugin available, good symbolication and grouping. Free tier exists; paid tiers scale with crash volume.
  - **Sentry** — Mature, excellent alerting and grouping, Unity SDK available. Free tier is generous for a small game. More general-purpose than Backtrace but well-proven.
  - **DIY (log files + Steam error reporting)** — Zero cost, minimal insight. Acceptable for internal dev but not for live players.
- **Recommendation**: **Sentry or Backtrace**. Both have free tiers that cover a small game's crash volume. Sentry has broader ecosystem support; Backtrace is more game-specialized. Either is a significant upgrade over DIY with minimal integration cost.
- **Verdict**: **Must resolve before Epic 20 (Build, Release & Steam Depot)**

---

### Telemetry / Analytics (UNRESOLVED — likely skip)
- **Fit**: **Not evaluated — directional guidance is "minimal or none"**
- **Assessment**: Stack doc Open Question #3. The product direction explicitly says "do not build a data pipeline the game doesn't need." For a P2P game with no custom backend, any telemetry solution requires either a third-party SaaS (recurring cost risk) or client-side logging (limited utility without aggregation).
- **Recommendation**: **Skip for launch.** Steam stats + crash reporting + playtest feedback provide sufficient signal for MVP. If post-launch data needs arise (e.g., Director tuning, map heatmaps), Unity Analytics or a lightweight self-hosted solution can be added. Building telemetry infrastructure for a $0-budget launch is scope creep.
- **Verdict**: **Defer — revisit post-launch**

---

## Stack Cohesion

**Overall cohesion: Strong.** The stack is deliberately lean, which is its greatest strength. Unity + C# + Steamworks + P2P is a well-trodden path for small-team multiplayer games on Steam. There are no exotic dependencies, no custom backend to maintain, no cloud infrastructure to provision. The deployment story is simple: build in Unity, upload to Steam depot, players download and play.

**Operational complexity: Minimal.** With no backend services, no dedicated servers, and no telemetry pipeline, the launch ops burden is effectively zero — which is the explicit requirement. The team ships a client and Steam handles distribution, matchmaking, and relay.

**Dev experience: Good.** Unity's editor, C# tooling (Rider/VS), and Steamworks.NET/Facepunch provide a productive development loop. The main friction point will be networking iteration (testing P2P requires multiple clients or Steam's local-testing tools), which the split-screen dev harness (Epic 8 Phase A) smartly mitigates.

**Risk concentration:** Nearly all technical risk lives in one place: **the custom game networking layer built on Riptide**. The transport is lightweight and proven; the risk is in the game-layer design — tick rate, authority model, state serialization, prediction/reconciliation, and the host/server abstraction that preserves the dedicated-server migration path. Every other technology in the stack is mature, well-understood, and low-risk for this use case. Designing the networking architecture well is the single most important engineering effort in the project. Fish-Net remains a viable fallback if the custom approach proves too costly mid-development.

---

## Alternatives (where warranted)

### Networking Framework — Fallback Options
The primary direction is **Riptide + custom game networking layer**. If the custom approach proves too costly mid-development (e.g., Epic 9 runs significantly over estimate), the fallback is:
- **Fish-Net**: Most actively developed full framework, explicit host/server roles, good Unity docs. Would require adapting its sync model to FPS needs but eliminates the custom layer cost.
- **Mirror**: More stable but slower-developing. Same tradeoff as Fish-Net.

These are safety nets, not the plan.

### Crash Reporting (Must Resolve Before External Testing)
**Sentry** (recommended) or **Backtrace** — both free-tier viable, both have Unity SDKs. Pick one and integrate it in Epic 20.

---

## Recommended Final Stack

| Layer | Technology | Status | Notes |
|-------|-----------|--------|-------|
| Engine | Unity (LTS release) | Keep | Pin to current LTS; do not chase bleeding-edge Unity versions mid-project |
| Language | C# | Keep | Standard Unity scripting, modern C# features available |
| Render Pipeline | URP (Universal) | Keep | Forward renderer; supports split-screen, mid-poly art, Steam Deck |
| Networking Topology | Peer-to-peer (Steamworks relay) | Keep | $0 ops cost; host/server abstraction required from day one |
| Networking Framework | Riptide + custom game networking layer | Keep | Lightweight UDP transport; FPS netcode (prediction, reconciliation, tick sync) built on top. Fork only if transport-level changes needed. Fish-Net as fallback. |
| Platform Services | Steamworks SDK (via Steamworks.NET or Facepunch.Steamworks) | Keep | Lobbies, matchmaking, achievements, stats, cloud saves, voice, relay |
| Anti-Cheat | VAC | Keep | Free with Steamworks; define escalation trigger for post-launch |
| Voice Chat | Steam Voice | Keep | Adequate for launch; most players will use Discord anyway |
| Crash Reporting | **Sentry** (recommended) or Backtrace | **RESOLVE** | Must decide before Epic 20; free tier covers MVP scale |
| Telemetry | None | Defer | Skip for launch; revisit post-launch if Director tuning data is needed |
| Backend Services | None (Steam only) | Keep | Zero custom backend at launch — correct for $0 ops budget |
| Distribution | Steam (Windows) | Keep | Only storefront in scope |

---

## Open Technical Questions (Carried Forward)

These are decisions that must be made during engineering, not product planning. They are listed here so they are not lost between phases.

1. **Networking game layer design** — Riptide handles transport; the team must design the game networking layer (tick rate, authority model, state serialization format, prediction/reconciliation strategy) before writing networking code in Epic 9. This is architecture work, not a vendor selection.
2. **Steamworks C# wrapper** — Steamworks.NET vs Facepunch.Steamworks. Minor decision; Facepunch is lighter and more idiomatic. Resolve during Epic 9 setup.
3. **Crash reporting vendor** — Sentry vs Backtrace vs Unity Cloud Diagnostics. Recommendation: Sentry. Resolve before Epic 20.
4. **Host migration strategy** — Full state serialization (complex, high reliability) vs graceful session termination with reconnect (simpler, worse UX) vs no host migration (L4D2 parity — session simply ends). This is a significant engineering scope decision that affects Epic 9.
5. **Steam Voice quality bar** — Is Steam Voice acceptable for 8-player Versus sessions? Answer: unknown until playtesting. Default to Steam Voice; revisit if playtest feedback is negative.
6. **Steam Cloud save schema** — Cosmetic unlocks, campaign completion flags, settings. Must be compact (Steam Cloud has per-user size limits). Define schema during Epic 17.
7. **VAC escalation trigger** — What player-report volume or cheat-pattern signal justifies evaluating EAC/BattlEye post-launch? Define a threshold during Epic 20.
8. **Object pooling architecture** — Common infected, projectiles, VFX, ragdolls all need pooling to avoid GC spikes during horde events. Design the pooling system during Epic 2.
9. **IL2CPP vs Mono for release builds** — IL2CPP recommended for release (better performance, light obfuscation); Mono for dev iteration speed. Confirm during Epic 20.

---

## Summary Verdict

This is a solid, deliberately lean stack for a small-team multiplayer FPS on Steam. The $0 ops budget constrains choices in a way that actually simplifies the architecture — no backend to maintain, no infrastructure to provision, no vendor bills to monitor. Unity + C# + Steamworks + P2P is a proven path for this genre and scale. The biggest risk is concentrated in one place: **the custom game networking layer built on Riptide** — the transport is lightweight and proven, but the FPS-specific netcode (tick-based sync, prediction, reconciliation, authority model) must be designed well before code is written. This is architecture work, not vendor selection, and it is the load-bearing engineering effort of the project. Get that right, and the rest of the stack is mature, well-understood, and low-friction. The second-order risk is GC discipline in C# during horde events — solvable with known patterns (object pooling) but requires intentional design from Epic 2 onward.
