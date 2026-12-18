using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;

using SuperMetroid.Core.Assets;

using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley;

/// <summary>
/// The cartridge's order of the Ceres Baby's colour steps, which the extractor alone knows: resting, then the horizontal
/// squish, the round pose and the vertical squish, each brighter than the one before.
/// </summary>
public static partial class CeresBabyCartridgeShades
{
    /// <summary>The Baby's shades: resting, horizontal squish, round and vertical squish, selected by its animation.</summary>
    public const int BabyShadeCount = 4;

    /// <summary>Names each of the four ordered colour steps by the shade it holds.</summary>
    /// <param name="steps">The Baby's colour steps in cartridge order.</param>
    internal static CeresBabyShadeColours FromSteps(RgbColor[][] steps) => Ensure.NotNull(steps) switch
    {
        [var resting, var horizontalSquish, var round, var verticalSquish] => new CeresBabyShadeColours
        {
            Resting = resting,
            HorizontalSquish = horizontalSquish,
            Round = round,
            VerticalSquish = verticalSquish,
        },
        _ => throw new InvalidDataException(
            $"Ceres Ridley Baby requires {BabyShadeCount} colour steps."),
    };
}
