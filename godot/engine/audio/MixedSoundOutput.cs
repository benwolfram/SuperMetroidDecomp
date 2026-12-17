using Godot;

namespace Engine.Audio;

/// <summary>
/// A sound output that plays to no sound card: it mixes what is playing itself, as many frames as it is asked for, at
/// <see cref="SampleRate"/>, through Godot's own playback of each sound (its decoding, its loops, its layers played
/// together). A recording asks it for an update's worth after each update, so the sound keeps step with the pictures
/// however fast or slow the updates run. The mix is every sound added together, each at the volume set for the music
/// or for the sounds and each channel's panned as it is set, as Godot's players add them, the channels through their
/// own buses' panners (<see cref="SoundPlayers"/>) and the rest on the master bus, which has nothing else on it.
/// </summary>
public sealed class MixedSoundOutput : ISoundOutput
{
    /// <summary>The frames a second it mixes at: the rate the game's sounds are made at, so each is read frame for frame.</summary>
    public const int SampleRate = 48000;

    private readonly Dictionary<string, AudioStreamPlayback> _channels = new(StringComparer.Ordinal);
    private readonly Dictionary<string, float> _pans = new(StringComparer.Ordinal);
    private AudioStreamPlayback? _music, _musicSoundEffects;
    private float _musicVolume = 1, _soundVolume = 1;

    /// <summary>
    /// The speed each playback is mixed at so that it steps through a sound made at <see cref="SampleRate"/> one frame
    /// for each frame it gives. Godot's resampler steps by <c>stream rate × speed ÷ mix rate</c> in fixed point of 16
    /// bits, rounded down (4.7.2, <c>AudioStreamPlaybackResampled::mix</c>), and mixes at the audio server's rate; the
    /// speed is a hair over the ratio of the two rates so that the rounding never falls a step short of exactly one.
    /// </summary>
    private readonly float _speed = (float)(AudioServer.GetMixRate() / SampleRate * (1 + 1.0 / (1 << 20)));

    /// <inheritdoc/>
    public void Play(string channel, AudioStream sound, bool music = false, float gain = 1, double from = 0)
    {
        ArgumentNullException.ThrowIfNull(sound);
        _channels[channel] = Started(sound, from);
        _gains[channel] = gain;
        if (music)
            _musical.Add(channel);
        else
            _musical.Remove(channel);
    }

    /// <summary>The channels playing music the game made itself, mixed at the music's volume.</summary>
    private readonly HashSet<string> _musical = new(StringComparer.Ordinal);

    /// <summary>How much louder than it is each channel plays what it was last given.</summary>
    private readonly Dictionary<string, float> _gains = new(StringComparer.Ordinal);

    /// <inheritdoc/>
    public void SetGain(string channel, float gain) => _gains[channel] = gain;

    /// <inheritdoc/>
    public void SetPan(string channel, float pan) => _pans[channel] = pan;

    /// <inheritdoc/>
    public void StopChannel(string channel) => _channels.Remove(channel);

    /// <inheritdoc/>
    public void Stop(string channel) => _channels.Remove(channel);

    /// <inheritdoc/>
    public void PlayMusic(AudioStream? music, AudioStream? soundEffects) =>
        (_music, _musicSoundEffects) = (music is null ? null : Started(music), soundEffects is null ? null : Started(soundEffects));

    /// <inheritdoc/>
    public void SetVolumes(float music, float sounds) => (_musicVolume, _soundVolume) = (music, sounds);

    /// <summary>
    /// Mixes the next <paramref name="frames"/> frames of everything playing into <paramref name="into"/>, left then
    /// right for each frame, as sixteen-bit samples held within their range. A sound that ends stops playing.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="into"/> does not hold exactly that many frames.</exception>
    public void Mix(int frames, Span<short> into)
    {
        if (into.Length != frames * 2)
            throw new ArgumentException($"{frames} frames take {frames * 2} samples, not {into.Length}.", nameof(into));
        Span<float> sum = frames * 2 <= 4096 ? stackalloc float[frames * 2] : new float[frames * 2];
        sum.Clear();
        foreach (string channel in _channels.Keys.ToArray())
        {
            if (!AddInto(_channels[channel], frames, sum, (_musical.Contains(channel) ? _musicVolume : _soundVolume) * _gains.GetValueOrDefault(channel, 1), _pans.GetValueOrDefault(channel)))
                _channels.Remove(channel);
        }

        if (_music is not null && !AddInto(_music, frames, sum, _musicVolume, pan: 0))
            _music = null;
        if (_musicSoundEffects is not null && !AddInto(_musicSoundEffects, frames, sum, _soundVolume, pan: 0))
            _musicSoundEffects = null;
        for (int sample = 0; sample < sum.Length; sample++)
            into[sample] = (short)Math.Clamp(Math.Round(sum[sample] * 32768f), short.MinValue, short.MaxValue);
    }

    /// <summary>A playback of <paramref name="sound"/> from <paramref name="from"/> seconds into it.</summary>
    private static AudioStreamPlayback Started(AudioStream sound, double from = 0)
    {
        AudioStreamPlayback playback = sound.InstantiatePlayback();
        playback.Start(from);
        return playback;
    }

    /// <summary>
    /// Adds the next frames of <paramref name="playback"/> to <paramref name="sum"/> at <paramref name="volume"/>, panned
    /// by <paramref name="pan"/>; false once it has ended.
    /// </summary>
    private bool AddInto(AudioStreamPlayback playback, int frames, Span<float> sum, float volume, float pan)
    {
        Vector2[] mixed = playback.MixAudio(_speed, frames);
        for (int frame = 0; frame < mixed.Length; frame++)
        {
            Vector2 heard = StereoPan.Apply(mixed[frame] * volume, pan);
            sum[frame * 2] += heard.X;
            sum[frame * 2 + 1] += heard.Y;
        }

        return mixed.Length == frames && playback.IsPlaying();
    }
}
