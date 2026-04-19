namespace RaceForTheCure.Sandbox.Pickups
{
    /// <summary>
    /// High-level category of a pickup. Determines visual placeholder and (later) behavior category.
    /// Extend carefully -- tests assert the three canonical values are present.
    /// </summary>
    public enum PickupKind
    {
        Weapon = 0,
        Ammo = 1,
        HealItem = 2,
    }
}
