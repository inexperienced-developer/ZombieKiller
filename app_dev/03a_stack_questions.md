# Stack & Deployment Questions — Race for the Cure

**Instructions:**
- Answer as many as you want, in any order
- Skip anything you'd rather leave flexible — I'll mark it as "not specified" in the requirements doc
- Save the file when done, then tell me "stack questions answered" (or similar) and I'll continue

---

## Pre-confirmed (no action needed unless you want to change)

These are already locked in from the brand doc. Only touch them if you want to revise.

- **Engine**: Unity
- **Language**: C# (Unity scripting)
- **Primary platform**: PC / Steam (Windows) at launch
- **Input**: Keyboard + mouse and controller (Xbox layout reference) on day one
- **Stretch platform**: Steam Deck friendly (not a certification target)
- **Deferred post-MVP**: Consoles, Mac, Linux, dedicated cert passes
- **Session size ceiling**: 8 players max per session (4 co-op Campaign, or 4v4 Versus)
- **Genre constraints**: Real-time multiplayer FPS / co-op horror, Mature rating, Steam as the storefront

If any of the above needs to change, note it here:
**Override / corrections:**


---

## Open Questions

## 1. Multiplayer networking model

Left 4 Dead 2 famously used peer-to-peer with one player as the host. Modern alternatives include dedicated servers (you run them, or community runs them) and hybrid models. At a product level, what matters here is who pays for the servers, how resilient the session is if the host quits, and how much cheat resistance you want out of the box.

- Do you want peer-to-peer, dedicated servers, or a hybrid (e.g. P2P for Campaign, dedicated for Versus)?
- In co-op, who should host the session — matchmade host, first-joiner, or a backend-assigned server?
- Any strong preference on cheat resistance vs operational cost?

**Answer:**


---

## 2. Backend services needed at launch

Steam gives you a lot for free: friends, lobbies, matchmaking, P2P relay, achievements, cloud saves. Anything beyond that means you run a backend. Which of the following does the MVP actually need, and which can wait?

- Player accounts / profiles beyond Steam identity
- Stats, leaderboards, or versus ranking
- Telemetry / analytics pipeline
- Server-side version gating or live config
- Campaign content delivery (streamed/patched levels)
- Matchmaking beyond Steam's built-in lobbies
- Anti-cheat enforcement backend
- Player reporting / moderation tooling

**Answer:**


---

## 3. Campaign content delivery

Classic L4D2 shipped all campaigns inside the client and added more over time via updates and DLC. How do you want to handle this?

- Are campaigns baked into the client at launch, or delivered as downloadable packs over time?
- Do you want paid DLC, free content drops, or both?
- Is Steam Workshop / user-made content a launch feature, a post-launch feature, or not planned?

**Answer:**


---

## 4. Persistence / player progression

Classic L4D2 has almost no persistent player data — you just play. Modern co-op shooters tend to track unlockables, cosmetics, campaign completion, and ranked ladders. Where on that spectrum does Race for the Cure sit?

- Any persistent player data at all at launch? (cosmetics, unlockables, campaign completion flags, versus rank, stats)
- If yes, is it per-player only, or does it sync across devices / installs?
- Or is the game deliberately session-only like classic L4D2 — nothing saved between matches?

**Answer:**


---

## 5. Third-party / platform SDKs

Game-side integrations that affect the stack shape. Preferences, requirements, or hard "no"s:

- Steamworks SDK — matchmaking, lobbies, achievements, Workshop, voice?
- Anti-cheat — VAC (free with Steam), EAC, BattlEye, or none at launch?
- Voice chat — Steam voice, in-engine voice, or no in-game voice (rely on Discord)?
- Crash reporting / diagnostics — Sentry, Backtrace, Unity Cloud Diagnostics, or DIY?

**Answer:**


---

## 6. Mod / Workshop support

L4D2's decade-plus longevity came largely from Steam Workshop mods and community campaigns. This is a significant scope and architecture decision, not just a feature flag.

- Is Workshop-style mod support a launch goal, a post-launch goal, or explicitly not planned?
- If yes, what kinds of mods are in scope — custom campaigns, skins, weapon reskins, full gameplay mods?

**Answer:**


---

## 7. Hosting footprint and budget sensitivity

If the answer to question 1 involves any servers you pay for, this question matters. If it's pure P2P, you can skip.

- What's the appetite for ongoing operational cost? (none, small fixed monthly, scales-with-players)
- Preference for self-hosted community servers, a small paid footprint you run, or strictly no servers?
- Any hard "will not do" lines on ops complexity?

**Answer:**


---
