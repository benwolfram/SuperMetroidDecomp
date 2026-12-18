using SuperMetroid.AssetExtraction.Assets;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The shape of the colour payloads at $8D:D906..D9CA.</summary>
public static partial class HyperBeamFxColorFormat
{
    /// <summary>Ten palette rows in the native <c>$8D:D900</c> cycle: red, yellow, green, blue and magenta endpoints, with intervening rows between them.</summary>
    public const int FrameCount = SamusColourSets.HyperBeamCycleFrames;
    /// <summary>Eight colors per native palette record, written to OBJ palette 6 colors 1..8; control words and frame duration are not included.</summary>
    public const int ColorsPerFrame = SamusColourSets.HyperBeamColours;
}
