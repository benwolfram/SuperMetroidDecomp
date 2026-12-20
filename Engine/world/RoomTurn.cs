using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// A turn a room is shown with: the player, what the player launches, and the objects of the room it names, are drawn
/// where turning them about a point puts them. It changes only where things are shown, never where they are, and what it does not name is
/// shown where it stands.
/// </summary>
/// <param name="Radians">How far it is turned, clockwise on screen.</param>
/// <param name="Centre">The point it is turned about, in the room.</param>
/// <param name="Objects">The objects of the room shown turned with the player; none where it names none.</param>
/// <param name="Leans">
/// Whether the room is shown tilting as one: every object of the room is turned, and the player and the objects lean
/// with the turn, shown at their exact turned place. Otherwise, as the cartridge drew it, what is turned stays upright
/// and is moved to the nearest whole pixel.
/// </param>
public readonly record struct RoomTurn(double Radians, PixelPosition Centre, IReadOnlyCollection<RoomObject>? Objects = null, bool Leans = false)
{
    /// <summary>Whether an object of the room is one of those shown turned.</summary>
    public bool Turns(RoomObject thing) => Leans || (Objects is not null && Objects.Contains(thing));

    /// <summary>Where a place in the room is shown under this turn, to the whole pixel.</summary>
    public PixelPosition Turned(PixelPosition place)
    {
        (double x, double y) = Exactly(place);
        return PixelPosition.FromWhole((int)Math.Round(x), (int)Math.Round(y));
    }

    /// <summary>Puts a node where this turn shows <paramref name="place"/>: leaning with it, exactly, where the room tilts as one.</summary>
    public void Show(Node2D node, PixelPosition place, bool leans = true)
    {
        if (!Leans)
        {
            EntityNode.Show(node, Turned(place));
            return;
        }

        (double x, double y) = Exactly(place);
        node.Position = new Vector2((float)x, (float)y);
        if (leans)
            node.Rotation = (float)Radians;
    }

    private (double X, double Y) Exactly(PixelPosition place)
    {
        int across = place.X.Whole - Centre.X.Whole, down = place.Y.Whole - Centre.Y.Whole;
        double cosine = Math.Cos(Radians), sine = Math.Sin(Radians);
        return (Centre.X.Whole + across * cosine - down * sine, Centre.Y.Whole + across * sine + down * cosine);
    }
}
