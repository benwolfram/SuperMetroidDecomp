using SuperMetroid.Core.Frontend.Ending.Artwork;

namespace SuperMetroid.Core.Frontend.Ending;

/// <summary>Post-credits star motion and animation data.</summary>
internal static partial class EndingShootingStarDefinitions
{
    /// <summary>The colouring every star draws in.</summary>
    internal const EndingSpriteColouring Colouring = EndingSpriteColouring.ShootingStars;

    /// <summary>
    /// The name each picture a visible star shows is written under (#2202): a faint speck, a bright speck, a dim star and
    /// the full star.
    /// </summary>
    internal static readonly IReadOnlyDictionary<EndingShootingStarLook, string> SheetFrameNames = new Dictionary<EndingShootingStarLook, string>
    {
        [EndingShootingStarLook.FaintSpeck] = "ShootingStar.FaintSpeck",
        [EndingShootingStarLook.BrightSpeck] = "ShootingStar.BrightSpeck",
        [EndingShootingStarLook.DimStar] = "ShootingStar.DimStar",
        [EndingShootingStarLook.FullStar] = "ShootingStar.FullStar",
    };
}
