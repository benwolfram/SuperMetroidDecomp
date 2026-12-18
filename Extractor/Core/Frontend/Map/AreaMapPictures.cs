using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rendering;

namespace SuperMetroid.Core.Frontend.Map;

/// <summary>
/// Shows an area map as the map screens draw it (#1467): a picture grid of the map's cells, each the extracted picture of
/// the cell (#1513) in the shade the screen shows it in.
/// </summary>
internal static partial class AreaMapPictures
{
    /// <summary>The frame name of the picture of <paramref name="shown"/>'s cell in its shade.</summary>
    internal static string FrameName(ShownMapCell shown) => $"Map.Cell.{shown.Cell.Name}.{MapCellShadeKeys.Written.Of(shown.Shade)}";

    /// <summary>The frame name of <paramref name="area"/>'s room-map frame page.</summary>
    internal static string RoomFrameName(AreaId area) => $"Map.RoomFrame.{AreaIdKeys.Written.Of(area)}";

    /// <summary>The frame name of the world map's foreground page in an area's world-map sheet.</summary>
    internal const string WorldForegroundFrame = "World.Foreground";

    /// <summary>The frame name of an area's world-map background page in its world-map sheet.</summary>
    internal const string WorldBackgroundFrame = "World.Background";
}
