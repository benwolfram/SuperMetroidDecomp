namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// A sheet as the Godot game's pictures are written from it (#1544, #1633): its frames, each with its picture, the shades the
/// pictures are pre-coloured in, each naming the pixels it recolours by colour key, its scene's backdrop as a colour key, and
/// the frames that show nothing. Every colour is an RGB colour written as <c>#rrggbb</c>.
/// </summary>
internal sealed partial record ConvertedSheetDocument
{
    /// <summary>
    /// The colour key of what the sheet's scene shows where nothing is drawn: a room tileset's backdrop; absent for every
    /// other sheet.
    /// </summary>
    public ColourKeyDocument? Backdrop { get; init; }

    /// <summary>The shades the sheet was pre-coloured in besides its own colours, by the shade's key (#1512); absent for none.</summary>
    public Dictionary<string, ConvertedSheetShadeDocument>? Shades { get; init; }

    /// <summary>The frames by name.</summary>
    public required Dictionary<string, ConvertedSheetFrameDocument> Frames { get; init; }

    /// <summary>
    /// The names of the frames the sheet's family draws that show nothing (#1513), which have no picture; absent for none. No
    /// name is also a frame of <see cref="Frames"/>.
    /// </summary>
    public string[]? Blank { get; init; }
}
