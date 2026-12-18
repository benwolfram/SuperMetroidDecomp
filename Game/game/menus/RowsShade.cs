using Godot;

namespace Game.Menus;

/// <summary>
/// A shade over what lies beneath a menu's page, from the display's left edge to a line across the standard screen
/// (<see cref="RightEdge"/>): the rows of a page laid over the whole of the picture beneath it, as the Graphics page is
/// over its picture of the game (#4453), stand on it and read clearly, while the picture shows through it and whole
/// right of it.
/// </summary>
public partial class RowsShade : Node2D
{
    /// <summary>Far enough beyond any display that the shade reaches every edge of it but the line.</summary>
    private const float Far = 1 << 14;

    /// <summary>How much of what is beneath the shade hides.</summary>
    private const float Opacity = 0.65f;

    /// <summary>The line across the standard screen the shade reaches to.</summary>
    public required int RightEdge { get; init; }

    /// <inheritdoc/>
    public override void _Draw() => DrawRect(new Rect2(-Far, -Far, RightEdge + Far, 2 * Far), new Color(0, 0, 0, Opacity));
}
