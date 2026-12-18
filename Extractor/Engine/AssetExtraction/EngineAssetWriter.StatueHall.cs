using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Areas.Tourian;
using SuperMetroid.Core.Areas.Tourian.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Chozo;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;
using Look = SuperMetroid.Core.Fx.Artwork.TourianStatueBlockPicture;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The hall of the statue at the way into Tourian. The old game makes the statue of three things: the room's
/// background picture, which holds Kraid's and Draygon's figures and whose blocks at their eyes change; sprites for
/// Phantoon's and Ridley's figures and the statue's base; and colours that change as a guardian is let go. The Godot
/// hall shows a picture for each guardian's eyes and one for it turned grey, over the room's backdrop.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The hall's data file and the folder its pictures and effects are kept in.</summary>
    private const string StatueHallFile = "rooms/tourian_statue_hall.json", StatueHallFolder = "rooms/tourian_statue_hall";

    /// <summary>Whether <paramref name="path"/> is a picture of the statue hall, whose guardians' eyes are read from their looks.</summary>
    private static bool IsStatueHallPicture(string path) => path.StartsWith(StatueHallFolder + "/", StringComparison.Ordinal);

    /// <summary>A picture being put together a pixel at a time, with where its corner lies.</summary>
    private sealed partial class Canvas(int left, int top, int width, int height)
    {
        internal int Left { get; } = left;
        internal int Top { get; } = top;
        internal int Width { get; } = width;
        internal int Height { get; } = height;
        internal RgbaPixel[] Pixels { get; } = new RgbaPixel[width * height];

        /// <summary>Lays a picture whose corner lies at a place over this one, where it falls inside it.</summary>
        internal void Lay(RgbaPixel[] pixels, int pictureWidth, int pictureHeight, int atX, int atY)
        {
            for (int y = 0; y < pictureHeight; y++)
            {
                for (int x = 0; x < pictureWidth; x++)
                {
                    int toX = atX + x - Left, toY = atY + y - Top;
                    if (toX >= 0 && toY >= 0 && toX < Width && toY < Height)
                        Pixels[toY * Width + toX] = pixels[y * pictureWidth + x];
                }
            }
        }
    }

    /// <summary>Writes the statue hall's data, its pictures and effects, and the patches of its floor.</summary>
    private void WriteStatueHall()
    {
        List<(RoomDefinition Room, RoomStateSettings State)> states = StatesOfRoomsWith(
            state => state.SetupBehavior == RoomSetupBehavior.RunStatueUnlockingAnimations, "holds the statue at the way into Tourian");
        RoomStateSettings hall = states[0].State;
        if (states.Any(placed => placed.State.GraphicsSet != hall.GraphicsSet || placed.State.Background != hall.Background))
            throw new InvalidDataException("The statue hall is drawn more than one way, and its pictures are written for one.");
        TilesetDefinition tileset = RoomTilesets.Get(hall.GraphicsSet);
        string imageSheet = BackdropSheet(hall) ?? throw new InvalidDataException("The statue hall has no background picture of its own.");
        string blockSheet = RoomBlockSheet.NameOf(tileset);
        string spawner = EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.TourianStatue);
        string entrance = TourianStatueShades.Entrance.Key;

        // The floor: clear when the way was opened before; crumbling away row by row as it opens.
        const string access = AssetFamilyNames.RoomObjectTourianAccessVisualDirectoryName;
        static (string Frame, RoomBlockShape Shape) FloorDrawn(RoomObjectDraw draw) => draw switch
        {
            RoomObjectFrameDraw<TourianAccessDraws.CrumbleDraw> crumbling =>
                (RoomObjectTourianAccessFrames.VisualId(draw), TourianAccessDraws.CrumbleFamily.Shape(crumbling.Frame)),
            RoomObjectFrameDraw<TourianAccessDraw> floor => (RoomObjectTourianAccessFrames.VisualId(draw), TourianAccessDraws.Family.Shape(floor.Frame)),
            _ => throw new InvalidDataException("The floor of the statue hall draws something that is not one of its own frames."),
        };
        TerrainChangeAt(states, "floor_clear", TourianAccessObjectDefinitions.FloorBlock, TourianAccessFloors.ForState(TourianAccessFloor.Clear),
            access, FloorDrawn, leaves: "floor_clear");
        PatchSequenceData floorCrumble = TerrainChangeAt(states, "floor_crumbles", TourianAccessObjectDefinitions.FloorBlock,
            TourianAccessFloors.ForState(TourianAccessFloor.Crumble), access, FloorDrawn);

        // The background picture, and the blocks of it that change with a guardian's eyes.
        (RgbaPixel[] plain, int imageWidth, int imageHeight) = _sheets.FrameShown(RoomBlockFamily, imageSheet, RoomBackgroundImage.FrameName);
        IReadOnlyList<RoomBackgroundCell> cells = _families.RoomBlocks.Backgrounds.TryGetValue(imageSheet, out IReadOnlyList<RoomBackgroundCell>? changing)
            ? changing
            : throw new InvalidDataException($"The installation lists no changing blocks for the background {imageSheet}.");
        const int cellSize = RoomGridConversions.BlockPixels;
        int columns = imageWidth / cellSize;

        var statues = new Dictionary<string, StatueData>(StringComparer.Ordinal);
        foreach (TourianStatue statue in new[] { TourianStatue.Kraid, TourianStatue.Phantoon, TourianStatue.Draygon, TourianStatue.Ridley })
        {
            TourianStatueAnimationDefinition definition = TourianStatueAnimationDefinitions.Statues[statue];
            string name = EngineSheets.FileName(statue.ToString()), folder = $"{StatueHallFolder}/{name}";
            var data = new StatueData();

            // As it is let go it greys in steps, each held so many updates and the last left in place. The cartridge
            // steps its colours through colourings that are the straight blend from its own colours to its grey: the
            // first is its own, the last its grey, and each between a step further, to within the cartridge's
            // rounding of a colour (read from the assets' sheets, 2026-11-26). So the Godot hall shows the
            // grey picture over it so much the more opaque at each step.
            var greyingUpdates = new List<int>();
            foreach (AnimationBeat<int, SuperMetroid.Core.Fx.ColourEffects.ColourEffectCue>.Frame step in
                     SuperMetroid.Core.Fx.ColourEffects.ColourEffectShownFrames.Steps(definition.ColourEffect)
                         .OfType<AnimationBeat<int, SuperMetroid.Core.Fx.ColourEffects.ColourEffectCue>.Frame>())
            {
                greyingUpdates.Add(step.Duration);
            }

            if (greyingUpdates.Count < 2)
                throw new InvalidDataException($"The grey-out {definition.ColourEffect} of the statue of {statue} has fewer than two colourings, and so no steps from its own colours to grey.");
            data.GreyingUpdates = greyingUpdates;
            if (definition.GreyedSprite is { } sprite)
            {
                // A figure that is a sprite: each look of its eyes is a picture of the whole figure.
                TourianStatueDecoration placed = TourianStatueDecorationDefinitions.SpawnOrder.Single(decoration => decoration.Kind == sprite switch
                {
                    TourianSpriteStatue.Phantoon => RoomEnemyProjectileKind.TourianStatuePhantoon,
                    TourianSpriteStatue.Ridley => RoomEnemyProjectileKind.TourianStatueRidley,
                    _ => throw new InvalidDataException($"The statue has a sprite figure this does not know: {sprite}."),
                });
                EnemyProjectileFrameId figure = sprite == TourianSpriteStatue.Phantoon ? EnemyProjectileFrameId.TourianStatuePhantoon : EnemyProjectileFrameId.TourianStatueRidley;
                string artwork = EncounterArtworkKeys.Written.Of(TourianSpriteStatueEyeLookDefinitions.Encounters[sprite]);
                string Frame(Look look) => $"{EnemySheetDefinitions.ProjectileFrameName(figure)}|{artwork}={TourianSpriteStatueEyeLookDefinitions.LookNames[look]}";
                string[] looks = [.. Enum.GetValues<Look>().Select(Frame)];

                // Every look is cut in each of the figure's colourings, so that all lie alike: as it stands, with its
                // eyes put out, and grey.
                EngineSheetPictures standing = _sheets.CutSpawnedShades(_tree, folder, spawner, looks, entrance);
                EngineSheetPictures cleared = _sheets.CutSpawnedShades(_tree, $"{folder}/cleared", spawner, looks, entrance, definition.ClearedShade.Key);
                EngineSheetPictures grey = _sheets.CutSpawnedShades(_tree, $"{folder}/grey", spawner, looks, entrance, definition.ClearedShade.Key, definition.GreyShade.Key);
                data.InRoom = true;
                data.Bright = standing.Of(Frame(Look.EyesBright));
                data.Dim = standing.Of(Frame(Look.EyesDim));
                data.Dark = standing.Of(Frame(Look.EyesDark));
                data.Released = cleared.Of(Frame(Look.Released));
                data.Grey = grey.Of(Frame(Look.Released));
                data.Offset = At(placed.Place.X + standing.OffsetX, placed.Place.Y + standing.OffsetY);
                data.GreyOffset = At(placed.Place.X + grey.OffsetX, placed.Place.Y + grey.OffsetY);
            }
            else
            {
                // A figure that is part of the background picture: the blocks at its eyes change, and its colours.
                string animation = $"animation {definition.Animation.Name}";
                var eyes = new List<(int X, int Y, string Picture)>();
                foreach (RoomBackgroundCell cell in cells)
                {
                    if (cell.Inputs.Any(input => input.Token == animation))
                    {
                        int at = cell.Cell;
                        eyes.Add((at % columns * cellSize, at / columns * cellSize, cell.Picture));
                    }
                }

                if (eyes.Count == 0)
                    throw new InvalidDataException($"The background {imageSheet} has no blocks that change with {definition.Animation.Name}.");

                // The picture with the figure's blocks showing one look, in the colourings named.
                Canvas Shown(Look look, params string[] shades)
                {
                    var whole = new Canvas(0, 0, imageWidth, imageHeight);
                    (RgbaPixel[] image, int _, int _) = _sheets.FrameShown(RoomBlockFamily, imageSheet, RoomBackgroundImage.FrameName, shades);
                    whole.Lay(image, imageWidth, imageHeight, 0, 0);
                    foreach ((int x, int y, string picture) in eyes)
                    {
                        (RgbaPixel[] block, int width, int height) = _sheets.FrameShown(RoomBlockFamily, blockSheet, $"{picture}|{animation}={definition.Picture(look).Name}", shades);
                        whole.Lay(block, width, height, x, y);
                    }

                    return whole;
                }

                // What of a picture differs from the plain background, with the figure's eye blocks, cut down to the
                // rectangle given or, with none given, to what it covers.
                (string Path, int Left, int Top) Written(string file, Canvas shown, (int Left, int Top, int Right, int Bottom)? within)
                {
                    bool Kept(int x, int y) =>
                        shown.Pixels[y * imageWidth + x] != plain[y * imageWidth + x] ||
                        eyes.Any(eye => x >= eye.X && x < eye.X + cellSize && y >= eye.Y && y < eye.Y + cellSize);
                    (int left, int top, int right, int bottom) = within ?? Bounds(Kept);
                    var cut = new Canvas(left, top, right - left, bottom - top);
                    for (int y = top; y < bottom; y++)
                    {
                        for (int x = left; x < right; x++)
                        {
                            if (Kept(x, y))
                                cut.Pixels[(y - top) * cut.Width + x - left] = shown.Pixels[y * imageWidth + x];
                        }
                    }

                    string path = $"{folder}/{file}.png";
                    _tree.WritePicture(path, cut.Width, cut.Height, cut.Pixels, PictureSource.Made("a part cut from a picture of the statue hall"));
                    return (path, left, top);
                }

                (int Left, int Top, int Right, int Bottom) Bounds(Func<int, int, bool> kept)
                {
                    int left = imageWidth, top = imageHeight, right = 0, bottom = 0;
                    for (int y = 0; y < imageHeight; y++)
                    {
                        for (int x = 0; x < imageWidth; x++)
                        {
                            if (!kept(x, y))
                                continue;
                            (left, top, right, bottom) = (Math.Min(left, x), Math.Min(top, y), Math.Max(right, x + 1), Math.Max(bottom, y + 1));
                        }
                    }

                    return (left, top, right, bottom);
                }

                // The looks of its eyes share one rectangle: that of its eyes put out, which changes the most.
                Canvas released = Shown(Look.Released, definition.ClearedShade.Key);
                (string releasedPath, int left, int top) = Written("released", released, null);
                (int, int, int, int) eyeBounds = Bounds((x, y) =>
                    released.Pixels[y * imageWidth + x] != plain[y * imageWidth + x] ||
                    eyes.Any(eye => x >= eye.X && x < eye.X + cellSize && y >= eye.Y && y < eye.Y + cellSize));
                (string greyPath, int greyLeft, int greyTop) = Written("grey", Shown(Look.Released, definition.ClearedShade.Key, definition.GreyShade.Key), null);
                data.InRoom = false;
                data.Bright = Written("bright", Shown(Look.EyesBright), eyeBounds).Path;
                data.Dim = Written("dim", Shown(Look.EyesDim), eyeBounds).Path;
                data.Dark = Written("dark", Shown(Look.EyesDark), eyeBounds).Path;
                data.Released = releasedPath;
                data.Grey = greyPath;
                data.Offset = At(left, top);
                data.GreyOffset = At(greyLeft, greyTop);
            }

            WriteStatueEyeGlows(data.Bright, data.Dim, data.Dark);

            // What rises and falls as it is let go is coloured by the light of its eyes.
            string[] glowing = [entrance, definition.Eye.Glow.Key];
            (string Name, TourianStatueProjectileSegment Segment, bool Loops, Action<string> Named)[] effects =
            [
                ("eye_glow", TourianStatueProjectileSegment.EyeGlow, false, file => data.EyeGlow = file),
                ("particle", TourianStatueProjectileSegment.Particle, true, file => data.Particle = file),
                ("tail", TourianStatueProjectileSegment.Tail, false, file => data.Tail = file),
                ("splash", TourianStatueProjectileSegment.Splash, false, file => data.Splash = file),
                ("soul", TourianStatueProjectileSegment.Soul, true, file => data.Soul = file),
            ];
            foreach ((string effect, TourianStatueProjectileSegment segment, bool loops, Action<string> named) in effects)
            {
                string[] frames = [.. TourianStatueProjectileAnimations.Segments.Beats(segment)
                    .Select(beat => beat.ShownFrame).Where(frame => frame.HasValue).Select(frame => EnemySheetDefinitions.ProjectileFrameName(frame!.Value))
                    .Distinct(StringComparer.Ordinal)];
                EngineSheetPictures pictures = _sheets.CutSpawnedShades(_tree, $"{folder}/{effect}", spawner, frames, glowing);

                // The hall itself does what these raise: the burst, the sparks, their tails.
                TimelineData timeline = EngineTimelines.Of(TourianStatueProjectileAnimations.Segments, segment, loops,
                    frame => pictures.Of(EnemySheetDefinitions.ProjectileFrameName(frame)), static (TourianStatueProjectileCue _) => null);
                timeline.Offset = At(pictures.OffsetX, pictures.OffsetY);
                string file = $"{folder}/{effect}.json";
                _tree.WriteData(file, timeline.Serialize());
                named(file);
            }

            statues[name] = data;
        }

        // The statue's base, a sprite that stands in the room.
        TourianStatueDecoration baseDecoration = TourianStatueDecorationDefinitions.SpawnOrder.Single(decoration => decoration.Kind == RoomEnemyProjectileKind.TourianStatueBaseDecoration);
        string baseFrame = EnemySheetDefinitions.ProjectileFrameName(EnemyProjectileFrameId.TourianStatueBaseDecoration);
        EngineSheetPictures basePictures = _sheets.CutSpawnedShades(_tree, $"{StatueHallFolder}/base", spawner, [baseFrame], entrance);

        // The dust the sinking statue raises: so many puffs at once, each thrown a chance distance, so many times over.
        Animation<ChozoTourianDustSegment> descent = ChozoTourianDustAnimations.TourianDescentDust;
        List<IAnimationBeat<EnemyProjectileFrameId, EnemyProjectileCommonCue>> puff = [.. ChozoTourianDustAnimations.Segments.Beats(descent.Phases[0].Segment)];
        EnemyProjectileScatter thrown = puff.OfType<AnimationBeat<EnemyProjectileFrameId, EnemyProjectileCommonCue>.Event>()
            .Select(raised => raised.Raised).OfType<EnemyProjectileCommonCue.Scatter>().Single().Spread;
        string dust = $"{StatueHallFolder}/dust.json";
        _tree.WriteData(dust, SharedTimeline(dust, puff, null, EnemySheetDefinitions.ProjectileFrameName,
            static (EnemyProjectileCommonCue cue) => cue is EnemyProjectileCommonCue.Scatter or EnemyProjectileCommonCue.Signal
                ? null
                : throw new InvalidDataException($"The dust of the sinking statue raises {cue}, which this does not know.")).Serialize());

        _tree.WriteData(StatueHallFile, new StatueHallData
        {
            Statues = statues,
            Base = new StatueBaseData
            {
                Picture = basePictures.Of(baseFrame),
                Offset = At(baseDecoration.Place.X + basePictures.OffsetX, baseDecoration.Place.Y + basePictures.OffsetY),
            },
            Dust = dust,
            DustPuffs = TourianStatueSequenceDefinitions.DescentDustPuffs,
            DustRounds = descent.Phases[0].Plays,
            DustUpdates = puff.Sum(beat => beat is AnimationBeat<EnemyProjectileFrameId, EnemyProjectileCommonCue>.Frame shown ? shown.Duration : 0),
            DustScatter = new DustScatterData
            {
                Width = thrown.Span.X,
                Height = thrown.Span.Y,
                MiddleX = thrown.Center.X,
                MiddleY = thrown.Center.Y,
            },
            FloorCrumble = floorCrumble,
            QuakeSound = EngineNames.Sound(EnemySound.Lavaquake),
            ReleaseSound = EngineNames.Sound(EnemySound.TourianStatueParticle),
        }.Serialize());
    }

    /// <summary>
    /// Writes the emission map beside each look of a guardian's glowing eyes (the experiment of #3999). Its eyes are
    /// what of its brightest look is not as its darkest, with the glints in them, which are the same in every look:
    /// a pixel with eye on two of its sides at least. Each look's own pixels glow there, each as bright as its
    /// strongest colour is against the strongest of the eyes at their brightest, squared, as a space pirate's eye
    /// glows: the darker ring of an eye dimmer than its middle, so it keeps its shading, and the dim and dark looks
    /// dimmer than the bright; a glint as bright as its look's eye is against the brightest look's, squared, so it
    /// dims with the eye.
    /// </summary>
    /// <exception cref="InvalidDataException">The looks are not the same size, or its brightest and darkest are alike.</exception>
    private void WriteStatueEyeGlows(string bright, string dim, string dark)
    {
        RgbaPixel[] Read(string picture, out Extent16<ImagePixels> size) => _tree.ReadPicture(picture, out size);

        static float Strongest(RgbaPixel pixel) => Math.Max(pixel.R, Math.Max(pixel.G, pixel.B)) / 255f;
        static byte Dimmed(byte value, float by) => (byte)MathF.Round(value * by);

        RgbaPixel[] brightest = Read(bright, out Extent16<ImagePixels> size), darkest = Read(dark, out Extent16<ImagePixels> darkSize);
        if (darkSize.X != size.X || darkSize.Y != size.Y)
            throw new InvalidDataException($"A guardian's looks {bright} and {dark} are not the same size.");
        int width = size.X, height = size.Y;
        bool[] eyes = [.. Enumerable.Range(0, brightest.Length).Select(i => brightest[i].A != 0 && !brightest[i].Equals(darkest[i]))];
        if (!eyes.Any(eye => eye))
            throw new InvalidDataException($"A guardian's looks {bright} and {dark} show its eyes alike.");
        bool Eye(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && eyes[y * width + x];
        bool[] glints = [.. Enumerable.Range(0, brightest.Length).Select(i =>
        {
            int x = i % width, y = i / width;
            return !eyes[i] && brightest[i].A != 0 && (Eye(x - 1, y) ? 1 : 0) + (Eye(x + 1, y) ? 1 : 0) + (Eye(x, y - 1) ? 1 : 0) + (Eye(x, y + 1) ? 1 : 0) >= 2;
        })];
        float EyeLevel(RgbaPixel[] look) => Enumerable.Range(0, look.Length).Where(i => eyes[i]).Max(i => Strongest(look[i]));
        float brightestEye = EyeLevel(brightest);
        float strongestOfAll = Math.Max(brightestEye, Enumerable.Range(0, brightest.Length).Where(i => glints[i]).Select(i => Strongest(brightest[i])).DefaultIfEmpty(0).Max());
        if (brightestEye <= 0)
            throw new InvalidDataException($"A guardian's look {bright} shows its eyes black.");
        foreach (string look in new[] { bright, dim, dark })
        {
            RgbaPixel[] pixels = Read(look, out Extent16<ImagePixels> lookSize);
            if (lookSize.X != width || lookSize.Y != height)
                throw new InvalidDataException($"A guardian's looks {bright} and {look} are not the same size.");
            float glintLevel = MathF.Pow(EyeLevel(pixels) / brightestEye, 2);
            var emission = new RgbaPixel[pixels.Length];
            for (int i = 0; i < pixels.Length; i++)
            {
                if (!eyes[i] && !glints[i])
                    continue;
                RgbaPixel pixel = pixels[i];
                float by = MathF.Pow(Strongest(pixel) / strongestOfAll, 2) * (glints[i] ? glintLevel : 1);
                emission[i] = new RgbaPixel(Dimmed(pixel.R, by), Dimmed(pixel.G, by), Dimmed(pixel.B, by), pixel.A);
            }

            _tree.WriteMap(EngineAssetTree.EmissionPath(look), width, height, emission, PictureSource.Made("what of a statue gives off light, from its picture"));
        }
    }
}
