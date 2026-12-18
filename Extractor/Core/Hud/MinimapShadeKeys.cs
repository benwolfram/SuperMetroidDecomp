namespace SuperMetroid.Core.Hud;

/// <summary>
/// The written key of each <see cref="MinimapShade"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class MinimapShadeKeys
{
    /// <summary>Each MinimapShade member's written key.</summary>
    internal static WrittenKeys<MinimapShade> Written { get; } = new(new Dictionary<MinimapShade, string>
    {
        [MinimapShade.Unexplored] = "Unexplored",
        [MinimapShade.Explored] = "Explored",
        [MinimapShade.SamusLocation] = "SamusLocation",
    });
}
