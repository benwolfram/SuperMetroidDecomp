using SuperMetroid.AssetExtraction.Samus.Artwork;
namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The shape of Samus's charge-related body palettes: suits, phases, frames and colours.</summary>
public static partial class SamusChargeColorFormat
{
    /// <summary>Six playback phases per suit, matching native charge lists $91:D7DB/$D7E7/$D7F3 and pseudo-Screw lists $D805/$D811/$D81D.</summary>
    public const int PhasesPerSuit = 6;
    /// <summary>Ten Hyper-shot playback frames in the native $91:D82B–$D83D reverse palette sequence.</summary>
    public const int HyperFrameCount = 10;
    /// <summary>Sixteen RGB5 words per Samus OBJ palette row, including the retained transparent-slot word and fifteen visible inks.</summary>
    public const int ColorsPerPalette = SamusColourSets.ColoursPerSet;
}
