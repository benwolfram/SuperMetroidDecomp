using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

/// <summary>
/// The destruction's editable Mode 7 maps (#1467): two destruction views and the native clear-map slice, which the extractor
/// composes the Ceres floor's shots from; the game draws those extracted floor pictures and reads none of these cells.
/// </summary>
public sealed partial class CeresDestructionMaps
{
    /// <summary>Retains the validated map cells.</summary>
    private CeresDestructionMaps(byte[] views) => Views = views;

    /// <summary>Two destruction views followed by the native clear-map slice, one map-lane byte per cell.</summary>
    public ReadOnlyMemory<byte> Views { get; }

    /// <summary>The three views' cells, in order.</summary>
    internal static CeresDestructionMaps Of(byte[] views)
    {
        if (Ensure.NotNull(views).Length != CeresDestructionMapFormat.MapByteCount)
            throw new InvalidDataException("Ceres destruction requires three ordered 32x24 maps.");
        return new CeresDestructionMaps(views);
    }
}
