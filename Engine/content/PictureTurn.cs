using Godot;

namespace Engine.Content;

/// <summary>
/// How a picture is turned over or around (#4749), as flags done in this order: its rows and columns swapped, then
/// flipped top for bottom, then flipped left for right. Their eight mixes are every chain of flips and rotations: a
/// quarter clockwise is <see cref="SwapAxes"/> and <see cref="FlipX"/>, a quarter anticlockwise <see cref="SwapAxes"/>
/// and <see cref="FlipY"/>, half round both flips. A picture is stored once for all its turns, and each name is listed
/// with the turn that makes what it shows from the file, as its number (<see cref="PictureNames"/>), which the library
/// turns it by as it reads it.
/// </summary>
[Flags]
public enum PictureTurn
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

/// <summary>Turning by a <see cref="PictureTurn"/>.</summary>
public static class PictureTurns
{
    /// <summary>Every flag a turn holds.</summary>
    public const PictureTurn Every = PictureTurn.SwapAxes | PictureTurn.FlipY | PictureTurn.FlipX;

    /// <summary>Turns <paramref name="image"/>, in place, by <paramref name="turn"/>.</summary>
    public static void Turn(Image image, PictureTurn turn)
    {
        if ((turn & ~Every) != 0)
            throw new ArgumentOutOfRangeException(nameof(turn), turn, "No such turn.");
        if (turn.HasFlag(PictureTurn.SwapAxes))
        {
            // A quarter clockwise lays its left column along the top, its bottom row first; flipped, the top row first.
            image.Rotate90(ClockDirection.Clockwise);
            image.FlipX();
        }

        if (turn.HasFlag(PictureTurn.FlipY))
            image.FlipY();
        if (turn.HasFlag(PictureTurn.FlipX))
            image.FlipX();
    }
}
