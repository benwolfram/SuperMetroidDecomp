namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// How a picture is turned over or around (#4749), as flags done in this order: its rows and columns swapped, then
/// flipped top for bottom, then flipped left for right. Their eight mixes are every chain of flips and rotations: a
/// quarter clockwise is <see cref="SwapAxes"/> and <see cref="FlipX"/>, a quarter anticlockwise <see cref="SwapAxes"/>
/// and <see cref="FlipY"/>, half round both flips. A picture is stored once for all its turns, and each name is listed
/// with the turn that makes what it shows from what is stored, as its number (<see cref="EngineAssetTree.PictureNamesPath"/>);
/// the game turns it so as it reads it (<c>Engine.Content.PictureTurn</c>). The flags are numbered by how many names
/// use each, the most used the lowest: of the extraction's 17,302 names that show their file turned, 12,485 flip it
/// left for right, 5,306 top for bottom, 2,631 swap its rows and columns.
/// </summary>
[Flags]
internal enum PictureTurn
{
    /// <summary>As it is.</summary>
    None = 0,

    /// <summary>Flipped left for right.</summary>
    FlipX = 1,

    /// <summary>Flipped top for bottom.</summary>
    FlipY = 2,

    /// <summary>Its rows made its columns: flipped over the diagonal from its top left corner.</summary>
    SwapAxes = 4,
}

/// <summary>Turning pictures (<see cref="PictureTurn"/>).</summary>
internal static partial class PictureTurns
{
    /// <summary>Every turn, as it is first.</summary>
    internal static readonly PictureTurn[] All = [.. Enumerable.Range(0, 8).Select(flags => (PictureTurn)flags)];

    /// <summary>
    /// The turn that undoes <paramref name="turn"/>: the same, but where the rows and columns are swapped, which turns
    /// the flips each into the other's.
    /// </summary>
    internal static PictureTurn Undoing(PictureTurn turn) => !turn.HasFlag(PictureTurn.SwapAxes)
        ? turn
        : PictureTurn.SwapAxes | (turn.HasFlag(PictureTurn.FlipX) ? PictureTurn.FlipY : 0) | (turn.HasFlag(PictureTurn.FlipY) ? PictureTurn.FlipX : 0);

    /// <summary>
    /// What turning by <paramref name="first"/> and then by <paramref name="then"/> comes to: the turn that does both.
    /// </summary>
    internal static PictureTurn After(PictureTurn then, PictureTurn first) => Combined.Value[(int)first, (int)then];

    /// <summary>Every two turns done one after the other, by the first and then the second, and the turn that does both.</summary>
    private static readonly Lazy<PictureTurn[,]> Combined = new(() =>
    {
        // Three by two pixels, no two alike, tell every turn apart.
        int[] grid = [0, 1, 2, 3, 4, 5];
        int[] once = new int[grid.Length], twice = new int[grid.Length], each = new int[grid.Length];
        var combined = new PictureTurn[All.Length, All.Length];
        foreach (PictureTurn first in All)
        {
            (int width, int height) = Turn<int>(grid, 3, 2, first, once);
            foreach (PictureTurn then in All)
            {
                (int across, int down) = Turn<int>(once, width, height, then, twice);
                combined[(int)first, (int)then] = All.Single(both =>
                    Turn<int>(grid, 3, 2, both, each) == (across, down) && each.AsSpan().SequenceEqual(twice));
            }
        }

        return combined;
    });

    /// <summary>
    /// Writes into <paramref name="turned"/> the picture of <paramref name="width"/> by <paramref name="height"/>
    /// pixels, given row by row in <paramref name="pixels"/>, turned by <paramref name="turn"/>, row by row; and gives
    /// its width and height turned.
    /// </summary>
    internal static (int Width, int Height) Turn<TPixel>(ReadOnlySpan<TPixel> pixels, int width, int height, PictureTurn turn, Span<TPixel> turned)
    {
        if (pixels.Length != width * height || turned.Length < pixels.Length)
            throw new ArgumentException($"A picture of {width} by {height} has {width * height} pixels; {pixels.Length} are given, and room for {turned.Length}.");
        bool swap = turn.HasFlag(PictureTurn.SwapAxes), flipY = turn.HasFlag(PictureTurn.FlipY), flipX = turn.HasFlag(PictureTurn.FlipX);
        (int across, int down) = swap ? (height, width) : (width, height);
        for (int y = 0; y < down; y++)
        {
            for (int x = 0; x < across; x++)
            {
                // Undone last first: the flips, of the picture as swapped, and then the swap.
                int swappedX = flipX ? across - 1 - x : x, swappedY = flipY ? down - 1 - y : y;
                (int fromX, int fromY) = swap ? (swappedY, swappedX) : (swappedX, swappedY);
                turned[y * across + x] = pixels[fromY * width + fromX];
            }
        }

        return (across, down);
    }
}
