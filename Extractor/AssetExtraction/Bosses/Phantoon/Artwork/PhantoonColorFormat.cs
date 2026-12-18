using SuperMetroid.AssetExtraction.Enemies.Artwork;
namespace SuperMetroid.AssetExtraction.Bosses.Phantoon.Artwork;

/// <summary>The shape of Phantoon's colours and the ship's power-on targets.</summary>
public static partial class PhantoonColorFormat
{
    /// <summary>The colours in each health palette.</summary>
    public const int HealthBandColorCount = 16;

    /// <summary>The colours of the materialization fade-out target.</summary>
    public const int FadeOutCount = 16;

    /// <summary>The colours of each powered part's target: one colour group's sixteen.</summary>
    public const int PoweredPartColourCount = 16;

    /// <summary>
    /// The parts of the Wrecked Ship its power-on fades after Phantoon's death (#1464, #1512). Each fades all of its
    /// colours toward its own target colours.
    /// </summary>
    internal static IReadOnlyList<WreckedShipPoweredPart> PoweredParts { get; } =
    [
        WreckedShipPoweredPart.Shared, WreckedShipPoweredPart.GreenDoors, WreckedShipPoweredPart.MagentaDoors,
        WreckedShipPoweredPart.BlueDoors, WreckedShipPoweredPart.Foreground, WreckedShipPoweredPart.Background,
        WreckedShipPoweredPart.Lights,
    ];
}
