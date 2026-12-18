namespace SuperMetroid.Core.Frontend.CeresCinematics;

/// <summary>
/// The written key of each <see cref="ZebesRevealActorRole"/> (#2520), written out so renaming a member never changes
/// a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class ZebesRevealActorRoleKeys
{
    /// <summary>Each ZebesRevealActorRole member's written key.</summary>
    internal static WrittenKeys<ZebesRevealActorRole> Written { get; } = new(new Dictionary<ZebesRevealActorRole, string>
    {
        [ZebesRevealActorRole.Planet] = "Planet",
        [ZebesRevealActorRole.StarsUpperLeft] = "StarsUpperLeft",
        [ZebesRevealActorRole.StarsUpperRight] = "StarsUpperRight",
        [ZebesRevealActorRole.StarsLowerLeft] = "StarsLowerLeft",
        [ZebesRevealActorRole.StarsLowerRight] = "StarsLowerRight",
        [ZebesRevealActorRole.Title] = "Title",
        [ZebesRevealActorRole.JapaneseSubtitle] = "JapaneseSubtitle",
    });
}
