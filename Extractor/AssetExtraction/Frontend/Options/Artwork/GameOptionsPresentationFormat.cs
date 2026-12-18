using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core.Frontend.Options.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Options;

namespace SuperMetroid.AssetExtraction.Frontend.Options.Artwork;

/// <summary>File identity, schema names and page geometry of the extracted <c>options-menu.json</c>.</summary>
public static partial class GameOptionsPresentationFormat
{
    /// <summary>The foreground option pages in document order (#2567): primary, then English and Japanese controller and special pages.</summary>
    public static IReadOnlyList<GameOptionsScreen> Tilemaps { get; } = GameOptionsScreen.All;
    /// <summary>The two special settings in document order (#2567), icon cancel then moonwalk.</summary>
    public static IReadOnlyList<GameOptionsToggle> Toggles { get; } = Ensure.EveryMemberOnce<GameOptionsToggle>(
    [
        GameOptionsToggle.IconCancel,
        GameOptionsToggle.Moonwalk,
    ]);
    /// <summary>The three menu layouts headings and cursors are anchored by, in primary, controller and special order (#2567).</summary>
    internal static IReadOnlyList<GameOptionsPage> MenuPages { get; } = Ensure.EveryMemberOnce<GameOptionsPage>(
    [
        GameOptionsPage.Primary,
        GameOptionsPage.Controller,
        GameOptionsPage.Special,
    ]);

}
