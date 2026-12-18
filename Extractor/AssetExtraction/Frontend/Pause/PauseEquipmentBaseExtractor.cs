using System.Buffers.Binary;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause;

/// <summary>Decodes the equipment page's base cells.</summary>
public static partial class PauseEquipmentBaseExtractor
{
    /// <summary>The equipment page's base cells, before the inventory and reserve patches.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A word names a character neither page loads.</exception>
    internal static PauseEquipmentBasePresentation Decode(ISnesAddressSpace bus)
    {
        byte[] source = RomDataReader.ReadFixedBank(bus, PauseMenuSourceDefinitions.EquipmentPage, PauseEquipmentBaseDefinitions.Cells * sizeof(ushort));
        return new([.. Enumerable.Range(0, PauseEquipmentBaseDefinitions.Cells).Select(index =>
            PauseTileWords.Tile(BinaryPrimitives.ReadUInt16LittleEndian(source.AsSpan(index * 2)), $"EquipmentBase.{index}"))]);
    }
}
