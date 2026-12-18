using Godot;

namespace Engine.World;

/// <summary>
/// A room's tiles drawn a second time, somewhere else: over a cover of the screen, in the colours that stay lit
/// under it (<see cref="Ui.LitColours"/>, given as its material). Whoever makes it puts it where its terrain is on
/// screen each update (<see cref="Follow"/>); it draws what the terrain draws and nothing of its own.
/// </summary>
public partial class LitTiles : Node2D
{
    /// <summary>The terrain whose tiles it draws.</summary>
    public Terrain? Of { get; set; }

    /// <summary>Puts it where its terrain is on screen now. Its tiles are drawn again as the terrain's change.</summary>
    public void Follow()
    {
        if (Of is null)
            return;
        GlobalPosition = Of.GlobalPosition;
    }

    private bool _drawing;

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        // Its tiles, drawn in pieces beneath it (TileChunks) as the terrain's own are, every tile of every layer.
        if (_drawing || Of is not { } terrain)
            return;
        _drawing = true;
        TileChunks.DrawFor(terrain, this, (on, tiles) => terrain.DrawTiles(on, null, tiles));
    }
}
