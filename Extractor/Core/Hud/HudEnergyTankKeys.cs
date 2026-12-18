namespace SuperMetroid.Core.Hud;

/// <summary>
/// The written key of each <see cref="HudEnergyTank"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class HudEnergyTankKeys
{
    /// <summary>Each HudEnergyTank member's written key.</summary>
    internal static WrittenKeys<HudEnergyTank> Written { get; } = new(new Dictionary<HudEnergyTank, string>
    {
        [HudEnergyTank.Full] = "Full",
        [HudEnergyTank.Empty] = "Empty",
    });
}
