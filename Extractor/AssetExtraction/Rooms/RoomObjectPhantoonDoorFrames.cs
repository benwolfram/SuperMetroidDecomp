using SuperMetroid.Core.Bosses.Phantoon;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.Phantoon.Artwork;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of Phantoon's door frames (#1678): the fight's door and the restored door frame.</summary>
public static partial class RoomObjectPhantoonDoorFrames
{

    /// <summary>The door frames in the extracted file's order (#2567): the fight's door, then the restored door.</summary>
    private static readonly IReadOnlyList<PhantoonDoorDraw> FrameOrder = Ensure.EveryMemberOnce<PhantoonDoorDraw>(
    [
        PhantoonDoorDraw.FightDoor,
        PhantoonDoorDraw.RestoredDoor,
    ]);

    /// <summary>The door as the extractor pictures it: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<PhantoonDoorDraw> Family { get; } =
        new("Phantoon door", Layouts());

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static PhantoonDoorFrames Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>
    /// Every door frame's geometry as the cartridge writes it: one run down each column of the frame's block shape, the
    /// door's transition column first, each cell colliding as the shape says. The run form is the cartridge's; the game
    /// draws the shape.
    /// </summary>
    private static List<RoomObjectFamilyFrame<PhantoonDoorDraw>> Layouts()
    {
        var layouts = new List<RoomObjectFamilyFrame<PhantoonDoorDraw>>();
        foreach (PhantoonDoorDraw frame in FrameOrder)
        {
            RoomObjectDraw draw = PhantoonDoorDraws.Family.Of(frame);
            if (!RoomObjectDrawIdentity.TryShape(PhantoonDoorDraws.Family, draw, out RoomBlockShape? described))
                throw new InvalidOperationException($"Phantoon door frame {frame} has no shape.");
            RoomBlockShape shape = described;
            RoomObjectShapeRun[] columns = [.. shape.Cells.Select(cell => cell.Cell.X).Distinct().Order().Select(column =>
                RoomObjectShapeRun.Column(new(column, 0), shape.Cells.Count(cell => cell.Cell.X == column)))];
            layouts.Add(new(frame, RoomObjectFrameLayout.Of(draw, shape, columns), PhantoonDoorDrawKeys.Written.Of(frame)));
        }
        return layouts;
    }
}
