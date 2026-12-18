using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core;
using System.Buffers.Binary;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.AssetExtraction.Fx.Artwork;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>Reads the eight room-FX palette blends from the cartridge.</summary>
public static partial class RoomFxPaletteBlendExtractor
{
    /// <summary>Each tint's three blend colours.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static RoomFxBlendInks Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new(RoomFxPaletteBlendTints.All.ToDictionary(id => id, id =>
        {
            byte[] source = RomDataReader.ReadFixedBank(bus, RoomFxLayer3TilemapSources.PaletteBlend(id),
                RoomFxPaletteBlendDefinitions.ColorCount * ColourWordCodec.ByteCount);
            return Enumerable.Range(0, RoomFxPaletteBlendDefinitions.ColorCount)
                .Select(index => RgbColor.FromWord(BinaryPrimitives.ReadUInt16LittleEndian(source.AsSpan(index * ColourWordCodec.ByteCount))))
                .ToArray();
        }));
    }
}
