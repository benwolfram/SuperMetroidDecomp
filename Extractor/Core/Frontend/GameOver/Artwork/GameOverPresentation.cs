using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Frontend.GameOver.Artwork;

/// <summary>
/// Immutable game-over screen anchors the game binds (#1616); the Baby's colourings are shades the extractor pre-colours (#1512).
/// The page is a picture the extractor composes once (#1467); the actors are drawn from the extracted game-over sheet, whose
/// compositions, page layout and colourings belong to the extractor that reads the extracted presentation
/// (#1463). Menu control, answer semantics, music and the Baby sequence are the game's own.
/// </summary>
public sealed partial class GameOverPresentation
{
    /// <summary>Retains the screen anchors and cursor duration; the page's composition is the extractor's, which pictures the page (#1467).</summary>
    /// <param name="placements">The validated anchors and cursor duration.</param>
    internal GameOverPresentation(GameOverPlacements placements)
    {
        BabyAnchor = placements.BabyAnchor;
        CursorX = placements.CursorX;
        YesCursorY = placements.YesCursorY;
        NoCursorY = placements.NoCursorY;
        CursorFrameDuration = placements.CursorFrameDuration;
    }

    /// <summary>Shared drawing origin of the Baby and egg compositions on the screen, in pixels.</summary>
    public Offset16<ScreenPixels> BabyAnchor { get; }
    /// <summary>The missile cursor's horizontal place on the screen, in pixels, shared by both answers.</summary>
    public int CursorX { get; }
    /// <summary>The missile cursor's vertical place on the screen for the Yes answer, in pixels.</summary>
    public int YesCursorY { get; }
    /// <summary>The missile cursor's vertical place on the screen for the No answer, in pixels.</summary>
    public int NoCursorY { get; }
    /// <summary>Menu updates per frame of the looping missile cursor, at least one.</summary>
    public int CursorFrameDuration { get; }
}
