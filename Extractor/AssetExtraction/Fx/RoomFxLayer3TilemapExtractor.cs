using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using System.Buffers.Binary;
using SuperMetroid.Core.Fx;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Rooms;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>Decodes the room effects' BG3 tilemap pages.</summary>
public static partial class RoomFxLayer3TilemapExtractor
{
    /// <summary>
    /// The six room effects' BG3 pages, checking the cartridge's pointer to each: the liquids' words from their definitions,
    /// the spores' attributes and the rain's and fog's calculated fields combined with the cartridge's tilemaps.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A pointer does not select its page's source.</exception>
    internal static RoomFxLayer3Pages Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var pages = new Dictionary<RoomFxType, BackgroundTile[]>();
        foreach (RoomFxType type in RoomFxLayer3TilemapFormat.Types)
        {
            int source = RoomFxLayer3TilemapSources.Page(type).Value;
            int pointer = RomDataReader.ReadWordFixedBank(bus,
                RoomFxLayer3SourceDefinitions.Layer3TilemapPointers.AddWithinBank(RoomFxRecordWords.Types.Word(type)));
            if ((RoomFxBankSourceDefinitions.Tilemaps | pointer) != source)
                throw new InvalidDataException(
                    $"Room-FX {type} tilemap pointer ${pointer:X4} does not select ${source:X6}.");
            byte[] native = type is RoomFxType.Lava or RoomFxType.Acid or RoomFxType.Water
                ? RoomFxLiquidTilemapDefinitions.ComposePage(type)
                : RomDataReader.ReadFixedBank(bus, source,
                    RoomFxLayer3TilemapFormat.PageByteCount);
            var cells = new BackgroundTile[RoomFxLayer3TilemapFormat.CellsPerPage];
            for (int index = 0; index < cells.Length; index++)
            {
                int raw = BinaryPrimitives.ReadUInt16LittleEndian(native.AsSpan(index * sizeof(ushort)));
                if (type == RoomFxType.Spores)
                    raw = (ushort)(new SnesBgTilemapWord(checked((ushort)raw)).CharacterIndex | RoomFxSporeTilemapDefinitions.Attributes(index));
                if (type is RoomFxType.Rain or RoomFxType.Fog)
                    raw = (ushort)((raw & ~RoomFxAtmosphereTilemapDefinitions.CalculatedMask(type)) |
                        RoomFxAtmosphereTilemapDefinitions.CalculatedFields(type, index));
                cells[index] = BackgroundTileWords.ToTile(checked((ushort)raw));
            }
            pages.Add(type, cells);
        }
        return new RoomFxLayer3Pages(pages);
    }
}
