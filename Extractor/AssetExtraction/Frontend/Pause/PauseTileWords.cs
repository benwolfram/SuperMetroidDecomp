using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause;

/// <summary>Decodes the cartridge's pause-screen tilemap words (#1466).</summary>
internal static partial class PauseTileWords
{
    /// <summary>
    /// The tile a pause tilemap word places: its character among the map characters followed by the interface's, its
    /// colour set, flips and priority.
    /// </summary>
    /// <param name="raw">The tilemap word.</param>
    /// <param name="name">What the word belongs to, naming it in a rejection.</param>
    /// <exception cref="InvalidDataException">The word names a character neither page loads.</exception>
    internal static BackgroundTile Tile(int raw, string name)
    {
        var word = new MapTileWord(checked((ushort)raw));
        if (word.CharacterIndex >= PauseBackdropDefinitions.AtlasTileCount * 2)
            throw new InvalidDataException($"Pause artwork {name} references unloaded character {word.CharacterIndex}.");
        return new BackgroundTile(word.CharacterIndex, word.PaletteIndex, (word.Mirroring & PictureFlip.Horizontal) != PictureFlip.None,
            (word.Mirroring & PictureFlip.Vertical) != PictureFlip.None, word.HasPriority);
    }

}
