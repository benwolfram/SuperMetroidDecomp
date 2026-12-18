namespace SuperMetroid.Core.Hud;

/// <summary>
/// The written key of each <see cref="HudIconCover"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class HudIconCoverKeys
{
    /// <summary>Each HudIconCover member's written key.</summary>
    internal static WrittenKeys<HudIconCover> Written { get; } = new(new Dictionary<HudIconCover, string>
    {
        [HudIconCover.Template] = "Template",
        [HudIconCover.Icon] = "Icon",
    });
}
