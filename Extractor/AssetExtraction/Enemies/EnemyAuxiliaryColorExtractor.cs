using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>Reads the four enemy colour animations the sheets are pre-coloured from.</summary>
internal static partial class EnemyAuxiliaryColorExtractor
{
    /// <summary>The face-block glow's, the drained sidehopper's and the Golden Torizo body's and belly's colour rows.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <remarks>Reads each family's native row stride, including the sidehopper's fifteen supplied colors per sixteen-word row. Runtime AI retains frame selection and cadence.</remarks>
    internal static EnemyAuxiliaryColorCatalog Decode(ISnesAddressSpace bus)
    {
        var palettes = new Dictionary<EnemyAuxiliaryPalette, ColourRows>();
        ICartridgeSource cartridge = bus;
        foreach (EnemyAuxiliaryPaletteDefinition definition in EnemyAuxiliaryColorDefinitions.All)
        {
            EnemyAuxiliaryPaletteSource stored = EnemySourceDefinitions.AuxiliaryPalettes[definition.Id];
            var rows = new RgbColor[definition.FrameCount][];
            for (int frame = 0; frame < rows.Length; frame++)
            {
                rows[frame] = new RgbColor[definition.ColorCount];
                for (int color = 0; color < rows[frame].Length; color++)
                    rows[frame][color] = RgbColor.FromWordIgnoringTopBit(RomDataReader.ReadWordFixedBank(cartridge, stored.FirstRow.Value +
                        (frame * stored.RowStrideColors + color) * sizeof(ushort)));
            }
            palettes.Add(definition.Id, new ColourRows(rows, definition.FrameCount, definition.ColorCount, $"Palette {definition.Id}"));
        }
        return new EnemyAuxiliaryColorCatalog(palettes);
    }
}
