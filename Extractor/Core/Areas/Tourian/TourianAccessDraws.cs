using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Areas.Tourian;

/// <summary>
/// The Tourian access floor's draws (<see cref="TourianAccessObjectDefinitions"/>, #2034): the block shape each opens,
/// from <see cref="TourianAccessObjectDrawDefinitions"/> (#1862), and the extracted picture each shows.
/// </summary>
internal static partial class TourianAccessDraws
{
    /// <summary>The floor's frames, pictured by the extracted Tourian access frames.</summary>
    internal static RoomObjectDrawFamily<TourianAccessDraw> Family { get; } =
        new RoomObjectDrawFamily<TourianAccessDraw>("Tourian access",
            frame => RoomObjectDrawFamily<TourianAccessDraw>.Defined(TourianAccessObjectDrawDefinitions.Shapes, frame));

    /// <summary>A crumbling row's breakup stages (#2291), pictured by the extracted Tourian access frames.</summary>
    internal static RoomObjectDrawFamily<CrumbleDraw> CrumbleFamily { get; } =
        new RoomObjectDrawFamily<CrumbleDraw>("Tourian access crumble",
            frame => RoomObjectDrawFamily<BlockBreakupStage>.Defined(TourianAccessObjectDrawDefinitions.CrumbleShapes, frame.Stage));

    /// <summary>A crumbling row showing <paramref name="stage"/> of its breakup.</summary>
    internal static RoomObjectFrameDraw<CrumbleDraw> Crumble(BlockBreakupStage stage) => CrumbleFamily.Of(new CrumbleDraw(stage));

    /// <summary>
    /// A crumbling row of the floor at one stage of its breakup, already open: the row's last stage is not drawn, as the
    /// empty row (<see cref="TourianAccessDraw.EmptyRow"/>) shows it gone.
    /// </summary>
    /// <param name="Stage">What the crumbling row shows.</param>
    internal readonly partial record struct CrumbleDraw(BlockBreakupStage Stage);
}
