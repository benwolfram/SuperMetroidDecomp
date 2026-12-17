using Godot;

namespace Engine.Audio;

/// <summary>
/// The game's sound output: Godot's players, beneath the node given, which play to the sound card. Each channel has a
/// player of its own, made the first time the channel is used (<c>Channel0</c>, <c>Channel1</c>, ...), on a bus of its
/// own that pans it (an <see cref="AudioEffectPanner"/>) and goes to the master bus; the music one (<c>Music</c>), and
/// one for the sound effects heard in the music (<c>MusicSoundEffects</c>), which plays at the sounds' volume, play on
/// the master bus as they are. The buses are this output's alone, named for it, and are removed with it
/// (<see cref="Dispose"/>).
/// </summary>
/// <param name="parent">The node the players are added beneath; they sound only while it is in the scene tree.</param>
public sealed class SoundPlayers(Node parent) : ISoundOutput, IDisposable
{
    private readonly Dictionary<string, Channel> _channels = new(StringComparer.Ordinal);
    private AudioStreamPlayer? _music, _musicSoundEffects;
    private float _musicVolume = 1, _soundVolume = 1;

    /// <summary>A channel's player, its bus by name, and the panner on the bus.</summary>
    private sealed record Channel(AudioStreamPlayer Player, string Bus, AudioEffectPanner Panner);

    /// <summary>The channels playing music the game made itself, heard at the music's volume.</summary>
    private readonly HashSet<string> _musical = new(StringComparer.Ordinal);

    /// <summary>How much louder than it is each channel plays what it was last given.</summary>
    private readonly Dictionary<string, float> _gains = new(StringComparer.Ordinal);

    /// <inheritdoc/>
    public void Play(string channel, AudioStream sound, bool music = false, float gain = 1, double from = 0)
    {
        _gains[channel] = gain;
        AudioStreamPlayer player = ChannelOf(channel).Player;
        if (music)
            _musical.Add(channel);
        else
            _musical.Remove(channel);
        player.VolumeLinear = (music ? _musicVolume : _soundVolume) * gain;
        player.Stream = sound;
        player.Play((float)from);
    }

    /// <inheritdoc/>
    public void SetGain(string channel, float gain)
    {
        _gains[channel] = gain;
        if (_channels.TryGetValue(channel, out Channel? playing))
            playing.Player.VolumeLinear = (_musical.Contains(channel) ? _musicVolume : _soundVolume) * gain;
    }

    /// <inheritdoc/>
    public void SetPan(string channel, float pan) => ChannelOf(channel).Panner.Pan = pan;

    /// <inheritdoc/>
    public void StopChannel(string channel)
    {
        if (_channels.TryGetValue(channel, out Channel? playing))
            playing.Player.Stop();
    }

    /// <inheritdoc/>
    public void Stop(string channel)
    {
        if (_channels.TryGetValue(channel, out Channel? playing))
            playing.Player.Stop();
    }

    /// <inheritdoc/>
    public void PlayMusic(AudioStream? music, AudioStream? soundEffects)
    {
        _music ??= Add("Music", _musicVolume);
        _musicSoundEffects ??= Add("MusicSoundEffects", _soundVolume);
        Start(_music, music);
        Start(_musicSoundEffects, soundEffects);
    }

    /// <summary>Plays <paramref name="stream"/> on <paramref name="player"/> from its start, or stops it for null.</summary>
    private static void Start(AudioStreamPlayer player, AudioStream? stream)
    {
        player.Stop();
        if (stream is null)
            return;
        player.Stream = stream;
        player.Play();
    }

    /// <inheritdoc/>
    public void SetVolumes(float music, float sounds)
    {
        if (music == _musicVolume && sounds == _soundVolume)
            return;
        (_musicVolume, _soundVolume) = (music, sounds);
        if (_music is not null)
            _music.VolumeLinear = music;
        if (_musicSoundEffects is not null)
            _musicSoundEffects.VolumeLinear = sounds;
        foreach ((string name, Channel channel) in _channels)
            channel.Player.VolumeLinear = (_musical.Contains(name) ? music : sounds) * _gains.GetValueOrDefault(name, 1);
    }

    /// <summary>Removes the channels' buses from the audio server; their players go with the node they are beneath.</summary>
    /// <exception cref="InvalidOperationException">A channel's bus is no longer on the audio server.</exception>
    public void Dispose()
    {
        foreach (Channel channel in _channels.Values)
        {
            int index = AudioServer.GetBusIndex(channel.Bus);
            if (index < 0)
                throw new InvalidOperationException($"The bus \"{channel.Bus}\" of a channel is no longer on the audio server.");
            AudioServer.RemoveBus(index);
        }

        _channels.Clear();
    }

    /// <summary>The channel of the name given, made with its bus and player the first time it is used.</summary>
    private Channel ChannelOf(string name)
    {
        if (_channels.TryGetValue(name, out Channel? channel))
            return channel;

        string player = $"Channel{_channels.Count}";
        string bus = $"{player}@{parent.GetInstanceId()}";
        int index = AudioServer.BusCount;
        AudioServer.AddBus(index);
        AudioServer.SetBusName(index, bus);
        AudioServer.SetBusSend(index, AudioServer.GetBusName(0));
        var panner = new AudioEffectPanner();
        AudioServer.AddBusEffect(index, panner);

        AudioStreamPlayer made = Add(player, _soundVolume);
        made.Bus = bus;
        channel = new Channel(made, bus, panner);
        _channels[name] = channel;
        return channel;
    }

    /// <summary>Adds a player beneath the parent, as loud as <paramref name="volume"/>.</summary>
    private AudioStreamPlayer Add(string name, float volume)
    {
        var player = new AudioStreamPlayer { Name = name, VolumeLinear = volume };
        parent.AddChild(player);
        return player;
    }
}
