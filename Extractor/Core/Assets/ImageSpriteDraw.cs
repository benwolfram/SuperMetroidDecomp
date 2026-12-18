namespace SuperMetroid.Core.Assets;

/// <summary>
/// A sprite draw of a finished, pre-coloured image: one frame of a sheet placed at an origin and mirrored about it. Its
/// colours come from the image, under the shading its owner names (#1392, #1512), and a gameplay draw sits whole at its
/// frame's depth among the room's layers (#1514). Every draw a frame shows is one; a draw shown in Samus's colours is
/// made one when the frame publishes, in the shading her colours show then (#2505).
/// </summary>
public sealed partial record ImageSpriteDraw : SpriteDraw
{
    /// <summary>Places a sheet frame.</summary>
    /// <param name="source">The actor or display element shown.</param>
    /// <param name="image">The sheet frame shown.</param>
    /// <param name="origin">Where on the screen the frame's origin lands; left of or above the screen is negative.</param>
    /// <param name="mirror">Mirrors the frame about its origin.</param>
    public ImageSpriteDraw(SpriteSource source, SpriteSheetFrame image, Offset16<ScreenPixels> origin, SpriteMirror mirror)
        : base(source, origin)
    {
        Image = Ensure.NotNull(image);
        Mirror = mirror;
    }

    /// <summary>The sheet frame shown.</summary>
    public SpriteSheetFrame Image { get; }

    /// <summary>Mirrors the frame about its origin.</summary>
    public SpriteMirror Mirror { get; }
}
