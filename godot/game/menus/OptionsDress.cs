using Godot;

namespace Game.Menus;

/// <summary>
/// What the options menu's CONFIGURATION page is drawn with (<see cref="PauseOptionsLook"/>), the pause screen's own
/// wherever it shows, so that it looks the same from the title as in game: the pieces the pause screen's pictures are cut
/// into, its letterings as fonts' data files (its rows', the equipment page's labels', and its headings', the equipment
/// page's boxes'), and the colour behind its pages.
/// </summary>
public sealed record OptionsDress(OptionsPageData Pictures, string RowsLettering, string HeadingsLettering, Color Backdrop);
