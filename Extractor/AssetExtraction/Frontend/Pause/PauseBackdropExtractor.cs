using SuperMetroid.AssetExtraction.CartridgeTables;
using System.Buffers.Binary;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause;

/// <summary>Decodes the pause backdrop of each area and its button row.</summary>
public static partial class PauseBackdropExtractor
{
    /// <summary>
    /// Each area's backdrop, the pause frame with the area's label written in, and the button strip; every cell is read
    /// from its tilemap word.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A word names a character neither page loads.</exception>
    internal static PauseBackdropPresentation Decode(ISnesAddressSpace bus)
    {
        byte[] frame = RomDataReader.ReadFixedBank(bus, PauseMenuSourceDefinitions.PauseFrameTilemap, PauseBackdropDefinitions.ByteCount);
        var areas = new Dictionary<AreaId, BackgroundTile[]>();
        foreach (AreaId area in AreaIds.All)
        {
            byte[] image = frame.ToArray();
            int label = RomDataReader.ReadWordFixedBank(bus,
                PauseMenuSourceDefinitions.PauseAreaLabelPointers.AddWithinBank(SuperMetroid.AssetExtraction.Progression.AreaNumberCodec.Encode(area) * 2));
            RomDataReader.ReadFixedBank(bus, SnesAddress.InBank(PauseMenuSourceDefinitions.PauseAreaLabelBank.Bank, label), PauseBackdropDefinitions.LabelWords * 2)
                .CopyTo(image, PauseBackdropDefinitions.LabelCell * 2);
            areas.Add(area, Tiles(image, area.ToString()));
        }
        return PauseBackdropPresentation.FromTilemaps(areas, Tiles(RomDataReader.ReadFixedBank(bus, PauseMenuSourceDefinitions.PauseButtonTilemap,
            PauseBackdropDefinitions.ButtonCells * 2), "Buttons"));

        static BackgroundTile[] Tiles(byte[] image, string name) => [.. Enumerable.Range(0, image.Length / sizeof(ushort))
            .Select(index => PauseTileWords.Tile(BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(index * 2)), $"{name} cell {index}"))];
    }
}
