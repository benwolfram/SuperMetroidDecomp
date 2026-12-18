using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// One colour an extracted shade shows (#1633): the pixels of <see cref="Colour"/> in recolour region <see cref="Region"/>
/// show <see cref="Shows"/>.
/// </summary>
public sealed partial record ColourSubstitutionDocument
{
    /// <summary>The colour the recoloured pixels hold, as <c>#rrggbb</c>.</summary>
    public required string Colour { get; init; }

    /// <summary>The recolour region among the image's pixels of that colour; absent for region zero.</summary>
    public int Region { get; init; }

    /// <summary>The colour they show, as <c>#rrggbb</c>.</summary>
    public required string Shows { get; init; }

    /// <summary>The manifest entry of <paramref name="substitution"/>.</summary>
    internal static ColourSubstitutionDocument Of(KeyedSubstitution substitution) => new()
    {
        Colour = ColourText.Format(substitution.Replaced.Colour),
        Region = substitution.Replaced.Region,
        Shows = ColourText.Format(substitution.Shown),
    };
}
