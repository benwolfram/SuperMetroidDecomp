using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>What each place in a converted sheet's list of colours shows (#1633), which all the sheet's pictures share.</summary>
/// <param name="Palette">How the sheet is coloured, which says where an ink lies in the list.</param>
/// <param name="Shown">
/// The pixel painted at each place: opaque in its colour; clear, keeping the colour of its own it has; or clear black.
/// </param>
/// <param name="Regions">
/// The recolour region (<see cref="ColourKey.Region"/>) of each place, zero for a clear one; null where every colour of the
/// sheet has the one region.
/// </param>
/// <param name="Blends">Whether a pixel painted at each place blends with what lies behind it, drawn as a sprite.</param>
internal sealed partial record ConvertedColours(SpriteImageColours Palette, RgbaPixel[] Shown, int[]? Regions, bool[] Blends)
{
    /// <summary>The recolour region of <paramref name="place"/>.</summary>
    internal int RegionOf(int place) => Regions is null ? 0 : Regions[place];
}
