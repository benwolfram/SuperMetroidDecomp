using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.SheetFamilies;

/// <summary>
/// One sheet family's converted sheets (#1635), as its composer yields them to the picture store, which writes their
/// pictures once for the whole extraction and then their manifests into the family's directory.
/// </summary>
/// <param name="Directory">The family's directory, directly under the content directory the store is written to.</param>
/// <param name="Sheets">The family's sheets, each under its written name.</param>
internal sealed partial record ConvertedSheetFamily(string Directory, IReadOnlyList<NamedConvertedSheet> Sheets)
{
    /// <summary>
    /// <paramref name="sheets"/>, each converted as the assets hold it (#1633); the sheets convert in parallel, each
    /// into its own place, so the order stays the sheets' own. A composed sheet is let go of as soon as it is converted, its
    /// place in <paramref name="sheets"/> emptied: it is three times the size of what the assets hold of it (#4898).
    /// </summary>
    /// <param name="sheets">The composed sheets, each under its written name; empty once they are converted.</param>
    internal static NamedConvertedSheet[] Convert(NamedComposedSheet[] sheets)
    {
        Ensure.NotNull(sheets);
        var installed = new NamedConvertedSheet[sheets.Length];
        ExtractionWork.For(0, sheets.Length, index =>
        {
            (string name, ComposedSpriteSheet composed) = sheets[index];
            sheets[index] = default;
            ComposedSpriteSheet sheet = Ensure.NotNull(composed);
            installed[index] = new NamedConvertedSheet(name,
                SheetConversion.Convert(sheet.Manifest, sheet.Size, sheet.Pixels, sheet.Inks) with { ShownWhole = sheet.ShownWhole });
        });
        return installed;
    }
}
