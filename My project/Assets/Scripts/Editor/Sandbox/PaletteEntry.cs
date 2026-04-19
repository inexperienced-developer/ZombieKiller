using RaceForTheCure.Sandbox.Pickups;
using RaceForTheCure.Sandbox.Spawning;

namespace RaceForTheCure.Editor.Sandbox
{
    /// <summary>Discriminator for which marker type a palette entry represents.</summary>
    public enum PaletteEntryKind
    {
        Pickup,
        Infected,
        Survivor,
    }

    /// <summary>Data describing a single armable entry in the sandbox placement palette.</summary>
    public struct PaletteEntry
    {
        public PaletteEntryKind Kind;
        public PickupDefinition PickupDefinition;
        public InfectedKind InfectedKind;
        public string DisplayName;
    }
}
