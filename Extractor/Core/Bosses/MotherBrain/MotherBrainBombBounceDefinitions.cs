namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// The Mother Brain bomb's Y acceleration while it falls and bounces, and the sideways speed each bounce restores. Before its first bounce it falls at the ordinary
/// gravity (<c>FallAcceleration</c>); each later bounce's gravity grows with the bounce number, up to a cap. The bomb
/// expires once it lands from its last bounce.
/// </summary>
internal static partial class MotherBrainBombBounceDefinitions
{
    /// <summary>The X at or right of which the bomb bounces off the arena's right wall.</summary>
    internal const int RightWallX = 240;

    /// <summary>The height of the floor the bomb bounces on.</summary>
    internal const int FloorY = 208;
}
