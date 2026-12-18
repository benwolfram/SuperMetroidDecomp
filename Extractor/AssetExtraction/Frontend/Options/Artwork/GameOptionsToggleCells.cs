namespace SuperMetroid.AssetExtraction.Frontend.Options.Artwork;

/// <summary>The special page's cells of a setting's two choices, which the menu recolours to show the setting.</summary>
/// <param name="EnabledCells">The cells of the setting's on choice.</param>
/// <param name="DisabledCells">The cells of the setting's off choice.</param>
internal sealed partial record GameOptionsToggleCells(int[] EnabledCells, int[] DisabledCells);
