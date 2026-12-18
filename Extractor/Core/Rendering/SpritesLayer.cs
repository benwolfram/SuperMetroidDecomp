using SuperMetroid.Core.Assets;
using System.Collections.Immutable;

namespace SuperMetroid.Core.Rendering;

/// <summary>
/// A layer of sprites (#1514): the sprite draws a screen shows at this place in its layer order, over the layers behind it,
/// the frontmost draw's pixel showing where its draws overlap. Which sprites belong to which layer is the screen's
/// decision: a screen showing its stars behind a planet and its debris in front of it publishes two sprite layers, one on
/// each side of the planet. Every draw is drawn whole at the layer's place; no part of a draw is placed among the layers
/// on its own.
/// </summary>
public sealed partial record SpritesLayer : DisplayLayer
{
    /// <summary>The draws, frontmost first.</summary>
    public ImmutableArray<ImageSpriteDraw> Draws { get; }

    /// <summary>How the sprites show over the layers behind them.</summary>
    public SpriteBlend Blend { get; }

    /// <summary>The colour added to each of the layer's sprite pixels that take part in blends, or null for none.</summary>
    public ShownColour? Tint { get; }

    /// <summary>Whether <paramref name="other"/> shows the same draws, in the same order, blended and tinted alike.</summary>
    /// <param name="other">The layer compared, or null.</param>
    /// <returns>True when both layers show equal draws the same way.</returns>
    public bool Equals(SpritesLayer? other) => other is not null && Blend == other.Blend && Tint == other.Tint
        && Draws.AsSpan().SequenceEqual(other.Draws.AsSpan());

    /// <summary>A hash of the blend, the tint and the number of draws, consistent with <see cref="Equals(SpritesLayer)"/>.</summary>
    /// <returns>The hash.</returns>
    public override int GetHashCode() => HashCode.Combine(Blend, Tint, Draws.Length);
}
