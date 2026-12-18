using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley;

/// <summary>Reads Ceres Ridley's and the Baby's colour tables from the cartridge, not their AI or fade timing.</summary>
public static partial class CeresRidleyColorExtractor
{
    /// <summary>
    /// The colours Ridley starts with, his eye and body fades, his health shades (least hurt first), the alarm's steps,
    /// the retreat's background and shared colours, and the Baby's shades.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    internal static CeresRidleyColorCatalog Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new CeresRidleyColorCatalog(
            Row(RidleySourceDefinitions.Ceres.StartColors, CeresRidleyColorFormat.StartColorCount),
            Rows(EnemySourceDefinitions.CeresRidleyEyeFadeRows, CeresRidleyColorFormat.EyeFadeShadeCount, CeresRidleyColorFormat.EyeFadeColorCount),
            Rows(RidleySourceDefinitions.Ceres.BodyFadeColors, RidleyShadeDefinitions.BodyFadeShadeCount, CeresRidleyColorFormat.BodyFadeColorCount),
            CartridgeColours.TableRows(RidleySourceDefinitions.Ceres.HealthTableOrder, RidleyHealthShadeDefinitions.LeastHurtFirst,
                row => Row(RidleySourceDefinitions.Ceres.HealthColors + row * CeresRidleyColorFormat.HealthColorCount * sizeof(ushort),
                    CeresRidleyColorFormat.HealthColorCount)),
            Rows(RidleySourceDefinitions.Ceres.AlarmColors, CeresRidleyColorFormat.AlarmStepCount, CeresRidleyColorFormat.AlarmColorCount),
            new CeresRidleyRetreatColours
            {
                Background = Row(RidleySourceDefinitions.Ceres.RetreatBgColors, CeresRidleyColorFormat.RetreatBgColorCount),
                Shared = Row(RidleySourceDefinitions.Ceres.RetreatSharedColors, CeresRidleyColorFormat.RetreatSharedColorCount),
            },
            CeresBabyCartridgeShades.FromSteps(Rows(RidleySourceDefinitions.Ceres.BabyColors, CeresBabyCartridgeShades.BabyShadeCount,
                CeresRidleyColorFormat.BabyColorCount)));

        RgbColor[][] Rows(int source, int rows, int colorsPerRow) =>
            [.. Enumerable.Range(0, rows).Select(row => Row(source + row * colorsPerRow * sizeof(ushort), colorsPerRow))];

        RgbColor[] Row(int source, int count) => CartridgeColours.RowAsShown(bus, source, count);
    }
}
