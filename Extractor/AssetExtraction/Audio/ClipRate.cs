using System.Numerics;
using SuperMetroid.Core.Audio;
using SuperMetroid.AssetExtraction.Audio.Synthesis;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>
/// The rate clips are rendered at, as a whole number of frames in each 60-Hz update: the S-DSP's native 534, or another a game's own mixer, tied to no clock, plays them at. Every position the driver analysis finds is a native sample; a clip at another rate places it at the same
/// moment, so updates' boundaries fall on whole frames in both.
/// </summary>
/// <param name="FramesPerUpdate">Frames in one update.</param>
internal sealed partial record ClipRate(int FramesPerUpdate)
{
    /// <summary>The S-DSP's own rate: 534 frames an update, 32,040 a second.</summary>
    internal static ClipRate Native { get; } = new(ManagedSnesDsp.NativeStereoFramesPerVideoFrame);

    /// <summary>Frames a second.</summary>
    internal int SampleRate => FramesPerUpdate * 60;

    /// <summary>Whether clips at this rate are the DSP's own output, frame for frame.</summary>
    internal bool IsNative => FramesPerUpdate == ManagedSnesDsp.NativeStereoFramesPerVideoFrame;

    /// <summary>The frame at this rate that native sample <paramref name="native"/>, counted from frame 0, falls on.</summary>
    internal long Frame(long native)
    {
        long update = Math.DivRem(native, ManagedSnesDsp.NativeStereoFramesPerVideoFrame, out long within);
        return update * FramesPerUpdate + (long)Math.Round(within * (double)FramesPerUpdate / ManagedSnesDsp.NativeStereoFramesPerVideoFrame);
    }

    /// <summary>The native moment of frame <paramref name="frame"/> at this rate, in native samples from frame 0.</summary>
    internal double NativeAt(long frame) => frame * (double)ManagedSnesDsp.NativeStereoFramesPerVideoFrame / FramesPerUpdate;

    /// <summary>A beat length in native samples as a beat length in this rate's frames, exactly.</summary>
    internal BeatLength Beat(BeatLength native)
    {
        long frames = checked(native.Frames * FramesPerUpdate);
        long beats = checked(native.Beats * ManagedSnesDsp.NativeStereoFramesPerVideoFrame);
        long divisor = (long)BigInteger.GreatestCommonDivisor(frames, beats);
        return new BeatLength(frames / divisor, beats / divisor);
    }
}
