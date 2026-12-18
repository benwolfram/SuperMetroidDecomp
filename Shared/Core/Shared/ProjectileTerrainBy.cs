namespace Rebirth.Shared;

/// <summary>What of a projectile meets terrain.</summary>
public enum ProjectileTerrainBy
{
    /// <summary>
    /// All it covers, tried at every pixel of its way: anything solid in it stops it, and so does the room's edge.
    /// </summary>
    Body,

    /// <summary>
    /// Its middle point alone, tried once for each way it moves, where the move ended: it moves the whole of its
    /// speed across and its middle is tried, then, if that did not stop it, the whole of its speed down and its
    /// middle is tried again. So a fast one passes what it steps over, and one that is stopped ends where the move
    /// left it, inside what it met. Its width and height are only what targets and solids meet. Outside the room
    /// nothing stops it, and a way out of the room does.
    /// </summary>
    Middle,

    /// <summary>
    /// The edge it leads with, tried once for each way it moves, where the move ended: it moves the whole of its
    /// speed across and its leading side is tried, then, if that did not stop it, the whole of its speed down and
    /// that side is tried. It is stopped only when every tile the edge lies in stops it
    /// (<c>Terrain.MeetShotEdge</c>), its hit lands on every tile the edge reached whether it is
    /// stopped or not, and it is tried once more where it was launched, before it first moves: going right and
    /// down whichever way it will go, but for one launched straight left. Outside the room nothing stops it, and a
    /// way out of the room does. It cannot bounce.
    /// </summary>
    FrontEdge,

    /// <summary>
    /// The side it leads with, tried once for each way it moves, where the move ended: it moves the whole of its
    /// speed across and that side is tried, then, if that did not stop it, the whole of its speed down. Any tile
    /// the side lies in that stops a body stops it (<c>Terrain.StopsEdge</c>), and it comes to
    /// rest against that tile on whole pixels, unless that would put it back behind where the move began. So one
    /// launched with its body in a ceiling and its leading side clear falls out of the ceiling. It cannot bounce.
    /// </summary>
    LeadingSide,
}
