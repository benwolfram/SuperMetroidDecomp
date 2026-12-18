using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Reads the map highlight's cycle from the cartridge: each frame's hold and highlight colour (#1637).</summary>
internal static partial class MapPaletteCycleExtractor
{
    /// <summary>The most frames the cycle may hold: its durations are read through a byte-sized index.</summary>
    private const int MaximumFrames = 255;

    /// <summary>
    /// Each frame's hold and highlight colour, read until the cartridge's $FF duration terminator. A frame's highlight
    /// inks hold one colour, which is its look.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">The cycle has no terminator, a frame holds for no ticks, or a frame's highlight colours differ.</exception>
    internal static MapPaletteCycle Decode(ISnesAddressSpace bus)
    {
        var durations = new List<int>();
        var highlights = new List<RgbColor>();
        for (int frame = 0; frame <= MaximumFrames; frame++)
        {
            int duration = bus.ReadCartridgeByte(MapSourceDefinitions.Animation.PaletteTiming + frame * MapSourceDefinitions.Animation.PaletteTimingStride);
            if (duration == byte.MaxValue)
                return new([.. durations], [.. highlights]);
            if (frame == MaximumFrames)
                break;
            if (duration == 0)
                throw new InvalidDataException($"Map highlight frame {frame} holds for no ticks.");
            RgbColor[] highlight = [.. MapPaletteCycleFormat.HighlightInks.Select(ink => RgbColor.FromWordIgnoringTopBit(RomDataReader.ReadWordFixedBank(bus,
                MapSourceDefinitions.Animation.PaletteColors + (frame * MapPaletteCycleFormat.ColorCount + ink) * sizeof(ushort))))];
            if (highlight.Distinct().Count() != 1)
                throw new InvalidDataException($"Map highlight frame {frame}'s highlight colours differ.");
            durations.Add(duration);
            highlights.Add(highlight[0]);
        }
        throw new InvalidDataException("Map highlight cycle has no terminator within its byte-sized frame range.");
    }
}
