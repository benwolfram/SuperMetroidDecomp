using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Frontend.Pause;

/// <summary>Decodes the reserve tank interface's labels, digits and arrow.</summary>
public static partial class PauseReserveUiExtractor
{
    /// <summary>
    /// The reserve labels' places and tiles (Mode and Reserve Tank through the cartridge's label tables, Manual and Auto
    /// directly), the digits' tiles, the arrow's cells, and its solid and pulsing colours.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A word names a character neither page loads.</exception>
    internal static PauseReserveUiPresentation Decode(ISnesAddressSpace bus)
    {
        var labels = new Dictionary<PauseReserveLabel, (int Cell, BackgroundTile[] Tiles)>
        {
            [PauseReserveLabel.Mode] = Label(0, PauseReserveUiDefinitions.LabelWords),
            [PauseReserveLabel.ReserveTank] = Label(1, PauseReserveUiDefinitions.LabelWords),
            [PauseReserveLabel.Manual] = DirectLabel(PauseMenuSourceDefinitions.ReserveManualText, PauseReserveUiDefinitions.ModeCell, PauseReserveUiDefinitions.ModeWords),
            [PauseReserveLabel.Auto] = DirectLabel(PauseMenuSourceDefinitions.ReserveAutoText, PauseReserveUiDefinitions.ModeCell, PauseReserveUiDefinitions.ModeWords),
        };
        int[] arrowCells =
        [
            .. Enumerable.Range(0, PauseReserveUiDefinitions.VerticalCount)
                .Select(index => PauseReserveUiDefinitions.VerticalStartCell + index * PauseReserveUiDefinitions.RowStrideCells),
            .. Enumerable.Range(0, PauseReserveUiDefinitions.HorizontalCount).Select(index => PauseReserveUiDefinitions.HorizontalStartCell + index),
        ];
        ReserveArrowColors[] frames = [.. Enumerable.Range(0, PauseReserveArrowDefinitions.ArrowFrames).Select(frame => new ReserveArrowColors(
            RgbColor.FromWordIgnoringTopBit(RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.ReserveArrowFirstColours + frame * 2)),
            RgbColor.FromWordIgnoringTopBit(RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.ReserveArrowSecondColours + frame * 2))))];
        return PauseReserveUiPresentation.Create(new PauseReserveUiSelection
        {
            LabelCells = labels.ToDictionary(pair => pair.Key, pair => pair.Value.Cell),
            LabelTiles = labels.ToDictionary(pair => pair.Key, pair => pair.Value.Tiles),
            DigitCell = PauseReserveUiDefinitions.DigitCell,
            Digits = [.. Enumerable.Range(0, PauseReserveUiDefinitions.DigitCount).Select(PauseReserveUiTiles.DigitTile)],
            ArrowCells = arrowCells,
            EnabledPalette = PauseReserveUiDefinitions.EnabledPalette,
            DisabledPalette = PauseReserveUiDefinitions.DisabledPalette,
            ArrowColours = new PauseReserveArrowColours(PauseReserveUiDefinitions.SolidShade, PauseReserveUiDefinitions.SolidLight, frames),
        });

        (int Cell, BackgroundTile[] Tiles) Label(int index, int words)
        {
            int destination = RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.ReserveLabelPlacements.AddWithinBank(index * 2)) -
                PauseMenuSourceDefinitions.EquipmentTilemapBase;
            int pointer = RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.ReserveLabelSources.AddWithinBank(index * 2));
            return DirectLabel(CartridgeBankWindow.At(PauseMenuSourceDefinitions.MenuBank, pointer), destination / 2, words);
        }

        (int Cell, BackgroundTile[] Tiles) DirectLabel(int address, int cell, int words) => (cell, [.. Enumerable.Range(0, words)
            .Select(index => PauseTileWords.Tile(RomDataReader.ReadWordFixedBank(bus, address + index * 2), $"Reserve label {address:X6}.{index}"))]);
    }
}
