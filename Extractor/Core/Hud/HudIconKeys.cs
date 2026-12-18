namespace SuperMetroid.Core.Hud;

/// <summary>
/// The written key of each <see cref="HudIcon"/> (#2520), written out so renaming a member never changes a name the
/// extraction, an extracted document or a save spells it by.
/// </summary>
internal static partial class HudIconKeys
{
    /// <summary>Each HudIcon member's written key.</summary>
    internal static WrittenKeys<HudIcon> Written { get; } = new(new Dictionary<HudIcon, string>
    {
        [HudIcon.Missile] = "Missile",
        [HudIcon.SuperMissile] = "SuperMissile",
        [HudIcon.PowerBomb] = "PowerBomb",
        [HudIcon.Grapple] = "Grapple",
        [HudIcon.XRay] = "XRay",
    });
}
