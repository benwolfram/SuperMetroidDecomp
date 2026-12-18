using SuperMetroid.AssetExtraction.Artwork;
using static SuperMetroid.AssetExtraction.Frontend.Pause.Artwork.PauseReserveUiDefinitions;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// The pause screen's reserve-tank labels' widths and the digit tiles the extractor reads
/// (<see cref="PauseReserveUiDefinitions"/>); <see cref="PauseReserveLabelKeys"/> keys the labels.
/// </summary>
public static partial class PauseReserveUiTiles
{
    /// <summary>The tile of decimal digit <paramref name="digit"/>.</summary>
    public static BackgroundTile DigitTile(int digit) => DigitZeroTile with { Tile = DigitZeroTile.Tile + digit };
}
