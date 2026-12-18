using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>The ending's post-credit panels: the result credits, the copyright and the Japanese subtitle.</summary>
public sealed partial class EndingTextPresentation
{
    /// <summary>The result panel's tiles, with the producer label written in.</summary>
    private readonly BackgroundTile[] resultPanel;
    /// <summary>The copyright panel's large-font tiles.</summary>
    private readonly BackgroundTile[] copyrightPanel;
    /// <summary>The Japanese subtitle's tiles.</summary>
    private readonly BackgroundTile[] japaneseSubtitle;

    /// <summary>Retains the panels.</summary>
    private EndingTextPresentation(
        BackgroundTile[] resultPanel,
        BackgroundTile[] copyrightPanel,
        BackgroundTile[] japaneseSubtitle)
    {
        this.resultPanel = resultPanel;
        this.copyrightPanel = copyrightPanel;
        this.japaneseSubtitle = [.. japaneseSubtitle];
    }
    /// <summary>Builds fresh 9-by-32 row-major tiles for the result credits: native panel $8C:DC9B with its producer label.</summary>
    public BackgroundTile[] BuildResultPanel() => resultPanel.ToArray();
    /// <summary>Returns fresh 2-by-32 row-major tiles containing the configured large year and company labels in the layout of native panel $8C:DEDB.</summary>
    public BackgroundTile[] BuildCopyrightPanel() => copyrightPanel.ToArray();
    /// <summary>Gets the 2-by-32 Japanese subtitle tiles of $8C:DF5B.</summary>
    public SubtitleSequence JapaneseSubtitle => new(this);

    /// <summary>The subtitle cells.</summary>
    public readonly partial struct SubtitleSequence : IReadOnlyList<BackgroundTile>
    {
        /// <summary>Presentation whose subtitle supplies this view.</summary>
        private readonly EndingTextPresentation owner;
        /// <summary>Creates a read-only view of the presentation's resolved Japanese subtitle cells.</summary>
        internal SubtitleSequence(EndingTextPresentation owner) => this.owner = owner;
        /// <summary>Number of row-major subtitle tiles: two rows of 32 cells.</summary>
        public int Count => EndingTextLayoutDefinitions.SubtitleCellCount;
        /// <summary>Gets the tile at a zero-based row-major index from 0 through 63.</summary>
        public BackgroundTile this[int index] => (uint)index < (uint)Count
            ? owner.japaneseSubtitle[index]
            : throw new ArgumentOutOfRangeException(nameof(index));
        /// <summary>Enumerates the resolved tiles from the first row's left edge through the second row's right edge.</summary>
        public IEnumerator<BackgroundTile> GetEnumerator()
        {
            for (int cell = 0; cell < Count; cell++) yield return this[cell];
        }
        /// <summary>Enumerates resolved subtitle tiles through the non-generic collection interface.</summary>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    /// <summary>The text the game types: the item percentage's heading and detail, and the final message.</summary>
    /// <exception cref="InvalidDataException">A label's length or glyphs are invalid.</exception>
    internal static EndingTypewriterText Typewriter(string heading, string detail, string finalMessage) =>
        new([.. Percentage(heading, detail)], [.. Final(finalMessage)]);

    /// <summary>The item-percentage characters, compiled from the heading and detail labels.</summary>
    /// <exception cref="InvalidDataException">A label's length or glyphs are invalid.</exception>
    private static EndingTextCharacter[] Percentage(string heading, string detail) =>
    [
        .. Compile(heading, EndingTextDefinitions.PercentageHeading, "percentage heading"),
        .. Compile(detail, EndingTextDefinitions.PercentageDetail, "percentage detail"),
    ];

    /// <summary>The final message's characters, compiled from its label.</summary>
    /// <exception cref="InvalidDataException">The label's length or glyphs are invalid.</exception>
    private static EndingTextCharacter[] Final(string finalMessage) => Compile(finalMessage, EndingTextDefinitions.FinalMessage, "final message");

    /// <summary>
    /// The panels: the result panel's tiles with <paramref name="producedBy"/> written in, the copyright's year and company
    /// in large glyphs, and the Japanese subtitle's tiles.
    /// </summary>
    /// <exception cref="InvalidDataException">A label's length or glyphs are invalid.</exception>
    internal static EndingTextPresentation Create(BackgroundTile[] resultTemplate, string producedBy, string copyrightYear, string copyrightCompany,
        BackgroundTile[] japaneseSubtitle)
    {
        BackgroundTile[] result = [.. resultTemplate];
        Array.Fill(result, EndingTextDefinitions.ResultBlankTile,
            EndingTextDefinitions.ResultProducedBy.Row * EndingTextDefinitions.TilemapWidth +
                EndingTextDefinitions.ResultProducedBy.Column,
            EndingTextDefinitions.ResultProducedBy.Width);
        Apply(result, producedBy, EndingTextDefinitions.ResultProducedBy,
            EndingTextDefinitions.ResultPanelRows, "result panel");
        var copyright = Enumerable.Repeat(EndingTextDefinitions.LargeBlankTile,
            EndingTextDefinitions.CopyrightRows * EndingTextDefinitions.TilemapWidth).ToArray();
        Apply(copyright, copyrightYear, EndingTextDefinitions.CopyrightYear,
            EndingTextDefinitions.CopyrightRows, "copyright year");
        Apply(copyright, copyrightCompany, EndingTextDefinitions.CopyrightCompany,
            EndingTextDefinitions.CopyrightRows, "copyright company");
        return new(result, copyright, japaneseSubtitle);
    }

    /// <summary>Compiles a bounded label into its target tilemap, including the lower row of large glyphs.</summary>
    private static void Apply(BackgroundTile[] target, string text,
        EndingTextRegionDefinition region, int rows, string identity)
    {
        EndingTextCharacter[] characters = Compile(text, region, identity);
        foreach (EndingTextCharacter character in characters)
        {
            int index = character.Row * EndingTextDefinitions.TilemapWidth + character.Column;
            if ((uint)index >= target.Length || character.Row >= rows)
                throw new InvalidDataException($"Ending {identity} exceeds its bounded tilemap.");
            target[index] = EndingTextGlyphs.CompileGlyph(character.Character, character.Style);
            if (IsLarge(character.Style))
                target[index + EndingTextDefinitions.TilemapWidth] = EndingTextGlyphs.CompileGlyph(character.Character, character.Style, bottom: true);
        }
    }

    /// <summary>Whether <paramref name="style"/>'s glyphs are two rows tall.</summary>
    public static bool IsLarge(EndingTextStyle style) => style is EndingTextStyle.CopyrightLarge or EndingTextStyle.FinalLarge;

    /// <summary>Validates label length and glyph support, then places each glyph within the specified region.</summary>
    private static EndingTextCharacter[] Compile(string text,
        EndingTextRegionDefinition region, string identity)
    {
        if (string.IsNullOrEmpty(text) || text.Length > region.Width)
            throw new InvalidDataException($"Ending {identity} must contain 1 through {region.Width} characters.");
        var result = new EndingTextCharacter[text.Length];
        for (int index = 0; index < text.Length; index++)
        {
            char glyph = text[index];
            try
            {
                _ = EndingTextGlyphs.CompileGlyph(glyph, region.Style);
                if (IsLarge(region.Style))
                    _ = EndingTextGlyphs.CompileGlyph(glyph, region.Style, bottom: true);
                result[index] = new(region.Row, region.Column + index, region.Style, glyph);
            }
            catch (ArgumentOutOfRangeException error)
            {
                throw new InvalidDataException($"Ending {identity} contains an unsupported glyph.", error);
            }
        }
        return result;
    }
}
