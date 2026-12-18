using SuperMetroid.Core;
using SuperMetroid.Core.Rooms;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>
/// Editable bounded text regions for station-completion and save-confirmation notices.
/// Confirmation input, timing and save behavior remain compiled.
/// </summary>
public sealed partial class GameplayMessageNoticePresentation
{
    /// <summary>Validated templates and bounded text overlays indexed by supported message ID.</summary>
    private readonly Dictionary<GameplayMessageId, CompiledNotice> notices;
    /// <summary>The YES and NO selection rows of each save confirmation, the only notices that have them.</summary>
    private readonly Dictionary<GameplayMessageId, SaveSelectionRows> selections;
    /// <summary>The 32-cell row copied above and below every notice's content.</summary>
    private readonly BackgroundTile[] border;

    /// <summary>Retains the notices, the save confirmations' rows and the border.</summary>
    private GameplayMessageNoticePresentation(
        Dictionary<GameplayMessageId, CompiledNotice> notices,
        Dictionary<GameplayMessageId, SaveSelectionRows> selections,
        BackgroundTile[] border)
    {
        this.notices = notices;
        this.selections = selections;
        this.border = border;
    }

    /// <summary>Determines whether this catalog contains the specified gameplay message.</summary>
    /// <param name="messageId">The gameplay message to query.</param>
    /// <returns><see langword="true"/> when the message is present.</returns>
    public bool Contains(GameplayMessageId messageId) => notices.ContainsKey(messageId);

    /// <summary>Copies the shared borders and content template, then blanks and paints each bounded text field using its palette and alignment.</summary>
    /// <param name="messageId">The gameplay message to build.</param>
    /// <returns>The row-major 32-cell-wide tilemap.</returns>
    public BackgroundTile[] Build(GameplayMessageId messageId)
    {
        CompiledNotice notice = Get(messageId);
        int width = GameplayMessageTilemapDefinitions.TilemapWidth;
        var result = new BackgroundTile[(notice.RowCount + GameplayMessageTilemapDefinitions.BorderRows) * width];
        border.CopyTo(result, 0);
        notice.Template.CopyTo(result, width);
        border.CopyTo(result, result.Length - width);

        Span<BackgroundTile> content = result.AsSpan(width, notice.Template.Length);
        foreach (CompiledTextRegion region in notice.Text)
        {
            Span<BackgroundTile> cells = content.Slice(region.Row * width + region.Column, region.Width);
            cells.Fill(GameplayMessageTitlePresentation.CompileGlyph(' ', region.Palette));
            int start = region.Alignment == GameplayMessageTextAlignment.Center
                ? (region.Width - region.Text.Length) / 2
                : 0;
            for (int index = 0; index < region.Text.Length; index++)
                cells[start + index] = GameplayMessageTitlePresentation.CompileGlyph(
                    region.Text[index], region.Palette);
        }
        return result;
    }

    /// <summary>Replaces the fixed selection-row span in an already built save-confirmation tilemap with its YES or NO variant.</summary>
    /// <param name="messageId">The save-confirmation message that owns the rows.</param>
    /// <param name="tilemap">The complete message tilemap to update.</param>
    /// <param name="choice">The choice whose row the notice shows: YES or NO (#2560).</param>
    public void ApplySelection(
        GameplayMessageId messageId,
        Span<BackgroundTile> tilemap,
        SaveChoice choice)
    {
        _ = Get(messageId);
        if (!selections.TryGetValue(messageId, out SaveSelectionRows? rows))
            throw new InvalidDataException($"Gameplay-message notice {messageId} has no selection rows.");
        BackgroundTile[] source = choice switch
        {
            SaveChoice.Yes => rows.Yes,
            SaveChoice.No => rows.No,
            _ => throw new ArgumentOutOfRangeException(nameof(choice), choice, "Undefined save choice."),
        };
        int firstCell = GameplayMessageTilemapDefinitions.SaveSelectionRow * GameplayMessageTilemapDefinitions.TilemapWidth;
        if (tilemap.Length < firstCell + GameplayMessageTilemapDefinitions.SaveSelectionRowWords)
        {
            throw new InvalidDataException(
                "Save confirmation tilemap is too short for its installed selection row.");
        }
        source.CopyTo(tilemap.Slice(firstCell, GameplayMessageTilemapDefinitions.SaveSelectionRowWords));
    }

    /// <summary>Builds the notices from each notice's tiles, text regions and selection rows, and the border both outer rows copy.</summary>
    /// <param name="border">The border's 32 tiles.</param>
    /// <param name="notices">Each notice.</param>
    /// <exception cref="InvalidDataException">The border is not 32 tiles, or a notice's size, text regions or selection rows are invalid.</exception>
    internal static GameplayMessageNoticePresentation Create(BackgroundTile[] border, IReadOnlyDictionary<GameplayMessageId, GameplayMessageNotice> notices)
    {
        if (border.Length != GameplayMessageTilemapDefinitions.TilemapWidth)
            throw new InvalidDataException("Gameplay-message notices require one 32-cell border.");

        var compiled = new Dictionary<GameplayMessageId, CompiledNotice>();
        var selections = new Dictionary<GameplayMessageId, SaveSelectionRows>();
        foreach (GameplayMessageId id in GameplayMessageNoticeDefinitions.MessageIds)
        {
            GameplayMessageNotice value = notices[id];
            int rowCount = GameplayMessageNotices.ContentRows(id);
            int expectedWords = rowCount * GameplayMessageTilemapDefinitions.TilemapWidth;
            bool save = GameplayMessageNotices.IsSaveConfirmation(id);
            if (value.RowCount != rowCount || value.Template is null ||
                value.Template.Length != expectedWords || value.Text is null ||
                value.Text.Length == 0 ||
                save != (value.YesSelection is not null && value.NoSelection is not null) ||
                value.YesSelection is { Length: not GameplayMessageTilemapDefinitions.SaveSelectionRowWords } ||
                value.NoSelection is { Length: not GameplayMessageTilemapDefinitions.SaveSelectionRowWords })
            {
                throw new InvalidDataException(
                    $"Gameplay-message notice {id} has invalid dimensions or selection rows.");
            }

            var occupied = new bool[expectedWords];
            var text = new List<CompiledTextRegion>(value.Text.Length);
            foreach (GameplayMessageTextRegion region in value.Text)
            {
                if (string.IsNullOrEmpty(region.Text) || region.Width <= 0 ||
                    region.Text.Length > region.Width || (uint)region.Palette >= 8 ||
                    region.Row < 0 || region.Row >= rowCount || region.Column < 0 ||
                    region.Column + region.Width > GameplayMessageTilemapDefinitions.TilemapWidth ||
                    region.Text.Any(static character =>
                        !GameplayMessageGlyphs.IsSupportedGlyph(character)) ||
                    !Enum.IsDefined(region.Alignment))
                {
                    throw new InvalidDataException(
                        $"Gameplay-message notice {id} has an invalid text region.");
                }
                int first = region.Row * GameplayMessageTilemapDefinitions.TilemapWidth +
                    region.Column;
                for (int index = first; index < first + region.Width; index++)
                {
                    if (occupied[index])
                        throw new InvalidDataException(
                            $"Gameplay-message notice {id} has overlapping text regions.");
                    occupied[index] = true;
                }
                text.Add(new(region.Row, region.Column, region.Width, region.Alignment,
                    region.Text, region.Palette));
            }

            compiled.Add(id, new(rowCount, [.. value.Template], text.ToArray()));
            if (value.YesSelection is { } yes && value.NoSelection is { } no)
                selections.Add(id, new([.. yes], [.. no]));
        }

        return new(compiled, selections, border);
    }

    /// <summary>Returns the owned message or rejects an unsupported ID before modifying its tilemap.</summary>
    private CompiledNotice Get(GameplayMessageId messageId) =>
        notices.TryGetValue(messageId, out CompiledNotice? notice)
            ? notice
            : throw new ArgumentOutOfRangeException(nameof(messageId), messageId,
                "The gameplay-message notice catalog does not own this message.");

    /// <summary>Validated tilemap content.</summary>
    private sealed partial record CompiledNotice(
        int RowCount,
        BackgroundTile[] Template,
        CompiledTextRegion[] Text);

    /// <summary>A save confirmation's fixed selection rows.</summary>
    /// <param name="Yes">The row showing YES selected.</param>
    /// <param name="No">The row showing NO selected.</param>
    private sealed partial record SaveSelectionRows(BackgroundTile[] Yes, BackgroundTile[] No);

    /// <summary>A nonoverlapping text span whose position, width, glyphs, palette, and alignment have been checked.</summary>
    private sealed partial record CompiledTextRegion(
        int Row,
        int Column,
        int Width,
        GameplayMessageTextAlignment Alignment,
        string Text,
        int Palette);
}
