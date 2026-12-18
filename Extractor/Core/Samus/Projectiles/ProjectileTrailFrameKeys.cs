namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>
/// The written key of each <see cref="ProjectileTrailFrame"/> (#2520), written out so renaming a member never changes
/// a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class ProjectileTrailFrameKeys
{
    /// <summary>Each ProjectileTrailFrame member's written key.</summary>
    internal static WrittenKeys<ProjectileTrailFrame> Written { get; } = new(new Dictionary<ProjectileTrailFrame, string>
    {
        [ProjectileTrailFrame.IceSparkleClustered] = "IceSparkleClustered",
        [ProjectileTrailFrame.IceSparkleTwinkling] = "IceSparkleTwinkling",
        [ProjectileTrailFrame.IceSparkleScattered] = "IceSparkleScattered",
        [ProjectileTrailFrame.IceSparkleFading] = "IceSparkleFading",
        [ProjectileTrailFrame.WaveRing] = "WaveRing",
        [ProjectileTrailFrame.WaveRingSpreading] = "WaveRingSpreading",
        [ProjectileTrailFrame.WaveRingWide] = "WaveRingWide",
        [ProjectileTrailFrame.WaveRingBreaking] = "WaveRingBreaking",
        [ProjectileTrailFrame.MissileSmokePuff] = "MissileSmokePuff",
        [ProjectileTrailFrame.MissileSmokeBillowing] = "MissileSmokeBillowing",
        [ProjectileTrailFrame.MissileSmokeThinning] = "MissileSmokeThinning",
        [ProjectileTrailFrame.MissileSmokeFading] = "MissileSmokeFading",
    });
}
