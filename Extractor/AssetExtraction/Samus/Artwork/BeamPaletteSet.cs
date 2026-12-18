using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus.Artwork;

/// <summary>The ordinary beam colours (#1596); selection and charge and Hyper animation stay in the game.</summary>
public sealed partial class BeamPaletteSet
{
    /// <summary>
    /// The selections with colours: the twelve retail combinations, then the Chainsaw beam's (Spazer, Plasma and Wave, $0D),
    /// whose palette the cartridge reads through the pointer table past its end (<see cref="BeamPaletteExtractor"/>).
    /// </summary>
    internal static IReadOnlyList<SamusBeamCombination> Selections { get; } =
        [.. BeamTileAtlasDefinitions.Equippable, SuperMetroid.Core.Samus.Projectiles.ChainsawBeamGraphicsDefinitions.Selection];

    /// <summary>Each selection's colours (<see cref="Selections"/>).</summary>
    private readonly IReadOnlyDictionary<SamusBeamCombination, RgbColor[]> palettes;

    /// <summary>Keeps each selection's colours.</summary>
    /// <exception cref="ArgumentException">A selection has no colours, or not sixteen.</exception>
    internal BeamPaletteSet(IReadOnlyDictionary<SamusBeamCombination, RgbColor[]> palettes)
    {
        Ensure.NotNull(palettes);
        if (palettes.Count != Selections.Count || Selections.Any(selection =>
                !palettes.TryGetValue(selection, out RgbColor[]? colours) || colours is null || colours.Length != BeamPaletteDefinitions.ColorCount))
            throw new ArgumentException($"Beam palettes need {BeamPaletteDefinitions.ColorCount} colours for each of {Selections.Count} selections.", nameof(palettes));
        this.palettes = palettes.ToDictionary(entry => entry.Key, entry => (RgbColor[])[.. entry.Value]);
    }

    /// <summary>One colour of <paramref name="selection"/>'s palette.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The selection has no palette, or the colour lies past the sixteen.</exception>
    public RgbColor ColourOf(SamusBeamCombination selection, int color)
    {
        if (!Selections.Contains(selection)) throw new ArgumentOutOfRangeException(nameof(selection), selection, "Beam palettes cover the retail combinations and the Chainsaw's only.");
        return Ensure.Listed(palettes, selection)[Ensure.BetweenInclusive(0, BeamPaletteDefinitions.ColorCount - 1, color)];
    }

    /// <summary>All sixteen colours of <paramref name="selection"/>'s palette.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The selection has no palette.</exception>
    public RgbColor[] Colours(SamusBeamCombination selection)
    {
        if (!Selections.Contains(selection)) throw new ArgumentOutOfRangeException(nameof(selection), selection, "Beam palettes cover the retail combinations and the Chainsaw's only.");
        return [.. Ensure.Listed(palettes, selection)];
    }
}
