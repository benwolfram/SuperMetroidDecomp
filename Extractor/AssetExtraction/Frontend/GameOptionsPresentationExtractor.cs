using SuperMetroid.Core.Input;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core.Frontend.Options;
using SuperMetroid.Core.Frontend.Options.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Options.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Frontend;

/// <summary>Reads the options menu from the cartridge.</summary>
public static partial class GameOptionsPresentationExtractor
{
    /// <summary>
    /// The options pages and their common backdrop, the controller labels and where each action's label sits, the language
    /// and special-setting cells the menu recolours, the headings' and cursor's compositions, and the heading and cursor
    /// places and timing the game is given.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A page does not expand to a whole page.</exception>
    internal static GameOptionsSourcePresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        BackgroundTile[] background = Tiles(RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.Menu.Background, GameOptionsSourceDefinitions.TilemapByteCount));
        Dictionary<GameOptionsScreen, BackgroundTile[]> pages = GameOptionsPresentationFormat.Tilemaps.ToDictionary(screen => screen,
            screen => Page(GameOptionsSourceDefinitions.Pages[screen]));
        Dictionary<ControllerButton, BackgroundTile[]> labels = GameOptionsPresentationDefinitions.ControllerLabelButtons.ToDictionary(button => button,
            button => Tiles(RomDataReader.ReadFixedBank(bus, GameOptionsSourceDefinitions.MenuBank | GameOptionsSourceDefinitions.ControllerLabelSources[button],
                GameOptionsPageDefinitions.ControllerLabelCellCount * sizeof(ushort))));
        Dictionary<ControllerAction, Position16<CharacterCells>> controllerAnchors = GameOptionsPageRows.ControllerActions
            .ToDictionary(action => action, GameOptionsPageCells.ControllerLabelAnchor);
        GameOptionsLanguageCells[] languageRegions = [.. GameOptionsPageCells.LanguagePaletteRegions
            .Select(region => new GameOptionsLanguageCells(CellRange(region.ByteOffset, region.ByteCount), region.Language))];
        var toggles = new Dictionary<GameOptionsToggle, GameOptionsToggleCells>
        {
            [GameOptionsToggle.IconCancel] = Toggle(GameOptionsPageCells.IconCancel),
            [GameOptionsToggle.Moonwalk] = Toggle(GameOptionsPageCells.Moonwalk),
        };
        Dictionary<GameOptionsPage, SpriteComposition> headingSprites = GameOptionsPresentationFormat.MenuPages.ToDictionary(page => page,
            page => MenuSpriteCompiler.Compile(MenuSpriteExtractor.Read(bus, GameOptionsSourceDefinitions.HeadingSpritemaps[page]),
                $"options {GameOptionsNames.HeadingSpriteName(page)}"));
        Dictionary<MenuMissileFrame, SpriteComposition> cursorSprites = MenuMissileAnimationDefinitions.Roll.ToDictionary(frame => frame,
            frame => MenuSpriteCompiler.Compile(MenuSpriteExtractor.Read(bus, MenuMissileSpritemaps.SpritemapId(frame)), $"options {MenuMissileFrames.Name(frame)}"));

        // The headings' and cursor's anchors are read from the cartridge's page setups and cursor tables; the game keeps no
        // copy of them (#1615). The cartridge's cursor table holds one entry per row, from the top.
        int headingRow = Word(GameOptionsSourceDefinitions.HeadingRowOperand);
        var cursorAnchors = new Dictionary<GameOptionsRow, Offset16<ScreenPixels>>();
        foreach (GameOptionsPage page in GameOptionsPresentationFormat.MenuPages)
        {
            int entry = 0;
            foreach (GameOptionsRow row in CursorRowsOn(page))
            {
                cursorAnchors.Add(row, Offset16<ScreenPixels>.Of(GameOptionsSourceDefinitions.CursorColumns[page],
                    Word(GameOptionsSourceDefinitions.CursorRowTables[page] + GameOptionsSourceDefinitions.CursorRowStride * entry)));
                entry++;
            }
        }
        var presentation = new GameOptionsPresentation(new GameOptionsPlacements
        {
            HeadingAnchors = GameOptionsPresentationFormat.MenuPages.ToDictionary(page => page,
                page => Offset16<ScreenPixels>.Of(Word(GameOptionsSourceDefinitions.HeadingColumnOperands[page]), headingRow)),
            CursorAnchors = cursorAnchors,
            CursorFrameDuration = MenuAnimationTimings.MissileFrameDuration(bus),
        });
        return new GameOptionsSourcePresentation(presentation, MenuRenderDefinitions.ObjectPalette, pages, background, labels, controllerAnchors,
            languageRegions, toggles, GameOptionsPageDefinitions.TilePalettes.Selected, GameOptionsPageDefinitions.TilePalettes.Unselected,
            headingSprites, cursorSprites);

        BackgroundTile[] Page(GameOptionsPageResource resource)
        {
            byte[] bytes = RomDataReader.Decompress(bus, resource.Address, maximumOutputBytes: GameOptionsSourceDefinitions.TilemapByteCount);
            if (bytes.Length != GameOptionsSourceDefinitions.TilemapByteCount)
            {
                throw new InvalidDataException(
                    $"The {resource.Description} options screen expanded to " +
                    $"${bytes.Length:X} bytes, expected ${GameOptionsSourceDefinitions.TilemapByteCount:X}.");
            }
            return Tiles(bytes);
        }

        int Word(int address) => RomDataReader.ReadWordFixedBank(bus, address);
    }

    /// <summary>The rows the cursor can point at on <paramref name="page"/>, from the top.</summary>
    private static IEnumerable<GameOptionsRow> CursorRowsOn(GameOptionsPage page) => page switch
    {
        GameOptionsPage.Primary => GameOptionsPageRows.Primary.Select(GameOptionsRow (row) => new GameOptionsRow.OnPrimaryPage(row)),
        GameOptionsPage.Controller => GameOptionsPageRows.Controller.Select(GameOptionsRow (row) => new GameOptionsRow.OnControllerPage(row)),
        GameOptionsPage.Special => GameOptionsPageRows.Special.Select(GameOptionsRow (row) => new GameOptionsRow.OnSpecialPage(row)),
        _ => throw new ArgumentOutOfRangeException(nameof(page), page, "Options rows exist only on the three menu pages."),
    };

    /// <summary>The tiles of a span of tilemap words.</summary>
    private static BackgroundTile[] Tiles(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length % sizeof(ushort) != 0)
            throw new InvalidDataException("Options tilemap content must contain whole words.");
        var tiles = new BackgroundTile[bytes.Length / sizeof(ushort)];
        for (int index = 0; index < tiles.Length; index++)
            tiles[index] = BackgroundTileWords.ToTile(LittleEndianBytes.Word(bytes[index * 2], bytes[index * 2 + 1]));
        return tiles;
    }

    /// <summary>Expands a native byte span into consecutive tile-cell indices.</summary>
    private static int[] CellRange(int byteOffset, int byteCount) =>
        Enumerable.Range(byteOffset / sizeof(ushort), byteCount / sizeof(ushort)).ToArray();

    /// <summary>Combines the top and bottom palette regions for each special-option toggle state.</summary>
    private static GameOptionsToggleCells Toggle(GameOptionsToggleLayout layout) => new(
        [.. CellRange(layout.EnabledTop, GameOptionsPageDefinitions.SpecialToggles.PaletteRegionByteCount),
            .. CellRange(layout.EnabledBottom, GameOptionsPageDefinitions.SpecialToggles.PaletteRegionByteCount)],
        [.. CellRange(layout.DisabledTop, GameOptionsPageDefinitions.SpecialToggles.PaletteRegionByteCount),
            .. CellRange(layout.DisabledBottom, GameOptionsPageDefinitions.SpecialToggles.PaletteRegionByteCount)]);
}
