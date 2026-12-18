using Engine.Shared;

namespace Engine.Core;

/// <summary>
/// Something in a room a sound can be asked for from (<see cref="SoundRequests.Request"/>): the sound is heard from where
/// it stands, followed for as long as the sound plays and it stays in the room the sound was asked for in.
/// </summary>
public interface ISoundSource
{
    /// <summary>Where it stands in the room.</summary>
    PixelPosition Position { get; }
}
