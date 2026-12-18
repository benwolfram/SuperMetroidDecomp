using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Frontend.Options.Artwork;

/// <summary>The primary-page cells of one row of a language's label, which the menu recolours to show the chosen language (#2560).</summary>
/// <param name="Cells">The row's page cells.</param>
/// <param name="Language">The language whose label the row holds.</param>
internal sealed partial record GameOptionsLanguageCells(int[] Cells, TextLanguage Language);
