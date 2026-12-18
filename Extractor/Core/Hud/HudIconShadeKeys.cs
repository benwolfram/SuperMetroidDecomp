namespace SuperMetroid.Core.Hud;

/// <summary>
/// The written key of each <see cref="HudIconShade"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class HudIconShadeKeys
{
    /// <summary>Each HudIconShade member's written key.</summary>
    internal static WrittenKeys<HudIconShade> Written { get; } = new(new Dictionary<HudIconShade, string>
    {
        [HudIconShade.Selected] = "Selected",
        [HudIconShade.Deselected] = "Deselected",
    });
}
