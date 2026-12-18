using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>
/// The extracted ending font as the extractor reads it (#1409): its selected glyph pixels, compiled to SNES 4-bpp
/// characters for the ending's sheets and kept as extracted.
/// </summary>
public sealed partial class EndingFontCharacters
{
    /// <summary>The extracted font's 4-bpp characters.</summary>
    private readonly byte[] characters;

    /// <summary>Retains the extracted font's 4-bpp characters.</summary>
    /// <param name="characters">The $1400-byte transfer of all 160 font and subtitle tiles in atlas order.</param>
    internal EndingFontCharacters(byte[] characters) => this.characters = characters;

    /// <summary>The $1400-byte SNES 4-bpp transfer containing all 160 selected font/subtitle tiles in atlas order.</summary>
    public ReadOnlyMemory<byte> Characters => characters;
}
