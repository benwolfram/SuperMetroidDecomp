using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.AssetExtraction.Assets;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The shape of the Hyper Beam's full-body palette cycle.</summary>
public static partial class SamusHyperBeamColorFormat
{
    /// <summary>Ten authored palette phases; this count does not specify the number of gameplay updates between phases.</summary>
    public const int FrameCount = SamusShadeDefinitions.FullBodyCycles.HyperBeamShadeCount;
    /// <summary>Sixteen colors in each complete OBJ palette, including transparent index zero and fifteen opaque ink slots.</summary>
    public const int ColorsPerFrame = SamusColourSets.ColoursPerSet;
    /// <summary>Required frame-by-color dimensions of the editable document.</summary>
    internal static FixedGridShape Shape => new(FrameCount, ColorsPerFrame);
}
