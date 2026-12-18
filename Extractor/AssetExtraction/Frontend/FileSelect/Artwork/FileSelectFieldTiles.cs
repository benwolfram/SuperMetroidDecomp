using SuperMetroid.AssetExtraction.Artwork;
using static SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork.FileSelectFieldTileDefinitions;

namespace SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;

/// <summary>
/// Spells file select's digits and slot letters in menu tiles (<see cref="FileSelectFieldTileDefinitions"/>, #1467), which
/// the extractor writes into the extracted presentation.
/// </summary>
public static partial class FileSelectFieldTiles
{
    /// <summary>The menu tile of decimal digit <paramref name="digit"/>.</summary>
    internal static BackgroundTile Digit(int digit) => DigitTileBase with { Tile = DigitTileBase.Tile + digit };

    /// <summary>The menu tile of save slot <paramref name="slot"/>'s letter.</summary>
    internal static BackgroundTile SlotLetter(SuperMetroid.Core.Saves.SaveSlot slot) => SamusLetterTileBase with
    {
        Tile = SamusLetterTileBase.Tile + slot switch
        {
            SuperMetroid.Core.Saves.SaveSlot.A => 0,
            SuperMetroid.Core.Saves.SaveSlot.B => 1,
            SuperMetroid.Core.Saves.SaveSlot.C => 2,
            _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "Undefined save slot."),
        },
    };
}
