using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.SheetFamilies;

/// <summary>Converts a family of composed sheets (#1635).</summary>
internal static partial class ConvertedSheetFamily
{
    /// <summary>
    /// <paramref name="sheets"/>, each converted (#1633); the sheets convert in parallel, each into its own place, so the order
    /// stays the sheets' own.
    /// </summary>
    /// <param name="sheets">The composed sheets, each under its name.</param>
    internal static NamedConvertedSheet[] Convert(NamedComposedSheet[] sheets)
    {
        Ensure.NotNull(sheets);
        var converted = new NamedConvertedSheet[sheets.Length];
        ExtractionWork.For(0, sheets.Length, index =>
            converted[index] = new NamedConvertedSheet(sheets[index].Name, SheetConversion.Convert(sheets[index].Sheet)));
        return converted;
    }
}
