namespace SuperMetroid.Core.Areas.Ceres;

/// <summary>
/// How the debris falling in Ceres's pre-elevator hall during the escape chooses its piece, from the current random
/// sample read without drawing (#1548), where each piece falls from and how it falls.
/// </summary>
internal static partial class CeresFallingDebrisDefinitions
{
    /// <summary>The downward speed a piece starts its fall with: a sixteenth of a pixel per update.</summary>
    internal static readonly SignedEightEight StartingFallSpeed = SignedEightEight.FromPixelFraction(1, 16);

    /// <summary>
    /// The speed a falling piece gains each update before it moves: a sixteenth of a pixel per update, so its first
    /// update already moves it an eighth of a pixel.
    /// </summary>
    internal static readonly SignedEightEight FallAcceleration = SignedEightEight.FromPixelFraction(1, 16);
}
