
using SuperMetroid.Core.Frontend.Intro;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>Stable identities and rectangle shape of the four portrait eye drawings. The extracted cells are the drawings; timing and pixels are outside this retained scope.</summary>
public static partial class IntroEyeTilemapFormat
{
    /// <summary>Number of BG cells across each eye rectangle.</summary>
    public const int Columns = 3;
    /// <summary>Number of BG cells down each eye rectangle.</summary>
    public const int Rows = 2;
    /// <summary>Number of row-major tilemap cells in each frame.</summary>
    public const int CellsPerFrame = Columns * Rows;

    /// <summary>The four eye drawings in the order the document lists them.</summary>
    internal static IReadOnlyList<IntroEyeFrame> Eyes { get; } =
        [IntroEyeFrame.Open, IntroEyeFrame.HalfOpen, IntroEyeFrame.Closed, IntroEyeFrame.Deadpan];

}
