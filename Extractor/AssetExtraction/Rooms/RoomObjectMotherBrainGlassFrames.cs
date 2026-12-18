using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of the eleven frames of Mother Brain's glass (#1557).</summary>
public static partial class RoomObjectMotherBrainGlassFrames
{

    /// <summary>The glass frames in the extracted file's order (#2567): intact, the pane's stages, the rim's, cleared.</summary>
    private static readonly IReadOnlyList<MotherBrainGlassDraw> FrameOrder = Ensure.EveryMemberOnce<MotherBrainGlassDraw>(
    [
        MotherBrainGlassDraw.Intact,
        MotherBrainGlassDraw.PaneCracked,
        MotherBrainGlassDraw.PaneCrackedThrough,
        MotherBrainGlassDraw.PaneTransition,
        MotherBrainGlassDraw.PaneShifted,
        MotherBrainGlassDraw.PaneShiftedCrumbling,
        MotherBrainGlassDraw.PaneShiftedEmptying,
        MotherBrainGlassDraw.RimBuckling,
        MotherBrainGlassDraw.RimBursting,
        MotherBrainGlassDraw.RimGone,
        MotherBrainGlassDraw.Cleared,
    ]);

    /// <summary>The glass as the extractor pictures it: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<MotherBrainGlassDraw> Family { get; } =
        new("Mother Brain glass", Layouts());

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static MotherBrainGlassFrames Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>
    /// Every glass frame's geometry as the cartridge writes it: the runs of its draw list, each cell colliding as the
    /// game's block shape for the frame says (#1608). The run form is the cartridge's; the game draws the shape.
    /// </summary>
    private static List<RoomObjectFamilyFrame<MotherBrainGlassDraw>> Layouts()
    {
        // The intact glass and a shifted pane's glass block are one-cell rows; every other run is a column. The pane's far
        // columns start three, two and one blocks left of the glass block, lower where their top block is not drawn.
        Offset16<RoomBlocks> origin = Offset16<RoomBlocks>.Zero;
        RoomObjectShapeRun[] square = [RoomObjectShapeRun.Column(origin, 4), RoomObjectShapeRun.Column(new(-3, 0), 4),
            RoomObjectShapeRun.Column(new(-2, 0), 4), RoomObjectShapeRun.Column(new(-1, 0), 4)];
        RoomObjectShapeRun[] pane = [RoomObjectShapeRun.Column(origin, 4), RoomObjectShapeRun.Column(new(-1, 1), 2)];
        var runs = new Dictionary<MotherBrainGlassDraw, RoomObjectShapeRun[]>
        {
            [MotherBrainGlassDraw.Intact] = [RoomObjectShapeRun.Row(origin, 1)],
            [MotherBrainGlassDraw.PaneCracked] = pane,
            [MotherBrainGlassDraw.PaneCrackedThrough] = pane,
            [MotherBrainGlassDraw.PaneTransition] = [RoomObjectShapeRun.Column(origin, 3)],
            [MotherBrainGlassDraw.PaneShifted] = [RoomObjectShapeRun.Row(origin, 1), RoomObjectShapeRun.Column(new(-3, 0), 4),
                RoomObjectShapeRun.Column(new(-2, 1), 2)],
            [MotherBrainGlassDraw.PaneShiftedCrumbling] = [RoomObjectShapeRun.Row(origin, 1), RoomObjectShapeRun.Column(new(-3, 1), 3),
                RoomObjectShapeRun.Column(new(-2, 1), 2)],
            [MotherBrainGlassDraw.PaneShiftedEmptying] = [RoomObjectShapeRun.Row(origin, 1), RoomObjectShapeRun.Column(new(-3, 1), 2)],
            [MotherBrainGlassDraw.RimBuckling] = [RoomObjectShapeRun.Column(origin, 4), RoomObjectShapeRun.Column(new(-3, 0), 4),
                RoomObjectShapeRun.Column(new(-2, 1), 2), RoomObjectShapeRun.Column(new(-1, 1), 2)],
            [MotherBrainGlassDraw.RimBursting] = square,
            [MotherBrainGlassDraw.RimGone] = square,
            [MotherBrainGlassDraw.Cleared] = square,
        };

        var layouts = new List<RoomObjectFamilyFrame<MotherBrainGlassDraw>>();
        foreach (MotherBrainGlassDraw frame in FrameOrder)
        {
            RoomObjectDraw draw = MotherBrainGlassDraws.Family.Of(frame);
            if (!RoomObjectDrawIdentity.TryShape(MotherBrainGlassDraws.Family, draw, out RoomBlockShape? shape))
                throw new InvalidOperationException($"Mother Brain glass frame {frame} has no shape.");
            layouts.Add(new(frame, RoomObjectShapeRun.Layout(draw, shape, runs[frame]), MotherBrainGlassDrawKeys.Written.Of(frame)));
        }
        return layouts;
    }
}
