using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Pictures of Zebes among the stars: the space behind the menus, and Zebes coming clear as the gunship flies from
/// Ceres. On a wide screen the stars carry on beyond its sides (#4435), a strip of each edge shown again and again; the
/// strip is as wide as the stars that lie beside the planet at the nearer side, so the planet is never shown again
/// (#4551).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// The fewest pixels of a column drawn one under another that are taken for the planet: a star is a few pixels
    /// across; the planet, a hundred.
    /// </summary>
    private const int PlanetColumnRun = 16;

    /// <summary>Whether <paramref name="path"/> is a picture of space with a planet in it, whose stars beside it are counted.</summary>
    private static bool IsSpaceBesidePlanet(string path) =>
        path is "cinematics/ceres_destruction/zebes.png" or "menus/file_select/background.png" or "menus/options/background.png";

    /// <summary>
    /// How many columns at each side of the picture of space <paramref name="picture"/> show only stars: from the
    /// nearer of its edges to the planet in it. The planet is found where its columns are long, and reaches out from
    /// there through every column its pixels touch: the dark edge of its disc is a few pixels tall, as a star is.
    /// </summary>
    /// <exception cref="InvalidDataException">No column of the picture shows the planet.</exception>
    private int StarsBesidePlanet(string picture)
    {
        RgbaPixel[] pixels;
        Extent16<ImagePixels> size;
        pixels = _tree.ReadPicture(picture, out size);
        int[] planet = [.. Enumerable.Range(0, size.X).Where(x => LongestRun(x) >= PlanetColumnRun)];
        if (planet.Length == 0)
            throw new InvalidDataException($"No column of the picture of space {picture} shows the planet.");
        int left = planet[0], right = planet[^1];
        while (left > 0 && Touches(left - 1, left))
            left--;
        while (right < size.X - 1 && Touches(right + 1, right))
            right++;
        return Math.Min(left, size.X - 1 - right);

        bool Drawn(int x, int y) => y >= 0 && y < size.Y && pixels[y * size.X + x].A != 0;

        // Whether a pixel drawn in column x touches, side or corner, one drawn in the planet's column beside it.
        bool Touches(int x, int beside) =>
            Enumerable.Range(0, size.Y).Any(y => Drawn(x, y) && (Drawn(beside, y - 1) || Drawn(beside, y) || Drawn(beside, y + 1)));

        int LongestRun(int x)
        {
            int longest = 0, run = 0;
            for (int y = 0; y < size.Y; y++)
            {
                run = pixels[y * size.X + x].A == 0 ? 0 : run + 1;
                longest = Math.Max(longest, run);
            }

            return longest;
        }
    }
}
