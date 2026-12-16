using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game;

/// <summary>
/// The sight line of the control style's free aim (<see cref="Settings.FreeAim"/>): a thin line from her muzzle along the
/// angle she aims, to the first terrain, solid or enemy in its way, or <see cref="Reach"/> pixels out. Shown only while the free
/// aim is in force and its style asks for a sight; it is a look alone, and play never reads it.
/// </summary>
public sealed partial class AimSight : Node2D
{
    /// <summary>How far the line reaches with nothing in its way, in pixels: a screen across.</summary>
    private const int Reach = 256;

    /// <summary>The line's colour: a red of the visor's, mostly opaque.</summary>
    private static readonly Color Line = new(1f, 0.25f, 0.2f, 0.8f);

    /// <summary>Whose aim it shows.</summary>
    public Samus? Of { get; init; }

    /// <summary>Where the line ends, from where it starts, in pixels; none while it is not shown.</summary>
    private Vector2? _end;

    /// <inheritdoc/>
    public override void _Ready()
    {
        ZIndex = RoomDepth.Frontmost;
        ZAsRelative = false;
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        Vector2? end = null;
        if (Of is { FreeHeading: { } heading } samus && samus.Visible && samus.GetParent() is Room room
            && Settings.ControlStyle.Of(room.Session).Aim is { Sight: true })
        {
            // The line starts at the barrel's end, between pixels as her arm turns, and looks for walls from its pixel.
            Vector2 tip = samus.BarrelTip;
            PixelPosition muzzle = samus.Position + PixelOffset.FromWhole((int)MathF.Round(tip.X), (int)MathF.Round(tip.Y));
            GlobalPosition = samus.GlobalPosition + tip;
            (int across, int down) = Settings.FreeAim.Along(heading);
            int reached = Reach;
            for (int step = 1; step <= Reach; step++)
            {
                var at = new PixelRect(muzzle.X.Whole + (across * step / 256), muzzle.Y.Whole + (down * step / 256), 1, 1);
                if (!room.Mover.IsFree(at, samus, samus.BodyMoves) || Hits(room, at))
                {
                    reached = step;
                    break;
                }
            }

            end = new Vector2(across * reached / 256f, down * reached / 256f);
        }

        if (end != _end)
        {
            _end = end;
            QueueRedraw();
        }
    }

    /// <summary>Whether a live enemy a shot could hit covers the pixel.</summary>
    private static bool Hits(Room room, PixelRect at)
    {
        foreach (Enemy enemy in room.Enemies)
        {
            if (!enemy.IsDead && !enemy.IsSafeFromHits && enemy.OwnRect is { } own && own.Overlaps(at))
                return true;
        }

        return false;
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_end is { } end)
            DrawLine(Vector2.Zero, end, Line, 1f);
    }
}
