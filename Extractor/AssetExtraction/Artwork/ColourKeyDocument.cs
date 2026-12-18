using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>A colour key in an extracted sheet manifest (#1633): a colour the image's pixels hold and its recolour region.</summary>
public sealed partial record ColourKeyDocument
{
    /// <summary>The colour, as <c>#rrggbb</c>.</summary>
    public required string Colour { get; init; }

    /// <summary>The recolour region among the image's pixels of that colour (<see cref="ColourKey.Region"/>).</summary>
    public required int Region { get; init; }

    /// <summary>The manifest entry of <paramref name="key"/>.</summary>
    internal static ColourKeyDocument Of(ColourKey key) => new() { Colour = ColourText.Format(key.Colour), Region = key.Region };
}
