using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.FileSelect;
using SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Saves;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Frontend.FileSelect;
using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core.Frontend.FileSelect.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.Core.Frontend;
using System.Diagnostics.CodeAnalysis;

namespace SuperMetroid.AssetExtraction.Frontend;

/// <summary>
/// Reads file select from the cartridge: its pages, the slot fields' pictures and the menu's actors. Save validation and
/// copying and clearing are not pictures.
/// </summary>
public static partial class FileSelectPresentationExtractor
{
    /// <summary>
    /// The main, copy and clear pages and their backdrop, the slot fields' patches, digits and letters, the borders', cursor's
    /// and helmets' compositions, and the slot fields, anchors and durations the game is given.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">Text escapes its page.</exception>
    internal static FileSelectSourcePresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var rawPatches = new Dictionary<int, RawPatch>();
        // Cache a decoded native text patch by its bank-local pointer across page variants.
        RawPatch Patch(int pointer)
        {
            if (!rawPatches.TryGetValue(pointer, out RawPatch? patch))
                rawPatches.Add(pointer, patch = ReadPatch(bus, pointer));
            return patch;
        }

        ushort[] mainWithData = BlankPage();
        AddMainStatic(mainWithData, includeDataCommands: true);
        ushort[] mainEmpty = BlankPage();
        AddMainStatic(mainEmpty, includeDataCommands: false);

        // Build a copy-mode page with its prompt, optional YES/NO question, and optional completion text.
        ushort[] CopyPage(int prompt, int promptDestination,
            bool confirmation = false, int? completion = null)
        {
            ushort[] page = DataBase(FileSelectTilemapSourceDefinitions.DataCopyMode,
                FileSelectNativeLayout.DataModeCopyDestination, prompt, promptDestination);
            if (confirmation)
                AddConfirmation(page);
            if (completion is int completed)
                Apply(page, Patch(completed), FileSelectNativeLayout.CopyCompletedDestination);
            return page;
        }

        // Build a clear-mode page with its prompt, optional confirmation, and optional cleared-result text.
        ushort[] ClearPage(int prompt, int promptDestination,
            bool confirmation = false, bool completed = false)
        {
            ushort[] page = DataBase(FileSelectTilemapSourceDefinitions.DataClearMode,
                FileSelectNativeLayout.DataModeClearDestination, prompt, promptDestination);
            if (confirmation)
                AddConfirmation(page);
            if (completed)
                Apply(page, Patch(FileSelectTilemapSourceDefinitions.DataCleared),
                    FileSelectNativeLayout.DataClearedDestination);
            return page;
        }

        BackgroundTile[] background = Tiles(RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.Menu.Background, MapSourceDefinitions.Menu.TilemapBytes));
        var pages = new Dictionary<FileSelectPage, BackgroundTile[]>
        {
            [FileSelectPage.MainWithData] = Tiles(mainWithData),
            [FileSelectPage.MainEmpty] = Tiles(mainEmpty),
            [FileSelectPage.CopySource] = Tiles(CopyPage(
                FileSelectTilemapSourceDefinitions.CopyWhichData, FileSelectNativeLayout.CopySourcePromptDestination)),
            [FileSelectPage.CopyDestination] = Tiles(CopyPage(
                FileSelectTilemapSourceDefinitions.CopySamusToWhere, FileSelectNativeLayout.CopyDestinationPromptDestination)),
            [FileSelectPage.CopyConfirm] = Tiles(CopyPage(
                FileSelectTilemapSourceDefinitions.CopySamusToSamus,
                FileSelectNativeLayout.CopyConfirmationPromptDestination, confirmation: true)),
            [FileSelectPage.CopyCompleted] = Tiles(CopyPage(
                FileSelectTilemapSourceDefinitions.CopySamusToSamus,
                FileSelectNativeLayout.CopyConfirmationPromptDestination, confirmation: true,
                completion: FileSelectTilemapSourceDefinitions.CopyCompleted)),
            [FileSelectPage.ClearSelection] = Tiles(ClearPage(
                FileSelectTilemapSourceDefinitions.ClearWhichData, FileSelectNativeLayout.ClearPromptDestination)),
            [FileSelectPage.ClearConfirm] = Tiles(ClearPage(
                FileSelectTilemapSourceDefinitions.ClearSamus, FileSelectNativeLayout.ClearPromptDestination,
                confirmation: true)),
            [FileSelectPage.ClearCompleted] = Tiles(ClearPage(
                FileSelectTilemapSourceDefinitions.ClearSamus, FileSelectNativeLayout.ClearPromptDestination,
                confirmation: true, completed: true)),
        };

        var patches = new Dictionary<FileSelectPatch, FileSelectCompiledPatch>
        {
            [FileSelectPatch.Energy] = Compiled(Patch(FileSelectTilemapSourceDefinitions.Energy)),
            [FileSelectPatch.NoData] = Compiled(Patch(FileSelectTilemapSourceDefinitions.NoData)),
            [FileSelectPatch.TimeColon] = Compiled(Patch(FileSelectTilemapSourceDefinitions.TimeColon)),
        };
        BackgroundTile[] digits = [.. Enumerable.Range(0, FileSelectPresentationDefinitions.DigitCount).Select(FileSelectFieldTiles.Digit)];
        Dictionary<SaveSlot, BackgroundTile> letters = SaveSlots.All.ToDictionary(slot => slot, FileSelectFieldTiles.SlotLetter);
        var borderSprites = new Dictionary<FileSelectBorder, SpriteComposition>
        {
            [FileSelectBorder.Main] = Sprite(FileSelectNativeLayout.NormalBorderSpritemap, FileSelectParts.BorderSpriteName(FileSelectBorder.Main)),
            [FileSelectBorder.Copy] = Sprite(FileSelectNativeLayout.CopyBorderSpritemap, FileSelectParts.BorderSpriteName(FileSelectBorder.Copy)),
            [FileSelectBorder.Clear] = Sprite(FileSelectNativeLayout.ClearBorderSpritemap, FileSelectParts.BorderSpriteName(FileSelectBorder.Clear)),
        };
        Dictionary<MenuMissileFrame, SpriteComposition> cursorSprites = MenuMissileAnimationDefinitions.Roll.ToDictionary(frame => frame,
            frame => Sprite(MenuMissileSpritemaps.SpritemapId(frame), MenuMissileFrames.Name(frame)));
        Dictionary<FileSelectHelmetFrame, SpriteComposition> helmetSprites = FileSelectHelmetAnimation.Turn.ToDictionary(frame => frame,
            frame => Sprite(FileSelectHelmetSpritemaps.SpritemapId(frame), FileSelectParts.HelmetSpriteName(frame)));
        var placements = new FileSelectPlacements
        {
            // The native layout places the slots' fields one under another, in the slots' order.
            MainSlots = SaveSlots.All.Select((slot, place) => KeyValuePair.Create(slot,
                Slot(FileSelectNativeLayout.MainSlotDestination(place, FileSelectSlotField.Energy),
                    FileSelectNativeLayout.MainSlotDestination(place, FileSelectSlotField.TimeValue)))).ToDictionary(),
            DataSlots = SaveSlots.All.Select((slot, place) => KeyValuePair.Create(slot,
                Slot(FileSelectNativeLayout.DataSlotDestination(place, FileSelectSlotField.Energy),
                    FileSelectNativeLayout.DataSlotDestination(place, FileSelectSlotField.TimeValue)))).ToDictionary(),
            BorderAnchors = new Dictionary<FileSelectBorder, Offset16<ScreenPixels>>
            {
                [FileSelectBorder.Main] = FileSelectNativeLayout.NormalBorderAnchor,
                [FileSelectBorder.Copy] = FileSelectNativeLayout.CopyBorderAnchor,
                [FileSelectBorder.Clear] = FileSelectNativeLayout.ClearBorderAnchor,
            },
            MainCursorAnchors = FileSelectItemRows.MainWithData.ToDictionary(row => row,
                row => new Offset16<ScreenPixels>(FileSelectCursorPositions.MainCursorX, FileSelectCursorPositions.MainSelectionY(row))),
            DataCursorAnchors = FileSelectItemRows.Data.ToDictionary(row => row,
                row => new Offset16<ScreenPixels>(FileSelectCursorPositions.DataCursorX, FileSelectCursorPositions.DataSelectionY(row))),
            ConfirmationCursorAnchors = new Dictionary<YesNoChoice, Offset16<ScreenPixels>>
            {
                [YesNoChoice.Yes] = FileSelectCursorPositions.ConfirmationYesAnchor,
                [YesNoChoice.No] = FileSelectCursorPositions.ConfirmationNoAnchor,
            },
            HelmetAnchors = FileSelectCursorPositions.Slots.ToDictionary(slot => slot,
                slot => new Offset16<ScreenPixels>(FileSelectCursorPositions.HelmetX, FileSelectCursorPositions.HelmetY(slot))),
            DynamicAnchors = new Dictionary<FileSelectAnchor, Position16<PlanePixels>>
            {
                [FileSelectAnchor.CopyDestinationSource] = Shown(FileSelectNativeLayout.CopyDestinationSourceLetterDestination),
                [FileSelectAnchor.CopyConfirmSource] = Shown(FileSelectNativeLayout.CopyConfirmationSourceLetterDestination),
                [FileSelectAnchor.CopyConfirmDestination] = Shown(FileSelectNativeLayout.CopyConfirmationDestinationLetterDestination),
                [FileSelectAnchor.ClearConfirmSource] = Shown(FileSelectNativeLayout.ClearConfirmationSourceLetterDestination),
            },
            CursorFrameDuration = MenuAnimationTimings.MissileFrameDuration(bus),
            HelmetFrameDuration = MenuAnimationTimings.HelmetFrameDuration(bus),
        };
        return new FileSelectSourcePresentation(new FileSelectPresentation(placements), MenuRenderDefinitions.ObjectPalette, pages, background, patches,
            digits, letters, borderSprites, cursorSprites, helmetSprites);

        SpriteComposition Sprite(int spritemap, string name) => MenuSpriteCompiler.Compile(MenuSpriteExtractor.Read(bus, spritemap), $"file-select {name}");

        // Overlay the title, three slot labels/time fields, Exit, and copy/clear commands only for occupied menus.
        void AddMainStatic(ushort[] page, bool includeDataCommands)
        {
            Apply(page, Patch(FileSelectTilemapSourceDefinitions.SamusData), FileSelectNativeLayout.SamusDataDestination);
            AddSlotLabels(page, FileSelectNativeLayout.MainSlotDestination);
            if (includeDataCommands)
            {
                Apply(page, Patch(FileSelectTilemapSourceDefinitions.DataCopy), FileSelectNativeLayout.DataCopyDestination);
                Apply(page, Patch(FileSelectTilemapSourceDefinitions.DataClear), FileSelectNativeLayout.DataClearDestination);
            }
            Apply(page, Patch(FileSelectTilemapSourceDefinitions.Exit), FileSelectNativeLayout.ExitDestination);
        }

        // Start a copy/clear page with its mode title, prompt, Exit, and three data-slot label/time fields.
        ushort[] DataBase(int mode, int modeDestination, int prompt,
            int promptDestination)
        {
            ushort[] page = BlankPage();
            Apply(page, Patch(mode), modeDestination);
            Apply(page, Patch(prompt), promptDestination);
            Apply(page, Patch(FileSelectTilemapSourceDefinitions.Exit), FileSelectNativeLayout.ExitDestination);
            AddSlotLabels(page, FileSelectNativeLayout.DataSlotDestination);
            return page;
        }

        // Overlay each save slot's label and time label where <paramref name="destination"/> places the slot's fields.
        void AddSlotLabels(ushort[] page, Func<int, FileSelectSlotField, int> destination)
        {
            for (int slot = 0; slot < SaveSlots.All.Count; slot++)
            {
                Apply(page, Patch(FileSelectTilemapFormat.SlotLabel(slot)), destination(slot, FileSelectSlotField.Label));
                Apply(page, Patch(FileSelectTilemapSourceDefinitions.Time), destination(slot, FileSelectSlotField.TimeLabel));
            }
        }

        // Overlay the shared question and YES/NO choices on a copy or clear page.
        void AddConfirmation(ushort[] page)
        {
            Apply(page, Patch(FileSelectTilemapSourceDefinitions.IsThisOkay),
                FileSelectNativeLayout.ConfirmationQuestionDestination);
            Apply(page, Patch(FileSelectTilemapSourceDefinitions.Yes), FileSelectNativeLayout.ConfirmationYesDestination);
            Apply(page, Patch(FileSelectTilemapSourceDefinitions.No), FileSelectNativeLayout.ConfirmationNoDestination);
        }
    }

    /// <summary>Decodes a bank-local text stream into relative cells, honoring row breaks until its end marker.</summary>
    private static RawPatch ReadPatch(ISnesAddressSpace bus, int pointer)
    {
        var cells = new List<RawPatchCell>();
        int address = FileSelectTilemapFormat.Bank | pointer;
        int x = 0, y = 0;
        while (true)
        {
            int word = RomDataReader.ReadWordFixedBank(bus, address);
            address = FileSelectTilemapFormat.Bank | (SnesAddressMath.OffsetInBank(address + 2));
            if (FileSelectTextControls.Of(word) is { } control)
            {
                // The two controls end the text or start its next row.
                if (control == FileSelectTextControl.End)
                    return new(cells.ToArray());
                x = 0;
                y++;
                continue;
            }
            cells.Add(new(new(checked((short)(x++)), checked((short)y)), new SnesBgTilemapWord(checked((ushort)word))));
        }
    }

    /// <summary>Places a relative text patch at a tilemap byte anchor and rejects cells escaping the page.</summary>
    private static void Apply(ushort[] page, RawPatch patch, int byteOffset)
    {
        Position16<CharacterCells> anchor = Point(byteOffset);
        foreach (RawPatchCell cell in patch.Cells)
        {
            int index = FileSelectPresentationFormat.PageSize.RowMajorIndex(anchor + cell.Offset);
            if ((uint)index >= page.Length)
                throw new InvalidDataException("Extracted file-select text escaped its page.");
            page[index] = cell.Word.Raw;
        }
    }

    /// <summary>Fills a complete file-select page with the cartridge's blank tile word.</summary>
    private static ushort[] BlankPage()
    {
        var page = new ushort[FileSelectPresentationFormat.CellCount];
        Array.Fill(page, BackgroundTileWords.ToWord(FileSelectFieldTileDefinitions.BlankTile));
        return page;
    }

    /// <summary>Derives one slot's energy, health, no-data, and time anchors from native tilemap offsets.</summary>
    private static FileSelectSlotFieldDocument Slot(int energyOffset, int timeOffset) => new()
    {
        EnergyAnchor = Shown(energyOffset),
        HealthAnchor = Shown(energyOffset + FileSelectNativeLayout.NextTilemapRowByteOffset + sizeof(ushort)),
        NoDataAnchor = Shown(energyOffset + FileSelectNativeLayout.NextTilemapRowByteOffset),
        TimeValueAnchor = Shown(timeOffset),
    };

    /// <summary>A decoded text patch's tiles, each where it lies from the patch's anchor.</summary>
    private static FileSelectCompiledPatch Compiled(RawPatch patch) =>
        new([.. patch.Cells.Select(cell => new FileSelectCompiledPatchCell(cell.Offset, BackgroundTileWords.ToTile(cell.Word.Raw)))]);

    /// <summary>The tiles of a page's little-endian tilemap words.</summary>
    private static BackgroundTile[] Tiles(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length % sizeof(ushort) != 0)
            throw new InvalidDataException("File-select page contains a partial word.");
        var words = new ushort[bytes.Length / sizeof(ushort)];
        for (int index = 0; index < words.Length; index++)
            words[index] = unchecked(LittleEndianBytes.Word(bytes[index * 2], bytes[index * 2 + 1]));
        return Tiles(words);
    }

    /// <summary>The tiles of a page's tilemap words, in row-major order.</summary>
    private static BackgroundTile[] Tiles(ReadOnlySpan<ushort> words)
    {
        var tiles = new BackgroundTile[words.Length];
        for (int index = 0; index < tiles.Length; index++)
            tiles[index] = BackgroundTileWords.ToTile(words[index]);
        return tiles;
    }


    /// <summary>Maps a tilemap byte offset to column and row within the file-select page width.</summary>
    private static Position16<CharacterCells> Point(int byteOffset)
    {
        int cell = byteOffset / sizeof(ushort);
        return new(checked((ushort)(cell % FileSelectPresentationFormat.PageColumns)),
            checked((ushort)(cell / FileSelectPresentationFormat.PageColumns)));
    }

    /// <summary>The page pixel the game shows a field at whose tilemap byte offset is <paramref name="byteOffset"/>.</summary>
    private static Position16<PlanePixels> Shown(int byteOffset) => Point(byteOffset).CornerPixel<PlanePixels>();

    /// <summary>Decoded relative tile cells from one native file-select text patch.</summary>
    private sealed partial record RawPatch(RawPatchCell[] Cells);
    /// <summary>One patch tile word and its row/column offset from the destination anchor.</summary>
    private readonly partial record struct RawPatchCell(Offset16<CharacterCells> Offset, SnesBgTilemapWord Word);
}
