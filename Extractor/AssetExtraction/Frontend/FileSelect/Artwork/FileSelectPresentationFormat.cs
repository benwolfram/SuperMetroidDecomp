using SuperMetroid.Core.Frontend.FileSelect;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.FileSelect.Artwork;
using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;

/// <summary>File select's page dimensions, and its pages, patches, borders and slot-letter anchors in order.</summary>
public static partial class FileSelectPresentationFormat
{
    /// <summary>The width in pixels of each menu page the extractor pictures.</summary>
    public const int PageWidthPixels = 256;
    /// <summary>The height in pixels of each menu page the extractor pictures.</summary>
    public const int PageHeightPixels = 256;
    /// <summary>Cells across each menu page.</summary>
    public const int PageColumns = PageWidthPixels / CharacterCellConversions.CellPixels;
    /// <summary>Cells down each menu page.</summary>
    public const int PageRows = PageHeightPixels / CharacterCellConversions.CellPixels;
    /// <summary>Number of row-major tile cells required in each menu page.</summary>
    public const int CellCount = PageColumns * PageRows;
    /// <summary>Size of each menu tilemap page in tile cells.</summary>
    public static Extent16<CharacterCells> PageSize => new(PageColumns, PageRows);
    /// <summary>The foreground pages, in document order (#2567).</summary>
    public static IReadOnlyList<FileSelectPage> Pages { get; } = Ensure.EveryMemberOnce<FileSelectPage>(
    [
        FileSelectPage.MainWithData,
        FileSelectPage.MainEmpty,
        FileSelectPage.CopySource,
        FileSelectPage.CopyDestination,
        FileSelectPage.CopyConfirm,
        FileSelectPage.CopyCompleted,
        FileSelectPage.ClearSelection,
        FileSelectPage.ClearConfirm,
        FileSelectPage.ClearCompleted,
    ]);
    /// <summary>The slot-field patches, in document order (#2567).</summary>
    public static IReadOnlyList<FileSelectPatch> Patches { get; } = Ensure.EveryMemberOnce<FileSelectPatch>(
    [
        FileSelectPatch.Energy,
        FileSelectPatch.NoData,
        FileSelectPatch.TimeColon,
    ]);
    /// <summary>The bordered headings, in document order (#2567).</summary>
    public static IReadOnlyList<FileSelectBorder> Borders { get; } = Ensure.EveryMemberOnce<FileSelectBorder>(
    [
        FileSelectBorder.Main,
        FileSelectBorder.Copy,
        FileSelectBorder.Clear,
    ]);
}
