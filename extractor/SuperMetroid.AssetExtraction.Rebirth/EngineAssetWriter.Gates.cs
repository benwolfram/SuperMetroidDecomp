using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The gates that slide down from their housings, and the switches beside them. A gate is a barrier that is only ever
/// told to open and shut; its switch is a barrier that never opens and tells it each time the right shot lands.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Where the lamp on a gate's housing lies in its pictures, in pixels from their top left, its last pixel included.</summary>
    private const int LampLeft = 5, LampTop = 9, LampRight = 10, LampBottom = 12;

    /// <summary>The lamp's colours lit: amber, with a white heart; and its one colour dark.</summary>
    private static readonly int[] LampLit = [0xffb500, 0xffffff];
    private const int LampDark = 0x632900;

    /// <summary>Whether <paramref name="path"/> is a picture of a gate's column, or of the part of one drawn in front.</summary>
    private static bool IsGateColumnPicture(string path) =>
        path.StartsWith("objects/gate/", StringComparison.Ordinal) && Path.GetFileName(path).StartsWith("column_", StringComparison.Ordinal)
        && path.EndsWith(".png", StringComparison.Ordinal);

    /// <summary>
    /// Writes an emission map beside each picture of a gate whose lamp is lit (the experiment of #3999): the lamp on
    /// its housing, dark red at rest and lit amber while its column moves, gives off light only while lit (the owner's,
    /// 2026-11-30). A picture whose lamp is dark, or hidden, has no map, so its lamp does not glow.
    /// </summary>
    /// <exception cref="InvalidDataException">No picture of the gate shows its lamp lit.</exception>
    private void WriteGateLampGlows()
    {
        bool any = false;
        foreach (string picture in _tree.WrittenPaths.Where(path =>
                     IsGateColumnPicture(path) && Path.GetFileName(path).Count(c => c == '.') == 1).ToArray())
        {
            RgbaPixel[] pixels;
            Extent16<ImagePixels> size;
            pixels = _tree.ReadPicture(picture, out size);
            // The lamp as it is seen: the housing's part drawn in front lies over the column, which slides behind it, so
            // the lamp shows lit there all the while the column moves, though the column covers it in the picture itself.
            string front = EngineAssetTree.FrontPath(picture);
            if (_tree.Holds(front))
            {
                RgbaPixel[] inFront = _tree.ReadPicture(front, out _);
                for (int i = 0; i < pixels.Length; i++)
                {
                    if (inFront[i].A != 0)
                        pixels[i] = inFront[i];
                }
            }

            var lamp = new List<int>();
            for (int down = LampTop; down <= LampBottom && down < size.Y; down++)
            {
                for (int across = LampLeft; across <= LampRight && across < size.X; across++)
                    lamp.Add(down * size.X + across);
            }

            static int ColourOf(RgbaPixel pixel) => (pixel.R << 16) | (pixel.G << 8) | pixel.B;
            if (lamp.Any(i => pixels[i].A != 0 && ColourOf(pixels[i]) == LampDark))
                continue;
            int[] lit = [.. lamp.Where(i => pixels[i].A != 0 && LampLit.Contains(ColourOf(pixels[i])))];
            if (lit.Length == 0)
                continue;
            var emission = new RgbaPixel[pixels.Length];
            foreach (int i in lit)
                emission[i] = pixels[i];
            _tree.WriteMap(EngineAssetTree.EmissionPath(picture), size.X, size.Y, emission, PictureSource.Made("what of a gate gives off light: its lamps, from its picture"));
            any = true;
        }

        if (!any)
            throw new InvalidDataException("No picture of the gate shows its lamp lit, where the lamp is taken to lie.");
    }

    /// <summary>Writes the gate and each colour and side of switch.</summary>
    private void WriteGates()
    {
        const string directory = AssetFamilyNames.RoomObjectDownwardGateVisualDirectoryName, folder = "objects/gate";
        const int block = EngineRoomObjects.Block;

        // The old game draws the housing with the room's blocks and the column with a sprite that slides a pixel an
        // update, behind the part of the housing that is drawn in front. Here each update of the gate's way is one
        // picture of both: the housing's blocks as that update has them, and the column where it has slid to.
        const int way = (DownwardGateDefinitions.GateHeightInBlocks - 1) * block;
        if (DownwardGateDefinitions.ClosedPositionOffsetPixels != way)
            throw new InvalidDataException("A closed gate's column does not lie its whole way down, which the Godot gate's pictures take it to.");
        static string FrameOf(DownwardGateImage image) =>
            (image.Draw is RoomObjectFrameDraw<DownwardGateDraw> framed
                ? framed.Frame
                : throw new InvalidDataException("A gate shows something that is not one of its own frames.")) switch
            {
                DownwardGateDraw.Open => "column-open",
                DownwardGateDraw.QuarterLowered => "column-quarter-lowered",
                DownwardGateDraw.HalfLowered => "column-half-lowered",
                DownwardGateDraw.ThreeQuartersLowered => "column-three-quarters-lowered",
                DownwardGateDraw.FullyLowered => "column-fully-lowered",
                DownwardGateDraw.Closed => "column-closed",
                DownwardGateDraw draw => throw new InvalidDataException($"A gate shows {draw}, which is not a look of its column."),
            };

        // The gate with its column let down so many pixels, over the housing as the image has it. The old column is
        // a picture a block taller for each block it has passed, placed by its lowest block: so its top lies within
        // the housing's own block, and its foot that many pixels below the housing. As a block is passed the taller
        // picture is taken on the way down at once, and on the way up only once the next block is entered; shut, it
        // is the tallest, wholly below the housing.
        string Lowered(DownwardGateImage image, int pixels, bool rising)
        {
            string frame = FrameOf(image);
            if (pixels == 0)
                return RoomObjects.Picture(directory, frame, folder, name: $"{frame}-00", rows: DownwardGateDefinitions.GateHeightInBlocks);
            bool atBlock = pixels % block == 0;
            int blocks = atBlock && (rising || pixels == way) ? pixels / block : pixels / block + 1;
            int top = atBlock && (rising || pixels == way) ? block : pixels % block;
            (RgbaPixel[] column, int width, int height) = _sheets.SpawnedFrame(EngineSheets.SharedSpawner, EnemySheetDefinitions.ProjectileFrameName(blocks switch
            {
                1 => EnemyProjectileFrameId.DownwardGateOneBlockTall,
                2 => EnemyProjectileFrameId.DownwardGateTwoBlocksTall,
                3 => EnemyProjectileFrameId.DownwardGateThreeBlocksTall,
                4 => EnemyProjectileFrameId.DownwardGateFourBlocksTall,
                _ => throw new InvalidDataException($"A gate's column let down {pixels} pixels would be {blocks} blocks tall, and it has no such picture."),
            }));
            if (height != blocks * block)
                throw new InvalidDataException($"The picture of a gate's column {blocks} blocks tall is {height} pixels tall.");
            return RoomObjects.Picture(
                directory, frame, folder, name: $"{frame}-{pixels:00}", over: (column, width, height, 0, top), rows: DownwardGateDefinitions.GateHeightInBlocks);
        }

        // How far down from its top an image's blocks are solid: the old gate's blocks are filled a row at each image,
        // its housing's one row always, whatever the column's sprite shows between.
        static int SolidHeight(DownwardGateImage image)
        {
            DownwardGateDraw draw = image.Draw is RoomObjectFrameDraw<DownwardGateDraw> framed
                ? framed.Frame
                : throw new InvalidDataException("A gate shows something that is not one of its own frames.");
            int rows = DownwardGateObjectDraws.Describe(draw).Blocks.Cells.Count(cell => cell.Collision != SuperMetroid.Core.Rooms.LevelData.RoomCollisionType.Air);
            if (rows == 0 || DownwardGateObjectDraws.Describe(draw).Blocks.Cells.Take(rows).Any(cell => cell.Collision == SuperMetroid.Core.Rooms.LevelData.RoomCollisionType.Air))
                throw new InvalidDataException($"A gate's {draw} is not solid from its housing down without a gap, which the Godot gate's one solid part is.");
            return rows * block;
        }

        static List<string> Standing(DownwardGateImage image) =>
            ["blocking", string.Create(System.Globalization.CultureInfo.InvariantCulture, $"solid_height:{SolidHeight(image)}")];

        // A movement, an update a step: the images of the housing in turn, each for its own updates, and the column a
        // pixel further each update from the image that starts it moving, until its way is done. The first step of
        // each image says how far down the gate is solid from then.
        TimelineData Moving(IReadOnlyList<DownwardGateImage> images, DownwardGateMovement movement)
        {
            bool rising = movement == DownwardGateMovement.Rising;
            var steps = new List<TimelineStepData>();
            int? moved = null;
            foreach (DownwardGateImage image in images)
            {
                if (image.Starts == movement)
                    moved = 0;
                for (int update = 0; update < image.Updates; update++)
                {
                    if (moved is { } so && so < way)
                        moved = so + 1;
                    int lowered = moved is { } far ? rising ? way - far : far : rising ? way : 0;
                    string picture = Lowered(image, lowered, rising);
                    if (update > 0 && steps[^1].Picture == picture)
                        steps[^1].Updates++;
                    else
                        steps.Add(new TimelineStepData { Picture = picture, Updates = 1 });
                    if (update == 0)
                        steps[^1].Cues = Standing(image);
                }
            }

            if (moved != way)
                throw new InvalidDataException($"A gate's {movement} moves its column {moved} pixels of the {way} of its way.");
            return new TimelineData { Steps = steps };
        }

        TimelineData Resting(DownwardGateImage image, int lowered) => new()
        {
            Steps = [new TimelineStepData { Picture = Lowered(image, lowered, rising: false), Updates = 1, Cues = Standing(image) }],
            LoopsTo = 0,
        };

        // Nothing wears a gate down: only its switch moves it, and, shut, Samus inside its column, for whom the old
        // gate rises as for its switch. It starts shut. With no hit taking anything off it, it never shows itself
        // hurt, so it has no look for that.
        new EngineObjectFile<BarrierValues>(_tree, "objects/gate.json")
            .With(v => v.MaxHealth = 1)
            .With(v => v.AnyHit = 0)
            .With(v => v.OpensAroundPlayer = true)
            // It draws its column on its own first update, and stands aside unseen until then (#4193).
            .With(v => v.ShownOnFirstTurn = true)
            .With(v => v.OpenSound = EngineNames.Sound(DownwardGateDefinitions.MovementSound))
            .With(v => v.CloseSound = EngineNames.Sound(DownwardGateDefinitions.MovementSound))
            .Collider("Solid", 0, 0, block, DownwardGateDefinitions.GateHeightInBlocks * block)
            .Timeline("closed", Resting(DownwardGateMovementDefinitions.Closed, way))
            .Timeline("opening", Moving(DownwardGateMovementDefinitions.Reopening, DownwardGateMovement.Rising))
            .Timeline("open", Resting(DownwardGateMovementDefinitions.Open, 0))
            .Timeline("closing", Moving(DownwardGateMovementDefinitions.Closing, DownwardGateMovement.Lowering))
            .Write();
        WriteGateLampGlows();

        // A switch is the one block beside the gate's housing, on its left or its right. The old switch looks the same
        // however often it is struck: it only tells its gate and is ready again, so it has no look for opening or open.
        foreach ((DownwardGateTrigger trigger, DownwardGateTriggerDefinition rules) in DownwardGateTriggerDefinitions.Triggers)
        {
            string colour = trigger.Color.ToString().ToLowerInvariant(), side = EngineNames.Side(trigger.Side);
            string frame = $"{colour}-{side}-trigger";
            static bool BesideTheHousing(int across, int down) => across != 0;
            (int left, int top, int columns, int rows) = RoomObjects.Bounds(directory, frame, BesideTheHousing);
            string picture = RoomObjects.Picture(directory, frame, folder, BesideTheHousing);
            // A switch gives off light from its surface as a door's cap does (the experiment of #3999): what of it is not
            // as the switch in another colour on the same side, the green one for the blue and the blue one for the rest.
            string other = trigger.Color.ToString().Equals("Blue", StringComparison.Ordinal) ? "green" : "blue";
            RoomObjects.WriteEmission(directory, frame, directory, $"{other}-{side}-trigger", folder, BesideTheHousing);
            var look = new TimelineData
            {
                Steps = [new TimelineStepData { Picture = picture, Updates = 1 }],
                LoopsTo = 0,
                Offset = At(left * block, top * block),
            };
            var setOffBy = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach ((SamusProjectileFamily family, string kind) in new[]
                     {
                         (SamusProjectileFamily.Beam, "beam"), (SamusProjectileFamily.Bomb, "bomb"), (SamusProjectileFamily.Missile, "missile"),
                         (SamusProjectileFamily.PowerBomb, "power_bomb"), (SamusProjectileFamily.SuperMissile, "super_missile"),
                     })
            {
                if (rules.SetOffBy.Accepts(family))
                    setOffBy[kind] = 1;
            }

            // What takes a super missile the hyper beam of a randomizer game's escape sets off too.
            if (colour == "green")
                setOffBy[EngineLayouts.EscapeBeamKind] = 1;

            // The grapple's touch lands on the switch's block as the cartridge's shots do, as a beam.
            if (rules.SetOffBy.Accepts(BlockStrike.GrappleTouch.Instance.Family))
                setOffBy["grapple"] = 1;

            var file = new EngineObjectFile<BarrierValues>(_tree, $"objects/gate_switch_{colour}_{side}.json")
                .With(v => v.MaxHealth = 1)
                .With(v => v.AnyHit = 0)
                .With(v => v.DamagedBy = setOffBy)
                .Collider("Solid", left * block, top * block, columns * block, rows * block)
                .Collider("Hurtbox", left * block, top * block, columns * block, rows * block)
                .Timeline("closed", look);
            if (rules.RejectionSound is { } rejected)
                file.With(v => v.RefusedSound = EngineNames.Sound(rejected));
            file.Write();
        }
    }
}
