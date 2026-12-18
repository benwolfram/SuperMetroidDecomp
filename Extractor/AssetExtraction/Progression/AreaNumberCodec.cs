using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Progression;

/// <summary>
/// The cartridge's numbering of the areas, which its room headers, save files and per-area tables use: the six Zebes
/// areas, then Ceres. Import and export decode and encode it here; the game names areas and never sees the number.
/// </summary>
public static partial class AreaNumberCodec
{
    /// <summary>Each area at the position of its number.</summary>
    internal static readonly AreaId[] Numbered =
    [
        AreaId.Crateria, AreaId.Brinstar, AreaId.Norfair, AreaId.WreckedShip, AreaId.Maridia, AreaId.Tourian, AreaId.Ceres,
    ];

    /// <summary>The area at <paramref name="number"/> of a per-area table the extractor or export walks.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="number"/> numbers no area.</exception>
    public static AreaId At(int number) =>
        (uint)number < (uint)Numbered.Length
            ? Numbered[number]
            : throw new ArgumentOutOfRangeException(nameof(number), number, "Numbers no area.");

    /// <summary>The number cartridge data gives <paramref name="area"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="area"/> is not an area.</exception>
    public static int Encode(AreaId area)
    {
        int number = Array.IndexOf(Numbered, area);
        return number >= 0 ? number : throw new ArgumentOutOfRangeException(nameof(area), area, "Not an area.");
    }
}
