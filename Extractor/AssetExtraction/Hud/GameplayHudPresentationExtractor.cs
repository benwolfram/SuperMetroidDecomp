using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Hud.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using System.Collections.Immutable;
using SuperMetroid.AssetExtraction.Frontend.Map;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>Reads the gameplay HUD's artwork from the cartridge.</summary>
public static partial class GameplayHudPresentationExtractor
{
    /// <summary>
    /// The HUD's top row, template, item icons, digits and AUTO indicator from the cartridge's HUD tilemaps, and the tiles,
    /// colour sets and places its HUD routines hold as immediates.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    internal static GameplayHudArtwork Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var icons = ImmutableDictionary.CreateBuilder<HudIcon, GameplayHudIcon>();
        int sourceWord = 0;
        for (int item = 0; item < GameplayHudStockDefinitions.IconSourceOrder.Count; item++)
        {
            HudIcon icon = GameplayHudStockDefinitions.IconSourceOrder[item];
            int width = GameplayHudStockDefinitions.IconWidths[icon];
            int count = width * GameplayHudIcon.Height;
            icons.Add(icon, new GameplayHudIcon(Point(GameplayHudStockCells.ItemCell(item)), width,
                ReadTiles(bus, HudSourceDefinitions.Icons + sourceWord * sizeof(ushort), count)));
            sourceWord += count;
        }
        var minimapHidden = MapTileWords.HudBlank;
        return new GameplayHudArtwork(new GameplayHudArtworkParts
        {
            TopRow = ReadTiles(bus, HudSourceDefinitions.TopRow, GameplayHudExtents.TopRowCellCount),
            Template = ReadTiles(bus, HudSourceDefinitions.Template, GameplayHudExtents.CellCount),
            Blank = GameplayHudStockDefinitions.Blank,
            FilledEnergyTank = GameplayHudStockDefinitions.FilledEnergyTank,
            EmptyEnergyTank = GameplayHudStockDefinitions.EmptyEnergyTank,
            EnergyTankCells = [.. Enumerable.Range(0, GameplayHudDefinitions.EnergyTankCount).Select(tank => Point(GameplayHudStockCells.EnergyTankCell(tank)))],
            HealthDigits = ReadTiles(bus, HudSourceDefinitions.HealthDigits, GameplayHudDefinitions.Numerals),
            AmmoDigits = ReadTiles(bus, HudSourceDefinitions.AmmoDigits, GameplayHudDefinitions.Numerals),
            HealthAnchor = Point(GameplayHudStockDefinitions.HealthAnchorByteOffset / sizeof(ushort)),
            MissileAmmoAnchor = Point(GameplayHudStockDefinitions.MissileAnchorByteOffset / sizeof(ushort)),
            SuperMissileAmmoAnchor = Point(GameplayHudStockDefinitions.SuperMissileAnchorByteOffset / sizeof(ushort)),
            PowerBombAmmoAnchor = Point(GameplayHudStockDefinitions.PowerBombAnchorByteOffset / sizeof(ushort)),
            AutoReserveFilled = ReadTiles(bus, HudSourceDefinitions.AutoReserve, GameplayHudExtents.AutoReserveCellCount),
            AutoReserveEmpty = ReadTiles(bus, HudSourceDefinitions.AutoReserve + HudSourceDefinitions.AutoReserveEmptyOffset,
                GameplayHudExtents.AutoReserveCellCount),
            AutoReserveCells = [.. Enumerable.Range(0, GameplayHudExtents.AutoReserveCellCount).Select(cell => Point(GameplayHudStockCells.AutoReserveCellIndex(cell)))],
            SelectedPalette = GameplayHudStockDefinitions.SelectedPalette,
            DeselectedPalette = GameplayHudStockDefinitions.DeselectedPalette,
            Icons = icons.ToImmutable(),
            MinimapAnchor = GameplayHudStockDefinitions.MinimapAnchor,
            MinimapHidden = minimapHidden.ToTile(),
            MinimapUnexploredColourVariant = minimapHidden.ForHud(explored: false).PaletteIndex,
            MinimapExploredColourVariant = minimapHidden.ForHud(explored: true).PaletteIndex,
            MinimapLocationColourVariant = minimapHidden.ForHud(explored: true).WithLocationBlink().PaletteIndex,
        });
    }

    /// <summary>The tiles of <paramref name="count"/> consecutive HUD tilemap words.</summary>
    private static ImmutableArray<BackgroundTile> ReadTiles(ISnesAddressSpace bus, int address, int count) =>
        [.. Enumerable.Range(0, count).Select(index => BackgroundTileWords.ToTile(RomDataReader.ReadWordFixedBank(bus, address + index * sizeof(ushort))))];

    /// <summary>The cell a word index of the HUD's drawn rows names.</summary>
    private static Position16<CharacterCells> Point(int index) =>
        new(checked((ushort)(index % GameplayHudExtents.Columns)), checked((ushort)(index / GameplayHudExtents.Columns)));
}
