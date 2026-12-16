using Godot;

namespace Engine.Audio;

/// <summary>
/// Where the <see cref="AudioDirector"/> plays what gameplay asked to hear: each channel one sound at a time, and the
/// music. The game plays them through Godot's players to the sound card (<see cref="SoundPlayers"/>); a recording mixes
/// them itself, an update's worth at a time (<see cref="MixedSoundOutput"/>).
/// </summary>
public interface ISoundOutput
{
    /// <summary>Plays <paramref name="sound"/> on <paramref name="channel"/> from its start, in place of what the channel was playing.</summary>
    void Play(string channel, AudioStream sound);

    /// <summary>
    /// Places what <paramref name="channel"/> plays from now on between the left, at -1, and the right, at 1: at 0 it
    /// is heard as it is, and toward either side the other side's half is moved over to it, as Godot's
    /// <see cref="AudioEffectPanner"/> pans (<see cref="StereoPan"/>).
    /// </summary>
    void SetPan(string channel, float pan);

    /// <summary>Stops what <paramref name="channel"/> is playing, if anything. The other channels and the music go on.</summary>
    void StopChannel(string channel);

    /// <summary>
    /// Plays <paramref name="music"/> from its start in place of the music playing, or plays none for null, and with it
    /// <paramref name="soundEffects"/>, the sound effects heard in it, or none for null: the music at the music's volume
    /// and its sound effects at the sounds'. Stopping a channel leaves both.
    /// </summary>
    void PlayMusic(AudioStream? music, AudioStream? soundEffects);

    /// <summary>How loud the music and the channels' sounds play from now on, each a share of full, from none to one.</summary>
    void SetVolumes(float music, float sounds);
}
