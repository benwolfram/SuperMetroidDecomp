using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Enemies.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.Phantoon;

namespace SuperMetroid.AssetExtraction.Bosses.Phantoon.Artwork;

/// <summary>
/// Phantoon's extracted RGB5 color targets for its health, materialization and ship-power transitions, each kept as
/// extracted. Boss phase selection and interpolation arithmetic remain compiled.
/// </summary>
public sealed partial class PhantoonColorCatalog
{
    /// <summary>The extracted health palettes, by band.</summary>
    private readonly Dictionary<PhantoonHealthBand, ColourRows> health;
    /// <summary>The extracted materialization fade-out target.</summary>
    private readonly ColourRows fadeOut;
    /// <summary>Each powered part's extracted target colours.</summary>
    private readonly Dictionary<WreckedShipPoweredPart, ColourRows> powerOn;

    /// <summary>Keeps every complete extracted colour set.</summary>
    /// <param name="health">Each health band's <see cref="PhantoonColorFormat.HealthBandColorCount"/> colours.</param>
    /// <param name="fadeOut">The fade-out target's <see cref="PhantoonColorFormat.FadeOutCount"/> colours.</param>
    /// <param name="powerOn">Each part the power-on fades, with its <see cref="PhantoonColorFormat.PoweredPartColourCount"/> target colours.</param>
    /// <exception cref="InvalidDataException">A set, a powered part or a colour is missing.</exception>
    internal PhantoonColorCatalog(IReadOnlyDictionary<PhantoonHealthBand, RgbColor[]> health, RgbColor[] fadeOut, IReadOnlyDictionary<WreckedShipPoweredPart, RgbColor[]> powerOn)
    {
        if (health.Count != PhantoonHealthBandDefinitions.HighestFirst.Count)
            throw new InvalidDataException("The health palettes must name exactly Phantoon's health bands.");
        this.health = PhantoonHealthBandDefinitions.HighestFirst.ToDictionary(band => band, band => new ColourRows(
            health.TryGetValue(band, out RgbColor[]? colours) ? colours : throw new InvalidDataException($"The health palettes have no colours for {band}."),
            PhantoonColorFormat.HealthBandColorCount, $"Phantoon {band} health palette"));
        this.fadeOut = new ColourRows(fadeOut, PhantoonColorFormat.FadeOutCount, "Phantoon fade-out");
        if (powerOn.Count != PhantoonColorFormat.PoweredParts.Count)
            throw new InvalidDataException("The power-on targets must name exactly the parts the power-on fades.");
        this.powerOn = new Dictionary<WreckedShipPoweredPart, ColourRows>();
        foreach (WreckedShipPoweredPart part in PhantoonColorFormat.PoweredParts)
            this.powerOn.Add(part, new ColourRows(powerOn.TryGetValue(part, out RgbColor[]? colours)
                    ? colours
                    : throw new InvalidDataException($"The power-on targets have no colours for {part}."),
                PhantoonColorFormat.PoweredPartColourCount, $"Phantoon power-on {part}"));
    }

    /// <summary>Phantoon's extracted health target <paramref name="color"/> of <paramref name="band"/>, selected by the health-palette update.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The colour is outside the band's palette.</exception>
    public RgbColor ResolveHealth(PhantoonHealthBand band, int color) => health[Ensure.NotNull(band)].Colour(color);

    /// <summary>The extracted fade-out target <paramref name="color"/>.</summary>
    public RgbColor ResolveFadeOut(int color) => fadeOut.Colour(color);

    /// <summary>
    /// The powered ship's extracted target colour <paramref name="color"/> of <paramref name="part"/>, one of the parts the
    /// power-on fades.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The power-on does not fade <paramref name="part"/>, or the colour is outside its group.</exception>
    public RgbColor ResolvePowerOn(WreckedShipPoweredPart part, int color) => powerOn.TryGetValue(part, out ColourRows? colours)
        ? colours.Colour(color)
        : throw new ArgumentOutOfRangeException(nameof(part), part, "The Wrecked Ship's power-on does not fade this part.");
}
