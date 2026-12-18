using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Areas.Tourian.Artwork;

namespace SuperMetroid.AssetExtraction;

/// <summary>Reads the Tourian statues' palettes from the cartridge, not their unlock conditions or animation.</summary>
public static partial class TourianStatueColorExtractor
{
    /// <summary>
    /// The entrance's base and statue palettes ($AA:D785, $AA:D765), the four bosses' eye glows ($86:B91E) keyed by
    /// statue, and the grey-transition band ($87:839C). The two whole palettes include colour zero.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static TourianStatuePalettes Decode(ISnesAddressSpace bus)
    {
        return new(
            new(Row(EnemySourceDefinitions.TourianStatueBaseColors, TourianStatueColorFormat.BaseColorCount)),
            new(Row(EnemySourceDefinitions.TourianStatueColors, TourianStatueColorFormat.StatueColorCount)),
            CartridgeColours.TableRows(EnemySourceDefinitions.TourianStatueEyeRowOrder, [.. TourianStatueColorDefinitions.EyeGlows.Keys],
                    row => Row(EnemySourceDefinitions.TourianStatueEyeColors + row * TourianStatueColorDefinitions.EyeColorCount * sizeof(ushort),
                        TourianStatueColorDefinitions.EyeColorCount))
                .ToDictionary(glow => glow.Key, glow => new TourianStatuePalettes.PaletteBand(glow.Value)),
            new(Row(EnemySourceDefinitions.TourianStatueGreyColors, TourianStatueColorDefinitions.GreyColorCount)));

        RgbColor[] Row(int source, int count) => CartridgeColours.Row(bus, source, count, "Tourian statue");
    }
}
