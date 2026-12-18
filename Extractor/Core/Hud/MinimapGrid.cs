using System.Collections.Immutable;
using SuperMetroid.Core.Hud.Artwork;

namespace SuperMetroid.Core.Hud;

/// <summary>
/// What the HUD's minimap shows (#1985): the area map's cells around Samus's, each place named by its offset in map cells
/// from her cell, two columns either side of it and one row above and below.
/// </summary>
public sealed partial class MinimapGrid
{
    /// <summary>The columns either side of Samus's cell and the rows above and below it that the minimap shows.</summary>
    public static Offset16<MapTiles> Reach =>
        new((GameplayHudDefinitions.MinimapSize.X - 1) / 2, (GameplayHudDefinitions.MinimapSize.Y - 1) / 2);
}
