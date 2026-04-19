namespace RaceForTheCure.Editor.Sandbox
{
    /// <summary>Holds the currently-armed palette entry, if any.</summary>
    public class PaletteState
    {
        public PaletteEntry? ArmedEntry { get; private set; }
        public bool IsArmed => ArmedEntry.HasValue;
        public void Arm(PaletteEntry entry) => ArmedEntry = entry;
        public void Clear() => ArmedEntry = null;
    }
}
