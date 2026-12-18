using System.Diagnostics.CodeAnalysis;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>Mother Brain's glass: its setup, its shatter projectiles and the hit count it keeps after the glass is gone.</summary>
internal sealed partial class MotherBrainGlassObjects
{
    /// <summary>The shatter sound's request priority.</summary>
    internal static readonly SoundRequestPriority ShatterSoundPriority = SoundRequestPriority.Essential;
}
