using System;
using System.Linq;
using Engine.Shared;

namespace Game;

/// <summary>
/// Where a ledge is and where Samus is put on it, under the ledge grab rule (<see cref="Rebirth.Values.SamusRulesData.LedgeGrab"/>),
/// as AM2R's grip has it, sized to her: a wall she falls along holding toward it whose top, its lip, lies a little
/// below the top of her body, with room above the lip. Pure: the room is asked only through the one question of
/// whether a rectangle of it is free.
/// </summary>
public static class LedgeRules
{
    /// <summary>How far below the top of her body a lip may lie and still be caught: more than she falls in an update.</summary>
    public const int GrabWindow = 12;

    /// <summary>
    /// How far her middle hangs out from the wall's face: the picture she hangs in ("ledge_hang") has the wall's face
    /// this far right of its middle, so all of her lies beside the wall and her arm cannon's rim reaches its corner.
    /// </summary>
    public const int HangReach = 9;

    /// <summary>How far below the lip her middle hangs: the picture has the lip this far above its middle.</summary>
    public const int HangDrop = 23;


    /// <summary>How much room above the lip, in the wall's column, makes it a ledge and not a step in a wall.</summary>
    public const int RoomAboveLip = 16;

    /// <summary>The look she climbs in: the extractor's timeline of <see cref="ClimbPoses"/>' pictures.</summary>
    public const string ClimbLookName = "ledge_climb";

    /// <summary>
    /// The poses of a climb onto a ledge on her right, each held so many updates as Super Metroid's are, with no motion
    /// between them: her middle from the ledge's face and lip. A dip, then the haul in three pictures of her body raised
    /// past the arm on the lip; on top, crouched at the edge, a kneel on one knee and up again, then rising to stand. A
    /// climb onto a ledge on her left is its mirror. The extractor's "ledge_climb" timeline shows a picture for each.
    /// </summary>
    public static readonly (int X, int Y, int Updates)[] ClimbPoses =
    [
        (-9, 24, 4), (-9, 23, 5), (-9, 23, 5), (-9, 23, 7),
        (-3, -16, 6), (1, -16, 8), (2, -16, 4), (5, -16, 3), (5, -24, 3),
    ];

    /// <summary>Her middle on each update of a climb, from <see cref="ClimbPoses"/>.</summary>
    private static readonly (int X, int Y)[] ClimbPath =
        [.. ClimbPoses.SelectMany(pose => Enumerable.Repeat((pose.X, pose.Y), pose.Updates))];

    /// <summary>The updates of the dip and the haul, after which a climb into the ball ends on top.</summary>
    public static int ClamberedUpdates => ClimbPoses.Take(4).Sum(pose => pose.Updates);

    /// <summary>The updates of a climb that ends crouched: all but the rise to stand.</summary>
    public static int CrouchedUpdates => ClimbUpdates - ClimbPoses[^1].Updates;

    /// <summary>The updates a climb that ends standing takes, from the hang to her place on top.</summary>
    public static int ClimbUpdates => ClimbPath.Length;

    /// <summary>The updates after letting go of a ledge in which she grabs none.</summary>
    public const int RegrabWait = 20;

    /// <summary>
    /// A ledge: <paramref name="Face"/> is the wall's face, the first column of the wall on its right side's left
    /// and the column after it on its left side's right; <paramref name="Lip"/> is the row of the wall's top.
    /// </summary>
    public readonly record struct Ledge(int Face, int Lip);

    /// <summary>
    /// The ledge beside <paramref name="body"/> on <paramref name="side"/>: the first solid row of the column touching
    /// her body there, no further than <see cref="GrabWindow"/> below its top, with <see cref="RoomAboveLip"/> free
    /// above it. None where that column is free all the way, or solid with no room above.
    /// </summary>
    public static Ledge? Find(PixelRect body, Facing side, Func<PixelRect, bool> isFree)
    {
        int face = side == Facing.Right ? body.Right : body.Left;
        int column = side == Facing.Right ? face : face - 1;
        for (int row = body.Top; row <= body.Top + GrabWindow; row++)
        {
            if (isFree(new PixelRect(column, row, 1, 1)))
                continue;
            return isFree(new PixelRect(column, row - RoomAboveLip, 1, RoomAboveLip)) ? new Ledge(face, row) : null;
        }

        return null;
    }

    /// <summary>Whether the wall below <paramref name="ledge"/>'s lip is still there to hold on to.</summary>
    public static bool Holds(Ledge ledge, Facing side, Func<PixelRect, bool> isFree) =>
        !isFree(new PixelRect(side == Facing.Right ? ledge.Face : ledge.Face - 1, ledge.Lip, 1, 1));

    /// <summary>The look she hangs in, which the extractor makes of the grapple swing's pictures: the wall's face and the lip lie where <see cref="HangReach"/> and <see cref="HangDrop"/> put them.</summary>
    public const string HangLook = "ledge_hang";

    /// <summary>The look she hangs in looking back over her shoulder, the way from the wall held: the hang's, her head turned.</summary>
    public const string LookBackLook = "ledge_look_back";

    /// <summary>Her middle as she hangs from <paramref name="ledge"/>: <see cref="HangReach"/> out from the wall, <see cref="HangDrop"/> below the lip.</summary>
    public static PixelPosition HangAt(Ledge ledge, Facing side) =>
        PixelPosition.FromWhole(side == Facing.Right ? ledge.Face - HangReach : ledge.Face + HangReach, ledge.Lip + HangDrop);

    /// <summary>The updates a climb ending in <paramref name="endsIn"/> takes: the ball's ends as she clears the top, the crouch's crouched on it.</summary>
    public static int ClimbUpdatesFor(string endsIn) =>
        endsIn == Engine.Actors.Player.Crawling ? ClamberedUpdates
        : endsIn == Engine.Actors.Player.Crouching ? CrouchedUpdates
        : ClimbUpdates;

    /// <summary>Her middle <paramref name="update"/> updates into a climb onto <paramref name="ledge"/> on <paramref name="side"/>, from the first update to the last.</summary>
    public static PixelPosition ClimbAt(Ledge ledge, Facing side, int update)
    {
        (int x, int y) = ClimbPath[Math.Clamp(update, 1, ClimbPath.Length) - 1];
        return PixelPosition.FromWhole(side == Facing.Right ? ledge.Face + x : ledge.Face - x, ledge.Lip + y);
    }

    /// <summary>Her middle once she has climbed onto <paramref name="ledge"/>: her feet on the lip, her body just past the wall's face.</summary>
    public static PixelPosition TopAt(Ledge ledge, Facing side, int halfWidth, int halfHeight) =>
        PixelPosition.FromWhole(side == Facing.Right ? ledge.Face + halfWidth : ledge.Face - halfWidth, ledge.Lip - halfHeight);

    /// <summary>
    /// The room a climb from <paramref name="hang"/> to <paramref name="top"/> passes through: everything between the
    /// two bodies, which must be free for her to climb.
    /// </summary>
    public static PixelRect ClimbsThrough(PixelRect hang, PixelRect top)
    {
        int left = Math.Min(hang.Left, top.Left), rightEdge = Math.Max(hang.Right, top.Right);
        int upper = Math.Min(hang.Top, top.Top), lower = top.Bottom;
        return new PixelRect(left, upper, rightEdge - left, lower - upper);
    }
}
