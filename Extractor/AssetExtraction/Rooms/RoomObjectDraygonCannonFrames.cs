using SuperMetroid.Core.Bosses.Draygon;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.Draygon.Artwork;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of Draygon's wall cannons' twelve frames (#1557).</summary>
public static partial class RoomObjectDraygonCannonFrames
{
    /// <summary>The way each cannon frame reaches from the cannon's core: the right cannon's frames right, the left's left.</summary>
    private static readonly IReadOnlyDictionary<DraygonCannonDraw, HorizontalDirection> Facings = new Dictionary<DraygonCannonDraw, HorizontalDirection>
    {
        [DraygonCannonDraw.RightShield] = HorizontalDirection.Right,
        [DraygonCannonDraw.RightShieldFlash] = HorizontalDirection.Right,
        [DraygonCannonDraw.RightSparksFlaring] = HorizontalDirection.Right,
        [DraygonCannonDraw.RightSparksSpreading] = HorizontalDirection.Right,
        [DraygonCannonDraw.RightSparksReceding] = HorizontalDirection.Right,
        [DraygonCannonDraw.RightSparksFlat] = HorizontalDirection.Right,
        [DraygonCannonDraw.LeftShield] = HorizontalDirection.Left,
        [DraygonCannonDraw.LeftShieldFlash] = HorizontalDirection.Left,
        [DraygonCannonDraw.LeftSparksFlaring] = HorizontalDirection.Left,
        [DraygonCannonDraw.LeftSparksSpreading] = HorizontalDirection.Left,
        [DraygonCannonDraw.LeftSparksReceding] = HorizontalDirection.Left,
        [DraygonCannonDraw.LeftSparksFlat] = HorizontalDirection.Left,
    };

    /// <summary>
    /// The rows a frame reaching each way is written as, where each starts and how many blocks long: a frame reaching right
    /// of the cannon's core is written as its two rows, core row first; a frame reaching left splits its top row into the
    /// core and the cell to its left, then writes the lower row from its left end.
    /// </summary>
    private static readonly Dictionary<HorizontalDirection, RoomObjectShapeRun[]> RowsByFacing =
        new Dictionary<HorizontalDirection, RoomObjectShapeRun[]>
        {
            [HorizontalDirection.Right] = [RoomObjectShapeRun.Row(new(0, 0), 2), RoomObjectShapeRun.Row(new(0, 1), 2)],
            [HorizontalDirection.Left] =
                [RoomObjectShapeRun.Row(new(0, 0), 1), RoomObjectShapeRun.Row(new(-1, 0), 1), RoomObjectShapeRun.Row(new(-1, 1), 2)],
        };


    /// <summary>The cannon frames in the extracted file's order (#2567): the right-facing frames, then the left-facing.</summary>
    private static readonly IReadOnlyList<DraygonCannonDraw> FrameOrder = Ensure.EveryMemberOnce<DraygonCannonDraw>(
    [
        DraygonCannonDraw.RightShield,
        DraygonCannonDraw.RightShieldFlash,
        DraygonCannonDraw.RightSparksFlaring,
        DraygonCannonDraw.RightSparksSpreading,
        DraygonCannonDraw.RightSparksReceding,
        DraygonCannonDraw.RightSparksFlat,
        DraygonCannonDraw.LeftShield,
        DraygonCannonDraw.LeftShieldFlash,
        DraygonCannonDraw.LeftSparksFlaring,
        DraygonCannonDraw.LeftSparksSpreading,
        DraygonCannonDraw.LeftSparksReceding,
        DraygonCannonDraw.LeftSparksFlat,
    ]);

    /// <summary>The cannons as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<DraygonCannonDraw> Family { get; } =
        new("Draygon cannon", Layouts());

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static DraygonCannonFrames Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>
    /// Every cannon frame's geometry as the cartridge writes it: the runs of its draw list, each cell colliding as the
    /// game's block shape for the frame says (#1608). The run form is the cartridge's; the game draws the shape.
    /// </summary>
    private static List<RoomObjectFamilyFrame<DraygonCannonDraw>> Layouts()
    {
        var layouts = new List<RoomObjectFamilyFrame<DraygonCannonDraw>>();
        foreach (DraygonCannonDraw frame in FrameOrder)
        {
            RoomObjectDraw draw = DraygonCannonDraws.Family.Of(frame);
            if (!RoomObjectDrawIdentity.TryShape(DraygonCannonDraws.Family, draw, out RoomBlockShape? described))
                throw new InvalidOperationException($"Draygon cannon frame {frame} has no shape.");
            layouts.Add(new(frame, RoomObjectFrameLayout.Of(draw, described, Ensure.Listed(RowsByFacing, Ensure.Listed(Facings, frame))),
                DraygonCannonDrawKeys.Written.Of(frame)));
        }
        return layouts;
    }

}
