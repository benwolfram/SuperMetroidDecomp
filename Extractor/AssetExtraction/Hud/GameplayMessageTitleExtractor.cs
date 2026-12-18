using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>Decodes the gameplay messages' one-row titles.</summary>
public static partial class GameplayMessageTitleExtractor
{
    /// <summary>
    /// The fifteen one-row item and status messages' titles and their shared 32-cell border, checking each message is a
    /// small one-row message whose outer columns are transparent and whose title shows one colour set.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A message's routines, size, transparency, colour sets or glyphs are not as the definitions give.</exception>
    internal static GameplayMessageTitlePresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var titles = new Dictionary<GameplayMessageId, GameplayMessageTitle>();
        foreach (GameplayMessageId id in GameplayMessageTitleDefinitions.MessageIds)
        {
            int definition = HudSourceDefinitions.Messages.DefinitionTable +
                GameplayMessageNumbers.DefinitionEntry(id) * HudSourceDefinitions.Messages.DefinitionBytes;
            int setup = bus.ReadCartridgeWord(definition);
            int draw = bus.ReadCartridgeWord((definition + 2));
            int pointer = bus.ReadCartridgeWord((definition + 4));
            int next = bus.ReadCartridgeWord((definition + HudSourceDefinitions.Messages.DefinitionBytes + 4));
            if (GameplayMessageRoutineWords.Routines.Decode(setup, "message setup routine") != GameplayMessageRoutine.SetupSmall ||
                GameplayMessageRoutineWords.Routines.Decode(draw, "message draw routine") != GameplayMessageRoutine.DrawSmallTilemap ||
                next - pointer != GameplayMessageTilemapDefinitions.TilemapWidth * sizeof(ushort))
            {
                throw new InvalidDataException(
                    $"Gameplay message {id} is not the expected one-row cartridge definition.");
            }

            var visible = new BackgroundTile[GameplayMessageTitleDefinitions.VisibleColumns];
            int content = HudSourceDefinitions.Messages.BankBase | pointer;
            for (int column = 0; column < GameplayMessageTilemapDefinitions.TilemapWidth; column++)
            {
                BackgroundTile cell = BackgroundTileWords.ToTile(bus.ReadCartridgeWord((content + column * sizeof(ushort))));
                if (column is < GameplayMessageTitleDefinitions.OuterLeftColumns or
                    >= (GameplayMessageTilemapDefinitions.TilemapWidth -
                        GameplayMessageTitleDefinitions.OuterRightColumns))
                {
                    if (cell != GameplayMessageTitleDefinitions.TransparentTile)
                        throw new InvalidDataException(
                            $"Gameplay message {id} has a nontransparent outer cell at {column}.");
                    continue;
                }
                visible[column - GameplayMessageTitleDefinitions.OuterLeftColumns] = cell;
            }

            int palette = visible.First(cell =>
                GameplayMessageTitlePresentation.DecodeGlyph(cell) != ' ').ColourVariant;
            string text = new(visible.Select((cell, column) =>
            {
                if (cell.ColourVariant != palette)
                    throw new InvalidDataException(
                        $"Gameplay message {id} mixes palettes inside its editable title at visible column {column}: {cell} versus palette {palette}.");
                return GameplayMessageTitlePresentation.DecodeGlyph(cell);
            }).ToArray());
            titles.Add(id, new() { Text = text.Trim(), Palette = palette });
        }

        var border = new BackgroundTile[GameplayMessageTilemapDefinitions.TilemapWidth];
        for (int column = 0; column < border.Length; column++)
            border[column] = BackgroundTileWords.ToTile(bus.ReadCartridgeWord((HudSourceDefinitions.Messages.SmallBorder + column * sizeof(ushort))));

        return GameplayMessageTitlePresentation.Create(border, titles);
    }
}
