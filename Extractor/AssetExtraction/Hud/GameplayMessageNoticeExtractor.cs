using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>Decodes the gameplay messages' notices.</summary>
public static partial class GameplayMessageNoticeExtractor
{
    /// <summary>
    /// The completion and save-confirmation notices: each its tiles, text regions and, for a save confirmation, its YES
    /// and NO rows, and their shared border, checking each uses the notice routines.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A notice's routines, glyphs or colour sets are not as the definitions give.</exception>
    internal static GameplayMessageNoticePresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var notices = new Dictionary<GameplayMessageId, GameplayMessageNotice>();
        foreach (GameplayMessageId id in GameplayMessageNoticeDefinitions.MessageIds)
        {
            int definition = HudSourceDefinitions.Messages.DefinitionTable +
                GameplayMessageNumbers.DefinitionEntry(id) * HudSourceDefinitions.Messages.DefinitionBytes;
            int setup = bus.ReadCartridgeWord(definition);
            int draw = bus.ReadCartridgeWord((definition + 2));
            int pointer = bus.ReadCartridgeWord((definition + 4));
            int rowCount = GameplayMessageNotices.ContentRows(id);
            GameplayMessageRoutine expectedSetup = GameplayMessageNotices.IsSaveConfirmation(id)
                ? GameplayMessageRoutine.SetupLarge
                : GameplayMessageRoutine.SetupSmall;
            if (GameplayMessageRoutineWords.Routines.Decode(setup, "message setup routine") != expectedSetup ||
                GameplayMessageRoutineWords.Routines.Decode(draw, "message draw routine") != GameplayMessageRoutine.DrawSmallTilemap)
            {
                throw new InvalidDataException(
                    $"Gameplay message {id} is not the expected completion/save notice.");
            }

            var template = new BackgroundTile[
                rowCount * GameplayMessageTilemapDefinitions.TilemapWidth];
            int content = HudSourceDefinitions.Messages.BankBase | pointer;
            for (int word = 0; word < template.Length; word++)
                template[word] = BackgroundTileWords.ToTile(bus.ReadCartridgeWord((content + word * sizeof(ushort))));

            var regions = new List<GameplayMessageTextRegion>();
            foreach (GameplayMessageTextRegionDefinition region in
                GameplayMessageNotices.StockTextRegions(id, template))
            {
                BackgroundTile[] cells = template.AsSpan(
                    region.Row * GameplayMessageTilemapDefinitions.TilemapWidth + region.Column,
                    region.Width).ToArray();
                int palette = cells.First(cell =>
                    GameplayMessageTitlePresentation.DecodeGlyph(cell) != ' ').ColourVariant;
                string padded = new(cells.Select((cell, column) =>
                {
                    if (cell.ColourVariant != palette)
                        throw new InvalidDataException(
                            $"Gameplay-message notice {id} mixes palettes in text region {region.Row}:{region.Column}, column {column}.");
                    return GameplayMessageTitlePresentation.DecodeGlyph(cell);
                }).ToArray());
                regions.Add(new()
                {
                    Row = region.Row,
                    Column = region.Column,
                    Width = region.Width,
                    Alignment = region.Alignment,
                    Text = region.Alignment == GameplayMessageTextAlignment.Center
                        ? padded.Trim()
                        : padded.TrimEnd(),
                    Palette = palette,
                });
            }

            BackgroundTile[]? yes = null;
            BackgroundTile[]? no = null;
            if (GameplayMessageNotices.IsSaveConfirmation(id))
            {
                yes = ReadSelection(bus, HudSourceDefinitions.Messages.SaveSelectionYesSourceWord);
                no = ReadSelection(bus, HudSourceDefinitions.Messages.SaveSelectionNoSourceWord);
            }
            notices.Add(id, new()
            {
                RowCount = rowCount,
                Template = template,
                Text = regions.ToArray(),
                YesSelection = yes,
                NoSelection = no,
            });
        }

        var border = new BackgroundTile[GameplayMessageTilemapDefinitions.TilemapWidth];
        for (int column = 0; column < border.Length; column++)
            border[column] = BackgroundTileWords.ToTile(bus.ReadCartridgeWord((HudSourceDefinitions.Messages.SmallBorder + column * sizeof(ushort))));

        return GameplayMessageNoticePresentation.Create(border, notices);
    }

    /// <summary>Copies one native save-confirmation choice row as tiles so YES and NO selection graphics remain distinct
    /// from editable text.</summary>
    private static BackgroundTile[] ReadSelection(
        ISnesAddressSpace bus,
        int sourceWord)
    {
        var result = new BackgroundTile[
            GameplayMessageTilemapDefinitions.SaveSelectionRowWords];
        for (int word = 0; word < result.Length; word++)
        {
            result[word] = BackgroundTileWords.ToTile(bus.ReadCartridgeWord((HudSourceDefinitions.Messages.SaveSelectionTilemap +
                (sourceWord + word) * sizeof(ushort))));
        }
        return result;
    }
}
