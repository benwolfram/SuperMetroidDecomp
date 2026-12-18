
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Fx.PaletteFx;

namespace SuperMetroid.AssetExtraction.Fx.Artwork;

/// <summary>
/// The colors of room and cinematic palette animations, cartridge data only the extractor reads (#1583, #1637): it pre-colours the
/// sheets each record shows from them. Every record colour is kept as extracted. Timing, destinations, instructions, and
/// side effects remain compiled engine mechanics.
/// </summary>
public sealed partial class RoomPaletteFxPresentation : IPaletteFxColorSource
{
    /// <summary>Every record colour the extractor read, by the record colour it is.</summary>
    internal readonly Dictionary<PaletteFxColorKey, RgbColor> colors;

    /// <summary>Keeps the complete extracted colour set.</summary>
    /// <param name="colors">Every record colour of every palette-effect family, as extracted.</param>
    internal RoomPaletteFxPresentation(Dictionary<PaletteFxColorKey, RgbColor> colors) => this.colors = colors;

    /// <inheritdoc />
    public bool TryReadColor(PaletteFxColorKey key, out RgbColor color) => colors.TryGetValue(key, out color);
}
