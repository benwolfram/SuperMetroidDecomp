namespace Game.Settings;

/// <summary>How the game sounds (#5253): its volumes, and where its sounds are heard from. The section of the configuration named for it.</summary>
public sealed record AudioSettings
{
    /// <summary>The most a volume is set to, and how far a step of it goes.</summary>
    public const int FullLevel = DisplaySettings.FullLevel, LevelStep = DisplaySettings.LevelStep;

    /// <summary>How loud the music plays, from none to full (#3033).</summary>
    public int MusicVolume { get; init => field = Math.Clamp(value, 0, FullLevel); } = FullLevel;

    /// <summary>How loud the sound effects play, from none to full (#3033).</summary>
    public int SoundVolume { get; init => field = Math.Clamp(value, 0, FullLevel); } = FullLevel;

    /// <summary>
    /// STEREO: a sound made by something in the room (an enemy, a door, a block breaking) is heard from its side of the
    /// display, where the cartridge plays every sound from where its own data puts it. On by default.
    /// </summary>
    public bool Stereo { get; init; } = true;

    /// <summary>The music's volume as a share of full.</summary>
    public float MusicShare => MusicVolume / (float)FullLevel;

    /// <summary>The sound effects' volume as a share of full.</summary>
    public float SoundShare => SoundVolume / (float)FullLevel;
}
