using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The picture of Samus hanging from a ledge on her right, which the cartridge has none of: made of two of its
/// pictures of her swinging on the grapple's line facing right, on the canvas they share. Her body is the one hanging
/// straight down; her arm cannon above it is the one of the swing a little further round, which leans toward the wall,
/// set on her arm so its rim reaches the ledge's corner. No pixel of either is redrawn.
/// </summary>
internal static class LedgeHangPicture
{
    /// <summary>The rows of the leaning swing's picture that hold its arm cannon and nothing else of her.</summary>
    internal const int CannonRows = 20;

    /// <summary>How far left the leaning arm cannon is moved to stand on the hanging body's arm.</summary>
    internal const int CannonShift = 9;

    /// <summary>The row of the hanging picture her body begins at, under the arm cannon it is shown without.</summary>
    internal const int BodyFrom = 19;

    /// <summary>The row her legs begin at, under her hips: they sway apart from the rest of her.</summary>
    internal const int LegsFrom = 42;

    /// <summary>The column of the picture the wall's face is at: everything of her lies left of it.</summary>
    internal const int WallColumn = 45;

    /// <summary>The row of the picture the ledge's top is at: the arm cannon's rim lies above it.</summary>
    internal const int LipRow = 13;

    /// <summary>
    /// Her hanging by a ledge on her right, of the picture of her hanging straight (<paramref name="hanging"/>) and the
    /// one of her arm cannon leaning (<paramref name="leaning"/>), her legs swayed <paramref name="legsSwayed"/> pixels
    /// away from the wall, and her body <paramref name="raised"/> pixels up past her arm, which stays on the lip: the
    /// haul of her climb, in which the arm is drawn over her.
    /// </summary>
    internal static RgbaPixel[] Compose(ReadOnlySpan<RgbaPixel> hanging, ReadOnlySpan<RgbaPixel> leaning, int width, int height, int legsSwayed, int raised = 0)
    {
        var made = new RgbaPixel[width * height];
        if (raised == 0)
            LayCannon(made, leaning, width);
        for (int y = BodyFrom; y < height; y++)
        {
            int moved = y >= LegsFrom ? legsSwayed : 0;
            for (int x = moved; x < width; x++)
            {
                RgbaPixel pixel = hanging[y * width + x];
                if (pixel.A != 0)
                    made[(y - raised) * width + x - moved] = pixel;
            }
        }

        if (raised != 0)
            LayCannon(made, leaning, width);
        return made;
    }

    /// <summary>Lays the leaning arm cannon over <paramref name="made"/>, moved onto the hanging body's arm.</summary>
    private static void LayCannon(RgbaPixel[] made, ReadOnlySpan<RgbaPixel> leaning, int width)
    {
        for (int y = 0; y < CannonRows; y++)
        {
            for (int x = CannonShift; x < width; x++)
            {
                RgbaPixel pixel = leaning[y * width + x];
                if (pixel.A != 0)
                    made[y * width + x - CannonShift] = pixel;
            }
        }
    }

    /// <summary><paramref name="pixels"/> turned left for right, for a ledge on her left.</summary>
    internal static RgbaPixel[] Mirrored(ReadOnlySpan<RgbaPixel> pixels, int width)
    {
        var turned = new RgbaPixel[pixels.Length];
        for (int at = 0; at < pixels.Length; at++)
            turned[at - at % width + width - 1 - at % width] = pixels[at];
        return turned;
    }
}
