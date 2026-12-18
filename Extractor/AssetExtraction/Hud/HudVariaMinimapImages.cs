using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Map;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>A tile of VARIA's map as the HUD's map draws it (#3032), in the colours of a cell explored, not yet, or where Samus is.</summary>
internal sealed partial record HudVariaMinimapCellImage(VariaMapTile Tile, MinimapShade Shade) : HudImage
{
    /// <inheritdoc/>
    public override string FrameName => $"Hud.VariaMinimap.{Tile.Name}.{MinimapShadeKeys.Written.Of(Shade)}";
}

/// <summary>An item mark as the HUD's map draws it over a cell (#3041), in the colours of an explored cell.</summary>
internal sealed partial record HudVariaMinimapMarkImage(VariaMapMark Mark) : HudImage
{
    /// <inheritdoc/>
    public override string FrameName => $"Hud.VariaMinimap.Mark.{Mark}";
}
