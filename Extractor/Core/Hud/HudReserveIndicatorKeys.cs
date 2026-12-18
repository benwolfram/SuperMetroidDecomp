namespace SuperMetroid.Core.Hud;

/// <summary>
/// The written key of each <see cref="HudReserveIndicator"/> (#2520), written out so renaming a member never changes
/// a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class HudReserveIndicatorKeys
{
    /// <summary>Each HudReserveIndicator member's written key.</summary>
    internal static WrittenKeys<HudReserveIndicator> Written { get; } = new(new Dictionary<HudReserveIndicator, string>
    {
        [HudReserveIndicator.Filled] = "Filled",
        [HudReserveIndicator.Empty] = "Empty",
        [HudReserveIndicator.Cleared] = "Cleared",
    });
}
