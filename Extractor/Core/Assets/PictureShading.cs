using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace SuperMetroid.Core.Assets;

/// <summary>
/// How a draw's picture is coloured (#1512, #1633): its own colours, with the shades its owner names laid over them in
/// order, then the fades between shadings it shows (#2215), then each colour effect applied in order, then the shades laid over the effects, whose colours are written over
/// what the effects show. A shade names the pixels it recolours by their colour key, the colour they hold with their
/// recolour region. A shading names shades and effects; it never selects a colour for a pixel or blends one.
/// </summary>
public sealed partial record PictureShading
{
    /// <summary>Keeps a draw's shades and effects.</summary>
    /// <param name="shades">The extracted shades laid over the standard colours, in order; a later one wins where they overlap.</param>
    /// <param name="effects">The colour effects applied after the shades, in order.</param>
    public PictureShading(ImmutableArray<PictureShade> shades, ImmutableArray<ColourEffect> effects)
        : this(shades, effects, [])
    {
    }

    /// <summary>Keeps a draw's shades, effects and the shades laid over its effects.</summary>
    /// <param name="shades">The extracted shades laid over the standard colours, in order; a later one wins where they overlap.</param>
    /// <param name="effects">The colour effects applied after the shades, in order.</param>
    /// <param name="overEffects">The extracted shades laid over what the effects show, in order.</param>
    public PictureShading(ImmutableArray<PictureShade> shades, ImmutableArray<ColourEffect> effects, ImmutableArray<PictureShade> overEffects)
        : this(shades, [], effects, overEffects)
    {
    }

    /// <summary>Keeps a draw's shades, the fades shown over them, its effects and the shades laid over its effects.</summary>
    /// <param name="shades">The extracted shades laid over the standard colours, in order; a later one wins where they overlap.</param>
    /// <param name="fades">The fades shown over the shades, in order (#2215).</param>
    /// <param name="effects">The colour effects applied after the fades, in order.</param>
    /// <param name="overEffects">The extracted shades laid over what the effects show, in order.</param>
    public PictureShading(ImmutableArray<PictureShade> shades, ImmutableArray<PictureShadeFade> fades, ImmutableArray<ColourEffect> effects,
        ImmutableArray<PictureShade> overEffects)
    {
        Shades = shades.IsDefault ? [] : shades;
        Fades = fades.IsDefault ? [] : fades;
        Effects = effects.IsDefault ? [] : effects;
        OverEffects = overEffects.IsDefault ? [] : overEffects;
    }

    /// <summary>The picture's standard colours, with no shade or effect.</summary>
    public static PictureShading Standard { get; } = new([], []);

    /// <summary>The picture under one shade.</summary>
    public static PictureShading Shaded(PictureShade shade) => new([shade], []);

    /// <summary>The extracted shades laid over the standard colours, in order.</summary>
    public ImmutableArray<PictureShade> Shades { get; }

    /// <summary>The fades shown over the shades, in order (#2215).</summary>
    internal ImmutableArray<PictureShadeFade> Fades { get; }

    /// <summary>The colour effects applied after the fades, in order.</summary>
    public ImmutableArray<ColourEffect> Effects { get; }

    /// <summary>The extracted shades laid over what the effects show, in order.</summary>
    internal ImmutableArray<PictureShade> OverEffects { get; }

    /// <summary>Whether both name the same shades and effects in the same order, so show a picture alike.</summary>
    public bool Equals(PictureShading? other) =>
        other is not null && Shades.SequenceEqual(other.Shades) && Fades.SequenceEqual(other.Fades) && Effects.SequenceEqual(other.Effects)
        && OverEffects.SequenceEqual(other.OverEffects);

    /// <summary>Hashes the shades and effects <see cref="Equals(PictureShading)"/> compares.</summary>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (PictureShade shade in Shades)
            hash.Add(shade);
        foreach (PictureShadeFade fade in Fades)
            hash.Add(fade);
        foreach (ColourEffect effect in Effects)
            hash.Add(effect);
        foreach (PictureShade shade in OverEffects)
            hash.Add(shade);
        return hash.ToHashCode();
    }
}
