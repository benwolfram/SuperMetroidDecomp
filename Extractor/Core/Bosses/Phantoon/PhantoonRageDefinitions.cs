namespace SuperMetroid.Core.Bosses.Phantoon;

/// <summary>The shape and pacing of Phantoon's enraged flame waves, independent of how each flame then moves.</summary>
internal static partial class PhantoonRageDefinitions
{
    /// <summary>Room-library sound emitted once after each complete wave.</summary>
    internal static SoundEffectId WaveSound => RoomSound.PhantoonSuperMissiled;
}
