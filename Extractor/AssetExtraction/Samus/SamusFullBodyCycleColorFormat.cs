using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The shape of Samus's full-body palette cycles.</summary>
public static partial class SamusFullBodyCycleColorFormat
{
    /// <summary>Number of supported suit variants: Power, Varia, and Gravity.</summary>
    public const int SuitCount = 3;
    /// <summary>Number of ordered palette shades in each family and suit.</summary>
    public const int ShadesPerSuit = 4;
    /// <summary>Number of RGB5 entries in each complete Samus OBJ palette.</summary>
    public const int ColorsPerPalette = SamusColourSets.ColoursPerSet;
    /// <summary>Four distinct shade palettes in each of four families for three suits.</summary>
    public const int PaletteCount = SuitCount * ShadesPerSuit * 4;
}
