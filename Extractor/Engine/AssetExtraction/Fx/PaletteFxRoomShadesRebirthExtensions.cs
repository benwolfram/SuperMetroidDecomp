using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>The members of <see cref="PaletteFxRoomShades"/> only the Godot game's assets use.</summary>
internal static partial class PaletteFxRoomShadesRebirthExtensions
{
    extension(PaletteFxRoomShades)
    {
        /// <summary>
        /// The colour objects an enemy's code spawns in a room loading <paramref name="state"/>, outside its FX records:
        /// Mother Brain's escape red flashes in her room (#4341).
        /// </summary>
        internal static IEnumerable<ColourEffectId> SpawnedByEnemiesIn(RoomStateSettings state) =>
            PaletteFxRoomShades.CodeSpawned.Where(spawned => spawned.Enemy is not null && spawned.RunsIn(state)).SelectMany(spawned => spawned.Effects);
    }
}
