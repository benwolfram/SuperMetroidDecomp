using SuperMetroid.Core;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>One immutable eight-tile beam sheet, its pixels as extracted (#1596).</summary>
public sealed partial class BeamTileAtlas
{
    /// <summary>The sheet's eight characters, four-bit planar, as the cartridge stores them.</summary>
    private readonly byte[] characters;

    /// <summary>Keeps the sheet's characters.</summary>
    private BeamTileAtlas(byte[] characters) => this.characters = characters;

    /// <summary>The sheet's eight-tile DMA payload.</summary>
    public ReadOnlyMemory<byte> Characters => characters;

    /// <summary>The sheet of <paramref name="characters"/>, the eight four-bit planar characters of one beam selection.</summary>
    /// <exception cref="InvalidDataException">The characters are not one sheet's eight.</exception>
    internal static BeamTileAtlas Of(byte[] characters) => Ensure.NotNull(characters).Length == BeamTileAtlasDefinitions.ByteCount
        ? new(characters)
        : throw new InvalidDataException($"A beam sheet holds {BeamTileAtlasDefinitions.ByteCount} bytes of characters, not {characters.Length}.");

}
