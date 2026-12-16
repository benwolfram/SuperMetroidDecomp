using System.Collections.Immutable;
using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Areas.Escape;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
using SuperMetroid.Core.Areas.Ceres.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Escape;
using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Fx.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Pre-assembles and pre-colours the pictures shown on each tileset's rooms' display layers (#1392, #1466, #1601): each
/// picture a writer writes over the room's layers, BG1 or BG2 (a Ceres warning page, a typed glyph), or the effect overlay,
/// BG3, shows (an effect's liquid or atmosphere, #1706), composed from the tile words the cartridge would write for it, coloured with the
/// tileset's standard palette over the characters the room has loaded, and pictured again for each value of the appearance
/// inputs that reach any of its characters, named by <see cref="AppearancePictureNames"/>; with the inputs each picture
/// depends on. Every position here is a pixel of a picture: the tilemap's cells are decoded into pixels where its words are read.
/// </summary>
internal static partial class WrittenPictureSheetComposer
{
    /// <summary>The tile-word writers in the order their pictures are composed and shaded (#2567): Zebes's escape text, then Ceres's.</summary>
    internal static WrittenOrder<TileWordWriter> WriterOrder { get; } = new(Ensure.EveryMemberOnce<TileWordWriter>(
        [TileWordWriter.ZebesEscapeText, TileWordWriter.CeresEscapeText]));

    /// <summary>The room effects in the order the overlay sheet holds their pictures (#2567).</summary>
    private static readonly WrittenOrder<RoomFxType> EffectOrder = new(Ensure.EveryMemberOnce<RoomFxType>(
    [
        RoomFxType.None,
        RoomFxType.Lava,
        RoomFxType.Acid,
        RoomFxType.Water,
        RoomFxType.Spores,
        RoomFxType.Rain,
        RoomFxType.Fog,
        RoomFxType.ScrollingSky,
        RoomFxType.Fireflea,
        RoomFxType.TourianEntranceStatue,
        RoomFxType.CeresRidley,
        RoomFxType.CeresElevator,
        RoomFxType.CeresHaze,
    ]));

    /// <summary>Tiles across the tilemaps pictures are written into.</summary>
    private const int SheetTiles = TilemapScreenGeometry.WidthInTiles;

    /// <summary>The pixels along either side of a tile.</summary>
    private const int TilePixels = RoomTileCanvas.CharacterPixels;

    /// <summary>
    /// Composes the sheet of <paramref name="writers"/>' BG1 and BG2 pictures over <paramref name="content"/>, the room as it
    /// has loaded and, where its backgrounds read the OBJ character table, as its encounters upload there.
    /// </summary>
    /// <exception cref="InvalidDataException">A picture reads a character nothing the room loads is bound over.</exception>
    internal static ComposedWrittenPictureSheet Compose(RoomBlockSheetInputs inputs, TilesetDefinition tileset, RoomBlockUploads.TilesetUploads uploads,
        IEnumerable<TileWordWriter> writers, BgArtworkBindings content)
    {
        Ensure.NotNull(inputs);
        Ensure.NotNull(uploads);
        TileWordWriter[] ordered = [.. Ensure.NotNull(writers).OrderBy(WriterOrder.PlaceOf)];
        List<WrittenSubject> subjects = [.. ordered.SelectMany(writer => Subjects(inputs, writer))];
        // Pictures written over Ceres Ridley's arena show only what the arena loads under its blocks and Ridley's looks place
        // there, never the tileset's (#1791).
        const WrittenPictureLayer layer = WrittenPictureLayer.WrittenOverRoom;
        ComposedPictures composed = Compose(inputs, tileset, WrittenPictureSheet.NameOf(layer, tileset), SpriteImageColours.Background,
            subjects, new WrittenOptions(
                new AppearanceOptions(uploads.ArenaLoad is null ? uploads.Options : []), BgCharacterSet.Tiles, uploads.WordUploads,
                Ensure.NotNull(content)),
            WritersColours(ordered, RoomStaticPaletteImage.Colours(inputs.Palettes.Get(tileset.Palette))));
        return new ComposedWrittenPictureSheet(layer, tileset, composed.Sheet, composed.Inputs);
    }

    /// <summary>
    /// The colours the pictures <paramref name="writers"/> write show (#1544), over their room's standard colours
    /// <paramref name="standard"/>: each writer's own, which every writer of one sheet shares.
    /// </summary>
    /// <exception cref="InvalidDataException">Two writers of the sheet show different colours, or a writer is undefined.</exception>
    private static RgbColor[] WritersColours(TileWordWriter[] writers, RgbColor[] standard)
    {
        // A sheet no writer writes on pictures nothing, in its room's standard colours.
        if (writers.Length == 0)
            return standard;
        RgbColor[] shared = ColoursOf(writers[0], standard);
        foreach (TileWordWriter writer in writers.Skip(1))
        {
            if (!shared.SequenceEqual(ColoursOf(writer, standard)))
                throw new InvalidDataException($"The pictures {writers[0]} and {writer} write share a sheet but show different colours.");
        }
        return shared;
    }

    /// <summary>
    /// The colours the pictures <paramref name="writer"/> writes show over their room's standard colours
    /// <paramref name="standard"/>: the self-destruct warning's own, the Zebes typewriter the room's.
    /// </summary>
    /// <exception cref="InvalidDataException">The writer is undefined.</exception>
    private static RgbColor[] ColoursOf(TileWordWriter writer, RgbColor[] standard) => writer switch
    {
        TileWordWriter.ZebesEscapeText => standard,
        TileWordWriter.CeresEscapeText => SuperMetroid.AssetExtraction.Bosses.RidleySheetShades.CeresWarningColours(standard),
        _ => throw new InvalidDataException($"Undefined tile word writer {writer}."),
    };

    /// <summary>
    /// Composes the sheet of the effect overlay's pictures a room of <paramref name="tileset"/> shows: the artwork of each room
    /// effect its rooms run (#1706), over the HUD's characters, and again for each frame its rooms' effects animate over
    /// BG3's characters (#1406).
    /// </summary>
    /// <exception cref="InvalidDataException">A picture reads a character nothing the room loads is bound over.</exception>
    internal static ComposedWrittenPictureSheet ComposeRoomEffects(RoomBlockSheetInputs inputs, TilesetDefinition tileset, RoomBlockUploads.TilesetUploads uploads)
    {
        Ensure.NotNull(inputs);
        Ensure.NotNull(uploads);
        // The game shows nothing where no effect's artwork lies (#1514), so the cell the effect area is cleared to is not
        // pictured. Each effect's transfer is cut into the pictures its overlay shows (#1706); a picture whose every row
        // repeats across is pictured as one period, which the overlay repeats at the picture's width (#1675).
        List<WrittenSubject> subjects = [.. uploads.FxTypes.OrderBy(EffectOrder.PlaceOf).SelectMany(type => EffectSubjects(type,
                BackgroundTileWords.ToWords(inputs.Maps.RoomFxPages.Resolve(type).Span)))];
        const WrittenPictureLayer layer = WrittenPictureLayer.FxOverlay;
        ComposedPictures composed = Compose(inputs, tileset, WrittenPictureSheet.NameOf(layer, tileset), SpriteImageColours.TwoBppBackground,
            subjects, Bg3Options(tileset, uploads),
            RoomStaticPaletteImage.Colours(inputs.Palettes.Get(tileset.Palette)));
        return new ComposedWrittenPictureSheet(layer, tileset, composed.Sheet, composed.Inputs);
    }

    /// <summary>
    /// What <paramref name="tileset"/>'s BG3 pictures are shown over: what its rooms show over BG3's characters after loading,
    /// which the pictures are pictured again for, and what they bind there beyond their load.
    /// </summary>
    /// <exception cref="InvalidDataException">No room of the tileset records what BG3 shows over.</exception>
    private static WrittenOptions Bg3Options(TilesetDefinition tileset, RoomBlockUploads.TilesetUploads uploads) =>
        uploads.TryGetBg3Content(out BgArtworkBindings? content)
            ? new(new AppearanceOptions(uploads.Bg3Options), BgCharacterSet.Layer3, [], content)
            : throw new InvalidDataException($"No room of {tileset} records what BG3 shows over.");

    /// <summary>
    /// The pictures effect <paramref name="type"/> shows of its transfer <paramref name="words"/> (#1706): a liquid's surface
    /// strip, its origin on the surface line, and its body; an atmosphere's rows it shows.
    /// </summary>
    /// <exception cref="InvalidDataException">The transfer cannot be cut into the pictures its effect shows.</exception>
    private static IEnumerable<WrittenSubject> EffectSubjects(RoomFxType type, ushort[] words)
    {
        if (!RoomFxTypes.ShowsLiquid(type))
        {
            int first = RoomEffectTransferCuts.AtmosphereFirstRow(words);
            return [new WrittenSubject(RoomEffectPictures.AtmosphereName(type), OnePeriodAcross(words[(first * SheetTiles)..]))];
        }
        LiquidTransferRows cut = RoomEffectTransferCuts.Liquid(words);
        return
        [
            new WrittenSubject(RoomEffectPictures.SurfaceName(type), OnePeriodAcross(words[..(cut.BodyFirstRow * SheetTiles)]))
            {
                Origin = new Offset16<ImagePixels>(0, RoomEffectTransferCuts.SurfaceRow),
            },
            new WrittenSubject(RoomEffectPictures.BodyName(type),
                OnePeriodAcross(words[(cut.BodyFirstRow * SheetTiles)..((cut.BodyFirstRow + cut.BodyRows) * SheetTiles)])),
        ];
    }

    /// <summary>
    /// Composes the sheet named <paramref name="sheetName"/>, coloured as <paramref name="kind"/>: each of <paramref name="subjects"/>
    /// pictured once for each value of the inputs whose options reach any of its characters, over the options' content,
    /// which binds the options' bound artwork beyond the room's load, each word's character read in the options' set,
    /// coloured in <paramref name="colours"/>; with the inputs each subject depends on.
    /// </summary>
    /// <exception cref="InvalidDataException">A picture reads a character nothing the room loads is bound over.</exception>
    private static ComposedPictures Compose(RoomBlockSheetInputs inputs, TilesetDefinition tileset, string sheetName, SpriteImageColours kind,
        List<WrittenSubject> subjects, WrittenOptions options, RgbColor[] colours)
    {
        BgArtworkBindings content = options.Content;
        int characterWords = options.Set.CharacterBytes() / sizeof(ushort);
        IReadOnlyList<BgCharacterUpload> load = RoomBlockUploads.LoadUploads(inputs, tileset);
        Dictionary<BgArtworkIdentity, ReadOnlyMemory<byte>> bytes = load.Append(RoomBlockUploads.HudCharacters(inputs))
            .Concat(options.Options.All.Select(option => option.Upload)).Concat(options.Bound)
            .GroupBy(upload => upload.Identity).ToDictionary(group => group.Key, group => group.First().Bytes);

        var inputsOf = new Dictionary<string, ImmutableArray<AppearanceInput>>(StringComparer.Ordinal);
        // Each subject's pictures are extracted as their two parts (#1634). A written picture covers its layer wherever it
        // lies, so one that inks nothing is still extracted.
        var pictures = new PaintedPictures(kind);
        foreach (WrittenSubject subject in subjects)
        {
            ImmutableArray<AppearanceInput> depends = RoomAppearanceComposition.InputsOver(options.Set,
                subject.Words.Select(word => word.Word.CharacterIndex).Distinct(), options.Options);
            if (!inputsOf.TryAdd(subject.Name, depends))
                throw new InvalidDataException($"{sheetName} pictures {subject.Name} twice.");
            foreach (AppearanceAssignment assignment in RoomAppearanceComposition.Assignments(depends, options.Options, withLoaded: true))
            {
                bool loaded = assignment.ShowsLoadThroughout;
                if (TryShown(subject, assignment.NameOf(subject.Name), assignment, out ShownPicture? shown))
                    pictures.AddParts(shown.Name, Painted(shown), keepsEmpty: true, shown.Origin);
                else if (loaded)
                    throw new InvalidDataException($"{sheetName} picture {subject.Name} reads a character its room loads nothing over.");
            }
        }

        return new ComposedPictures(pictures.ToSheet(colours), inputsOf);

        // `subject`'s words as they show while its inputs take the values of `assignment`, named `name`, laid from its
        // top-left written tile, as `picture`; false where a word's character shows nothing for them.
        bool TryShown(WrittenSubject subject, string name, AppearanceAssignment assignment,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out ShownPicture? picture)
        {
            picture = null;
            int left = subject.Words.Min(word => word.Corner.X), top = subject.Words.Min(word => word.Corner.Y);
            int right = subject.Words.Max(word => word.Corner.X), bottom = subject.Words.Max(word => word.Corner.Y);
            var origin = new Position16<ImagePixels>(left, top);
            var words = new List<PictureWord>();
            foreach (SubjectWord written in subject.Words)
            {
                SnesBgTilemapWord word = written.Word;
                if (!RoomAppearanceComposition.TryShowing(new CharacterSpan(options.Set, word.CharacterIndex, 1), assignment,
                        options.Options, content, out BgArtworkShown shown))
                    return false;
                words.Add(new PictureWord(written.Corner - origin, new ShownWord(word, shown)));
            }
            picture = new ShownPicture(name, new(right - left + TilePixels, bottom - top + TilePixels), words, subject.Origin);
            return true;
        }

        RoomTileCanvas Painted(ShownPicture picture)
        {
            var canvas = new RoomTileCanvas(picture.Size);
            foreach (PictureWord word in picture.Words)
                Paint(canvas, word.Offset, word.Word);
            return canvas;
        }

        void Paint(RoomTileCanvas canvas, Offset16<ImagePixels> at, ShownWord word)
        {
            ReadOnlySpan<byte> character = bytes[word.Shown.Artwork].Span.Slice(word.Shown.WordOffset * sizeof(ushort), characterWords * sizeof(ushort));
            if (Ensure.Listed(SpriteImageColourDefinitions.Colourings, kind).TwoBitCharacters)
                canvas.PaintTwoBppTile(at.X, at.Y, word.Word, character);
            else
                canvas.PaintTile(at.X, at.Y, word.Word, character);
        }
    }

    /// <summary>The pictures <paramref name="writer"/> writes, each named as gameplay writes it, in a stable order.</summary>
    /// <exception cref="InvalidDataException">The writer's extracted artwork is missing.</exception>
    private static IEnumerable<WrittenSubject> Subjects(RoomBlockSheetInputs inputs, TileWordWriter writer) => writer switch
    {
        TileWordWriter.ZebesEscapeText => Typed(inputs.EscapeTypewriter.Get(EscapeTypewriterMessageId.Zebes)),
        TileWordWriter.CeresEscapeText => [.. CeresWarningPages(inputs),
            .. Typed(inputs.EscapeTypewriter.Get(EscapeTypewriterMessageId.Ceres))],
        _ => throw new InvalidDataException($"Undefined tile word writer {writer}."),
    };

    /// <summary>
    /// The pages of the warning Ceres Ridley's getaway writes over BG1: its EMERGENCY title, a row of words, and the Japanese
    /// subtitle's two lines, each two rows of words (#2425).
    /// </summary>
    /// <exception cref="InvalidDataException">The extracted area artwork has no Ceres warning pages, or a page runs past its row.</exception>
    private static IEnumerable<WrittenSubject> CeresWarningPages(RoomBlockSheetInputs inputs)
    {
        CeresEscapeOverlays overlays = inputs.Objects.Areas.CeresEscapeOverlayTilemaps
            ?? throw new InvalidDataException("The installed area artwork has no Ceres warning tilemaps.");
        foreach (CeresEscapeWarningPicture page in CeresEscapeOverlayPages.All)
        {
            if (page.Corner.X / ScreenGeometry.BackgroundCellSizePixels % SheetTiles + page.Width > SheetTiles)
                throw new InvalidDataException($"The Ceres warning page {page.Name} runs past the end of its row.");
            if (!overlays.TryResolve(page, out ReadOnlyMemory<BackgroundTile> tiles))
                throw new InvalidDataException($"The installed Ceres warning tilemaps hold no {page.Name} page.");
            yield return new WrittenSubject(page.Picture, Rows(BackgroundTileWords.ToWords(tiles.Span), page.Width));
        }
    }

    /// <summary>Each glyph <paramref name="program"/> types, once, named as the typewriter names it, from its program's tile base.</summary>
    private static IEnumerable<WrittenSubject> Typed(EscapeTypewriterMessage program)
    {
        BackgroundTile tileBase = EscapeTypewriterGlyphTiles.TileBaseOf(program.Id);
        var typed = new HashSet<char>();
        foreach (EscapeTypewriterLine line in program.Lines)
        {
            // The typewriter types each character's low byte, and names its picture by that.
            foreach (char character in line.Text.Select(text => (char)(byte)text))
            {
                if (typed.Add(character) && EscapeTypewriterGlyphTiles.GlyphOf(character, tileBase) is { } glyph)
                    yield return new WrittenSubject(EscapeTypewriterGlyph.PictureOf(program.Id, character), [new SubjectWord(default, new SnesBgTilemapWord(BackgroundTileWords.ToWord(glyph)))]);
            }
        }
    }

    /// <summary><paramref name="words"/> laid out from the top-left, <see cref="SheetTiles"/> to a row, each tile at its pixel.</summary>
    private static SubjectWord[] Rows(ushort[] words) => Rows(words, SheetTiles);

    /// <summary>The words of rows <paramref name="width"/> tiles wide, each at its tile's pixel.</summary>
    private static SubjectWord[] Rows(ushort[] words, int width) =>
        [.. words.Select((word, index) => new SubjectWord(new(index % width * TilePixels, index / width * TilePixels), new SnesBgTilemapWord(word)))];

    /// <summary>
    /// The words of a picture of an effect's transfer, rows of <see cref="SheetTiles"/>, as one period across (#1675): where every row repeats
    /// with a shorter period of whole 16x16 cells that divides the row, that period of each row; otherwise every row whole.
    /// BG3 wraps the transfer across every row's width, so the period repeated shows what the whole row does.
    /// </summary>
    private static SubjectWord[] OnePeriodAcross(ushort[] words)
    {
        int rows = words.Length / SheetTiles;
        for (int period = CellSideTiles; period < SheetTiles; period += CellSideTiles)
        {
            if (SheetTiles % period != 0 || !Enumerable.Range(0, rows).All(row => RepeatsAcross(words.AsSpan(row * SheetTiles, SheetTiles), period)))
                continue;
            var kept = new ushort[rows * period];
            for (int row = 0; row < rows; row++)
                words.AsSpan(row * SheetTiles, period).CopyTo(kept.AsSpan(row * period, period));
            return Rows(kept, period);
        }
        return Rows(words);
    }

    /// <summary>Tiles along a 16x16 cell's side: a period across is whole cells.</summary>
    private const int CellSideTiles = 2;

    /// <summary>Whether <paramref name="row"/> repeats every <paramref name="period"/> tiles.</summary>
    private static bool RepeatsAcross(ReadOnlySpan<ushort> row, int period)
    {
        for (int start = period; start < row.Length; start += period)
        {
            if (!row.Slice(start, period).SequenceEqual(row[..period]))
                return false;
        }
        return true;
    }

    /// <summary>One tile word a picture writes, at its tile's top-left pixel.</summary>
    /// <param name="Corner">The tile's top-left pixel, from the picture's own top-left.</param>
    /// <param name="Word">The tile word.</param>
    private readonly partial record struct SubjectWord(Position16<ImagePixels> Corner, SnesBgTilemapWord Word);

    /// <summary>One picture something writes: the name gameplay writes it by and the tile words it is composed from.</summary>
    /// <param name="Name">The name.</param>
    /// <param name="Words">The words, each at its tile's pixel.</param>
    private sealed partial record WrittenSubject(string Name, SubjectWord[] Words)
    {
        /// <summary>The picture's origin from its top-left pixel: a liquid's surface strip's lies on its surface line (#1706), every other picture's at its corner.</summary>
        public Offset16<ImagePixels> Origin { get; init; }
    }

    /// <summary>One frame of the sheet: a picture's words as they show for one set of values of its inputs.</summary>
    /// <param name="Name">The frame's name.</param>
    /// <param name="Size">Its size in pixels.</param>
    /// <param name="Words">Each word as it shows, at its tile's pixel within the frame.</param>
    /// <param name="Origin">Its origin from its top-left pixel, its subject's.</param>
    private sealed partial record ShownPicture(string Name, Extent16<ImagePixels> Size, List<PictureWord> Words, Offset16<ImagePixels> Origin);

    /// <summary>One word of a frame as it shows, at its tile's offset from the frame's top-left pixel.</summary>
    /// <param name="Offset">The offset of the word's tile from the frame's top-left pixel.</param>
    /// <param name="Word">The word as it shows.</param>
    private readonly partial record struct PictureWord(Offset16<ImagePixels> Offset, ShownWord Word);

    /// <summary>A composed sheet and the inputs each of its subjects depends on, by the name its pictures begin with.</summary>
    /// <param name="Sheet">The sheet.</param>
    /// <param name="Inputs">The inputs.</param>
    private sealed partial record ComposedPictures(ComposedSpriteSheet Sheet, IReadOnlyDictionary<string, ImmutableArray<AppearanceInput>> Inputs);

    /// <summary>A tile word as it shows over the artwork bound at its character.</summary>
    /// <param name="Word">The tile word.</param>
    /// <param name="Shown">The artwork it shows.</param>
    private readonly partial record struct ShownWord(SnesBgTilemapWord Word, BgArtworkShown Shown);

    /// <summary>What a layer's pictures are shown over beyond the room's load.</summary>
    /// <param name="Options">What the rooms show over the layer's characters after loading, each picture pictured again for.</param>
    /// <param name="Set">The character set the layer's words read.</param>
    /// <param name="Bound">Artwork the room binds beyond its load, which its pictures show over.</param>
    /// <param name="Content">What the room binds over its characters, the options' bound artwork beyond its load included.</param>
    private sealed partial record WrittenOptions(AppearanceOptions Options, BgCharacterSet Set, IReadOnlyList<BgCharacterUpload> Bound, BgArtworkBindings Content);
}
