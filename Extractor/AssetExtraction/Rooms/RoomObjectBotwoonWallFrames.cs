using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Extracted, replaceable Botwoon wall-clear visual blocks, and the editable identity that names them.</summary>
public static partial class RoomObjectBotwoonWallFrames
{

    /// <summary>The Botwoon wall as the extractor pictures them: every frame's geometry and published name.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameExtractor.DrawFamily("Botwoon wall", All, VisualId);

    /// <summary>The frames' pictures, each as the cartridge draws it (#1557).</summary>
    internal static RoomObjectFamilyPictures Compile(IReadOnlyDictionary<string, RoomObjectFrameImage> pictures) =>
        new(RoomObjectFrameExtractor.Images(pictures, Family));

    /// <summary>Assigns the lone wall-clear draw its stable artwork key and rejects other draw identities.</summary>
    internal static string VisualId(RoomObjectDraw draw) => draw == BotwoonWallObjectDrawDefinitions.Clear
        ? "clear-wall"
        : throw new InvalidDataException($"Botwoon wall draw {draw} has no visual ID.");

    /// <summary>
    /// The wall clear's draw list as the cartridge writes it: one run down the column from the wall's top block, each cell
    /// colliding as the game's block shape for the clear says (#1608). The run form is the cartridge's; the game draws
    /// the shape.
    /// </summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All
    {
        get
        {
            RoomObjectDraw draw = BotwoonWallObjectDrawDefinitions.Clear;
            if (!RoomObjectDrawIdentity.TryShape(BotwoonWallObjectDraws.Family, draw, out RoomBlockShape? shape))
                throw new InvalidOperationException("Botwoon's wall clear has no shape.");
            var collisions = new RoomCollisionType[shape.Cells.Count];
            for (int cell = 0; cell < collisions.Length; cell++) collisions[cell] = shape.CollisionAt(new Offset16<RoomBlocks>(0, cell));
            yield return RoomObjectDrawListExport.SingleRun(draw, RoomObjectRunDirection.Vertical, collisions);
        }
    }
}
