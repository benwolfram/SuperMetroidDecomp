using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Bosses.Torizo;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of Bomb Torizo's intact and cleared hand frames (#1557), and the published names that key them.</summary>
public static partial class RoomObjectBombTorizoHandFrames
{
    /// <summary>
    /// Each hand frame's strips, where each starts and how many blocks long: the intact hand is written as the hand's block
    /// and the one right of it, the block left of it, the pair above and the three below; the cleared hand splits the
    /// hand's row into its right and left halves, then writes the rows below, at the top and above.
    /// </summary>
    private static readonly Dictionary<BombTorizoHandDraw, RoomObjectShapeRun[]> Strips =
        new Dictionary<BombTorizoHandDraw, RoomObjectShapeRun[]>
        {
            [BombTorizoHandDraw.Intact] =
            [
                RoomObjectShapeRun.Row(new(0, 0), 2), RoomObjectShapeRun.Row(new(-1, 0), 1),
                RoomObjectShapeRun.Row(new(0, -1), 2), RoomObjectShapeRun.Row(new(-1, 1), 3),
            ],
            [BombTorizoHandDraw.Cleared] =
            [
                RoomObjectShapeRun.Row(new(0, 0), 2), RoomObjectShapeRun.Row(new(-2, 0), 2), RoomObjectShapeRun.Row(new(-2, 1), 4),
                RoomObjectShapeRun.Row(new(-2, -2), 4), RoomObjectShapeRun.Row(new(-2, -1), 4),
            ],
        };


    /// <summary>The Bomb Torizo hand as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Bomb Torizo hand", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>The intact and cleared hand draw lists, in authored order.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All
    {
        get
        {
            yield return DrawListOf(BombTorizoHandDraws.Family.Of(BombTorizoHandDraw.Intact));
            yield return DrawListOf(BombTorizoHandDraws.Family.Of(BombTorizoHandDraw.Cleared));
        }
    }

    /// <summary>The draw list of <paramref name="draw"/>, which must be one of the Bomb Torizo hand draws.</summary>
    /// <exception cref="InvalidDataException"><paramref name="draw"/> is not a Bomb Torizo hand draw.</exception>
    internal static RoomObjectDrawLists.DrawList DrawListOf(RoomObjectDraw draw) =>
        TryGet(draw, out RoomObjectDrawLists.DrawList list) ? list : throw new InvalidDataException($"{draw} is not a Bomb Torizo hand draw.");

    /// <summary>
    /// The draw list of the intact or cleared hand as the cartridge writes it: its horizontal strips in write order, each
    /// cell colliding as the game's block shape for the frame says (#1608). The run form is the cartridge's; the game
    /// draws the shape.
    /// </summary>
    internal static bool TryGet(RoomObjectDraw request, out RoomObjectDrawLists.DrawList list)
    {
        if (!RoomObjectDrawIdentity.TryShape(BombTorizoHandDraws.Family, request, out RoomBlockShape? described))
        {
            list = default;
            return false;
        }
        list = RoomObjectDrawListExport.Runs(request, described,
            Ensure.Listed(Strips, RoomObjectDrawIdentity.FrameOf<BombTorizoHandDraw>(request, "Bomb Torizo hand")));
        return true;
    }

    /// <summary>Gets the stable artwork ID for a supported hand draw.</summary>
    internal static string VisualId(RoomObjectDraw request) =>
        VisualId(RoomObjectDrawIdentity.FrameOf<BombTorizoHandDraw>(request, "Bomb Torizo hand draw with a visual ID"));

    /// <summary>Maps an intact or cleared hand draw to its stable artwork ID.</summary>
    internal static string VisualId(BombTorizoHandDraw frame) => BombTorizoHandDrawKeys.Written.Of(frame);
}
