using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Frontend.Options.Artwork;

/// <summary>
/// Immutable options-screen anchors the game binds. The pages, controller labels, language highlights and toggle choices
/// are pictures the extractor composes once and the game places by name (#1467); the heading and cursor are drawn from the
/// extracted options sheet, whose compositions belong to the extractor that reads the extracted presentation and
/// never reach the game (#1463, #1616). Navigation, binding swaps, toggles and fades remain application mechanics.
/// </summary>
public sealed partial class GameOptionsPresentation
{
    /// <summary>The extracted heading anchors by menu layout.</summary>
    private readonly Dictionary<GameOptionsPage, Offset16<ScreenPixels>> headingAnchors;
    /// <summary>The extracted cursor anchors by row.</summary>
    private readonly Dictionary<GameOptionsRow, Offset16<ScreenPixels>> cursorAnchors;

    /// <summary>Keeps the complete extracted anchors; the assets are their only source (#1596).</summary>
    /// <param name="placements">The validated anchors and cursor duration.</param>
    internal GameOptionsPresentation(GameOptionsPlacements placements)
    {
        Ensure.NotNull(placements);
        headingAnchors = placements.HeadingAnchors.ToDictionary(pair => pair.Key, pair => pair.Value);
        cursorAnchors = placements.CursorAnchors.ToDictionary(pair => pair.Key, pair => pair.Value);
        CursorFrameDuration = placements.CursorFrameDuration;
    }

    /// <summary>Menu updates per frame of the looping missile cursor, at least one.</summary>
    public int CursorFrameDuration { get; }

    /// <summary>The heading's origin on <paramref name="page"/>.</summary>
    internal Offset16<ScreenPixels> HeadingPosition(GameOptionsPage page) => Ensure.Listed(headingAnchors, page);

    /// <summary>The cursor origin on <paramref name="row"/>: the row's extracted anchor (#2206, #2415).</summary>
    internal Offset16<ScreenPixels> CursorPosition(GameOptionsRow row) => Ensure.Listed(cursorAnchors, Ensure.NotNull(row));
}
