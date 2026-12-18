using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Frontend.CeresCinematics.Artwork;

/// <summary>
/// The shades the extractor pre-colours the Ceres cinematics' sprite sheets in (#1512): each colouring a Ceres actor draws
/// in. The gunship engine's flicker is a colour-effect shade (<see cref="Fx.ColourEffects.ColourEffectShades"/>). Which inks each
/// recolours, and to what, is the extractor's.
/// </summary>
public static partial class CeresShades
{
    /// <summary>
    /// The written name of each colouring's shade (#2511), written out so renaming a colouring's identity never changes a
    /// name on disk.
    /// </summary>
    private static readonly IdentityTable<CeresSpriteColouring, string> DrawnKeys =
        new(new Dictionary<CeresSpriteColouring, string>
        {
            [CeresSpriteColouring.SpaceObjects] = "CeresSpaceObjects",
            [CeresSpriteColouring.Station] = "CeresStation",
            [CeresSpriteColouring.Zebes] = "CeresZebes",
            [CeresSpriteColouring.ZebesTitle] = "CeresZebesTitle",
            [CeresSpriteColouring.Explosions] = "CeresExplosions",
        });

    /// <summary>A Ceres actor's recolourable parts drawn in <paramref name="colouring"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The colouring has no written name.</exception>
    public static PictureShade Drawn(CeresSpriteColouring colouring) => new(DrawnKeys[colouring], 0);
}
