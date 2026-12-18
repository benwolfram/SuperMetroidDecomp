namespace SuperMetroid.Core.Bosses.SporeSpawn;

/// <summary>
/// How wide Spore Spawn sways (#2334): how far either side of his sway's centre he swings across, in room pixels; he
/// swings up and down less, by <see cref="SporeSpawnArenaDefinitions.VerticalSwayNarrowing"/>. His descent and his
/// fight's start set it, and each closing of his shell widens a narrow sway (<c>Widened</c>), so it never passes
/// the widest his fight's start sets.
/// </summary>
/// <param name="Pixels">How far either side of his sway's centre he swings across, in room pixels.</param>
internal readonly partial record struct SporeSpawnSwayRadius(int Pixels)
{
}
