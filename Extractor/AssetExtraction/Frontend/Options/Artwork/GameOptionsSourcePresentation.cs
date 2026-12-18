using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.Core.Frontend.Options;
using SuperMetroid.Core.Frontend.Options.Artwork;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Map;

namespace SuperMetroid.AssetExtraction.Frontend.Options.Artwork;

/// <summary>
/// The options screen as the extractor reads it (#1463, #1638): the anchors (<see cref="Presentation"/>), which the game is
/// given, and the pages, labels, highlight regions and the heading and cursor compositions the options sheets are composed
/// from, which the game never receives (#1616).
/// </summary>
public sealed partial class GameOptionsSourcePresentation
{
    /// <summary>Each menu layout's heading sprite.</summary>
    internal readonly Dictionary<GameOptionsPage, SpriteComposition> headingSprites;

    /// <summary>The missile cursor's sprite by animation frame.</summary>
    internal readonly Dictionary<MenuMissileFrame, SpriteComposition> cursorSprites;

    /// <summary>The tiles of each options page.</summary>
    private readonly Dictionary<GameOptionsScreen, BackgroundTile[]> pages;

    /// <summary>The common backdrop page.</summary>
    private readonly BackgroundTile[] background;

    /// <summary>The controller-button glyphs, keyed by every assignable button.</summary>
    internal readonly Dictionary<ControllerButton, BackgroundTile[]> controllerLabels;

    /// <summary>The controller-label anchors, one per action.</summary>
    internal readonly Dictionary<ControllerAction, Position16<CharacterCells>> controllerLabelAnchors;

    /// <summary>The primary page's language highlight regions.</summary>
    private readonly GameOptionsLanguageCells[] languageRegions;

    /// <summary>The special-setting choice cells, keyed by toggle.</summary>
    private readonly Dictionary<GameOptionsToggle, GameOptionsToggleCells> specialToggles;

    /// <summary>The heading and cursor anchors and the cursor's timing the game binds.</summary>
    public GameOptionsPresentation Presentation { get; }

    /// <summary>OBJ palette index 0-7 the missile cursor and menu-heading compositions are composed in.</summary>
    public int CursorPalette { get; }

    /// <summary>Retains the layout, the pages and labels, the recoloured cells, the colour sets and the compositions.</summary>
    internal GameOptionsSourcePresentation(GameOptionsPresentation presentation, int cursorPalette, Dictionary<GameOptionsScreen, BackgroundTile[]> pages,
        BackgroundTile[] background, Dictionary<ControllerButton, BackgroundTile[]> controllerLabels,
        Dictionary<ControllerAction, Position16<CharacterCells>> controllerLabelAnchors, GameOptionsLanguageCells[] languageRegions,
        Dictionary<GameOptionsToggle, GameOptionsToggleCells> specialToggles, int selectedPalette, int unselectedPalette,
        Dictionary<GameOptionsPage, SpriteComposition> headingSprites, Dictionary<MenuMissileFrame, SpriteComposition> cursorSprites)
    {
        Presentation = presentation;
        CursorPalette = cursorPalette;
        this.pages = pages;
        this.background = background;
        this.controllerLabels = controllerLabels;
        this.controllerLabelAnchors = controllerLabelAnchors;
        this.languageRegions = languageRegions;
        this.specialToggles = specialToggles;
        SelectedPalette = selectedPalette;
        UnselectedPalette = unselectedPalette;
        this.headingSprites = headingSprites;
        this.cursorSprites = cursorSprites;
    }

    /// <summary>BG palette index 0-7 applied to the currently chosen language and special-toggle text regions.</summary>
    public int SelectedPalette { get; }
    /// <summary>BG palette index 0-7 applied to the other language and toggle choices; differs from <see cref="SelectedPalette"/>.</summary>
    public int UnselectedPalette { get; }

    /// <summary>Returns an independent mutable copy of one foreground page.</summary>
    internal BackgroundTile[] CreatePage(GameOptionsScreen tilemap) => (BackgroundTile[])pages[tilemap].Clone();

    /// <summary>Recolors English and Japanese text regions according to the selected language.</summary>
    internal void ApplyLanguage(Span<BackgroundTile> primaryPage, TextLanguage language)
    {
        foreach (GameOptionsLanguageCells region in languageRegions)
            ApplyPalette(primaryPage, region.Cells, language == region.Language ? SelectedPalette : UnselectedPalette);
    }

    /// <summary>The primary-page cells of both language labels, every row the cartridge recolours to show the language.</summary>
    private int[] LanguageCells() => [.. languageRegions.SelectMany(region => region.Cells)];

    /// <summary>Writes the selected button glyph into one controller action's two-row label area.</summary>
    internal void ApplyControllerLabel(Span<BackgroundTile> page, ControllerAction action, ControllerButton button)
    {
        if (!controllerLabelAnchors.ContainsKey(action))
            throw new ArgumentOutOfRangeException(nameof(action), action, "Not an assignable action.");
        BackgroundTile[] cells = Ensure.Listed(controllerLabels, button);
        foreach (GameOptionsLabelCell cell in ControllerLabelCells(action))
            page[cell.PageCell] = cells[cell.GlyphCell];
    }

    /// <summary>Each page cell of controller action <paramref name="action"/>'s label, with its place in the label's glyph.</summary>
    private IEnumerable<GameOptionsLabelCell> ControllerLabelCells(ControllerAction action)
    {
        Position16<CharacterCells> anchor = Ensure.Listed(controllerLabelAnchors, action);
        for (int row = 0; row < GameOptionsPageDefinitions.ControllerLabelHeight; row++)
        for (int column = 0; column < GameOptionsPageDefinitions.ControllerLabelWidth; column++)
            yield return new GameOptionsLabelCell((anchor.Y + row) * GameOptionsPageDefinitions.MenuTilemapWidth + anchor.X + column,
                row * GameOptionsPageDefinitions.ControllerLabelWidth + column);
    }

    /// <summary>Recolors the enabled and disabled labels for one special setting.</summary>
    internal void ApplySpecialToggle(Span<BackgroundTile> page, GameOptionsToggle name, bool enabled)
    {
        ApplyPalette(page, ToggleChoiceCells(name, GameOptionsToggleState.Enabled), enabled ? SelectedPalette : UnselectedPalette);
        ApplyPalette(page, ToggleChoiceCells(name, GameOptionsToggleState.Disabled), enabled ? UnselectedPalette : SelectedPalette);
    }

    /// <summary>The page cells of <paramref name="name"/>'s <paramref name="state"/> choice.</summary>
    private int[] ToggleChoiceCells(GameOptionsToggle name, GameOptionsToggleState state) =>
        state == GameOptionsToggleState.Enabled ? specialToggles[name].EnabledCells : specialToggles[name].DisabledCells;

    /// <summary>Changes only the colour variant of selected tilemap cells, preserving their artwork and mirroring.</summary>
    private static void ApplyPalette(Span<BackgroundTile> page, IEnumerable<int> cells, int palette)
    {
        foreach (int cell in cells)
            page[cell] = page[cell] with { ColourVariant = palette };
    }

    /// <summary>
    /// Every picture of the options screen the menus' sheet holds (#1467): the backdrop page; each page less its dynamic
    /// cells; both language labels as the primary page shows them with either language selected, composed whole (#1780);
    /// each action's label naming each assignable button; and each toggle's two choices on each special page with either
    /// selected.
    /// </summary>
    internal IEnumerable<ScreenPictureSubject> Subjects()
    {
        int width = GameOptionsPageDefinitions.MenuTilemapWidth;
        yield return ScreenPictureSubject.Page(GameOptionsNames.BackgroundFrame, background, width);
        foreach (GameOptionsScreen tilemap in GameOptionsPresentationFormat.Tilemaps)
            yield return ScreenPictureSubject.Page(GameOptionsNames.PageFrame(tilemap), pages[tilemap], width, DynamicCells(tilemap));
        foreach (TextLanguage language in TextLanguageKeys.InListedOrder)
        {
            BackgroundTile[] primary = CreatePage(GameOptionsScreen.Primary);
            ApplyLanguage(primary, language);
            yield return ScreenPictureSubject.Cells(GameOptionsNames.LanguageFrame(language), primary, width, LanguageCells());
        }
        foreach (ControllerAction action in GameOptionsPageRows.ControllerActions)
        {
            int[] cells = [.. ControllerLabelCells(action).Select(cell => cell.PageCell)];
            foreach (ControllerButton button in GameOptionsPresentationDefinitions.ControllerLabelButtons)
            {
                BackgroundTile[] controller = CreatePage(GameOptionsScreen.Settings(GameOptionsPage.Controller, TextLanguage.English));
                ApplyControllerLabel(controller, action, button);
                yield return ScreenPictureSubject.Cells(GameOptionsNames.ControllerLabelFrame(action, button),
                    controller, width, cells);
            }
        }
        foreach (GameOptionsScreen special in TextLanguageKeys.InListedOrder.Select(language => GameOptionsScreen.Settings(GameOptionsPage.Special, language)))
        foreach (GameOptionsToggle toggle in GameOptionsPresentationFormat.Toggles)
        foreach (bool enabled in new[] { false, true })
        {
            BackgroundTile[] page = CreatePage(special);
            ApplySpecialToggle(page, toggle, enabled);
            int[] cells = [.. ToggleChoiceCells(toggle, GameOptionsToggleState.Enabled), .. ToggleChoiceCells(toggle, GameOptionsToggleState.Disabled)];
            yield return ScreenPictureSubject.Cells(GameOptionsNames.ToggleFrame(special, toggle, enabled), page, width, cells);
        }
    }

    /// <summary>
    /// The name of every picture of the options screen the menus' sheet holds (#1467), in <see cref="Subjects"/> order: the
    /// names alone (#1638).
    /// </summary>
    internal static IEnumerable<string> SubjectNames()
    {
        yield return GameOptionsNames.BackgroundFrame;
        foreach (GameOptionsScreen tilemap in GameOptionsPresentationFormat.Tilemaps)
            yield return GameOptionsNames.PageFrame(tilemap);
        foreach (TextLanguage language in TextLanguageKeys.InListedOrder)
            yield return GameOptionsNames.LanguageFrame(language);
        for (int action = 0; action < GameOptionsPageRows.ControllerActions.Count; action++)
            foreach (ControllerButton button in GameOptionsPresentationDefinitions.ControllerLabelButtons)
                yield return GameOptionsNames.ControllerLabelFrame(GameOptionsPageRows.ControllerActions[action], button);
        foreach (GameOptionsScreen special in TextLanguageKeys.InListedOrder.Select(language => GameOptionsScreen.Settings(GameOptionsPage.Special, language)))
        foreach (GameOptionsToggle toggle in GameOptionsPresentationFormat.Toggles)
        foreach (bool enabled in new[] { false, true })
            yield return GameOptionsNames.ToggleFrame(special, toggle, enabled);
    }

    /// <summary>The cells of <paramref name="tilemap"/> its pictures over it show instead of the page's own picture.</summary>
    private IEnumerable<int> DynamicCells(GameOptionsScreen tilemap) => tilemap.Page switch
    {
        GameOptionsPage.Primary => LanguageCells(),
        GameOptionsPage.Controller =>
            GameOptionsPageRows.ControllerActions.SelectMany(action => ControllerLabelCells(action).Select(cell => cell.PageCell)),
        GameOptionsPage.Special => GameOptionsPresentationFormat.Toggles.SelectMany(toggle =>
            ToggleChoiceCells(toggle, GameOptionsToggleState.Enabled).Concat(ToggleChoiceCells(toggle, GameOptionsToggleState.Disabled))),
        _ => throw new ArgumentOutOfRangeException(nameof(tilemap), tilemap, "Undefined options page."),
    };

}
