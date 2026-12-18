using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of the nineteen ordinary shot-block frames (#1557), and the published names that key them.</summary>
public static partial class RoomObjectShotBlockFrames
{

    /// <summary>The breakup's stages in the extracted file's order (#2567): rock, pieces, dust, gone, each in every arrangement.</summary>
    private static readonly IReadOnlyList<BlockBreakupStage> BreakupStages = Ensure.EveryMemberOnce<BlockBreakupStage>(
    [
        BlockBreakupStage.Rock,
        BlockBreakupStage.Pieces,
        BlockBreakupStage.Dust,
        BlockBreakupStage.Gone,
    ]);
    /// <summary>The shot-block as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Shot-block", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>The published artwork identity of a shot-block draw: its shape and breakup stage, or its restoration (#1994).</summary>
    /// <exception cref="InvalidDataException"><paramref name="draw"/> is not a shot-block draw.</exception>
    internal static string VisualId(RoomObjectDraw draw) => draw switch
    {
        RoomObjectFrameDraw<ShotBlockObjectDraws.BreakupDraw> { Frame: var breakup } => $"{BlockArrangementKeys.Written.Of(breakup.Layout)}-{BlockBreakupStageKeys.Written.Of(breakup.Stage)}",
        RoomObjectFrameDraw<ShotBlockObjectDraws.RestorationDraw> { Frame: var restoration } => $"{BlockArrangementKeys.Written.Of(restoration.Layout)}-restore",
        _ => throw new InvalidDataException($"{draw} is not a shot-block draw."),
    };

    /// <summary>The draw lists of every breakup and restoration draw, built from the calculated draws.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All => Calculated.Select(Export);

    /// <summary>The draw list of a shot-block draw: its block shape written in its arrangement's runs (#1862).</summary>
    private static RoomObjectDrawLists.DrawList Export(RoomObjectDraw draw) => draw switch
    {
        RoomObjectFrameDraw<ShotBlockObjectDraws.BreakupDraw> { Frame: var breakup } =>
            RoomObjectShapeRun.DrawList(draw, breakup.Blocks, RoomObjectShapeRun.Arrangement(breakup.Layout)),
        RoomObjectFrameDraw<ShotBlockObjectDraws.RestorationDraw> { Frame: var restoration } =>
            RoomObjectShapeRun.DrawList(draw, restoration.Blocks, RoomObjectShapeRun.Arrangement(restoration.Layout)),
        _ => throw new InvalidOperationException($"{draw} is not a shot-block draw."),
    };

    /// <summary>Yields breakup stages interleaved by shape, followed by the three restoration draws.</summary>
    internal static IEnumerable<RoomObjectDraw> Calculated
    {
        get
        {
            foreach (BlockBreakupStage stage in BreakupStages)
            {
                yield return ShotBlockObjectDraws.Breakup(BlockArrangement.Single, stage);
                yield return ShotBlockObjectDraws.Breakup(BlockArrangement.Horizontal, stage);
                yield return ShotBlockObjectDraws.Breakup(BlockArrangement.Vertical, stage);
                yield return ShotBlockObjectDraws.Breakup(BlockArrangement.Square, stage);
            }
            yield return ShotBlockObjectDraws.Restoration(BlockArrangement.Horizontal);
            yield return ShotBlockObjectDraws.Restoration(BlockArrangement.Vertical);
            yield return ShotBlockObjectDraws.Restoration(BlockArrangement.Square);
        }
    }
}
