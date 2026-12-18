using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>
/// One extracted ending backdrop as the extractor reads it (#1409): its Mode 7 characters as chunky 8-bit pixels,
/// the high-byte lane the ending floor sheets compose from. The discarded odd bytes of the native packed map source never
/// reach visible VRAM because the subsequent high-byte-only transfer overwrites them.
/// </summary>
public sealed partial class EndingFloorSceneCharacters : EndingFloorSceneArtwork
{
    /// <summary>Retains the validated low-byte map and high-byte character lanes for one scene.</summary>
    /// <param name="map">The row-ordered tile indices.</param>
    /// <param name="characters">The chunky Mode 7 characters.</param>
    private EndingFloorSceneCharacters(byte[] map, byte[] characters)
        : base(map, characters.Length / EndingFloorArtworkFormat.CharacterBytes) => Characters = characters;

    /// <summary>The $4000 chunky pixel bytes for 256 ordered 8x8 tiles, written to the high VRAM byte lane.</summary>
    public ReadOnlyMemory<byte> Characters { get; }

    /// <summary>A floor scene's 128x64 map and its Mode-7 characters.</summary>
    internal static EndingFloorSceneCharacters Of(byte[] map, byte[] characters)
    {
        if (Ensure.NotNull(map).Length != EndingFloorArtworkFormat.MapByteCount ||
            Ensure.NotNull(characters).Length != EndingFloorArtworkFormat.CharacterByteCount)
            throw new InvalidDataException("Ending Mode-7 scenes require a 128x64 map and their native characters.");
        return new EndingFloorSceneCharacters(map, characters);
    }

}
