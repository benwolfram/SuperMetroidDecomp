using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Areas.Escape;

/// <summary>
/// The extracted escape-timer typeface as the extractor reads it (#1409): the extracted PNG's pixels compiled to the
/// timer's four-bit planar characters, which only the extractor reads (#1513).
/// </summary>
public sealed partial class EscapeTimerCharacters
{
    /// <summary>The 25 timer characters in four-bit planar load order.</summary>
    internal readonly byte[] characters;

    /// <summary>Retains the extracted characters.</summary>
    /// <param name="characters">The 25 timer characters the extracted pixels compile to, in transfer order.</param>
    private EscapeTimerCharacters(byte[] characters)
    {
        this.characters = characters;
        Artwork = new SpriteArtwork(new SpriteArtworkId(SpriteArtworkKind.EscapeTimerTiles), characters);
    }

    /// <summary>The 25 timer characters as owned sprite artwork, in transfer order: character 0 is OBJ character $1E0.</summary>
    public SpriteArtwork Artwork { get; }

    /// <summary>The timer's characters, SNES 4-bpp planar.</summary>
    /// <exception cref="InvalidDataException">They are not the timer's whole character run.</exception>
    internal static EscapeTimerCharacters Of(byte[] characters) =>
        Ensure.NotNull(characters).Length == EscapeTimerTileAtlasFormat.TotalByteCount ? new(characters)
            : throw new InvalidDataException(
                $"Escape timer artwork has {characters.Length} bytes; expected {EscapeTimerTileAtlasFormat.TotalByteCount}.");
}
