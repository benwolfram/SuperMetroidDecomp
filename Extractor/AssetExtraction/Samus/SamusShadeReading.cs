using System.Collections.Immutable;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// One of Samus's shades with where the cartridge holds the colours it reads from her palettes (#4757): by ink, the address
/// of the colour's word. A sprite sheet made for the cartridge rewrites those palettes, and from these places the game
/// colours an extracted sheet's pictures as the cartridge, so rewritten, would show them. An ink the shade gives a colour
/// that no palette of hers holds as it is has no place.
/// </summary>
/// <param name="Shade">The shade.</param>
/// <param name="Addresses">By ink, the address of the word the shade's colour for it is read from.</param>
internal sealed partial record SamusShadeReading(SheetShade Shade, ImmutableSortedDictionary<int, int> Addresses);
