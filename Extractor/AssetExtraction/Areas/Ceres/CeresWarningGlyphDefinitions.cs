namespace SuperMetroid.AssetExtraction.Areas.Ceres;

/// <summary>
/// The document that holds the Ceres escape warning pages (#1466), and where the warning's characters begin among the
/// room's characters. The pages' entries are the original's packed tile placements, so the document is cartridge data (#1638):
/// extraction composes the pages' pictures from it, the assets hold those pictures, and gameplay writes them by page.
/// </summary>
internal static partial class CeresWarningGlyphDefinitions
{
    /// <summary>$A6:C4D9: the warning text's characters begin at character $182, where its Latin letters start.</summary>
    internal const int WarningFirstCharacter = 386;
}
