using System.Collections.Immutable;
using SuperMetroid.Core;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Hud.Artwork;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Map;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>
/// The gameplay HUD as the extractor reads it (#1466, #1638): the layout the game places the HUD's images by, and the tiles each
/// image is pictured from, which are cartridge data. The HUD's writers lay those tiles out as the cartridge's HUD routines write them;
/// the extractor pictures every image the game can place from them, and verification compares them with the cartridge's. The
/// game receives only the layout (<see cref="Presentation"/>), never the tiles (#1616).
/// </summary>
public sealed partial class GameplayHudArtwork
{
    /// <summary>The decoded tiles and layout.</summary>
    private readonly GameplayHudArtworkParts parts;

    /// <summary>Takes the extractor's decoded, validated HUD tiles and layout.</summary>
    /// <exception cref="ArgumentException">The parts do not hold one tile for each cell.</exception>
    internal GameplayHudArtwork(GameplayHudArtworkParts parts)
    {
        LayoutParts = Layout(parts);
        Presentation = new GameplayHudPresentation(LayoutParts);
        this.parts = parts;
    }

    /// <summary>The layout the game places the HUD's images by; the tiles they are pictured from stay with the extractor (#1616).</summary>
    public GameplayHudPresentation Presentation { get; }

    /// <summary>The layout's parts (#1638).</summary>
    internal GameplayHudPresentationParts LayoutParts { get; }

    /// <summary>Gets the tile used to clear mutable HUD cells.</summary>
    internal BackgroundTile Blank => parts.Blank;
    /// <summary>Gets the tile for a filled energy tank.</summary>
    internal BackgroundTile FilledEnergyTank => parts.FilledEnergyTank;
    /// <summary>Gets the tile for an empty energy tank.</summary>
    internal BackgroundTile EmptyEnergyTank => parts.EmptyEnergyTank;
    /// <summary>Gets the colour variant applied to the selected item icon.</summary>
    internal int SelectedPalette => parts.SelectedPalette;
    /// <summary>Gets the colour variant applied to deselected item icons.</summary>
    internal int DeselectedPalette => parts.DeselectedPalette;

    /// <summary>Writes the complete editable HUD template into a mutable tilemap.</summary>
    /// <param name="tiles">The 32-by-3 HUD tilemap to populate.</param>
    internal void ApplyTemplate(Span<BackgroundTile> tiles)
    {
        ValidateTilemap(tiles);
        parts.Template.AsSpan().CopyTo(tiles);
    }

    /// <summary>Draws an item icon when its anchor cell is currently blank.</summary>
    /// <param name="tiles">The mutable 32-by-3 HUD tilemap.</param>
    /// <param name="item">The item icon.</param>
    internal void TryApplyIcon(Span<BackgroundTile> tiles, HudIcon item)
    {
        ValidateTilemap(tiles);
        GameplayHudIcon icon = Icon(item);
        if (tiles[Index(icon.Anchor)].Tile != Blank.Tile)
            return;
        for (int cell = 0; cell < icon.Cells.Length; cell++)
            tiles[Index(icon.CellAt(cell))] = icon.Cells[cell];
    }

    /// <summary>Applies a colour variant to every nonblank cell of the selected item icon.</summary>
    /// <param name="tiles">The mutable 32-by-3 HUD tilemap.</param>
    /// <param name="selectedItem">The selected item.</param>
    /// <param name="palette">The colour variant to apply.</param>
    internal void ToggleItemHighlight(Span<BackgroundTile> tiles, HudItem selectedItem, int palette)
    {
        ValidateTilemap(tiles);
        if ((uint)palette >= BackgroundTile.ColourVariants) throw new ArgumentOutOfRangeException(nameof(palette));
        if (Enum.GetValues<HudIcon>().Count(item => HudIconDefinitions.Items[item] == selectedItem) != 1)
            return;
        HudIcon shown = Enum.GetValues<HudIcon>().Single(item => HudIconDefinitions.Items[item] == selectedItem);
        GameplayHudIcon icon = Icon(shown);
        for (int cell = 0; cell < icon.Cells.Length; cell++)
        {
            int destination = Index(icon.CellAt(cell));
            if (tiles[destination] != Blank)
                tiles[destination] = tiles[destination] with { ColourVariant = palette };
        }
    }

    /// <summary>
    /// The tiles <paramref name="image"/> is pictured from: what the cartridge's HUD routines write in its cells, an icon's
    /// cells drawn over the template and shaded as the HUD draws them.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The image is not one of the HUD's.</exception>
    internal HudImageTiles Tiles(HudImage image) => Ensure.NotNull(image) switch
    {
        HudTopRowImage => new HudImageTiles(image, new(GameplayHudExtents.Columns, 1), parts.TopRow),
        HudTemplateImage => new HudImageTiles(image, GameplayHudExtents.Size, parts.Template),
        HudEnergyTankImage tank => OneCell(image, TankTile(tank.Tank)),
        HudEnergyDigitImage digit => OneCell(image, parts.HealthDigits[digit.Numeral]),
        HudAmmoDigitImage digit => OneCell(image, parts.AmmoDigits[digit.Numeral]),
        HudIconImage icon => IconTiles(icon),
        HudReserveIndicatorImage reserve => new HudImageTiles(image, GameplayHudExtents.AutoReserveSize, ReserveTiles(reserve.Indicator)),
        HudMinimapCellImage cell => OneCell(image, MinimapTile(cell)),
        HudMinimapHiddenImage => OneCell(image, parts.MinimapHidden),
        HudMaxAmmoDigitImage digit => OneCell(image, MaxAmmoTile(VariaMaxAmmoDisplay.DigitTiles[digit.Numeral], digit.Shade)),
        HudVariaMinimapCellImage cell => OneCell(image, new BackgroundTile(
            cell.Tile.Number, MinimapColourVariant(cell.Shade), cell.Tile.FlipHorizontally, cell.Tile.FlipVertically, HighPriority: true)),
        HudVariaMinimapMarkImage mark => OneCell(image, new BackgroundTile(
            VariaMap.MarkTile(mark.Mark), MinimapColourVariant(MinimapShade.Explored), FlipHorizontally: false, FlipVertically: false, HighPriority: true)),
        HudMaxAmmoIconImage icon => new HudImageTiles(
            image, new(checked((ushort)VariaMaxAmmoDisplay.IconTiles(icon.Item).Count), 1),
            [.. VariaMaxAmmoDisplay.IconTiles(icon.Item).Select(tile => MaxAmmoTile(tile, icon.Shade))]),
        _ => throw new ArgumentOutOfRangeException(nameof(image), image, "Undefined HUD image."),
    };

    /// <summary>A tile of VARIA's max ammo display, in the colours of a cell selected or not, as its patch draws them.</summary>
    private BackgroundTile MaxAmmoTile(int tile, HudIconShade shade) => new(
        tile, shade switch
        {
            HudIconShade.Selected => SelectedPalette,
            HudIconShade.Deselected => DeselectedPalette,
            _ => throw new ArgumentOutOfRangeException(nameof(shade), shade, "Undefined HUD icon shade."),
        }, FlipHorizontally: false, FlipVertically: false, HighPriority: false);

    /// <summary>The cells of item icon <paramref name="image"/> names: the template, the icon added over it, then the shade.</summary>
    private HudImageTiles IconTiles(HudIconImage image)
    {
        var drawn = new BackgroundTile[GameplayHudExtents.CellCount];
        ApplyTemplate(drawn);
        if (image.Cover == HudIconCover.Icon)
            TryApplyIcon(drawn, image.Item);
        if (image.Shade is { } shade)
            ToggleItemHighlight(drawn, HudIconDefinitions.Items[image.Item], shade switch
            {
                HudIconShade.Selected => SelectedPalette,
                HudIconShade.Deselected => DeselectedPalette,
                _ => throw new ArgumentOutOfRangeException(nameof(image), shade, "Undefined icon shade."),
            });
        GameplayHudIcon icon = Icon(image.Item);
        var cells = ImmutableArray.CreateBuilder<BackgroundTile>(icon.Cells.Length);
        for (int cell = 0; cell < icon.Cells.Length; cell++)
            cells.Add(drawn[Index(icon.CellAt(cell))]);
        return new HudImageTiles(image, new(checked((ushort)icon.Width), GameplayHudIcon.Height), cells.MoveToImmutable());
    }

    /// <summary>The tile of an energy tank shown full or empty.</summary>
    private BackgroundTile TankTile(HudEnergyTank shown) => shown switch
    {
        HudEnergyTank.Full => FilledEnergyTank,
        HudEnergyTank.Empty => EmptyEnergyTank,
        _ => throw new ArgumentOutOfRangeException(nameof(shown), shown, "Undefined energy tank state."),
    };

    /// <summary>The tiles the AUTO indicator shows under <paramref name="indicator"/>, row by row; a cleared indicator is blank.</summary>
    private ImmutableArray<BackgroundTile> ReserveTiles(HudReserveIndicator indicator) => indicator switch
    {
        HudReserveIndicator.Filled => parts.AutoReserveFilled,
        HudReserveIndicator.Empty => parts.AutoReserveEmpty,
        HudReserveIndicator.Cleared => [.. Enumerable.Repeat(Blank, GameplayHudExtents.AutoReserveCellCount)],
        _ => throw new ArgumentOutOfRangeException(nameof(indicator), indicator, "Undefined reserve indicator."),
    };

    /// <summary>
    /// The tile a revealed minimap cell shows: the map character and mirroring that picture its cell (#1513), in its
    /// shade's colour variant, in front.
    /// </summary>
    private BackgroundTile MinimapTile(HudMinimapCellImage cell)
    {
        MapCellSource source = MapCellCharacters.Source(cell.Cell);
        return new(source.Character, MinimapColourVariant(cell.Shade), highPriority: true, source.Mirroring);
    }

    /// <summary>The colour variant of a minimap cell in <paramref name="shade"/>.</summary>
    private int MinimapColourVariant(MinimapShade shade) => shade switch
    {
        MinimapShade.Unexplored => parts.MinimapUnexploredColourVariant,
        MinimapShade.Explored => parts.MinimapExploredColourVariant,
        MinimapShade.SamusLocation => parts.MinimapLocationColourVariant,
        _ => throw new ArgumentOutOfRangeException(nameof(shade), shade, "Undefined minimap shade."),
    };

    /// <summary>A one-cell image of <paramref name="tile"/>.</summary>
    private static HudImageTiles OneCell(HudImage image, BackgroundTile tile) => new(image, new(1, 1), [tile]);

    /// <summary>The extracted cells of item icon <paramref name="item"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="item"/> names no item icon.</exception>
    private GameplayHudIcon Icon(HudIcon item) => parts.Icons.TryGetValue(item, out GameplayHudIcon? icon)
        ? icon
        : throw new ArgumentOutOfRangeException(nameof(item), item, "Undefined item icon.");

    /// <summary>Converts an HUD tile coordinate to the mutable row-major cell index.</summary>
    private static int Index(Position16<CharacterCells> point) => GameplayHudExtents.Size.RowMajorIndex(point);

    /// <summary>Requires a destination span for exactly three 32-cell HUD rows.</summary>
    private static void ValidateTilemap(Span<BackgroundTile> tiles)
    {
        if (tiles.Length != GameplayHudExtents.CellCount)
            throw new ArgumentException("Gameplay HUD requires exactly 96 mutable cells.", nameof(tiles));
    }

    /// <summary>The layout the game places the HUD's images by, after requiring one tile for each of the HUD's cells.</summary>
    /// <exception cref="ArgumentException">The parts do not hold one tile for each cell.</exception>
    private static GameplayHudPresentationParts Layout(GameplayHudArtworkParts parts)
    {
        Ensure.NotNull(parts);
        if (parts.TopRow.Length != GameplayHudExtents.TopRowCellCount || parts.Template.Length != GameplayHudExtents.CellCount ||
            parts.EnergyTankCells.Length != GameplayHudDefinitions.EnergyTankCount || parts.AutoReserveCells.Length != GameplayHudExtents.AutoReserveCellCount ||
            parts.AutoReserveFilled.Length != GameplayHudExtents.AutoReserveCellCount || parts.AutoReserveEmpty.Length != GameplayHudExtents.AutoReserveCellCount ||
            parts.HealthDigits.Length != GameplayHudDefinitions.Numerals || parts.AmmoDigits.Length != GameplayHudDefinitions.Numerals ||
            !Enum.GetValues<HudIcon>().All(parts.Icons.ContainsKey) || parts.Icons.Count != Enum.GetValues<HudIcon>().Length)
            throw new ArgumentException("The gameplay HUD's artwork does not hold one picture for each of its cells.", nameof(parts));
        return new GameplayHudPresentationParts
        {
            EnergyTankCorners = [.. parts.EnergyTankCells.Select(Shown)],
            HealthAnchor = Shown(parts.HealthAnchor),
            AmmoFields = new(new Dictionary<HudAmmoCounter, HudAmmoField>
            {
                [HudAmmoCounter.Missiles] = new(Shown(parts.MissileAmmoAnchor), GameplayHudDefinitions.MissileDigits),
                [HudAmmoCounter.SuperMissiles] = new(Shown(parts.SuperMissileAmmoAnchor), GameplayHudDefinitions.SuperMissileDigits),
                [HudAmmoCounter.PowerBombs] = new(Shown(parts.PowerBombAmmoAnchor), GameplayHudDefinitions.PowerBombDigits),
            }),
            // The indicator's cells form its block, so it is placed by its first, upper-left cell.
            AutoReserveCorner = Shown(parts.AutoReserveCells[0]),
            // The cartridge draws an icon only over a blank anchor, and nothing but the template ever sits under an icon.
            Icons = parts.Icons.ToImmutableDictionary(pair => pair.Key, pair => new HudIconPlacement(
                Shown(pair.Value.Anchor), parts.Template[Index(pair.Value.Anchor)].Tile == parts.Blank.Tile)),
            MinimapAnchor = Shown(parts.MinimapAnchor),
        };
    }

    /// <summary>
    /// The screen pixel the corner of cell <paramref name="cell"/> of the drawn rows shows at: the document counts the
    /// drawn rows' cells from the first row below the static top row.
    /// </summary>
    private static Position16<ScreenPixels> Shown(Position16<CharacterCells> cell) =>
        cell.CornerPixel<ScreenPixels>() + new Offset16<ScreenPixels>(0, GameplayHudDefinitions.TopRowHeightPixels);
}
