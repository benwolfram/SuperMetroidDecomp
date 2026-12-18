using static SuperMetroid.AssetExtraction.Areas.Ceres.CeresWarningTextPageDefinitions;

namespace SuperMetroid.AssetExtraction.Areas.Ceres;

/// <summary>
/// The extracted characters each Ceres warning page shows (#1406, #1463, #1513): consecutive full pages of the extracted
/// warning text from its first byte, the last a half page.
/// </summary>
internal static partial class CeresWarningTextPages
{
    /// <summary>The byte of the extracted warning text warning page <paramref name="page"/> starts at.</summary>
    internal static int ByteOffset(int page) => page * PageCharacters * CharacterBytes;

    /// <summary>The bytes warning page <paramref name="page"/> shows: a full page, or half of one for the last.</summary>
    internal static int ByteCount(int page) =>
        (page == PageCount - 1 ? PageCharacters / 2 : PageCharacters) * CharacterBytes;
}
