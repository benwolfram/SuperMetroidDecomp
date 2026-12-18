using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The extracted ten-frame full-body Hyper Beam colour cycle, every frame's colours kept as extracted.</summary>
public sealed partial class SamusHyperBeamColors
{
    /// <summary>Every extracted cycle frame's sixteen colours, in cycle order.</summary>
    internal readonly RgbColor[][] frames;

    /// <summary>Keeps copies of the complete extracted cycle.</summary>
    /// <param name="frames">All <see cref="SamusHyperBeamColorFormat.FrameCount"/> frames of <see cref="SamusHyperBeamColorFormat.ColorsPerFrame"/> colours, in cycle order.</param>
    /// <exception cref="InvalidDataException">The cycle is missing a frame or a colour.</exception>
    internal SamusHyperBeamColors(RgbColor[][] frames)
    {
        if (!SamusHyperBeamColorFormat.Shape.Fits(frames))
            throw new InvalidDataException("Samus Hyper Beam colors require ten frames of sixteen colors.");
        this.frames = [.. frames.Select(frame => (RgbColor[])frame.Clone())];
    }

    /// <summary>
    /// The extracted colours keyed by what they show (#1464): every cycle frame's suit colours, in cycle order. The
    /// document's frame-by-colour layout ends here.
    /// </summary>
    public SamusHyperBeamColours ToColours() =>
        new([.. frames.Select(frame => frame.ToImmutableArray())]);
}
