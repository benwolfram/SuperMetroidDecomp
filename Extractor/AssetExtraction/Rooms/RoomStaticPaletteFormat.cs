using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>One editable RGB5 palette file per distinct graphics-set color source.</summary>
public static partial class RoomStaticPaletteFormat
{
    /// <summary>The background colours a room's palette selects: eight sixteen-colour rows.</summary>
    public const int ColorCount = 128;

    /// <summary>The bytes of a room palette's packed colours, two per colour.</summary>
    public const int ByteCount = ColorCount * ColourWordCodec.ByteCount;
}
