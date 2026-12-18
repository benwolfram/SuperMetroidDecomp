namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>How an S-DSP voice reads its sample between source frames.</summary>
internal enum VoiceInterpolation
{
    /// <summary>The hardware's four-tap Gaussian filter, exactly as the console plays it.</summary>
    Gaussian,

    /// <summary>A band-limited windowed sinc, without the Gaussian filter's dulling of the sample.</summary>
    BandLimited,
}
