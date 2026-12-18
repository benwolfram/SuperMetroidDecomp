using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;

using SuperMetroid.AssetExtraction.Video;
using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Fx.PaletteFx;
namespace SuperMetroid.AssetExtraction.Frontend.Title;

/// <summary>Decodes the title screen's colours and its animated colour frames.</summary>
internal static partial class TitlePaletteExtractor
{
    /// <summary>The title's whole CGRAM image, its two ambient palette effects' colours, the copyright skip's two colours and the crying Baby's.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static TitlePalettePresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var source = new SnesCgram();
        CartridgePaletteReader.LoadToCgram(source, bus, TitleSourceDefinitions.Palette);
        ImmutableArray<RgbColor> screen = [.. new CgramPalettes(source).Image];
        if (screen.Length != ScreenColourImage.ColorCount)
            throw new InvalidDataException($"The title's colours number {screen.Length}, not {ScreenColourImage.ColorCount}.");
        var animated = new Dictionary<PaletteFxColorKey, RgbColor>();
        foreach (TitleScreenAmbientPaletteFxColorDefinition definition in (TitleScreenAmbientPaletteFxColorDefinition[])[
                     TitleScreenAmbientPaletteFxColorDefinitions.TubeLight, TitleScreenAmbientPaletteFxColorDefinitions.Displays])
        {
            RgbColor[][] frames = PaletteFxColorExtraction.ReadFrames(bus, definition.ColorFrames);
            for (int frame = 0; frame < frames.Length; frame++)
            {
                for (int index = 0; index < frames[frame].Length; index++)
                    animated.Add(definition.Color(frame, index), frames[frame][index]);
            }
        }
        var babyCries = TitleSourceDefinitions.BabyCryColours.ToDictionary(cry => cry.Key, cry =>
            CartridgeColours.Row(bus, cry.Value, TitleSheetInks.GroupColours, $"Title Baby Metroid {cry.Key} cry"));
        return new TitlePalettePresentation(screen, animated, TitleSkipCopyrightColours.White, TitleSkipCopyrightColours.Tint, babyCries);
    }
}
