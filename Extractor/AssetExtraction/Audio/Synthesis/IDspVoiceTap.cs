namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>
/// Follows the S-DSP's voices cycle by cycle for a render that plays them at another rate: where each reads in the frames
/// it plays, how fast it steps, its envelope and its volume. A tap only reads; the DSP's own output is unchanged.
/// </summary>
internal interface IDspVoiceTap
{
    /// <summary>Voice <paramref name="voice"/> ran one cycle.</summary>
    /// <param name="voice">The voice, 0 through 7.</param>
    /// <param name="played">The frames it plays since its key-on.</param>
    /// <param name="position">Where in them it reads this cycle.</param>
    /// <param name="step">The frames it advances a cycle.</param>
    /// <param name="envelope">Its envelope level, 0 through 0x7FF.</param>
    /// <param name="volumeLeft">Its signed left volume.</param>
    /// <param name="volumeRight">Its signed right volume.</param>
    /// <param name="dry">Whether the tap plays it: it reaches the main mix, plays a keyed sample, and not the noise generator.</param>
    void Cycled(int voice, PlayedSamples played, double position, double step, int envelope, int volumeLeft, int volumeRight, bool dry);

    /// <summary>The cycle ended with the given master volumes and mute flag.</summary>
    void CycleEnded(int masterLeft, int masterRight, bool mute);

    /// <summary>
    /// A frame of native output was copied out: <paramref name="side"/> is its echo and noise-voice output alone,
    /// interleaved stereo at the native rate, which the tap's own render of the sample voices leaves to the DSP.
    /// </summary>
    void FrameEnded(ReadOnlySpan<short> side);
}
