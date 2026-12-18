using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Enemies.Chozo;

/// <summary>The authored draws and timing of the terrain changes the two Chozo statues' room objects make.</summary>
internal static partial class ChozoStatueObjectDefinitions
{
    /// <summary>The Lower Norfair plug crumbling: a one-block breakup whose last image, the cleared block, shows for one update.</summary>
    internal static TerrainChange CrumblePlug { get; } = ScriptedTerrainChangeDefinitions.SingleBlockBreakup(sound: null, SoundRequestPriority.Normal);
}
