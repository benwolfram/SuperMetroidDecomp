using Godot;

namespace Engine.Ui;

/// <summary>
/// A flash over a choice the player tapped on a touch screen (#4838): a light rectangle over it, fading away over a few
/// updates, so that the player sees the tap was taken. It frees itself once it has faded. A mouse's click does not flash.
/// </summary>
public partial class TapFlash : Node2D
{
    /// <summary>How many updates it fades over, and how light it is as it begins.</summary>
    public const int Updates = 12;
    private const float Lightest = 0.6f;

    private int _left = Updates;

    /// <summary>The rectangle it flashes, in its parent's coordinates.</summary>
    public Rect2 Area { get; init; }

    /// <summary>Flashes <paramref name="area"/>, given in <paramref name="parent"/>'s coordinates, over what else it shows.</summary>
    public static void Over(Node parent, Rect2 area)
    {
        ArgumentNullException.ThrowIfNull(parent);
        parent.AddChild(new TapFlash { Name = "TapFlash", Area = area, ZIndex = (int)RenderingServer.CanvasItemZMax - 1 });
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (--_left <= 0)
        {
            QueueFree();
            return;
        }

        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw() => DrawRect(Area, new Color(1, 1, 1, Lightest * _left / Updates));
}

/// <summary>
/// A menu's take of a choice asked for by a tap (#4838), put off while the choice flashes, so that the player sees what
/// they tapped before the menu acts on it; a click takes at once. A menu asks it once an update.
/// </summary>
public sealed class TapTake
{
    private int _left;

    /// <summary>
    /// Whether the menu takes its choice this update: one the pointer takes now that is no tap (<paramref name="takes"/>,
    /// <paramref name="tapped"/>), or one a tap took, its flash played out. A tap's take begins the flash
    /// (<paramref name="flash"/>) and waits it out.
    /// </summary>
    public bool Taken(bool takes, bool tapped, Action flash)
    {
        ArgumentNullException.ThrowIfNull(flash);
        bool due = _left > 0 && --_left == 0;
        if (!takes || !tapped)
            return takes || due;
        flash();
        _left = TapFlash.Updates;
        return due;
    }
}
