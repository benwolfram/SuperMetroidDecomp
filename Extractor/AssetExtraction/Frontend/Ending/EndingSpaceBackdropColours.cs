using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.AssetExtraction.Fx.PaletteFx;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.Core.Fx.ColourEffects;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>
/// The backdrops of the space behind the exploding planet (#1583), by frame of the space's colour effect. The extractor takes
/// them from the palette-effect colours, which are its cartridge data (#1637): the space's records are the shared whiteout
/// ramp's, and each record's first colour is the backdrop it shows. The extracted ending backdrops hold them in frame order,
/// and the game reads these backdrops and no other palette-effect colour.
/// </summary>
internal static partial class EndingSpaceBackdropColours
{
    /// <summary>The backdrop each record of the space's colours shows, read from <paramref name="colours"/>.</summary>
    /// <param name="colours">The extractor's palette-effect colours.</param>
    /// <exception cref="InvalidDataException">A record's first colour is not defined.</exception>
    internal static EndingSpaceBackdrops From(IPaletteFxColorSource colours)
    {
        Ensure.NotNull(colours);
        PaletteFxColorFrames frames = ZebesExplosionWhiteoutPaletteFxColorDefinitions.ColorFrames;
        var backdrops = new RgbColor[frames.FrameCount];
        for (int frame = 0; frame < frames.FrameCount; frame++)
        {
            PaletteFxColorKey first = frames.Color(frame, 0);
            backdrops[frame] = colours.TryReadColor(first, out RgbColor backdrop)
                ? backdrop
                : throw new InvalidDataException($"Palette-FX record {first.Record.Record}'s first colour has no definition.");
        }
        return FromFrameOrder(backdrops);
    }

    /// <summary>The space's backdrops from one colour for each frame of its colour effect, first frame first.</summary>
    /// <param name="backdrops">Each frame's backdrop, first frame first.</param>
    /// <exception cref="InvalidDataException">The backdrops are not one for each frame.</exception>
    internal static EndingSpaceBackdrops FromFrameOrder(ReadOnlySpan<RgbColor> backdrops)
    {
        PaletteFxColorFrames frames = ZebesExplosionWhiteoutPaletteFxColorDefinitions.ColorFrames;
        if (backdrops.Length != frames.FrameCount)
            throw new InvalidDataException($"The space behind the exploding planet requires a backdrop for each of its {frames.FrameCount} frames.");
        var byFrame = new Dictionary<ColourEffectFrame, RgbColor>(frames.FrameCount);
        for (int frame = 0; frame < frames.FrameCount; frame++)
            byFrame.Add(frames.Frame(frame).Frame, backdrops[frame]);
        return new EndingSpaceBackdrops(byFrame);
    }
}
