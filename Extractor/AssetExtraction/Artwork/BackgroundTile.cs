using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// One placed background tile (#1403, #1422): which of a layer's tiles it shows, under which of the tile's colour
/// variants, mirrored and prioritised as the cartridge's tilemaps lay it out. Only the extractor reads these (#1467): it
/// composes the rooms', the HUD's, room effects', bosses' and the frontend screens' tilemaps into extracted pictures.
/// </summary>
/// <param name="Tile">The tile shown, by its place in the layer's tile set.</param>
/// <param name="ColourVariant">Which of the tile's pre-coloured variants the tile shows.</param>
/// <param name="FlipHorizontally">Whether the tile is mirrored left to right.</param>
/// <param name="FlipVertically">Whether the tile is mirrored top to bottom.</param>
/// <param name="HighPriority">Whether the tile is in the layer's upper priority tier.</param>
public readonly partial record struct BackgroundTile(int Tile, int ColourVariant, bool FlipHorizontally, bool FlipVertically, bool HighPriority)
{
    /// <summary>The tiles a layer's tile set holds: a placement shows one of them.</summary>
    public const int TileCount = 1024;

    /// <summary>The pre-coloured variants of each tile a placement can select.</summary>
    public const int ColourVariants = 8;

    /// <summary>Places <paramref name="tile"/> under <paramref name="colourVariant"/>, mirrored by <paramref name="flip"/>.</summary>
    /// <param name="tile">The tile shown, 0 through one less than <see cref="TileCount"/>.</param>
    /// <param name="colourVariant">The colour variant, 0 through one less than <see cref="ColourVariants"/>.</param>
    /// <param name="highPriority">Whether the tile is in the layer's upper priority tier.</param>
    /// <param name="flip">The mirroring the tile is drawn with.</param>
    public BackgroundTile(int tile, int colourVariant, bool highPriority, PictureFlip flip = PictureFlip.None)
        : this(tile, colourVariant, (flip & PictureFlip.Horizontal) != PictureFlip.None, (flip & PictureFlip.Vertical) != PictureFlip.None, highPriority)
    {
    }

    /// <summary>The tile shown, 0 through one less than <see cref="TileCount"/>.</summary>
    public int Tile
    {
        get;
        init => field = Ensure.BetweenInclusive(0, TileCount - 1, value);
    } = Ensure.BetweenInclusive(0, TileCount - 1, Tile);

    /// <summary>The colour variant, 0 through one less than <see cref="ColourVariants"/>.</summary>
    public int ColourVariant
    {
        get;
        init => field = Ensure.BetweenInclusive(0, ColourVariants - 1, value);
    } = Ensure.BetweenInclusive(0, ColourVariants - 1, ColourVariant);

    /// <summary>The mirroring the tile is drawn with; documents store its two axes.</summary>
    public PictureFlip Flip => (FlipHorizontally ? PictureFlip.Horizontal : PictureFlip.None) | (FlipVertically ? PictureFlip.Vertical : PictureFlip.None);
}
