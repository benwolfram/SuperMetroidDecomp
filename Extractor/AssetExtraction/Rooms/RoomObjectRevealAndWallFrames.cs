using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The extracted pictures of the small reveals and walls room objects draw (#1557): the three bombed reveals, the cleared
/// passage of Crateria's main street escape, the opened wall of the old Tourian escape shaft and the four rescue-wall
/// frames of the escape animals, and the identities that name them.
/// </summary>
public static partial class RoomObjectRevealAndWallFrames
{

    /// <summary>The bombed reveals in the extracted file's order (#2567), which lists them first.</summary>
    private static readonly IReadOnlyList<RoomObjectBombedRevealDraw> Reveals = Ensure.EveryMemberOnce<RoomObjectBombedRevealDraw>(
    [
        RoomObjectBombedRevealDraw.CrumbleSingle,
        RoomObjectBombedRevealDraw.PowerBomb,
        RoomObjectBombedRevealDraw.SuperMissile,
    ]);

    /// <summary>The rescue wall's frames in the extracted file's order (#2567), which lists them last: cracking, breaking, crumbling, blank.</summary>
    private static readonly IReadOnlyList<EscapeAnimalDraw> RescueWallFrames = Ensure.EveryMemberOnce<EscapeAnimalDraw>(
    [
        EscapeAnimalDraw.Cracking,
        EscapeAnimalDraw.Breaking,
        EscapeAnimalDraw.Crumbling,
        EscapeAnimalDraw.Blank,
    ]);

    /// <summary>The reveal and wall as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Reveal and wall", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>Every reveal and wall frame's draw list, built from the geometry and collision the game writes.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All
    {
        get
        {
            // Each reveal is written as one block, the passage as one row of two, the shaft wall as two columns of three and
            // each rescue wall as one column of three (#1862).
            foreach (RoomObjectBombedRevealDraw reveal in Reveals)
            {
                RoomObjectDraw draw = BombedRevealObjectDraws.Family.Of(reveal);
                yield return RoomObjectShapeRun.DrawList(draw, Required(draw, RoomObjectDrawIdentity.TryShape(BombedRevealObjectDraws.Family, draw, out var shape), shape),
                    RoomObjectShapeRun.Row(new(0, 0), 1));
            }
            RoomObjectDraw passage = CrateriaMainstreetEscapePassageObjectDefinitions.ClearPairDraw;
            yield return RoomObjectShapeRun.DrawList(passage,
                Required(passage, RoomObjectDrawIdentity.TryShape(CrateriaMainstreetEscapePassageDraws.Family, passage, out var passageShape), passageShape),
                RoomObjectShapeRun.Row(new(0, 0), 2));
            RoomObjectDraw wall = OldTourianEscapeShaftWallObjectDefinitions.OpenWallDraw;
            yield return RoomObjectShapeRun.DrawList(wall, Required(wall, RoomObjectDrawIdentity.TryShape(OldTourianEscapeShaftWallDraws.Family, wall, out var wallShape), wallShape),
                RoomObjectShapeRun.Column(new(0, 0), 3), RoomObjectShapeRun.Column(new(1, 0), 3));
            foreach (EscapeAnimalDraw frame in RescueWallFrames)
            {
                RoomObjectDraw animalWall = EscapeAnimalWalls.Family.Of(frame);
                yield return RoomObjectShapeRun.DrawList(animalWall,
                    Required(animalWall, RoomObjectDrawIdentity.TryShape(EscapeAnimalWalls.Family, animalWall, out var animalShape), animalShape),
                    RoomObjectShapeRun.Column(new(0, 0), 3));
            }
        }
    }

    /// <summary>The extracted identity of a reveal or wall frame.</summary>
    /// <exception cref="InvalidDataException">The draw is not a reveal or wall frame.</exception>
    internal static string VisualId(RoomObjectDraw draw) => draw switch
    {
        RoomObjectFrameDraw<RoomObjectBombedRevealDraw> { Frame: RoomObjectBombedRevealDraw.CrumbleSingle } => "bombed-reveal-crumble-block",
        RoomObjectFrameDraw<RoomObjectBombedRevealDraw> { Frame: RoomObjectBombedRevealDraw.PowerBomb } => "bombed-reveal-power-bomb-block",
        RoomObjectFrameDraw<RoomObjectBombedRevealDraw> { Frame: RoomObjectBombedRevealDraw.SuperMissile } => "bombed-reveal-super-missile-block",
        RoomObjectFrameDraw<CrateriaMainstreetEscapePassageObjectDefinitions.Draw> => "crateria-escape-passage-cleared",
        RoomObjectFrameDraw<OldTourianEscapeShaftWallObjectDefinitions.Draw> => "old-tourian-escape-shaft-wall-opened",
        RoomObjectFrameDraw<EscapeAnimalDraw> { Frame: EscapeAnimalDraw.Cracking } => "escape-animal-wall-cracking",
        RoomObjectFrameDraw<EscapeAnimalDraw> { Frame: EscapeAnimalDraw.Breaking } => "escape-animal-wall-breaking",
        RoomObjectFrameDraw<EscapeAnimalDraw> { Frame: EscapeAnimalDraw.Crumbling } => "escape-animal-wall-crumbling",
        RoomObjectFrameDraw<EscapeAnimalDraw> { Frame: EscapeAnimalDraw.Blank } => "escape-animal-wall-blank",
        _ => throw new InvalidDataException($"Reveal and wall draw {draw} has no visual ID."),
    };


    /// <summary>The block shape a frame's own family describes.</summary>
    /// <exception cref="InvalidOperationException">The family does not describe the frame.</exception>
    private static RoomBlockShape Required(RoomObjectDraw draw, bool described, RoomBlockShape? shape) =>
        described && shape is not null ? shape : throw new InvalidOperationException($"Reveal and wall frame {draw} has no block shape.");
}
