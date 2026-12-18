using SuperMetroid.Core;
using SuperMetroid.Core.Rooms;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>
/// Editable UTF-8 titles and visual tile templates for the seven large item-instruction
/// panels. Controller substitution, timing and item behavior remain compiled.
/// </summary>
public sealed partial class GameplayMessagePanelPresentation
{
    /// <summary>Validated titles and four-row templates for the seven large item-instruction messages.</summary>
    private readonly Dictionary<GameplayMessageId, CompiledPanel> panels;
    /// <summary>Thirty-two tiles copied above and below each panel's content.</summary>
    private readonly BackgroundTile[] border;

    /// <summary>Retains the panels and the border.</summary>
    private GameplayMessagePanelPresentation(
        Dictionary<GameplayMessageId, CompiledPanel> panels,
        BackgroundTile[] border)
    {
        this.panels = panels;
        this.border = border;
    }

    /// <summary>Reports whether this catalog owns the message's large item-instruction panel; unrelated title and notice IDs return false.</summary>
    /// <param name="messageId">Message identity to query without building a tilemap.</param>
    /// <returns>True for the seven supported large item-instruction messages.</returns>
    public bool Contains(GameplayMessageId messageId) => panels.ContainsKey(messageId);

    /// <summary>Builds the complete six-row panel without cartridge reads.</summary>
    /// <param name="messageId">Supported large item-instruction message whose title and four-row template are selected.</param>
    /// <returns>A new caller-owned 192-tile message in 32-column row-major order; the message-box state subsequently patches its compiled controller-button slot.</returns>
    /// <remarks>The same border row is copied above and below the four content rows. The title replaces columns 3..28 of the first content row without changing the template's other rows.</remarks>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="messageId"/> is not owned by this panel catalog.</exception>
    public BackgroundTile[] Build(GameplayMessageId messageId)
    {
        if (!panels.TryGetValue(messageId, out CompiledPanel? panel))
            throw new ArgumentOutOfRangeException(nameof(messageId), messageId,
                "The gameplay-message panel catalog does not own this message.");

        var result = new BackgroundTile[GameplayMessagePanelDefinitions.TilemapWords];
        border.CopyTo(result, 0);
        panel.Template.CopyTo(result, GameplayMessageTilemapDefinitions.TilemapWidth);
        border.CopyTo(result, result.Length - GameplayMessageTilemapDefinitions.TilemapWidth);

        Span<BackgroundTile> titleRow = result.AsSpan(
            GameplayMessageTilemapDefinitions.TilemapWidth +
                GameplayMessagePanelDefinitions.OuterLeftColumns,
            GameplayMessagePanelDefinitions.VisibleColumns);
        titleRow.Fill(GameplayMessageTitlePresentation.CompileGlyph(' ', panel.Palette));
        int start = panel.Column - GameplayMessagePanelDefinitions.OuterLeftColumns;
        for (int index = 0; index < panel.Title.Length; index++)
            titleRow[start + index] = GameplayMessageTitlePresentation.CompileGlyph(
                panel.Title[index], panel.Palette);
        return result;
    }

    /// <summary>Builds the panels from each large message's tiles and title, and the border both outer rows copy.</summary>
    /// <param name="border">The border's 32 tiles.</param>
    /// <param name="panels">Each large message's panel.</param>
    /// <exception cref="InvalidDataException">The border is not 32 tiles, or a panel's title, colour set, column or outer title-row tile is invalid.</exception>
    internal static GameplayMessagePanelPresentation Create(BackgroundTile[] border, IReadOnlyDictionary<GameplayMessageId, GameplayMessagePanel> panels)
    {
        if (border.Length != GameplayMessageTilemapDefinitions.TilemapWidth)
            throw new InvalidDataException("Gameplay-message panels require one 32-cell border.");

        var compiled = new Dictionary<GameplayMessageId, CompiledPanel>();
        foreach (GameplayMessageId id in GameplayMessagePanelDefinitions.MessageIds)
        {
            GameplayMessagePanel value = panels[id];
            if (string.IsNullOrEmpty(value.Title) ||
                value.Title.Length > GameplayMessagePanelDefinitions.VisibleColumns ||
                value.Title.Any(static character =>
                    !GameplayMessageGlyphs.IsSupportedGlyph(character)) ||
                (uint)value.Palette >= 8 ||
                value.Column < GameplayMessagePanelDefinitions.OuterLeftColumns ||
                value.Column + value.Title.Length >
                    GameplayMessageTilemapDefinitions.TilemapWidth -
                    GameplayMessagePanelDefinitions.OuterRightColumns ||
                value.Template is null ||
                value.Template.Length != GameplayMessagePanelDefinitions.ContentWords)
            {
                throw new InvalidDataException(
                    $"Gameplay-message panel {id} has unsupported title, palette or template dimensions.");
            }

            for (int column = 0; column < GameplayMessageTilemapDefinitions.TilemapWidth; column++)
            {
                if ((column < GameplayMessagePanelDefinitions.OuterLeftColumns ||
                     column >= GameplayMessageTilemapDefinitions.TilemapWidth -
                         GameplayMessagePanelDefinitions.OuterRightColumns) &&
                    value.Template[column] != GameplayMessageTitleDefinitions.TransparentTile)
                {
                    throw new InvalidDataException(
                        $"Gameplay-message panel {id} title row has a nontransparent outer cell at {column}.");
                }
            }

            compiled.Add(id, new(value.Title, value.Palette, value.Column, [.. value.Template]));
        }

        return new(compiled, border);
    }

    /// <summary>Immutable title, palette, placement, and owned tiles for one large instruction panel.</summary>
    private sealed partial record CompiledPanel(
        string Title,
        int Palette,
        int Column,
        BackgroundTile[] Template);
}
