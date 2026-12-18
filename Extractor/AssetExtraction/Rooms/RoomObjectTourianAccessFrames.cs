using SuperMetroid.Core.Areas.Tourian;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Areas.Tourian.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Extracted, replaceable Tourian entrance access-floor visuals.</summary>
public static partial class RoomObjectTourianAccessFrames
{

    /// <summary>The stages of a row's crumble the floor draws, in their published order (#2567): rock, pieces, dust.</summary>
    private static readonly BlockBreakupStage[] CrumbleStages = [BlockBreakupStage.Rock, BlockBreakupStage.Pieces, BlockBreakupStage.Dust];

    /// <summary>The four-block rows each access frame is written as: the empty row its one, the clear frame the passage's six.</summary>
    private static readonly IReadOnlyDictionary<TourianAccessDraw, int> RowCounts = new Dictionary<TourianAccessDraw, int>
    {
        [TourianAccessDraw.EmptyRow] = 1,
        [TourianAccessDraw.Clear] = 6,
    };

    /// <summary>The Tourian access floor as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Tourian access", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectTourianAccessVisuals Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>The draw lists of every Tourian access draw, in the cartridge's order: the empty row, the crumble's stages, the clear.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All =>
        [Compile(TourianAccessDraw.EmptyRow), .. CrumbleStages.Select(CompileCrumble),
            Compile(TourianAccessDraw.Clear)];

    /// <summary>Gets the stable artwork identity of a Tourian access draw: a crumble stage's, or the empty row's or the clear's.</summary>
    internal static string VisualId(RoomObjectDraw draw) =>
        RoomObjectDrawIdentity.TryFrame(draw, out TourianAccessDraws.CrumbleDraw crumble)
            ? CrumbleVisualId(crumble.Stage)
            : VisualId(RoomObjectDrawIdentity.FrameOf<TourianAccessDraw>(draw, "Tourian access"));

    /// <summary>Names the empty row or the six-row clear frame for visual files.</summary>
    internal static string VisualId(TourianAccessDraw draw) => TourianAccessDrawKeys.Written.Of(draw);

    /// <summary>Names a drawn stage of a row's crumble for visual files (#2291): the crumble's word, then the stage's key.</summary>
    private static string CrumbleVisualId(BlockBreakupStage stage) =>
        TourianAccessObjectDrawDefinitions.CrumbleShapes.ContainsKey(stage) ? "crumble-" + BlockBreakupStageKeys.Written.Of(stage)
            : throw new InvalidOperationException($"A Tourian access row's crumble draws no stage {stage}.");

    /// <summary>The draw list of a Tourian access draw: its block shape written one four-block row at a time, top row first (#1862).</summary>
    internal static RoomObjectDrawLists.DrawList Compile(TourianAccessDraw draw) =>
        Compile(TourianAccessDraws.Family.Of(draw), TourianAccessDraws.Family, Ensure.Listed(RowCounts, draw));

    /// <summary>The draw list of a drawn stage of a row's crumble: one four-block row (#2291).</summary>
    internal static RoomObjectDrawLists.DrawList CompileCrumble(BlockBreakupStage stage) =>
        Compile(TourianAccessDraws.Crumble(stage), TourianAccessDraws.CrumbleFamily, 1);

    /// <summary>The draw list of a frame of <paramref name="family"/>: its block shape written one four-block row at a time, top row first.</summary>
    private static RoomObjectDrawLists.DrawList Compile<TFrame>(RoomObjectDraw request, RoomObjectDrawFamily<TFrame> family, int rows) where TFrame : struct
    {
        if (!RoomObjectDrawIdentity.TryShape(family, request, out RoomBlockShape? shape))
            throw new InvalidOperationException($"Tourian access frame {request} has no shape.");
        return RoomObjectShapeRun.DrawList(request, shape,
            [.. Enumerable.Range(0, rows).Select(row => RoomObjectShapeRun.Row(new(0, row), 4))]);
    }
}
