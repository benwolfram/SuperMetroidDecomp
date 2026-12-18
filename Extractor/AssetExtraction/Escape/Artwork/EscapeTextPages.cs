using static SuperMetroid.AssetExtraction.Escape.Artwork.EscapeTextSheetFormat;

namespace SuperMetroid.AssetExtraction.Escape.Artwork;

/// <summary>
/// Locates each of the five escape-text character pages (<see cref="EscapeTextSheetFormat.PageCount"/>) in the extracted sheet
/// and in OBJ character memory.
/// </summary>
public static partial class EscapeTextPages
{
    /// <summary>Where text page <paramref name="page"/> starts within the extracted sheet, from the escape text's page list.</summary>
    public static int PageOffset(int page) => (uint)page < PageCount
        ? page * PageBytes : throw new ArgumentOutOfRangeException(nameof(page));

    /// <summary>Four full $200-byte pages followed by the final $100-byte page.</summary>
    public static int PageByteCount(int page) => (uint)page < PageCount
        ? Math.Min(PageBytes, ByteCount - page * PageBytes) : throw new ArgumentOutOfRangeException(nameof(page));

    /// <summary>The sprite character text page <paramref name="page"/> begins at, from the same page list.</summary>
    public static int PageFirstCharacter(int page) => (uint)page < PageCount
        ? FirstCharacter + page * PageBytes / CharacterBytes : throw new ArgumentOutOfRangeException(nameof(page));
}
