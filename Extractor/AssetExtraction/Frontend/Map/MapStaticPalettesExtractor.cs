using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Progression;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;

using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Decodes the pause, file-select and world-map screens' colours.</summary>
internal static partial class MapStaticPalettesExtractor
{
    /// <summary>
    /// The pause and file-select screens' colours, and each Zebes area's world map's, made by running that area's
    /// bounded copy program over the file-select colours.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A copy program writes outside the colours or has no terminator.</exception>
    internal static MapStaticPalettes Decode(ISnesAddressSpace bus)
    {
        var pause = new SnesCgram(); CartridgePaletteReader.LoadToCgram(pause, bus, MapSourceDefinitions.Artwork.PauseColors);
        var file = new SnesCgram(); CartridgePaletteReader.LoadToCgram(file, bus, MapSourceDefinitions.Menu.Colors);
        var world = new Dictionary<AreaId, RgbColor[]>();
        foreach (AreaId selected in AreaIds.Zebes)
        {
            var colors = new SnesCgram(); CartridgePaletteReader.LoadToCgram(colors, bus, MapSourceDefinitions.Menu.Colors);
            for (int row = 0; row < FileSelectEntryColourDefinitions.BlackSets; row++)
                new CgramPalettes(colors).BackgroundRow(row).Write(FileSelectEntryColourDefinitions.BlackColour, RgbColor.Black);
            foreach (AreaId area in AreaIds.Zebes)
            {
                int offsets = area == selected ? MapSourceDefinitions.FileSelectMap.ActivePaletteOffsets : MapSourceDefinitions.FileSelectMap.InactivePaletteOffsets;
                int cursor = MapSourceDefinitions.FileSelectMap.PalettePrograms + RomDataReader.ReadWordFixedBank(bus, offsets + AreaNumberCodec.Encode(area) * sizeof(ushort));
                bool terminated = false;
                for (int record = 0; record < MapSourceDefinitions.Artwork.MaximumCopyRecords; record++, cursor += MapSourceDefinitions.Artwork.CopyRecordBytes)
                {
                    int source = RomDataReader.ReadWordFixedBank(bus, cursor);
                    if (source == ushort.MaxValue) { terminated = true; break; }
                    int destination = RomDataReader.ReadWordFixedBank(bus, cursor + sizeof(ushort));
                    if ((destination & 1) != 0 || destination / 2 + MapSourceDefinitions.Artwork.CopyColorCount > CgramPalettes.ColorCount)
                        throw new InvalidDataException("World-map palette copy exceeds the color range.");
                    CartridgePaletteReader.LoadToCgram(colors, bus, MapSourceDefinitions.FileSelectMap.PaletteColors + source, MapSourceDefinitions.Artwork.CopyColorCount, destination / 2);
                }
                if (!terminated) throw new InvalidDataException("World-map palette copy program has no terminator.");
            }
            world.Add(selected, Colours(colors));
        }
        return new(Colours(pause), Colours(file), world);
    }
    /// <summary>All of a CGRAM image's colours.</summary>
    private static RgbColor[] Colours(SnesCgram palette) => [.. new CgramPalettes(palette).Image];
}
