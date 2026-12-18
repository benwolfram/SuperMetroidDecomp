namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>
/// The written key of each main-flare and spark picture (#2520, #2553), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class ChargeFlarePictureKeys
{
    /// <summary>Each MainFlarePicture member's written key.</summary>
    internal static WrittenKeys<MainFlarePicture> MainFlare { get; } = new(new Dictionary<MainFlarePicture, string>
    {
        [MainFlarePicture.Ember] = "Ember",
        [MainFlarePicture.Glow] = "Glow",
        [MainFlarePicture.WhiteBall] = "WhiteBall",
        [MainFlarePicture.Starburst] = "Starburst",
    });

    /// <summary>Each SparkPicture member's written key.</summary>
    internal static WrittenKeys<SparkPicture> Sparks { get; } = new(new Dictionary<SparkPicture, string>
    {
        [SparkPicture.Widest] = "SparksWidest",
        [SparkPicture.Wider] = "SparksWider",
        [SparkPicture.Wide] = "SparksWide",
        [SparkPicture.Narrow] = "SparksNarrow",
        [SparkPicture.Narrower] = "SparksNarrower",
        [SparkPicture.Narrowest] = "SparksNarrowest",
    });
}
