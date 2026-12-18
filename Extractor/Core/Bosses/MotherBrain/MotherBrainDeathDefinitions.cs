using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Earthquakes;

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>The definition data of Mother Brain's death and the escape it starts: the escape door and the subtitle.</summary>
public static partial class MotherBrainDeathDefinitions
{
    /// <summary>The screen position of the escape subtitle.</summary>
    public const int SubtitleX = 128, SubtitleY = 192;

    /// <summary>
    /// Where the escape door's dust bursts, in the order it bursts (#1872, #2315), continuing the place her burst cycle
    /// stands at and starting again after the last.
    /// </summary>
    internal static IReadOnlyList<Position16<RoomPixels>> EscapeDoorDustPositions { get; } =
    [
        new(24, 116),
        new(9, 144),
        new(24, 128),
        new(8, 108),
    ];

    /// <summary>The block the escape door opens at, in the room's left wall.</summary>
    internal static readonly Position16<RoomBlocks> EscapeDoorBlock = new(0, 6);
}
