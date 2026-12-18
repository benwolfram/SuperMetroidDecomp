using SuperMetroid.Core.Assets;
using SuperMetroid.Core;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>Editable reserve-label, digit and arrow presentation sources and dimensions; the arrow's pulse length is <see cref="PauseReserveArrowDefinitions"/>.</summary>
public static partial class PauseReserveUiDefinitions
{
    /// <summary>Fixed label lengths and digit glyph count.</summary>
    public const int LabelWords = 7, ModeWords = 4, DigitCount = 10;
    /// <summary>Number of decimal places in the reserve-supply display.</summary>
    public const int SupplyDigitPlaces = 3;
    /// <summary>$82:AB47 destination for MANUAL/AUTO replacement text.</summary>
    public const int ModeCell = 327;
    /// <summary>$82:8FCE destination for the three reserve-supply digits.</summary>
    public const int DigitCell = 392;
    /// <summary>$82:ADE4/$ADF6 solid-arrow color six.</summary>
    public static RgbColor SolidShade { get; } = new FadeLevelColour(22, 10, 0).ToColour();
    /// <summary>$82:ADDD/$ADEF solid-arrow color eleven.</summary>
    public static RgbColor SolidLight { get; } = new FadeLevelColour(30, 28, 0).ToColour();
    /// <summary>BG palette selectors used by enabled and disabled reserve arrows.</summary>
    public const int EnabledPalette = 6, DisabledPalette = 7;
    /// <summary>First vertical arrow cell, number of vertical arrows, and row stride in cells.</summary>
    public const int VerticalStartCell = 258 / 2, VerticalCount = 8, RowStrideCells = 64 / 2;
    /// <summary>First horizontal arrow cell and number of adjacent horizontal arrows.</summary>
    public const int HorizontalStartCell = 770 / 2, HorizontalCount = 2;
    /// <summary>$82:8F70: the zero digit's tile, glyph 4 in palette two; digits zero through nine are consecutive.</summary>
    public static BackgroundTile DigitZeroTile { get; } = new(4, 2, FlipHorizontally: false, FlipVertically: false, HighPriority: false);
}
