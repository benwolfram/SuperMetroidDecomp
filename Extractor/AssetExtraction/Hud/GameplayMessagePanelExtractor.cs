using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Hud;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>Decodes the gameplay messages' large panels.</summary>
public static partial class GameplayMessagePanelExtractor
{
    /// <summary>
    /// The seven large item-instruction panels, each its tiles, its title's text, colour set and column, and their shared
    /// border, checking the cartridge patches the shoot and run buttons as the definitions give.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A panel's binding, routine, size, glyph or title is not as the definitions give.</exception>
    internal static GameplayMessagePanelPresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var panels = new Dictionary<GameplayMessageId, GameplayMessagePanel>();
        foreach (GameplayMessageId id in GameplayMessagePanelDefinitions.MessageIds)
        {
            int definition = HudSourceDefinitions.Messages.DefinitionTable +
                GameplayMessageNumbers.DefinitionEntry(id) * HudSourceDefinitions.Messages.DefinitionBytes;
            int setup = bus.ReadCartridgeWord(definition);
            int draw = bus.ReadCartridgeWord((definition + 2));
            int pointer = bus.ReadCartridgeWord((definition + 4));
            int next = bus.ReadCartridgeWord((definition + HudSourceDefinitions.Messages.DefinitionBytes + 4));
            GameplayMessageRoutine expectedSetup = GameplayMessageButtons.PanelBinding(id) switch
            {
                GameplayMessagePanelButtonBinding.Shoot => GameplayMessageRoutine.PatchShootButton,
                GameplayMessagePanelButtonBinding.Run => GameplayMessageRoutine.PatchRunButton,
                null => throw new InvalidDataException(
                    $"Gameplay-message panel {id} lacks a compiled button binding."),
                _ => throw new InvalidDataException(
                    $"Gameplay-message panel {id} lacks a compiled button binding."),
            };
            if (GameplayMessageRoutineWords.Routines.Decode(setup, "message setup routine") != expectedSetup ||
                GameplayMessageRoutineWords.Routines.Decode(draw, "message draw routine") != GameplayMessageRoutine.DrawLargeTilemap ||
                next - pointer != GameplayMessagePanelDefinitions.ContentWords * sizeof(ushort))
            {
                throw new InvalidDataException(
                    $"Gameplay message {id} is not the expected four-row cartridge panel.");
            }

            var template = new BackgroundTile[
                GameplayMessagePanelDefinitions.ContentWords];
            int content = HudSourceDefinitions.Messages.BankBase | pointer;
            for (int word = 0; word < template.Length; word++)
                template[word] = BackgroundTileWords.ToTile(bus.ReadCartridgeWord((content + word * sizeof(ushort))));

            BackgroundTile[] visible = template.AsSpan(
                GameplayMessagePanelDefinitions.OuterLeftColumns,
                GameplayMessagePanelDefinitions.VisibleColumns).ToArray();
            int palette = visible.First(cell =>
                GameplayMessageTitlePresentation.DecodeGlyph(cell) != ' ').ColourVariant;
            string paddedTitle = new(visible.Select((cell, column) =>
            {
                if (cell.ColourVariant != palette)
                    throw new InvalidDataException(
                        $"Gameplay-message panel {id} mixes palettes in title column {column}.");
                return GameplayMessageTitlePresentation.DecodeGlyph(cell);
            }).ToArray());
            int leadingSpaces = paddedTitle.Length - paddedTitle.TrimStart().Length;
            panels.Add(id, new()
            {
                Title = paddedTitle.Trim(),
                Palette = palette,
                Column = GameplayMessagePanelDefinitions.OuterLeftColumns + leadingSpaces,
                Template = template,
            });
        }

        var border = new BackgroundTile[GameplayMessageTilemapDefinitions.TilemapWidth];
        for (int column = 0; column < border.Length; column++)
            border[column] = BackgroundTileWords.ToTile(bus.ReadCartridgeWord((HudSourceDefinitions.Messages.LargeBorder + column * sizeof(ushort))));

        return GameplayMessagePanelPresentation.Create(border, panels);
    }
}
