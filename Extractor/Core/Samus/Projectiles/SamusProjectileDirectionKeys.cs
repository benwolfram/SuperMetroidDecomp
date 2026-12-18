namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>
/// The written key of each <see cref="SamusProjectileDirection"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class SamusProjectileDirectionKeys
{
    /// <summary>Each SamusProjectileDirection member's written key.</summary>
    internal static WrittenKeys<SamusProjectileDirection> Written { get; } = new(new Dictionary<SamusProjectileDirection, string>
    {
        [SamusProjectileDirection.UpFacingRight] = "UpFacingRight",
        [SamusProjectileDirection.UpRight] = "UpRight",
        [SamusProjectileDirection.Right] = "Right",
        [SamusProjectileDirection.DownRight] = "DownRight",
        [SamusProjectileDirection.DownFacingRight] = "DownFacingRight",
        [SamusProjectileDirection.DownFacingLeft] = "DownFacingLeft",
        [SamusProjectileDirection.DownLeft] = "DownLeft",
        [SamusProjectileDirection.Left] = "Left",
        [SamusProjectileDirection.UpLeft] = "UpLeft",
        [SamusProjectileDirection.UpFacingLeft] = "UpFacingLeft",
    });
}
