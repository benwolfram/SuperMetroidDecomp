using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of the fourteen downward-gate column and trigger frames (#1557), and the published names that key them.</summary>
public static partial class RoomObjectDownwardGateFrames
{

    /// <summary>The gate's frames in the extracted file's order (#2567): the column open, lowering and closed, then the four colours' left and right triggers.</summary>
    private static readonly IReadOnlyList<DownwardGateDraw> FrameOrder = Ensure.EveryMemberOnce<DownwardGateDraw>(
    [
        DownwardGateDraw.Open,
        DownwardGateDraw.QuarterLowered,
        DownwardGateDraw.HalfLowered,
        DownwardGateDraw.ThreeQuartersLowered,
        DownwardGateDraw.FullyLowered,
        DownwardGateDraw.Closed,
        DownwardGateDraw.TriggerBlueLeft,
        DownwardGateDraw.TriggerBlueRight,
        DownwardGateDraw.TriggerRedLeft,
        DownwardGateDraw.TriggerRedRight,
        DownwardGateDraw.TriggerGreenLeft,
        DownwardGateDraw.TriggerGreenRight,
        DownwardGateDraw.TriggerYellowLeft,
        DownwardGateDraw.TriggerYellowRight,
    ]);

    /// <summary>The downward-gate as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Downward gate", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>Enumerates the column open, lowering and closed, followed by four left/right trigger color pairs.</summary>
    private static IEnumerable<RoomObjectDraw> Draws()
    {
        foreach (DownwardGateDraw gate in FrameOrder)
            yield return DownwardGateObjectDraws.Family.Of(gate);
    }

    /// <summary>The draw list of <paramref name="draw"/>, which must be one of the downward gate draws.</summary>
    /// <exception cref="InvalidDataException"><paramref name="draw"/> is not a downward gate draw.</exception>
    internal static RoomObjectDrawLists.DrawList DrawListOf(RoomObjectDraw draw) =>
        TryGet(draw, out RoomObjectDrawLists.DrawList list) ? list : throw new InvalidDataException($"{draw} is not a downward gate draw.");

    /// <summary>Builds the draw list of a recognized column or trigger draw from its geometry.</summary>
    internal static bool TryGet(RoomObjectDraw request, out RoomObjectDrawLists.DrawList list)
    {
        bool found = RoomObjectDrawIdentity.TryFrame(request, out DownwardGateDraw gate);
        DownwardGateObjectDraws.Draw draw = DownwardGateObjectDraws.Describe(gate);
        // The column is written as one five-block column, a right trigger as one row of two, and a left trigger as its
        // block then the trigger left of it (#1862).
        list = found
            ? RoomObjectShapeRun.DrawList(request, draw.Blocks, draw.Part switch
            {
                DownwardGatePart.Column => [RoomObjectShapeRun.Column(new(0, 0), 5)],
                DownwardGatePart.RightTrigger => [RoomObjectShapeRun.Row(new(0, 0), 2)],
                DownwardGatePart.LeftTrigger => [RoomObjectShapeRun.Row(new(0, 0), 1), RoomObjectShapeRun.Row(new(-1, 0), 1)],
                _ => throw new InvalidOperationException($"Undefined {nameof(DownwardGatePart)} {draw.Part}."),
            })
            : default;
        return found;
    }

    /// <summary>Maps a draw to its published artwork identity: the column by how far it is lowered, a trigger by its colour and side (#1994).</summary>
    internal static string VisualId(RoomObjectDraw request)
    {
        if (!RoomObjectDrawIdentity.TryFrame(request, out DownwardGateDraw gate))
            throw new InvalidDataException($"Downward gate draw list {request} has no visual ID.");
        return gate switch
        {
            DownwardGateDraw.Open => "column-open",
            DownwardGateDraw.QuarterLowered => "column-quarter-lowered",
            DownwardGateDraw.HalfLowered => "column-half-lowered",
            DownwardGateDraw.ThreeQuartersLowered => "column-three-quarters-lowered",
            DownwardGateDraw.FullyLowered => "column-fully-lowered",
            DownwardGateDraw.Closed => "column-closed",
            DownwardGateDraw.TriggerBlueLeft => "blue-left-trigger",
            DownwardGateDraw.TriggerBlueRight => "blue-right-trigger",
            DownwardGateDraw.TriggerRedLeft => "red-left-trigger",
            DownwardGateDraw.TriggerRedRight => "red-right-trigger",
            DownwardGateDraw.TriggerGreenLeft => "green-left-trigger",
            DownwardGateDraw.TriggerGreenRight => "green-right-trigger",
            DownwardGateDraw.TriggerYellowLeft => "yellow-left-trigger",
            DownwardGateDraw.TriggerYellowRight => "yellow-right-trigger",
            _ => throw new InvalidDataException($"Downward gate draw {request} has no visual ID."),
        };
    }

    /// <summary>Builds every column and trigger draw list from its calculated shape.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All
    {
        get
        {
            foreach (RoomObjectDraw draw in Draws())
            {
                yield return DrawListOf(draw);
            }
        }
    }
}
