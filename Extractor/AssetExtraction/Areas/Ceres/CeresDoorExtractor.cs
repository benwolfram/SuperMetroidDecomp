using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using System.Buffers.Binary;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Areas.Ceres.Artwork;
using SuperMetroid.AssetExtraction.Rooms.Artwork;

namespace SuperMetroid.AssetExtraction.Areas.Ceres;

/// <summary>Decodes the Ceres-door actor's direct tile DMA and its colour rows.</summary>
internal static partial class CeresDoorExtractor
{
    /// <summary>Decodes the Ceres door's tile DMA and its normal, escape and animated appearances.</summary>
    /// <param name="bus">Supported-cartridge address space containing the Ceres door tile and palette sources.</param>
    internal static CeresDoorSourceArtwork Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var tiles = new RoomCharacterAtlas(RomDataReader.ReadFixedBank(bus,
            CeresSourceDefinitions.Door.Characters, CeresDoorVisualFormat.CharacterBytes));
        return new CeresDoorSourceArtwork(tiles, new CeresDoorVisuals(
            ReadColors(bus, CeresSourceDefinitions.Door.NormalColors, CeresDoorVisualDefinitions.SetupColorCount),
            ReadColors(bus, CeresSourceDefinitions.Door.EscapeColors, CeresDoorVisualDefinitions.SetupColorCount),
            [.. Enumerable.Range(0, CeresDoorVisualDefinitions.AnimationStepCount)
                .Select(row => ReadColors(bus,
                    CeresSourceDefinitions.Door.AnimationColors + row * CeresSourceDefinitions.Door.AnimationRowBytes,
                    CeresDoorVisualDefinitions.AnimationColorCount))]));
    }

    /// <summary>Decodes packed cartridge colour words and rejects colours with an unsupported high bit.</summary>
    private static RgbColor[] ReadColors(ISnesAddressSpace bus, int sourceAddress,
        int count)
    {
        byte[] source = RomDataReader.ReadFixedBank(bus, sourceAddress,
            count * sizeof(ushort));
        var colors = new RgbColor[count];
        for (int index = 0; index < count; index++)
        {
            int word = BinaryPrimitives.ReadUInt16LittleEndian(source.AsSpan(index * 2));
            if (!RgbColor.IsColorWord(checked((ushort)word)))
                throw new InvalidDataException(
                    $"Ceres-door color ${sourceAddress + index * 2:X6} has an unrepresentable high bit.");
            colors[index] = RgbColor.FromWordIgnoringTopBit(word);
        }
        return colors;
    }

}
