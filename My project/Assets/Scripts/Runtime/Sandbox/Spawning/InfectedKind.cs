namespace RaceForTheCure.Sandbox.Spawning
{
    /// <summary>
    /// Placeholder codenames for the infected roster. Common + Dummy + 8 specials.
    /// The 8 special names are internal placeholders and will be renamed when brand is ready.
    /// Order is load-bearing: tests assert this exact set in this exact order.
    /// </summary>
    public enum InfectedKind
    {
        Common = 0,
        Dummy = 1,
        Puker = 2,
        Strangler = 3,
        Pouncer = 4,
        Bulldozer = 5,
        Acidic = 6,
        Rider = 7,
        Wailer = 8,
        Juggernaut = 9,
    }
}
