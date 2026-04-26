# MinMax Slider Attribute

**Epic:** Cross-cutting utility (introduced alongside RFTC2-2)
**Status:** Implemented
**Last updated:** 2026-04-25

## Design Intent

Unity's Inspector has no built-in `[MinMaxSlider]` attribute. A `Vector2` field renders as two number boxes, which is fine for arbitrary 2D vectors but wrong for **range** fields where `x` is a min and `y` is a max bounded by absolute limits (look-pitch range, FOV bounds, audio dB range, infected speed variants, etc.).

`MinMaxSlider` gives those range fields a min/max slider in the Inspector with two side-fields for direct numeric entry. Designers drag the handles; engineers type exact values; both writes are clamped to the absolute bounds and to each other (min cannot exceed max, max cannot fall below min).

It's a small piece of editor ergonomics, but it's the kind of thing that pays for itself the moment a designer asks "what are the limits on this?" and you can answer "drag the handles -- the slider IS the limit."

## How It Works

Two files:

1. **Runtime attribute** -- a tiny `PropertyAttribute` subclass that captures the absolute min/max as `readonly float` fields. Lives in the runtime assembly so any production type can be annotated with it without pulling in editor code.
2. **Editor drawer** -- a `CustomPropertyDrawer` that renders the slider when the Inspector encounters a `Vector2` decorated with the attribute. Lives in the editor assembly.

The split mirrors Unity's own pattern (`HeaderAttribute` runtime + drawer in `UnityEditor.UI`); the editor assembly references the runtime assembly, not vice versa, so production builds don't ship editor code.

### Usage

```csharp
using RaceForTheCure.Attributes;
using UnityEngine;

public class SurvivorLook : MonoBehaviour
{
    [SerializeField, MinMaxSlider(-90f, 90f)]
    private Vector2 _pitchRange = new Vector2(-85f, 85f);
}
```

In the Inspector, `_pitchRange` renders as: `[label] [min field] [<====slider====>] [max field]`. The slider is bounded by `-90` and `90`; the current range starts at `(-85, 85)` and the user can drag either handle or type into either field.

### Absolute Bounds vs Current Range

These are two different concepts:

- **Absolute bounds** -- the constructor arguments `MinMaxSlider(-90f, 90f)`. These are the hard physical or domain limits. A pitch range can't exceed (-90, 90) because that's the literal sphere of look directions. They are baked into the attribute and don't change at runtime.
- **Current range** -- the field's `Vector2` value `(-85, 85)`. This is the tuned "what we actually use" range. It can be narrower than the absolute bounds; clamping prevents it from being wider.

Don't bake the current range into the attribute -- the value is what designers tune; the attribute is what stops them from tuning past sanity.

## Technical Implementation

### Key Classes

| Class | Responsibility | Path |
|-------|----------------|------|
| `MinMaxSliderAttribute` | `PropertyAttribute` carrying absolute Min/Max bounds | `Assets/Scripts/Runtime/Attributes/MinMaxSliderAttribute.cs` |
| `MinMaxSliderDrawer` | `CustomPropertyDrawer` that renders the slider + side fields and clamps writes | `Assets/Scripts/Editor/Attributes/MinMaxSliderDrawer.cs` |

### Assembly Layout

The runtime attribute lives in the runtime asmdef; the drawer lives in the editor asmdef and references the runtime asmdef. This is the standard Unity pattern -- production code can use the attribute, but the drawer is stripped from player builds.

### Non-Vector2 Fields

If the attribute is applied to a non-`Vector2` property, the drawer renders an explicit error label (`"MinMaxSlider requires Vector2."`) instead of silently falling back to the default drawer. Loud failure is the right move here -- if you wanted a number range you'd use `[Range]`; if you wanted two independent floats you'd use two fields.

## When to Use It

Any tunable **range** where the bounds are domain-meaningful and the inner range is a designer choice:

- Look pitch limits ([SurvivorLook](../systems/survivor-look.md))
- Camera FOV bounds (sprint zoom, scope zoom)
- Audio dB ranges (per-bus volume sliders)
- Infected speed variants (Common Infected speed jitter)
- Random spawn delays (min/max seconds between waves)

Don't use it for `Vector2` values that aren't ranges -- 2D positions, UV offsets, scale factors. Use the default drawer for those.

## Open Questions / Future Work

- **Integer variant.** If a `Vector2Int` range field appears (e.g., min/max horde size), an `IntMinMaxSlider` sibling drawer is the obvious follow-up. Not built today because nothing needs it yet.
- **Step / snap.** The slider is continuous. If a designer asks for snap-to-integer or snap-to-quarter behavior, that's a one-line addition in the drawer.
