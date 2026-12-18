using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Engine.Audio;

/// <summary>
/// Plays what gameplay asked to hear. Once per update, after the game has run, it takes the sounds the session
/// accepted and plays each on its channel, with any sound the game made itself on that sound's own channel
/// (<see cref="SoundRequests.PlayMade"/>), and changes the music, with the sound effects heard in it, when either
/// changes. It decides nothing:
/// which sound wins a channel was settled when the sound was asked for. Gameplay never waits on it. Where the sounds
/// are played is its output's: Godot's players to the sound card (<see cref="SoundPlayers"/>), or a recording's own mix
/// (<see cref="MixedSoundOutput"/>).
/// <para>
/// Where the game hears sounds by place (<see cref="GameDefinition.PlacesSounds"/>), each channel is panned every update
/// toward what its sound is heard from (<see cref="AcceptedSound.From"/>), by where that stands across the part of the
/// room on the display: in its middle as the sound is, at either edge or past it all the way to that side, as Godot's
/// own 2D players pan at full strength. It is followed while it stays in the room the sound was asked for in; once
/// that room is left the channel stays where it was last heard. A sound from nothing in particular is heard as it is,
/// and so is every channel while the game does not hear sounds by place.
/// </para>
/// </summary>
public partial class AudioDirector : Node
{
    private readonly GameSession _session;
    private readonly ISoundOutput _output;
    private readonly SoundPlayers? _players;
    private readonly Dictionary<string, AudioStream> _loaded = new(StringComparer.Ordinal);

    /// <summary>The music loaded so far, by its path and whether it loops.</summary>
    private readonly Dictionary<(string Path, bool Loops), AudioStream> _loadedMusic = [];
    private readonly Dictionary<string, HeardFrom> _heardFrom = new(StringComparer.Ordinal);
    private string _musicPlaying = "", _musicSoundEffectsPlaying = "";

    /// <summary>A director playing what <paramref name="session"/> asks to hear through Godot's players, beneath itself.</summary>
    public AudioDirector(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
        _players = new SoundPlayers(this);
        _output = _players;
        Name = "AudioDirector";
    }

    /// <summary>A director playing what <paramref name="session"/> asks to hear into <paramref name="output"/>.</summary>
    public AudioDirector(GameSession session, ISoundOutput output)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(output);
        _session = session;
        _output = output;
        Name = "AudioDirector";
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta) => Step();

    /// <summary>The players the director made for itself give their buses back as it is freed.</summary>
    public override void _Notification(int what)
    {
        if (what == NotificationPredelete)
            _players?.Dispose();
    }

    /// <summary>
    /// Plays what was accepted since the last update at the volumes the game sets now, each channel heard from where
    /// its sound's maker now stands, and follows the music asked for.
    /// </summary>
    public void Step()
    {
        (float musicVolume, float soundVolume) = _session.Definition.Volumes(_session);
        _output.SetVolumes(musicVolume, soundVolume);
        foreach (string channel in _session.Sounds.TakeSilenced())
            _output.StopChannel(channel);

        IReadOnlyList<AcceptedSound> accepted = _session.Sounds.TakeAccepted();
        foreach (AcceptedSound sound in accepted)
            _heardFrom[sound.Channel] = new HeardFrom(sound.From, _session.RoomInPlay);
        bool placed = _session.Definition.PlacesSounds(_session);
        PixelRect shown = _session.Shown.RectOf(_session.Camera);
        foreach ((string channel, HeardFrom heard) in _heardFrom)
            _output.SetPan(channel, placed ? heard.PanAcross(shown, _session.RoomInPlay) : 0);
        foreach (AcceptedSound sound in accepted)
            _output.Play(sound.Channel, Load($"{_session.Definition.SoundFolder}/{sound.Sound}.ogg"));
        foreach ((string channel, AudioStream? made, bool madeMusic, float gain, double from) in _session.Sounds.TakeMade())
        {
            if (made is null)
                _output.StopChannel(channel);
            else
                _output.Play(channel, made, madeMusic, gain, from);
        }

        foreach ((string channel, float gain) in _session.Sounds.TakeMadeGains())
            _output.SetGain(channel, gain);

        string music = _session.Sounds.Music, soundEffects = _session.Sounds.MusicSoundEffects;
        if (music == _musicPlaying && soundEffects == _musicSoundEffectsPlaying)
            return;
        (_musicPlaying, _musicSoundEffectsPlaying) = (music, soundEffects);
        bool loops = _session.Sounds.MusicLoops;
        _output.PlayMusic(
            music.Length == 0 ? null : LoadMusic($"{_session.Definition.MusicFolder}/{music}.ogg", loops),
            soundEffects.Length == 0 ? null : LoadMusic($"{_session.Definition.SoundFolder}/{soundEffects}.ogg", loops));
    }

    /// <summary>The music at a path in the assets tree, looping or not as the game says, loaded once each way.</summary>
    private AudioStream LoadMusic(string path, bool loops)
    {
        if (!_loadedMusic.TryGetValue((path, loops), out AudioStream? stream))
        {
            stream = _session.Content.LoadMusic(path, loops);
            _loadedMusic[(path, loops)] = stream;
        }

        return stream;
    }

    /// <summary>The sound at a path in the assets tree, loaded once.</summary>
    private AudioStream Load(string path)
    {
        if (!_loaded.TryGetValue(path, out AudioStream? stream))
        {
            stream = _session.Content.LoadSound(path);
            _loaded[path] = stream;
        }

        return stream;
    }

    /// <summary>
    /// Where a channel's sound is heard from: what made it, if anything, in the room it was asked for in, and the pan
    /// it was last heard at.
    /// </summary>
    private sealed class HeardFrom(ISoundSource? source, Room? room)
    {
        private float _pan;

        /// <summary>
        /// The pan of the sound with <paramref name="shown"/> on the display: from where its maker stands while
        /// <paramref name="roomInPlay"/> is still the room it was asked for in, and otherwise as it was last.
        /// </summary>
        public float PanAcross(PixelRect shown, Room? roomInPlay)
        {
            if (source is not null && roomInPlay == room)
            {
                float half = shown.Width / 2f;
                _pan = Math.Clamp((source.Position.X.Whole - shown.Left - half) / half, -1f, 1f);
            }

            return _pan;
        }
    }
}
