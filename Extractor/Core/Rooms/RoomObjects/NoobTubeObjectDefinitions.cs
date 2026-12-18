using SuperMetroid.Core.Input;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Earthquakes;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>What Maridia's n00b tube does: what wakes it, the block it occupies, its sounds, its earthquake and its debris counts.</summary>
public static partial class NoobTubeObjectDefinitions
{
    /// <summary>The sound queued for an ineffective shot.</summary>
    public static readonly SoundEffectId IneffectiveShotSound = EnemySound.DudShot;

    /// <summary>The sound queued when the glass breaks.</summary>
    public static readonly SoundEffectId BreakSound = EnemySound.GlassTubeShatter;
}
