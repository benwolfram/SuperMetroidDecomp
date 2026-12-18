using Godot;

namespace Engine.World;

/// <summary>
/// The part of a backdrop's picture that lies in front of the things standing in the room: the near wall of a
/// chamber, drawn by the cartridge over whoever stands in it. Its backdrop makes it, keeps it at its own depth
/// (<see cref="RoomDepth.BackdropInFront"/>) and draws it; it moves and changes colour with the backdrop.
/// </summary>
[Tool]
public partial class BackdropFront : Node2D
{
    /// <summary>The backdrop whose picture's front part it shows.</summary>
    internal Backdrop? Of { get; set; }

    /// <inheritdoc/>
    public override void _Draw() => Of?.DrawFront(this);
}

/// <summary>
/// What of a backdrop's picture glows (the experiment of #3999): its emission map, drawn over the picture unlit and added
/// on, the world's dark undone for it and as much of it given as every glow is (<see cref="WorldLight.Given"/>), and
/// lighting nothing, as far-off screens shine (the Wrecked Ship's screens that
/// show metroids). Its backdrop makes it the first time its picture has a map, draws it laid as the picture is, and
/// steps it with the picture. Shown while the experiment's glows are. Presentation alone: nothing of play reads it.
/// </summary>
public partial class BackdropGlow : Node2D
{
    /// <summary>The backdrop whose picture's glow it shows.</summary>
    internal Backdrop? Of { get; set; }

    public BackdropGlow() => Material = new CanvasItemMaterial
    {
        BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded,
    };

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (FindRoom() is not { } room)
            return;
        Visible = room.Session.Light.Shows(Look.Lighting);
        SelfModulate = room.Session.Light.Glowing;
    }

    /// <summary>The room it is in: the nearest above it.</summary>
    private Room? FindRoom()
    {
        for (Node? node = GetParent(); node is not null; node = node.GetParent())
        {
            if (node is Room room)
                return room;
        }

        return null;
    }

    /// <inheritdoc/>
    public override void _Draw() => Of?.DrawGlow(this);
}
