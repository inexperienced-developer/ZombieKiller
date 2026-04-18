# Brand Guidelines — Race for the Cure

`[WORKING TITLE — confirmed TBD]` Candidates offered by the user: "Run", "Race for the Cure". "Race for the Cure" is used throughout this document as the working title because it is more evocative, plays on the survival-horror "cure" trope, and suggests the kinetic desperation the game is built around.

## Identity

- **Game Name**: Race for the Cure `[WORKING TITLE — confirmed TBD]`
- **Tagline**: `[TBD — prior proposed tagline was rejected by the user as not fitting the tone. Leave blank for now; revisit after first playable when the voice of the game is clearer. Marketing copy and key-art can ship without a tagline until then.]`
- **One-line description**: A 4-player co-op and 4v4 versus zombie shooter where the infected coordinate — and the other survivors might be worse than the dead.

### Core Product Pillars
1. **Coordinated infected intelligence** — AI and player-controlled specials share positional and cooldown awareness. No more solo-queue chaos.
2. **L4D2's proven loop, preserved** — AI Director rhythm, dynamic banter, crescendo/finale cadence, incap spiral, safe rooms, scarce throwables.
3. **Humans are antagonists too** — Hostile survivors, raiders, and bandits are a first-class threat alongside the infected. This is the defining departure from L4D2 and must carry through to narrative, encounter design, and marketing.
4. **Campy horror with dramatic weight** — L4D2's gallows humor sits on top of Walking Dead / TLoU-style personal stakes.
5. **Not Back 4 Blood** — No card-system grind, no generic banter, no spammy director, no bloated roster.

## Target Audience

- **Primary**: Co-op shooter fans aged 18+. L4D2 veterans are the compass — the game should feel immediately legible to them.
- **Secondary**: Walking Dead / TLoU narrative-horror fans willing to try a co-op shooter for the story beats and human-vs-human tension.
- **Tertiary**: Newcomers to the co-op horror genre. The game should onboard them without gate-keeping.
- **Expected rating**: Mature (17+) / PEGI 18 `[ASSUMED — rationale: zombie gore, dismemberment, hostile human antagonists, and L4D2-style swearing in banter all point to Mature; user did not explicitly object]`.
- **Use context**: Solo queue into matchmaking, or 2–4 friends on voice. Sessions 20–60 minutes (one campaign chapter or one versus round).
- **Technical level**: Comfortable with Steam, KB/M or controller, no expectation of esports-tier mechanical skill.

## Tone of Voice

**Direction**: Campy gallows humor in a serious place. Survivors crack jokes because the alternative is screaming. Marketing copy is punchy and quotable, slightly tongue-in-cheek, never parodic. The game takes its world seriously — the characters don't always.

**Survivor banter examples** (flavor, not final lines):
- *"Reloading — cover me, or don't, I guess."*
- *"That one's been dead a week and still runs faster than you."*
- *"If we make it out, first round's on whoever didn't get bit."*

**Marketing copy examples**:
- *"Four survivors. Eight ways to die. One of them has a pulse."*
- *"The dead coordinate now. The living never did."*

**Menu / system copy**: Dry, functional, occasionally wry. Never "quippy for quippy's sake."
- *"Safe room reached. Catch your breath."*
- *"Connection lost. The horde didn't notice."*

**What to avoid**: Quip-every-line Whedonisms. Edgelord nihilism. Fourth-wall breaks. Modern-meme references. Anything that reads as "we're too cool to be scared."

## Color Palette

The palette serves both the in-game HUD and key art. It leans warm and desaturated (Firewatch grading) with sharp functional accents for gameplay-critical signals. The B&W incap filter is treated as a full-screen effect, not a palette entry.

| Token | Hex | Usage |
|-------|-----|-------|
| Primary — Rust | `#B5472A` | Key art accents, logo, menu highlights, primary CTA in menus |
| Primary Dark — Dried Blood | `#6E1F10` | Hover / pressed menu states, danger-zone overlays |
| Secondary — Amber Sun | `#E8A63D` | Firewatch-grade warm light accents, pickup highlights, safe-room glow |
| Accent — Infection Green | `#7FA63D` | Boomer bile, infection cues, special-infected outlines, hostile marker for infected faction |
| Surface — Ash | `#2A2622` | Menu panels, HUD backplates, tooltip surfaces |
| Background — Soot | `#15120F` | Main menu / loading backgrounds |
| Ink — Bone | `#E8DFD1` | Primary HUD and menu text |
| Muted — Smoke | `#8A837A` | Secondary text, disabled states, chapter subtitles |
| Health — Pulse Red | `#C9302A` | Health bar fill, damage vignette, low-HP pulse |
| Warning — Warning Amber | `#D98B1F` | Temporary health, caution prompts, incoming-horde UI flash |
| Danger — Human Hostile Red | `#9B1B1B` | Raider/bandit markers, friendly-fire warnings, destructive confirms |
| Success — Safe Green | `#4A7A3D` | Safe room reached, objective complete (distinct from infection green) |

**Key-art palette direction**: Saturated warm sky (amber sun, rust horizon) over a desaturated ink/soot foreground — Firewatch silhouettes with grime. Blood reads brown-rust, not comic red. Infection green is reserved for gameplay cues and should not dominate marketing.

**HUD filter states**:
- **Normal**: Full palette.
- **Low HP**: Desaturation + red vignette pulse.
- **Incap (B&W)**: Full greyscale, red retained only on Pulse Red health and Human Hostile Red markers `[ASSUMED — rationale: preserves L4D2's read while keeping the human-antagonist signal legible]`.

## Typography

| Role | Font | Weight | Base Size |
|------|------|--------|-----------|
| HUD numerics & labels | Barlow Condensed | 600 (Semibold) | 14–18 px |
| Menu headings | Oswald | 700 (Bold) | 32–64 px |
| Menu body | Barlow | 400 / 600 | 14–16 px |
| Subtitles / captions | Barlow | 500 (Medium) | 22–28 px |
| In-game tooltips | Barlow | 400 | 13–15 px |
| Mono (debug / console) | JetBrains Mono | 400 | 13 px |

`[ASSUMED — rationale: Barlow and Oswald are open-license, battle-tested game-UI humanist sans-serifs; condensed weights survive HUD pressure at small sizes; Oswald's vertical compression reads as grimy/industrial without being stencil-military]`

**Subtitle rules**: Always include speaker name prefix. Ink on 60% Soot backplate. Caption support for sound effects (e.g. *[distant horde]*, *[Boomer nearby]*) at launch `[ASSUMED — rationale: matches L4D2 baseline, which the user set as the accessibility floor]`.

## Visual Style

- **Geometry**: Mid-poly. Stylized silhouettes, readable character shapes at distance, no sub-pixel detail work. This is a hard constraint the user set for Unity performance headroom.
- **Lighting**: Firewatch-inspired warm key lights against cool shadows. Hero moments (safe rooms, finale approaches) bathed in amber-sun backlight. Interior horror sections lean on pools of practical light (flashlights, flickering fluorescents, fire).
- **Color grading**: Warm saturated highlights, desaturated midtones, crushed cool shadows. Blood and gore read brown-rust under most lighting, not pure red.
- **Density**: Grounded-real environment clutter (TLoU-adjacent) — abandoned diners, overgrown suburbs, collapsed highways. Not post-apocalyptic fantasy. Not military base realism.
- **Character design**: 4 fixed survivors with distinct silhouettes, each with a personal story thread rather than an L4D2-style single-note archetype. Clothing lived-in, practical, regionally grounded.
- **Gore**: Campy L4D2-style — chunky dismemberment, arterial spray, ragdolls. Not torture-porn. Not clinical RE-style anatomy. Over-the-top as a stress-release valve for the grim setting.
- **Human antagonists**: Visually distinct from survivors through silhouette, color, and staging — cooler tones, harder edges, different light treatment. Players must never confuse a raider for a teammate at combat range.
- **Corner radius / UI shape language**: Sharp edges, 2–4 px max radius, thin 1 px rust/ink dividers. No rounded "app-like" UI.
- **Spacing philosophy**: Dense but legible — HUD elements hug screen edges L4D2-style, center of screen kept clear for combat read.

## Logo & Iconography

`[ASSUMED — rationale: user said "we can work around" and left this open, asked only that it match the L4D2-meets-WD/TLoU vibe]`

**Logo direction**: Grimy hand-painted wordmark. Rust primary on soot background. Letterforms feel stenciled-but-weathered — not military-clean stencil, not horror-movie drip. Subtle texture overlay (dust, scratches) baked in at the wordmark level, not applied as a post filter.

**Signature motif**: Silhouetted running figures against an amber sun, evoking the "Run / Race for the Cure" working title. This motif scales from full key art down to a faction badge / Steam icon. It replaces L4D2's hand-over-skull as the brand lock-up.

**Special infected icons**: Silhouette-driven, high-contrast on the HUD. Each special reads as a unique shape at 24 px. Infection Green outline when the player is being targeted by that special.

**Faction identity**:
- **Survivors**: Bone ink + rust accents. Warm lighting in marketing.
- **Infected**: Infection green + soot. Cool/dim lighting.
- **Human antagonists**: Human Hostile Red + ash. Neutral-cold lighting. Their staging should feel like an intrusion into the survivor color space.

## Accessibility

**Launch commitment**: L4D2 baseline only. Subtitles (with speaker tags and sound-effect captions) and a difficulty selector are in scope for MVP. Everything else is deferred.

**Deferred to post-MVP**: Colorblind modes, controller aim assist tuning, motion-sickness reduction, audio cues for hearing-impaired beyond captions, difficulty tier below L4D2 Easy, remappable UI scale.

This reflects the user's explicit direction: *"Who cares for now — no parity with L4D2."* Do not treat accessibility as a P1 launch commitment. Revisit during a dedicated post-MVP pass.

## Platform Priority

- **Primary**: PC / Steam.
- **Input**: KB/M day one. Controller support day one (Xbox layout as reference).
- **Steam Deck**: Friendly but not a certification target at launch `[ASSUMED — rationale: mid-poly art constraint and PC-first posture make Deck-friendliness a cheap win, but user did not commit]`.
- **Console**: No commitment. Not in scope for MVP.
- **Resolution / aspect**: 16:9 primary, 21:9 supported, 32:9 best-effort `[ASSUMED]`.

## North-Star Sentence

`[ASSUMED — rationale: user gave "free reign" on north-star; this captures the campy-grim tone, the human-antagonist pillar, and the L4D2 core feel in one line]`

> *"Race for the Cure is the moment your team barely makes it to the safe room laughing and swearing — while the thing chasing you might be a zombie, or it might be another person."*

## Assumed Decisions

Items filled in by the brand consultant where user input was absent or explicitly open:

1. **Working title "Race for the Cure"** — picked from the user's two candidates; flagged TBD.
2. **Tagline** — REMOVED. Prior proposal was rejected by the user as not fitting the tone. Deferred until after first playable when the voice of the game is clearer.
3. **Full color hex palette** — user gave tonal direction (Firewatch + WD/TLoU + L4D2 campy); hexes derived to match.
4. **Typography stack (Barlow / Oswald / JetBrains Mono)** — user gave no preference; open-license humanist sans chosen for HUD legibility and grimy-industrial feel.
5. **Logo direction (grimy hand-painted wordmark, running-figure + amber sun motif)** — user said "we can work around"; direction proposed to give design a starting point.
6. **Age rating Mature** — implied by content, not explicitly confirmed.
7. **B&W incap filter retains Pulse Red + Human Hostile Red** — needed to preserve the human-antagonist signal during downed states.
8. **Steam Deck friendliness** — implied by PC-first + mid-poly constraint, not user-committed.
9. **Aspect ratio support** — standard PC assumptions.
10. **North-star sentence** — user gave free reign.

All assumed items are revisitable and expected to be challenged in later phases.
