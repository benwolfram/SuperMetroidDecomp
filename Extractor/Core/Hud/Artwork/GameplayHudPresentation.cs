namespace SuperMetroid.Core.Hud.Artwork;

/// <summary>
/// The extracted gameplay HUD's layout (#1466): where each of the HUD's images is placed for each of its values. The extractor
/// pipeline decodes and validates the editable HUD document into it and pictures every image, keeping the source artwork it pictures
/// them from to itself (#1616); <c>HudState.Shown</c> places the images the HUD's values select. Placements are screen
/// pixels across the HUD: the static top row at its top, then the band the values are drawn over.
/// </summary>
public sealed partial class GameplayHudPresentation
{
    /// <summary>The decoded layout.</summary>
    private readonly GameplayHudPresentationParts parts;

    /// <summary>Where each item icon is placed, the layout's placement of every icon.</summary>
    private readonly IdentityTable<HudIcon, HudIconPlacement> icons;

    /// <summary>Takes the extractor's decoded, validated HUD layout.</summary>
    /// <exception cref="ArgumentException">The layout does not place each of the HUD's elements.</exception>
    internal GameplayHudPresentation(GameplayHudPresentationParts parts)
    {
        this.parts = Ensure.NotNull(parts);
        if (parts.EnergyTankCorners.Length != GameplayHudDefinitions.EnergyTankCount ||
            parts.Icons.Count != Enum.GetValues<HudIcon>().Length)
            throw new ArgumentException("The gameplay HUD's layout does not place each of its elements.", nameof(parts));
        icons = new(parts.Icons);
    }

    /// <summary>The static top row, across the HUD's top.</summary>
    public static PlacedHudImage TopRow => new(HudTopRowImage.Instance, Position16<ScreenPixels>.Zero);

    /// <summary>The template, across the band the HUD's values are drawn over, below the static top row.</summary>
    public static PlacedHudImage Template => new(HudTemplateImage.Instance, new Position16<ScreenPixels>(0, GameplayHudDefinitions.TopRowHeightPixels));

    /// <summary>
    /// Item icon <paramref name="icon"/>'s place: the icon where it has been added over a template that leaves room for it,
    /// otherwise the template, in the shade the current selection gives them; null where it shows the template unshaded.
    /// </summary>
    /// <param name="icon">The item icon.</param>
    /// <param name="added">Whether the HUD has added the icon.</param>
    /// <param name="shade">The shade the current selection gives the icon's place, or null.</param>
    public PlacedHudImage? Icon(HudIcon icon, bool added, HudIconShade? shade)
    {
        HudIconPlacement placement = icons[icon];
        HudIconCover cover = added && placement.ShowsOverTemplate ? HudIconCover.Icon : HudIconCover.Template;
        return cover == HudIconCover.Template && shade is null ? null
            : new PlacedHudImage(new HudIconImage(icon, cover, shade), placement.Anchor);
    }

    /// <summary>One energy tank full or empty.</summary>
    /// <param name="tank">The tank, below <see cref="GameplayHudDefinitions.EnergyTankCount"/>.</param>
    /// <param name="shown">Whether the tank is full or empty.</param>
    public PlacedHudImage EnergyTank(int tank, HudEnergyTank shown) =>
        new(new HudEnergyTankImage(shown), parts.EnergyTankCorners[Ensure.BetweenInclusive(0, GameplayHudDefinitions.EnergyTankCount - 1, tank)]);

    /// <summary>The two-digit energy count.</summary>
    /// <param name="remainder">The energy beyond full tanks, 0 through 99.</param>
    public IEnumerable<PlacedHudImage> EnergyCount(int remainder) =>
        Digits(remainder, parts.HealthAnchor, GameplayHudDefinitions.EnergyCountDigits).Select(digit => new PlacedHudImage(new HudEnergyDigitImage(digit.Numeral), digit.Corner));

    /// <summary>The ammunition count <paramref name="counter"/> shows.</summary>
    /// <param name="counter">The ammunition counter.</param>
    /// <param name="value">The ammunition count to display.</param>
    public IEnumerable<PlacedHudImage> Ammo(HudAmmoCounter counter, int value)
    {
        HudAmmoField field = parts.AmmoFields[counter];
        // A count the game has drained below zero shows as CountsRunBelowZero.HudShown describes.
        return Digits(CountsRunBelowZero.HudShown(value), field.Anchor, field.Digits)
            .Select(digit => new PlacedHudImage(new HudAmmoDigitImage(digit.Numeral), digit.Corner));
    }

    /// <summary>The AUTO reserve indicator as <paramref name="indicator"/> shows it; a cleared indicator shows its place blank.</summary>
    /// <param name="indicator">What the indicator shows.</param>
    public PlacedHudImage AutoReserve(HudReserveIndicator indicator) =>
        new(new HudReserveIndicatorImage(indicator), parts.AutoReserveCorner);

    /// <summary>One minimap square: a revealed map square in its shade, or the empty square.</summary>
    /// <param name="output">The minimap square, counted in area-map squares from the minimap's upper-left square.</param>
    /// <param name="cell">What the minimap square shows.</param>
    public PlacedHudImage MinimapCell(Position16<MapTiles> output, MinimapCell cell)
    {
        if (!GameplayHudDefinitions.MinimapSize.Contains(output)) throw new ArgumentOutOfRangeException(nameof(output));
        HudImage image = Ensure.NotNull(cell) switch
        {
            MinimapHiddenCell => HudMinimapHiddenImage.Instance,
            MinimapMapCell shown => HudMinimapCellImage.Of(shown),
            _ => throw new ArgumentOutOfRangeException(nameof(cell), cell, "Undefined minimap cell."),
        };
        const int square = GameplayHudDefinitions.MinimapSquarePixels;
        return new PlacedHudImage(image, parts.MinimapAnchor + new Offset16<ScreenPixels>(output.X * square, output.Y * square));
    }

    /// <summary>Each digit of <paramref name="value"/>'s last <paramref name="count"/> decimal digits and where it is shown.</summary>
    private static IEnumerable<HudDigitPlacement> Digits(int value, Position16<ScreenPixels> anchor, int count)
    {
        int divisor = 1;
        for (int place = 1; place < count; place++)
            divisor *= GameplayHudDefinitions.Numerals;
        for (int digit = 0; digit < count; digit++)
        {
            yield return new HudDigitPlacement((value / divisor) % GameplayHudDefinitions.Numerals,
                anchor + new Offset16<ScreenPixels>(digit * GameplayHudDefinitions.DigitWidthPixels, 0));
            divisor /= GameplayHudDefinitions.Numerals;
        }
    }
}
