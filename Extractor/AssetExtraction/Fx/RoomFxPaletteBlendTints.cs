using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.Core.Fx.Artwork;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>The tints the room-FX palette blends colour (<see cref="RoomFxPaletteBlendDefinitions"/>).</summary>
public static partial class RoomFxPaletteBlendTints
{
    /// <summary>The eight tints, in the order the extractor reads their blends.</summary>
    public static IEnumerable<RoomEffectTint> All
    {
        get
        {
            yield return RoomEffectTint.Lava;
            yield return RoomEffectTint.LandingSiteRain;
            yield return RoomEffectTint.IndigoMaridiaWater;
            yield return RoomEffectTint.WaterAndAcid;
            yield return RoomEffectTint.Fog;
            yield return RoomEffectTint.TealMaridiaWater;
            yield return RoomEffectTint.GreenMaridiaWater;
            yield return RoomEffectTint.PurpleMaridiaWater;
        }
    }
}
