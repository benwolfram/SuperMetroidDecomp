using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;
namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// One authored piece of a sprite: a small or large square of characters from the sprite's character sheet, placed
/// relative to the sprite's origin. It becomes a <see cref="SpriteFramePart"/> once the artwork it reads and the
/// screen's sprite sizes are known.
/// </summary>
/// <param name="Offset">Top-left corner relative to the sprite origin: X from <see cref="MinimumX"/> through
/// <see cref="MaximumX"/> and Y from <see cref="MinimumY"/> through <see cref="MaximumY"/> pixels.</param>
/// <param name="Large">Whether the piece draws at its screen's large sprite size instead of the small one.</param>
/// <param name="Character">The piece's first character on the sheet, 0 through <see cref="MaximumCharacter"/>; a
/// larger piece reads the sixteen-wide grid from it.</param>
/// <param name="Flip">The piece's own mirroring.</param>
/// <param name="Palette">The piece's palette row, 0 through <see cref="MaximumPalette"/>.</param>
/// <param name="Depth">Where the piece draws among the room's layers.</param>
public readonly partial record struct SpritePart(
    Offset16<ScreenPixels> Offset,
    bool Large,
    int Character,
    PictureFlip Flip,
    int Palette,
    ActorDepth Depth)
{
    /// <summary>The furthest left a piece may start, in pixels from the sprite origin.</summary>
    public const int MinimumX = -256;
    /// <summary>The furthest right a piece may start, in pixels from the sprite origin.</summary>
    public const int MaximumX = 255;
    /// <summary>The furthest up a piece may start, in pixels from the sprite origin.</summary>
    public const int MinimumY = -128;
    /// <summary>The furthest down a piece may start, in pixels from the sprite origin.</summary>
    public const int MaximumY = 127;
    /// <summary>The last character a sprite's character sheet holds.</summary>
    public const int MaximumCharacter = 511;
    /// <summary>The last of the eight sprite palette rows.</summary>
    public const int MaximumPalette = 7;
    /// <summary>A validated piece.</summary>
    /// <param name="offset">Top-left corner relative to the sprite origin: X from <see cref="MinimumX"/> through
    /// <see cref="MaximumX"/> and Y from <see cref="MinimumY"/> through <see cref="MaximumY"/> pixels.</param>
    /// <param name="large">Whether the piece draws at the screen's large sprite size.</param>
    /// <param name="character">First character on the sheet, 0 through <see cref="MaximumCharacter"/>.</param>
    /// <param name="palette">Palette row, 0 through <see cref="MaximumPalette"/>.</param>
    /// <param name="depth">Where the piece draws among the room's layers.</param>
    /// <param name="flip">The piece's own mirroring.</param>
    /// <exception cref="ArgumentOutOfRangeException">A field is outside its range.</exception>
    public static SpritePart Create(Offset16<ScreenPixels> offset, bool large, int character, int palette, ActorDepth depth,
        PictureFlip flip = PictureFlip.None)
    {
        Ensure.BetweenInclusive(MinimumX, MaximumX, offset.X);
        Ensure.BetweenInclusive(MinimumY, MaximumY, offset.Y);
        Ensure.BetweenInclusive(0, MaximumCharacter, character);
        Ensure.BetweenInclusive(0, MaximumPalette, palette);
        if (!Enum.IsDefined(depth))
            throw new ArgumentOutOfRangeException(nameof(depth));
        if ((flip & ~(PictureFlip.Horizontal | PictureFlip.Vertical)) != PictureFlip.None)
            throw new ArgumentOutOfRangeException(nameof(flip));
        return new(offset, large, character, flip, palette, depth);
    }

    /// <summary>A single small piece at the sprite origin.</summary>
    /// <param name="character">The piece's character on the sheet, 0 through <see cref="MaximumCharacter"/>.</param>
    /// <param name="palette">Palette row, 0 through <see cref="MaximumPalette"/>.</param>
    /// <param name="depth">Where the piece draws among the room's layers.</param>
    /// <param name="flip">The piece's own mirroring.</param>
    /// <exception cref="ArgumentOutOfRangeException">A field is outside its range.</exception>
    public static SpritePart Single(int character, int palette, ActorDepth depth, PictureFlip flip = PictureFlip.None) =>
        Create(Offset16<ScreenPixels>.Zero, false, character, palette, depth, flip);

    /// <summary>
    /// The piece mirrored top to bottom about the sprite's origin (#2557): its rows start as far below the origin as they
    /// ended above it, and its own vertical mirroring is reversed.
    /// </summary>
    /// <param name="height">The piece's height in pixels at its screen's sprite size.</param>
    public SpritePart MirroredVertically(int height) =>
        this with { Offset = new(Offset.X, -Offset.Y - height), Flip = Flip ^ PictureFlip.Vertical };

    /// <summary>Whether the piece's pixels are drawn in reverse horizontal order.</summary>
    public bool FlipsHorizontally => (Flip & PictureFlip.Horizontal) != PictureFlip.None;

    /// <summary>Whether the piece's rows are drawn in reverse vertical order.</summary>
    public bool FlipsVertically => (Flip & PictureFlip.Vertical) != PictureFlip.None;

    /// <summary>
    /// The piece as a whole-frame part over artwork whose character 0 is sheet character <paramref name="firstCharacter"/>,
    /// on a screen whose sprites draw at <paramref name="sizes"/>.
    /// </summary>
    /// <param name="firstCharacter">The sheet character the bound artwork starts at.</param>
    /// <param name="sizes">The screen's small and large sprite sizes.</param>
    /// <param name="inheritPalette">Whether the part takes the draw's palette instead of its own.</param>
    public SpriteFramePart ToFramePart(int firstCharacter, ScreenObjectSizes sizes, bool inheritPalette = false) =>
        new(Offset, Large ? sizes.Large : sizes.Small, Character - firstCharacter, Flip,
            inheritPalette ? null : Palette, Depth);
}
