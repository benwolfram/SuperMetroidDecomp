using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Saves;

namespace SuperMetroid.Core.Frontend.FileSelect.Artwork;

/// <summary>
/// Immutable file-select layout the game binds: each slot field's anchors, the copy and clear pages' slot-letter anchors,
/// the cursor and helmet anchors and the frame durations. The pages, field patches and glyphs are pictures the extractor
/// composes once (#1467); the actors are drawn from the extracted file-select sheet, whose compositions belong to the
/// extractor that reads the extracted presentation and never reach the game (#1463, #1616). Save-file validation,
/// menu navigation, copy/clear operations and fades are the game's own.
/// </summary>
public sealed partial class FileSelectPresentation
{
    /// <summary>The slot fields, anchors and durations the extractor validated.</summary>
    private readonly FileSelectPlacements placements;

    /// <summary>Keeps the layout's anchors and durations.</summary>
    /// <param name="placements">The validated layout.</param>
    internal FileSelectPresentation(FileSelectPlacements placements) => this.placements = placements;

    /// <summary>Menu updates per missile-cursor animation frame, at least one.</summary>
    public int CursorFrameDuration => placements.CursorFrameDuration;
    /// <summary>Menu updates per selected-slot helmet animation frame, at least one.</summary>
    public int HelmetFrameDuration => placements.HelmetFrameDuration;

    /// <summary>Selects the main or data-management field anchors for one save slot.</summary>
    internal FileSelectSlotFieldDocument Slot(FileSelectCursorPage page, SaveSlot slot) => Ensure.Listed(page switch
    {
        FileSelectCursorPage.Main => placements.MainSlots,
        FileSelectCursorPage.DataManagement => placements.DataSlots,
        _ => throw new ArgumentOutOfRangeException(nameof(page), page, "Undefined file-select page."),
    }, slot);

    /// <summary>The origin of <paramref name="border"/>'s bordered heading.</summary>
    internal Offset16<ScreenPixels> BorderPosition(FileSelectBorder border) => Ensure.Listed(placements.BorderAnchors, border);

    /// <summary>The origin of <paramref name="slot"/>'s helmet.</summary>
    internal Offset16<ScreenPixels> HelmetPosition(SaveSlot slot) => Ensure.Listed(placements.HelmetAnchors, slot);

    /// <summary>The page pixel a copy or clear prompt's slot letter is shown at.</summary>
    internal Position16<PlanePixels> DynamicAnchor(FileSelectAnchor anchor) => placements.DynamicAnchors[anchor];

    /// <summary>Where the cursor points at each item on each page that shows one.</summary>
    private IdentityTable<FileSelectCursorPage, Func<FileSelectItem, Offset16<ScreenPixels>>> CursorAnchors => field ??= new(new Dictionary<FileSelectCursorPage, Func<FileSelectItem, Offset16<ScreenPixels>>>
    {
        [FileSelectCursorPage.Main] = item => Ensure.Listed(placements.MainCursorAnchors, item),
        [FileSelectCursorPage.DataManagement] = item => Ensure.Listed(placements.DataCursorAnchors, item),
    });

    /// <summary>The cursor anchor at <paramref name="item"/>'s row on the main page or a copy or clear page.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The item is not a row of that page.</exception>
    internal Offset16<ScreenPixels> CursorPosition(FileSelectCursorPage page, FileSelectItem item) => CursorAnchors[page](item);

    /// <summary>The cursor anchor at <paramref name="answer"/>'s row of a copy or clear confirmation.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The answer is undefined.</exception>
    internal Offset16<ScreenPixels> CursorPosition(YesNoChoice answer) => Ensure.Listed(placements.ConfirmationCursorAnchors, answer);
}
