using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Bosses.Draygon;

/// <summary>Draygon's wall cannons: the terrain they write and the hits that destroy them.</summary>
internal static partial class DraygonCannonDefinitions
{
    /// <summary>Both blocks of a destroyed cannon: the spike-block family with the destroyed-cannon behaviour.</summary>
    internal static readonly DraygonCannonTerrain DestroyedCannon = new(RoomCollisionType.SpikeBlock, RoomBlockBehavior.Reacting(SpikeReaction.TurretSpike));

    /// <summary>The hits a shielded cannon takes before it is destroyed; a Super Missile destroys it at once.</summary>
    internal const int HitsToDestroy = 3;
}
