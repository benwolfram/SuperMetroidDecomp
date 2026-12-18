using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.GameOver;
using SuperMetroid.Core.Frontend.GameOver.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Map;

namespace SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork;

/// <summary>
/// The game-over screen as the extractor reads it (#1463, #1616, #1638): the page's tiles the menus' picture of the page is
/// composed from (#1467), the Baby, egg and cursor compositions and palette selectors the game-over sheet is composed from,
/// and the layout (<see cref="Presentation"/>), which the game is given.
/// </summary>
public sealed partial class GameOverSourcePresentation
{
    /// <summary>The page's tiles, row by row, which the menus' picture of the page is composed from (#1467).</summary>
    internal readonly BackgroundTile[] page;

    /// <summary>Each Baby frame's composition.</summary>
    internal readonly Dictionary<GameOverBabyFrame, SpriteComposition> babySprites;

    /// <summary>The egg's composition.</summary>
    internal readonly SpriteComposition eggSprite;

    /// <summary>The missile cursor's composition by animation frame.</summary>
    internal readonly Dictionary<MenuMissileFrame, SpriteComposition> cursorSprites;

    /// <summary>Retains the layout, the page, the Baby's colourings, the compositions and their palette selectors.</summary>
    internal GameOverSourcePresentation(GameOverPresentation presentation, BackgroundTile[] tilemap, GameOverBabyPaint babyPaint,
        Dictionary<GameOverBabyFrame, SpriteComposition> babySprites, SpriteComposition eggSprite, Dictionary<MenuMissileFrame, SpriteComposition> cursorSprites,
        int babyPalette, int eggPalette, int cursorPalette)
    {
        Presentation = presentation;
        BabyPaint = babyPaint;
        BabyPaletteIndex = babyPalette;
        EggPaletteIndex = eggPalette;
        CursorPaletteIndex = cursorPalette;
        page = tilemap;
        this.babySprites = babySprites;
        this.eggSprite = eggSprite;
        this.cursorSprites = cursorSprites;
    }

    /// <summary>What the game binds of the presentation: the Baby's and the cursor's anchors and the cursor's frame duration.</summary>
    public GameOverPresentation Presentation { get; }

    /// <summary>The Baby's idle and crying colours, which the extractor pre-colours the Baby's shades in (#1512).</summary>
    internal GameOverBabyPaint BabyPaint { get; }

    /// <summary>Sprite palette selector 0-7 the Baby composition is composed in.</summary>
    public int BabyPaletteIndex { get; }

    /// <summary>OBJ palette selector 0-7 the egg composition is composed in.</summary>
    public int EggPaletteIndex { get; }

    /// <summary>OBJ palette selector 0-7 all four missile-cursor frames are composed in.</summary>
    public int CursorPaletteIndex { get; }

    /// <summary>The menus' picture of the page: every cell of the page, named for the game to place (#1467).</summary>
    internal ScreenPictureSubject PageSubject() =>
        ScreenPictureSubject.Page(GameOverPresentationDefinitions.PageFrame, page, GameOverPageDefinitions.TilemapWidth);
}
