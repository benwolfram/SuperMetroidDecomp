using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads the native beam sheets, one per pictured selection.</summary>
public static partial class BeamTileExtractor
{
    /// <summary>Reads each pictured beam selection's characters from the cartridge.</summary>
    /// <param name="bus">Supported-cartridge address space containing the beam tile pointer table and four-bit planar graphics.</param>
    /// <returns>Each pictured selection's sheet.</returns>
    internal static IReadOnlyDictionary<SamusBeamCombination, BeamTileAtlas> Decode(ISnesAddressSpace bus) =>
        BeamTileAtlasDefinitions.Pictured.ToDictionary(selection => selection, selection =>
        {
            int pointer = RomDataReader.ReadWordFixedBank(bus, SamusSourceDefinitions.TilePointers.Value + selection.TableIndex * 2);
            return BeamTileAtlas.Of(RomDataReader.ReadFixedBank(bus,
                SamusSourceDefinitions.CharacterDataBank.Value | pointer, BeamTileAtlasDefinitions.ByteCount));
        });
}
