using SuperMetroid.Core.Bosses.SporeSpawn;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The extracted pictures of Spore Spawn's four ceiling frames (#1557), and the published names that key them.</summary>
public static partial class RoomObjectSporeSpawnCeilingFrames
{

    /// <summary>The ceiling's frames in the extracted file's order (#2567): the clear, then the ceiling cracked, crumbling and crumbled.</summary>
    private static readonly IReadOnlyList<SporeSpawnCeilingDraw> FrameOrder = Ensure.EveryMemberOnce<SporeSpawnCeilingDraw>(
    [
        SporeSpawnCeilingDraw.Clear,
        SporeSpawnCeilingDraw.CeilingCracked,
        SporeSpawnCeilingDraw.CeilingCrumbling,
        SporeSpawnCeilingDraw.CeilingCrumbled,
    ]);

    /// <summary>The Spore Spawn ceiling as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Spore Spawn ceiling", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>The draw lists of the clear and crumble frames.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All
    {
        get
        {
            foreach (SporeSpawnCeilingDraw frame in FrameOrder)
            {
                yield return DrawListOf(SporeSpawnCeilingDraws.Family.Of(frame));
            }
        }
    }

    /// <summary>Selects a ceiling draw's published artwork key.</summary>
    internal static string VisualId(RoomObjectDraw request) =>
        VisualId(RoomObjectDrawIdentity.FrameOf<SporeSpawnCeilingDraw>(request, "Spore Spawn ceiling draw with a visual ID"));

    /// <summary>Names the clear layout and the three successive crumble appearances for visual editing.</summary>
    internal static string VisualId(SporeSpawnCeilingDraw frame) => SporeSpawnCeilingDrawKeys.Written.Of(frame);

    /// <summary>The draw list of <paramref name="draw"/>, which must be one of the Spore Spawn ceiling draws.</summary>
    /// <exception cref="InvalidDataException"><paramref name="draw"/> is not a Spore Spawn ceiling draw.</exception>
    internal static RoomObjectDrawLists.DrawList DrawListOf(RoomObjectDraw draw) =>
        TryGet(draw, out RoomObjectDrawLists.DrawList list) ? list : throw new InvalidDataException($"{draw} is not a Spore Spawn ceiling draw.");

    /// <summary>
    /// The draw list of a clear or crumble frame as the cartridge writes it: the square's two rows, top row first, each
    /// cell colliding as the game's block shape for the frame says (#1608). The run form is the cartridge's; the game
    /// draws the shape.
    /// </summary>
    internal static bool TryGet(RoomObjectDraw request, out RoomObjectDrawLists.DrawList list)
    {
        if (!RoomObjectDrawIdentity.TryShape(SporeSpawnCeilingDraws.Family, request, out RoomBlockShape? described))
        {
            list = default;
            return false;
        }
        int rowWidth = 2;
        list = RoomObjectDrawListExport.Runs(request, described,
            [RoomObjectShapeRun.Row(new(0, 0), rowWidth), RoomObjectShapeRun.Row(new(0, 1), rowWidth)]);
        return true;
    }
}
