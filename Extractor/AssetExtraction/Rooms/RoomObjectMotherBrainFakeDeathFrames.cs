using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The extracted pictures of the room changes of Mother Brain's fake death (#1557): the wall fill, the escape door, the
/// twelve mural rows and the six tube clears.
/// </summary>
public static partial class RoomObjectMotherBrainFakeDeathFrames
{

    /// <summary>
    /// The tube clears in the extracted file's order after the wall, the door and the mural rows (#2567): the ceiling's,
    /// then the bottom's middle, left and right.
    /// </summary>
    private static readonly IReadOnlyList<MotherBrainFakeDeathDraw> TubeClears =
    [
        MotherBrainFakeDeathDraw.ClearCeilingBlock,
        MotherBrainFakeDeathDraw.ClearCeilingTube,
        MotherBrainFakeDeathDraw.ClearBottomMiddleSideTube,
        MotherBrainFakeDeathDraw.ClearBottomMiddleTubes,
        MotherBrainFakeDeathDraw.ClearBottomLeftTube,
        MotherBrainFakeDeathDraw.ClearBottomRightTube,
    ];

    /// <summary>The fake-death room changes as the extractor pictures them: every frame's geometry and published name, by draw.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } = CreateFamily();

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static MotherBrainFakeDeathFrames Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>
    /// Every fake-death room frame's geometry as the cartridge writes it, and its published name, in the extracted file's
    /// order: the wall and the door, the mural's rows top to bottom, then the tube clears. Each frame's geometry is the runs
    /// of its draw list, each cell colliding as the game's block shape for the frame says (#1608). The run form is the
    /// cartridge's; the game draws the shape.
    /// </summary>
    private static RoomObjectFrameFamily<RoomObjectDraw> CreateFamily()
    {
        // A mural row is one thirteen-cell row. The wall writes the origin and the block below it, then the block above;
        // the door writes its left column, then its right. A tube clear writes its column, the middle pair its right column
        // after, and a side tube its one centreward cell after.
        Offset16<RoomBlocks> origin = Offset16<RoomBlocks>.Zero;
        var runs = new Dictionary<MotherBrainFakeDeathDraw, RoomObjectShapeRun[]>
        {
            [MotherBrainFakeDeathDraw.FillWall] = [RoomObjectShapeRun.Column(origin, 2), RoomObjectShapeRun.Column(new(0, -1), 1)],
            [MotherBrainFakeDeathDraw.EscapeDoor] = [RoomObjectShapeRun.Column(origin, 4), RoomObjectShapeRun.Column(new(1, 0), 4)],
            [MotherBrainFakeDeathDraw.ClearCeilingBlock] = [RoomObjectShapeRun.Column(origin, 2)],
            [MotherBrainFakeDeathDraw.ClearCeilingTube] = [RoomObjectShapeRun.Column(origin, 5)],
            [MotherBrainFakeDeathDraw.ClearBottomMiddleSideTube] = [RoomObjectShapeRun.Column(origin, 4)],
            [MotherBrainFakeDeathDraw.ClearBottomMiddleTubes] = [RoomObjectShapeRun.Column(origin, 7), RoomObjectShapeRun.Column(new(1, 0), 7)],
            [MotherBrainFakeDeathDraw.ClearBottomLeftTube] = [RoomObjectShapeRun.Column(origin, 5), RoomObjectShapeRun.Row(new(1, 0), 1)],
            [MotherBrainFakeDeathDraw.ClearBottomRightTube] = [RoomObjectShapeRun.Column(origin, 5), RoomObjectShapeRun.Row(new(-1, 0), 1)],
        };
        RoomObjectShapeRun[] muralRow = [RoomObjectShapeRun.Row(origin, 13)];

        var layouts = new List<RoomObjectFamilyFrame<RoomObjectDraw>>();
        void Add<TFrame>(RoomObjectDrawFamily<TFrame> family, RoomObjectFrameDraw<TFrame> draw, RoomObjectShapeRun[] frameRuns, string id)
            where TFrame : struct
        {
            if (!RoomObjectDrawIdentity.TryShape(family, draw, out RoomBlockShape? shape))
                throw new InvalidOperationException($"Mother Brain fake-death frame {draw} has no shape.");
            layouts.Add(new(draw, RoomObjectShapeRun.Layout(draw, shape, frameRuns), id));
        }
        void AddFrame(MotherBrainFakeDeathDraw frame) =>
            Add(MotherBrainFakeDeathDraws.Family, MotherBrainFakeDeathDraws.Family.Of(frame), runs[frame], MotherBrainFakeDeathDrawKeys.Written.Of(frame));

        AddFrame(MotherBrainFakeDeathDraw.FillWall);
        AddFrame(MotherBrainFakeDeathDraw.EscapeDoor);
        for (int row = 0; row < MotherBrainMuralDefinitions.RowCount; row++)
            Add(MotherBrainFakeDeathDraws.MuralRowFamily, MotherBrainFakeDeathDraws.MuralRow(row), muralRow, MuralRowId(row));
        foreach (MotherBrainFakeDeathDraw frame in TubeClears)
            AddFrame(frame);
        return new("Mother Brain fake-death room", layouts);
    }

    /// <summary>The published name of the mural's row <paramref name="row"/>, counted from its top row: its row number from one.</summary>
    private static string MuralRowId(int row) => $"mural-row-{row + 1}";
}
