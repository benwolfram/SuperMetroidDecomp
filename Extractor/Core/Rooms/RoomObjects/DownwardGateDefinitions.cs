using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>The downward gate's column, sounds and the placement and travel of its gate projectile.</summary>
internal static partial class DownwardGateDefinitions
{
    /// <summary>The room blocks marked solid while the closed gate occupies its column.</summary>
    public const int GateHeightInBlocks = 5;
    /// <summary>The sound a red, green or yellow gate trigger makes as it turns a shot away.</summary>
    public static readonly SoundEffectId RejectedShotSound = EnemySound.DudShot;
    /// <summary>The sound the gate's movement plays.</summary>
    public static readonly SoundEffectId MovementSound = RoomSound.GateMoving;

    /// <summary>How far below its room-object origin the closed gate projectile stands, in pixels.</summary>
    public const int ClosedPositionOffsetPixels = 64;
}
