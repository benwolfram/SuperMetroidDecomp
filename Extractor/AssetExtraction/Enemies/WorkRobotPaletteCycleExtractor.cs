using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Enemies.WorkRobots;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>Reads the Work Robot's glow cycle from the cartridge.</summary>
public static partial class WorkRobotPaletteCycleExtractor
{
    /// <summary>The bytes of one cycle record: four colour words, then the record's timer word.</summary>
    private const int CycleRecordBytes = 10;

    /// <summary>The four colours of each of the cycle's six records.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static WorkRobotPaletteCycle Decode(ISnesAddressSpace bus) => new(new ColourRows(
        [.. Enumerable.Range(0, WorkRobotGlowAnimations.Cycle.Count).Select(frame => CartridgeColours.Row(bus,
            EnemySourceDefinitions.WorkRobotPaletteCycleRecords + frame * CycleRecordBytes, WorkRobotPaletteDefinitions.ColorCount,
            "Work Robot"))],
        WorkRobotGlowAnimations.Cycle.Count, WorkRobotPaletteDefinitions.ColorCount, "Work Robot palette cycle"));
}
