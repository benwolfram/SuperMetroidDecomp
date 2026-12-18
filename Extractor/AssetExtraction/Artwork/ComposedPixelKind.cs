namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// How a pixel the extractor composed against the cartridge's colours shows once extracted (#1633), as its composed palette
/// index decides: the extractor's knowledge while it converts a sheet, never extracted beside the pixel.
/// </summary>
internal enum ComposedPixelKind
{
    /// <summary>Clear, keeping no colour of its own: extracted as clear black.</summary>
    Transparent,

    /// <summary>Clear, keeping a colour of its own, which a layer drawn opaque shows: extracted as that colour under alpha zero.</summary>
    Clear,

    /// <summary>Opaque.</summary>
    Opaque,

    /// <summary>Opaque, and blending with what lies behind it where the sheet is drawn as sprites.</summary>
    Blending,
}
