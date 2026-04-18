# SOLoader + SOConstants

**Epic:** Cross-cutting utility (used across all epics)
**Status:** Implemented
**Last updated:** 2026-04-18

## Design Intent

A static, cache-backed accessor for ScriptableObject singletons loaded from the `Resources/` folder. It exists so systems can grab well-known SOs by name (via a constants file) without every MonoBehaviour requiring a serialized field that a designer must remember to wire up.

Not a replacement for serialized fields -- an alternative access path when the SO is genuinely singleton-like (one InputChannel in the project, one global game config, etc.). Systems that want to support both serialized wiring and automatic lookup use the **hybrid pattern** (see Usage below).

## How It Works

`SOLoader` holds a static dictionary cache. On first lookup, it calls `Resources.Load<ScriptableObject>(path)` using a path defined in `SOConstants`. On cache hit, it returns the cached reference. On miss with no asset found, it logs an error.

`SOConstants` is a strings-only class with string constants for every well-known SO path. Having every path in one file means no typo-prone string literals scattered across the codebase.

### Public API

| Member | Purpose |
|--------|---------|
| `SOLoader.TryGetSO(string name)` | Returns the cached or freshly loaded SO, or `null` if the path doesn't resolve |
| `SOLoader.SOCache` | The underlying dictionary (exposed for test seeding) |
| `SOConstants.INPUT_CHANNEL` | Path constant for the shared InputChannel asset |

## Usage Patterns

### Pattern A -- Pure SOLoader access (no Inspector field)

When the SO is truly singleton-like and the component has no need to override per-instance.

```csharp
private InputChannel _inputChannel;

private void Awake()
{
    _inputChannel = SOLoader.TryGetSO(SOConstants.INPUT_CHANNEL) as InputChannel;
}
```

### Pattern B -- Hybrid (serialized field with SOLoader fallback) *recommended*

Designer can override per-instance via the Inspector (useful for tests or scene-local overrides); production defaults to the singleton in Resources.

```csharp
[SerializeField] private InputChannel _inputChannel;

private InputChannel InputChannel
{
    get
    {
        if (_inputChannel == null)
            _inputChannel = SOLoader.TryGetSO(SOConstants.INPUT_CHANNEL) as InputChannel;
        return _inputChannel;
    }
}
```

## Constraints

- **Resources folder requirement.** The SO asset must live somewhere under a folder literally named `Resources` for `Resources.Load` to find it. The canonical location for this project is `Assets/Resources/ScriptableObjects/<Area>/<AssetName>.asset`.
- **Resources loads into memory at session start.** For small counts (a handful of singletons) this is a non-issue. If the count grows into the dozens or hundreds, migrate to Addressables.
- **Testability.** Tests that need a custom or null channel must seed `SOCache` manually or use Pattern B with a serialized field injected via reflection.

## Technical Implementation

| Class | Responsibility | Path |
|-------|----------------|------|
| `SOLoader` | Static cache + Resources lookup | `Assets/Scripts/ScriptableObjects/SOLoader.cs` |
| `SOConstants` | Path constants for well-known SOs | `Assets/Scripts/ScriptableObjects/SOLoader.cs` |

## Open Questions / Future Work

- **Addressables migration.** When the game ships with more asset content, Resources will become a bottleneck. The SOLoader API can stay the same while swapping the internal implementation to Addressables.
- **Editor-time validation.** A custom editor pass that verifies every `SOConstants` path resolves to an actual asset would catch broken references at build time instead of runtime.
