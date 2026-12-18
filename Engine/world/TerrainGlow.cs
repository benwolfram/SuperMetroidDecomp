using Godot;

namespace Engine.World;

/// <summary>
/// What of a room's tiles glows by their pictures' emission maps (#4393): each map drawn over its tile, unlit and added
/// on, the world's dark undone for it and as much of it given as every glow is (<see cref="WorldLight.Given"/>), lighting nothing, as a backdrop's glow is (<see cref="BackdropGlow"/>): the lamp
/// on the housing a growing shutter hangs from. Its terrain makes it as it enters play lit, at the depth of the tiles'
/// parts in front and after their light there, so it lies over every part of a tile, the housing's front too; and has
/// its pieces drawn again as its tiles change. Shown while the glows are. Presentation alone: nothing of play reads it.
/// </summary>
public partial class TerrainGlow : Node2D
{
    public TerrainGlow() => Material = new CanvasItemMaterial
    {
        BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded,
    };

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (GetParent()?.GetParent() is not Room room)
            return;
        Visible = room.Session.Light.Shows(Look.Lighting);
        SelfModulate = room.Session.Light.Glowing;
    }
}
