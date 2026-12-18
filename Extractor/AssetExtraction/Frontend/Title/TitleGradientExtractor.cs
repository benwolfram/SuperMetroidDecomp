using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Title.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rendering;
using SuperMetroid.Core.Spatial;
using System.Collections.Immutable;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Frontend.Title;

/// <summary>Decodes the title screen's gradient.</summary>
internal static partial class TitleGradientExtractor
{
    /// <summary>The title's HDMA gradient for each of its sixteen zoom ranges, from no zoom up.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static TitleGradientPresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var variants = new ScreenGradient[TitleGradientFormat.VariantCount];
        for (int variant = 0; variant < variants.Length; variant++)
            variants[variant] = TitleGradientDecoder.Decode(bus, checked((ushort)(variant * TitleGradientFormat.ZoomRangeWidth.TwoHundredFiftySixths)));
        // The first gradient, the no-zoom range's, is also the one the floor shows at its own size.
        return new TitleGradientPresentation(variants, ownSize: variants[0]);
    }
}
