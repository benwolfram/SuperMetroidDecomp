namespace SuperMetroid.Core.Enemies.BossBodies;

/// <summary>
/// The written key of each <see cref="BossBodyDepth"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class BossBodyDepthKeys
{
    /// <summary>Each BossBodyDepth member's written key.</summary>
    internal static WrittenKeys<BossBodyDepth> Written { get; } = new(new Dictionary<BossBodyDepth, string>
    {
        [BossBodyDepth.BehindSprites] = "BehindSprites",
        [BossBodyDepth.InFrontOfSprites] = "InFrontOfSprites",
    });
}
