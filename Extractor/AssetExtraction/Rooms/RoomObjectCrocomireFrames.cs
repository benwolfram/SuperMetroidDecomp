using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.Crocomire;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of Crocomire's five bridge and invisible-wall frames (#1557), and the published names that key them.</summary>
public static partial class RoomObjectCrocomireFrames
{

    /// <summary>The bridge and wall frames in the extracted file's order (#2567).</summary>
    private static readonly IReadOnlyList<CrocomireArenaMutation> FrameOrder = Ensure.EveryMemberOnce<CrocomireArenaMutation>(
    [
        CrocomireArenaMutation.ClearBridge,
        CrocomireArenaMutation.CrumbleBridgeBlock,
        CrocomireArenaMutation.ClearBridgeBlock,
        CrocomireArenaMutation.ClearInvisibleWall,
        CrocomireArenaMutation.CreateInvisibleWall,
    ]);

    /// <summary>The frames that write one of the arena's invisible walls; every other frame writes along the bridge's row.</summary>
    private static readonly HashSet<CrocomireArenaMutation> WallFrames = new HashSet<CrocomireArenaMutation>
    {
        CrocomireArenaMutation.ClearInvisibleWall,
        CrocomireArenaMutation.CreateInvisibleWall,
    };

    /// <summary>The Crocomire arena as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Crocomire arena", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>The draw lists of every bridge and wall draw.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All
    {
        get
        {
            foreach (CrocomireArenaMutation frame in FrameOrder)
            {
                yield return DrawListOf(CrocomireArenaDraws.Family.Of(frame));
            }
        }
    }

    /// <summary>The draw list of <paramref name="draw"/>, which must be one of the Crocomire arena draws.</summary>
    /// <exception cref="InvalidDataException"><paramref name="draw"/> is not a Crocomire arena draw.</exception>
    internal static RoomObjectDrawLists.DrawList DrawListOf(RoomObjectDraw draw) =>
        TryGet(draw, out RoomObjectDrawLists.DrawList list) ? list : throw new InvalidDataException($"{draw} is not a Crocomire arena draw.");

    /// <summary>
    /// The draw list of one bridge or wall frame as the cartridge writes it: the runs of its draw list, each cell
    /// colliding as the game's block shape for the frame says (#1608). The run form is the cartridge's; the game draws
    /// the shape.
    /// </summary>
    internal static bool TryGet(RoomObjectDraw draw, out RoomObjectDrawLists.DrawList list)
    {
        if (!RoomObjectDrawIdentity.TryShape(CrocomireArenaDraws.Family, draw, out RoomBlockShape? described))
        {
            list = default;
            return false;
        }
        RoomBlockShape shape = described;
        // A wall is written as its three columns, each down from the wall's top row and started from the origin rather
        // than from the column before. A bridge is written as the one run along its row.
        int wallColumnHeight = 8;
        RoomObjectShapeRun[] wall =
        [
            RoomObjectShapeRun.Column(new(0, 0), wallColumnHeight), RoomObjectShapeRun.Column(new(1, 0), wallColumnHeight),
            RoomObjectShapeRun.Column(new(2, 0), wallColumnHeight),
        ];
        list = RoomObjectDrawListExport.Runs(draw, shape,
            WallFrames.Contains(RoomObjectDrawIdentity.FrameOf<CrocomireArenaMutation>(draw, "Crocomire arena"))
                ? wall
                : [RoomObjectShapeRun.Row(Offset16<RoomBlocks>.Zero, shape.Cells.Count)]);
        return true;
    }

    /// <summary>Maps an arena draw to the published bridge or wall artwork key.</summary>
    internal static string VisualId(RoomObjectDraw draw) =>
        CrocomireArenaDrawKeys.Written.Of(RoomObjectDrawIdentity.FrameOf<CrocomireArenaMutation>(draw, "Crocomire arena"));
}
