using System.Collections.Frozen;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>
/// Editable UTF-8 titles for the cartridge's one-row gameplay message boxes.
/// Message timing, input handling and item identity remain compiled behavior.
/// </summary>
public sealed partial class GameplayMessageTitlePresentation
{
    /// <summary>Validated one-row text and palette keyed by the supported gameplay message identities.</summary>
    private readonly Dictionary<GameplayMessageId, CompiledTitle> titles;

    /// <summary>Retains the titles and the border.</summary>
    private GameplayMessageTitlePresentation(
        Dictionary<GameplayMessageId, CompiledTitle> titles,
        BackgroundTile[] border)
    {
        this.titles = titles;
        Border = border;
    }

    /// <summary>Thirty-two tiles copied to both outer rows of every built message.</summary>
    private BackgroundTile[] Border { get; }

    /// <summary>Reports whether this catalog owns the message's one-row title; large item panels and separate notices are not owned here.</summary>
    /// <param name="messageId">Message identity to query without constructing a tilemap.</param>
    /// <returns>True for the fifteen supported one-row item and status titles.</returns>
    public bool Contains(GameplayMessageId messageId) => titles.ContainsKey(messageId);

    /// <summary>Builds the complete three-row message tilemap without cartridge reads.</summary>
    /// <param name="messageId">Supported one-row message whose title and palette are selected.</param>
    /// <returns>A new caller-owned 96-tile message in 32-column row-major order, with the same supplied border above and below its title row.</returns>
    /// <remarks>The title is centered within columns 6..24, rounding its starting column down when padding is uneven. Six left and seven right outer cells remain transparent.</remarks>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="messageId"/> is not owned by this title catalog.</exception>
    public BackgroundTile[] Build(GameplayMessageId messageId)
    {
        if (!titles.TryGetValue(messageId, out CompiledTitle? title))
            throw new ArgumentOutOfRangeException(nameof(messageId), messageId,
                "The gameplay-message title catalog does not own this message.");

        var result = new BackgroundTile[GameplayMessageTitleDefinitions.TilemapWords];
        Border.CopyTo(result, 0);
        Border.CopyTo(result, GameplayMessageTilemapDefinitions.TilemapWidth * 2);
        Span<BackgroundTile> content = result.AsSpan(
            GameplayMessageTilemapDefinitions.TilemapWidth,
            GameplayMessageTilemapDefinitions.TilemapWidth);
        content[..GameplayMessageTitleDefinitions.OuterLeftColumns].Fill(
            GameplayMessageTitleDefinitions.TransparentTile);
        content[^GameplayMessageTitleDefinitions.OuterRightColumns..].Fill(
            GameplayMessageTitleDefinitions.TransparentTile);
        Span<BackgroundTile> visible = content.Slice(
            GameplayMessageTitleDefinitions.OuterLeftColumns,
            GameplayMessageTitleDefinitions.VisibleColumns);
        visible.Fill(CompileGlyph(' ', title.Palette));
        int start = (visible.Length - title.Text.Length) / 2;
        for (int index = 0; index < title.Text.Length; index++)
            visible[start + index] = CompileGlyph(title.Text[index], title.Palette);
        return result;
    }

    /// <summary>Builds the titles from each one-row message's text and colour set, and the border both outer rows copy.</summary>
    /// <param name="border">The border's 32 tiles.</param>
    /// <param name="titles">Each one-row message's title.</param>
    /// <exception cref="InvalidDataException">The border is not 32 tiles, or a title is empty, too wide, shows an unsupported glyph or names an invalid colour set.</exception>
    internal static GameplayMessageTitlePresentation Create(BackgroundTile[] border, IReadOnlyDictionary<GameplayMessageId, GameplayMessageTitle> titles)
    {
        if (border.Length != GameplayMessageTilemapDefinitions.TilemapWidth)
            throw new InvalidDataException("Gameplay-message titles require one 32-cell border.");
        var compiled = new Dictionary<GameplayMessageId, CompiledTitle>();
        foreach (GameplayMessageId id in GameplayMessageTitleDefinitions.MessageIds)
        {
            GameplayMessageTitle value = titles[id];
            if (string.IsNullOrEmpty(value.Text) ||
                value.Text.Length > GameplayMessageTitleDefinitions.VisibleColumns ||
                value.Text.Any(static character => !GameplayMessageGlyphs.IsSupportedGlyph(character)) ||
                (uint)value.Palette >= 8)
            {
                throw new InvalidDataException(
                    $"Gameplay-message title {id} has unsupported text, width or palette.");
            }
            compiled.Add(id, new(value.Text, value.Palette));
        }
        return new(compiled, border);
    }
    /// <summary>The tile showing a supported title character in <paramref name="palette"/>, in the upper priority tier.</summary>
    internal static BackgroundTile CompileGlyph(char character, int palette) =>
        new(GlyphTile(character), palette, highPriority: true);

    /// <summary>The title tile that draws a supported character.</summary>
    private static int GlyphTile(char character) =>
        GameplayMessageTitleDefinitions.PunctuationTiles.TryGetValue(character, out int punctuation) ? punctuation
        : character is >= 'A' and <= 'Z' ? GameplayMessageTitleDefinitions.FirstLetterTile + character - 'A'
        : throw new InvalidDataException($"Gameplay-message title glyph U+{(int)character:X4} is not supported.");

    /// <summary>Recovers a supported title character from the tile <paramref name="cell"/> shows.</summary>
    internal static char DecodeGlyph(BackgroundTile cell) =>
        GlyphsByTile.TryGetValue(cell.Tile, out char character)
            ? character
            : throw new InvalidDataException($"Tile {cell.Tile} is not a gameplay-message title glyph.");

    /// <summary>Every character a title can show.</summary>
    private const string TitleAlphabet = " -.?ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    /// <summary>Each title character keyed by the tile <see cref="GlyphTile"/> draws it with.</summary>
    private static readonly FrozenDictionary<int, char> GlyphsByTile =
        TitleAlphabet.ToFrozenDictionary(GlyphTile, character => character);

    /// <summary>A title's text and colour set.</summary>
    private sealed partial record CompiledTitle(string Text, int Palette);
}
