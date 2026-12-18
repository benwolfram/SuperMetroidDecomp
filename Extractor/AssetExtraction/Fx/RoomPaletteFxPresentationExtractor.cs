using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.AssetExtraction.Fx.PaletteFx;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>Decodes the room palette effects' colour frames.</summary>
internal static partial class RoomPaletteFxPresentationExtractor
{
    /// <summary>
    /// Every room and cinematic palette effect's colours, keyed by the colour each frame writes. A program's runs share
    /// its first run's colour words, so each run's keys take the same colours.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A run's frames differ in shape from its program's first run's.</exception>
    internal static RoomPaletteFxPresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var colors = new Dictionary<PaletteFxColorKey, RgbColor>();
        foreach (RoomPaletteFxProgram program in RoomPaletteFxPrograms.All)
        {
            RgbColor[][] frames = PaletteFxColorExtraction.ReadFrames(bus, program.Runs[0].Frames);
            foreach (RoomPaletteFxRun run in program.Runs)
            {
                if (frames.Length != run.Frames.FrameCount || frames.Any(frame => frame.Length != run.Frames.ColorsPerFrame))
                    throw new InvalidDataException($"Room palette-FX {run.Owner} differs in shape from its program's first run.");
                for (int frame = 0; frame < frames.Length; frame++)
                {
                    for (int index = 0; index < frames[frame].Length; index++)
                        colors.Add(run.Frames.Color(frame, index), frames[frame][index]);
                }
            }
        }
        return new RoomPaletteFxPresentation(colors);
    }
}
