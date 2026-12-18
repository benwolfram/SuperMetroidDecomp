using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Decodes Mother Brain's rainbow, grey and normal colour frames.</summary>
internal static partial class MotherBrainRainbowPaletteExtractor
{
    /// <summary>
    /// Her rainbow cycle, her fades to grey as she is drained and back from it as she revives, her fake death's fade to
    /// grey, and her normal colours, each table followed to its zero terminator.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A table ends early or lacks its terminator.</exception>
    internal static MotherBrainRainbowPalette Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new MotherBrainRainbowPalette(
            ReadTable(MotherBrainSourceDefinitions.Palettes.RainbowPointerTable, MotherBrainRainbowColourFormat.RainbowFrameCount,
                MotherBrainRainbowPaletteGeometry.ColorCount, MotherBrainRainbowPaletteGeometry.ColorCount),
            new(ReadTable(MotherBrainSourceDefinitions.Palettes.DrainedToGreyPointerTable, MotherBrainRainbowPaletteGeometry.GreyFrameCount,
                MotherBrainRainbowPaletteGeometry.DrainedColors, MotherBrainRainbowPaletteGeometry.BackLegCount)),
            new(ReadTable(MotherBrainSourceDefinitions.Palettes.RevivalFromGreyPointerTable, MotherBrainRainbowPaletteGeometry.GreyFrameCount,
                MotherBrainRainbowPaletteGeometry.RevivalColors, MotherBrainRainbowPaletteGeometry.BackLegCount)),
            new(ReadFakeDeathToGrey()),
            ReadFrame(MotherBrainSourceDefinitions.Palettes.NormalBrainColors, MotherBrainRainbowPaletteGeometry.ColorCount,
                MotherBrainRainbowPaletteGeometry.ColorCount, legSource: MotherBrainSourceDefinitions.Palettes.NormalRearLegColors));

        MotherBrainRainbowPalette.PaletteFrame[] ReadTable(int table, int frames, int bodyCount, int legCount)
        {
            var values = new MotherBrainRainbowPalette.PaletteFrame[frames];
            for (int frame = 0; frame < frames; frame++)
            {
                int pointer = bus.ReadCartridgeWord(table + frame * sizeof(ushort));
                if (pointer == 0)
                    throw new InvalidDataException($"Mother Brain palette table ${table:X6} ends before frame {frame}.");
                int source = MotherBrainSourceDefinitions.Palettes.PaletteBank | pointer;
                // A table frame lays its back legs' colours right after its body's.
                values[frame] = ReadFrame(source, bodyCount, legCount, legSource: source + bodyCount * sizeof(ushort));
            }
            if (bus.ReadCartridgeWord(table + frames * sizeof(ushort)) != 0)
                throw new InvalidDataException($"Mother Brain palette table ${table:X6} lacks its native terminator.");
            return values;
        }

        MotherBrainRainbowPalette.PaletteFrame[] ReadFakeDeathToGrey()
        {
            var frames = new MotherBrainRainbowPalette.PaletteFrame[MotherBrainFakeDeathFadeDefinitions.FrameCount];
            for (int frame = 0; frame < frames.Length; frame++)
            {
                int pointer = bus.ReadCartridgeWord(MotherBrainSourceDefinitions.Palettes.FakeDeathToGreyPointerTable + frame * sizeof(ushort));
                if (pointer == 0)
                    throw new InvalidDataException($"Mother Brain fake-death fade ends before frame {frame}.");
                frames[frame] = new(CartridgeColours.RowAsShown(bus, MotherBrainSourceDefinitions.Palettes.PaletteBank | pointer,
                    MotherBrainRainbowPaletteGeometry.FakeDeathColors), []);
            }
            if (bus.ReadCartridgeWord(MotherBrainSourceDefinitions.Palettes.FakeDeathToGreyPointerTable + frames.Length * sizeof(ushort)) != 0)
                throw new InvalidDataException("Mother Brain fake-death fade lacks its native terminator.");
            return frames;
        }

        MotherBrainRainbowPalette.PaletteFrame ReadFrame(int source, int bodyCount, int legCount, int legSource) =>
            new(CartridgeColours.RowAsShown(bus, source, bodyCount), CartridgeColours.RowAsShown(bus, legSource, legCount));
    }
}
