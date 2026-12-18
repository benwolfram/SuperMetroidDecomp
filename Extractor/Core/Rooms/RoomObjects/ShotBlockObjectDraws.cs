using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// The breakup and restoration draws of the ordinary shot blocks (#1557, #1862, #1994, #2034): the block shape each draws,
/// by its arrangement (#2484), and the extracted picture each shows at each <see cref="BlockBreakupStage"/> of the breakup.
/// </summary>
internal static partial class ShotBlockObjectDraws
{
    /// <summary>The shot blocks' breakup frames, pictured by the extracted shot-block frames.</summary>
    internal static RoomObjectDrawFamily<BreakupDraw> BreakupFamily { get; } =
        new RoomObjectDrawFamily<BreakupDraw>("shot-block",
            frame => frame.Blocks);

    /// <summary>The shot blocks' restoration frames, pictured by the extracted shot-block frames.</summary>
    internal static RoomObjectDrawFamily<RestorationDraw> RestorationFamily { get; } =
        new RoomObjectDrawFamily<RestorationDraw>("shot-block",
            frame => frame.Blocks);

    /// <summary>A shot block of <paramref name="shape"/> showing <paramref name="stage"/> of its breakup.</summary>
    internal static RoomObjectFrameDraw<BreakupDraw> Breakup(BlockArrangement shape, BlockBreakupStage stage) =>
        BreakupFamily.Of(new BreakupDraw(shape, stage));

    /// <summary>The draw that restores a broken shot block of <paramref name="shape"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="shape"/> has no blocks linked to its parent to rebuild, as a single block has none.</exception>
    internal static RoomObjectFrameDraw<RestorationDraw> Restoration(BlockArrangement shape) =>
        RestorationFamily.Of(new RestorationDraw(Restored.ContainsKey(shape) ? shape : throw new ArgumentOutOfRangeException(nameof(shape))));

    /// <summary>Every block a breakup draw of each arrangement opens: all of them air.</summary>
    private static readonly Dictionary<BlockArrangement, RoomBlockShape> BrokenUp = BlockArrangementDefinitions.Children.ToDictionary(pair => pair.Key,
        pair => new RoomBlockShape([new(Offset16<RoomBlocks>.Zero, RoomCollisionType.Air), .. pair.Value.Select(child => new RoomBlockShapeCell(child, RoomCollisionType.Air))]));

    /// <summary>The blocks a restoration of each arrangement with linked blocks rebuilds: a shootable parent with its other blocks linked to it.</summary>
    private static readonly Dictionary<BlockArrangement, RoomBlockShape> Restored = BlockArrangementDefinitions.Children
        .Where(pair => pair.Value.Any())
        .ToDictionary(pair => pair.Key, pair => RoomBlockShapes.Linked(RoomCollisionType.ShootableBlock, pair.Value));

    /// <summary>
    /// A shot block of one shape at one stage of its breakup. Every breakup draw opens its blocks to air; what it shows is its
    /// extracted picture (#1557).
    /// </summary>
    /// <param name="Layout">The blocks' arrangement.</param>
    /// <param name="Stage">What the breaking blocks show.</param>
    internal readonly partial record struct BreakupDraw(BlockArrangement Layout, BlockBreakupStage Stage)
    {
        /// <summary>The blocks the draw opens: the whole arrangement, all air.</summary>
        internal RoomBlockShape Blocks => BrokenUp[Layout];
    }

    /// <summary>
    /// A broken shot block of one shape growing back: its children linked to its shootable parent. What it shows is its
    /// extracted picture (#1557).
    /// </summary>
    /// <param name="Layout">The blocks' arrangement, never a single block.</param>
    internal readonly partial record struct RestorationDraw(BlockArrangement Layout)
    {
        /// <summary>The blocks the draw rebuilds around its shootable parent.</summary>
        internal RoomBlockShape Blocks => Restored[Layout];
    }
}
