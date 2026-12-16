using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// The manifest of a sprite sheet as the extractor composes it, against the cartridge's colours: each frame's picture,
/// origin, colour groups and depth, and the half of the colour table its palette indices name. It is converted to a
/// <see cref="ConvertedSheetDocument"/>, which names the pictures' own colours (#1544).
/// </summary>
internal sealed partial record SpriteSheetDocument
{
    /// <summary>Which half of the colour table the sheet's palette indices and colours name.</summary>
    public required SpriteImageColours Palette { get; init; }

    /// <summary>The colours of that half the sheet was coloured with.</summary>
    public required RgbColor[] Colours { get; init; }

    /// <summary>
    /// The palette index of the colour the sheet's scene shows where nothing is drawn, for a room tileset's block sheet;
    /// absent for every other sheet (#1544).
    /// </summary>
    public int? Backdrop { get; init; }

    /// <summary>
    /// The palette bits a sprite sheet's draws OR into each ink's own row (#1512): an ink is its part's own row and colour,
    /// coloured from that row with these bits ORed in; zero for a sheet whose parts are drawn in their own rows.
    /// </summary>
    public int PaletteBits { get; init; }

    /// <summary>The shades the sheet was pre-coloured in besides its standard colours, by <see cref="PictureShade.Key"/> (#1512); absent for none.</summary>
    public Dictionary<string, SpriteSheetShadeDocument>? Shades { get; init; }

    /// <summary>The frames by name.</summary>
    public required Dictionary<string, SpriteSheetFrameDocument> Frames { get; init; }

    /// <summary>
    /// The names of the frames the sheet's family draws that show nothing (#1513): each inks no pixel, so the sheet holds
    /// no picture for it and its draw draws nothing; absent for none. No name is also a frame of <see cref="Frames"/>.
    /// </summary>
    public string[]? Blank { get; init; }
}
