using SuperMetroid.Core.Rendering;

namespace SuperMetroid.Core.Frontend.Title.Artwork;

/// <summary>
/// The title's editable gradients, one for each zoom range (<see cref="TitleGradientFormat.VariantCount"/>), each described by its stops (#1468).
/// The gradients contain no game-data locations, animation scripts, or gameplay state.
/// </summary>
public sealed partial class TitleGradientPresentation
{
    /// <summary>The independently authored gradients in order of their zoom ranges, from no zoom up.</summary>
    private readonly ScreenGradient[] variants;

    /// <summary>The gradient the floor shows at its own size, where the final zoom ends and the idle title screen stays.</summary>
    private readonly ScreenGradient ownSize;

    /// <summary>
    /// Retains the gradients the extractor validated: one for each of the <see cref="TitleGradientFormat.VariantCount"/> zoom
    /// ranges, which together reach the floor's own size, and the gradient the floor shows at its own size.
    /// </summary>
    /// <param name="variants">The gradients in order of their zoom ranges, from no zoom up.</param>
    /// <param name="ownSize">The gradient the floor shows at its own size.</param>
    /// <exception cref="ArgumentException">The gradients are not one for each zoom range.</exception>
    internal TitleGradientPresentation(ScreenGradient[] variants, ScreenGradient ownSize)
    {
        this.variants = Ensure.NotNull(variants).Length == TitleGradientFormat.VariantCount
            ? variants
            : throw new ArgumentException($"The title has {TitleGradientFormat.VariantCount} gradients, one for each zoom range, not {variants.Length}.", nameof(variants));
        this.ownSize = ownSize;
    }
}
