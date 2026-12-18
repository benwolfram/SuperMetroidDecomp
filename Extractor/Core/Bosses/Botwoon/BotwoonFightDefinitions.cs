namespace SuperMetroid.Core.Bosses.Botwoon;

/// <summary>Botwoon's fight: its opening delay, its spit volleys and cooldown, the floor he dies on and his head's trail.</summary>
internal static partial class BotwoonFightDefinitions
{
    /// <summary>The updates Botwoon waits in his hole before his first traversal.</summary>
    internal const int OpeningDelay = 256;

    /// <summary>The floor row his falling head and body segments land on as he dies.</summary>
    internal const int FloorY = 200;

    /// <summary>His head's collision half-extents facing up or down: eight pixels across, sixteen tall.</summary>
    internal static Extent16<RoomPixels> VerticalHeadRadius { get; } = new(8, 16);

    /// <summary>His head's collision half-extents facing left or right: sixteen pixels across, eight tall.</summary>
    internal static Extent16<RoomPixels> HorizontalHeadRadius { get; } = new(16, 8);

    /// <summary>His head's collision half-extents facing a diagonal: twelve pixels each way.</summary>
    internal static Extent16<RoomPixels> DiagonalHeadRadius { get; } = new(12, 12);
}
