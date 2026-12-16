using Engine.World;

namespace Engine.Core;

/// <summary>
/// How the sounds and music that gameplay asks for come to be heard: whether each is let in, how long it waits, and
/// on which update it starts. <see cref="SoundRequests"/> asks it; the audio director plays what it starts. The
/// engine has none of its own: a game supplies its flow through <see cref="GameDefinition.CreateSoundFlow"/>. Whatever it keeps is the game's state,
/// moved on once an update and never by a sound device.
/// </summary>
public interface ISoundFlow
{
    /// <summary>The music playing, by name, as gameplay sees it; empty for silence.</summary>
    string Music { get; }

    /// <summary>
    /// The sound effects heard in the music playing, a sound by name; empty for none. They are no music: they play with
    /// the music, started and stopped with it, at the sounds' volume (#4743).
    /// </summary>
    string MusicSoundEffects { get; }

    /// <summary>
    /// Whether the music playing, and the sound effects heard in it, loop: played to their end and on from their loop,
    /// over and over, or played once. The flow says, never the music's files, which a player may put their own in
    /// place of (#4781).
    /// </summary>
    bool MusicLoops { get; }

    /// <summary>Whether a sound that was asked for is still waiting to be handed on to be heard.</summary>
    bool HasWaitingSounds { get; }

    /// <summary>Whether music that was asked for is still waiting to play.</summary>
    bool HasWaitingMusic { get; }

    /// <summary>Asks for a sound, as it is asked for in the update, and says what became of it.</summary>
    /// <param name="sound">The sound, by name.</param>
    /// <param name="channel">The channel the asker would have it sound on.</param>
    /// <param name="priority">How readily it gives way.</param>
    /// <param name="from">What it is heard from, carried to the sound started (<see cref="AcceptedSound.From"/>) and read by nothing else.</param>
    SoundAdmission Ask(string sound, string channel, SoundPriority priority, ISoundSource? from);

    /// <summary>Asks for every sound to stop, with the priority of a sound asked for.</summary>
    void AskSilence(SoundPriority priority);

    /// <summary>
    /// Asks for a fanfare: a piece heard in the music's place, after which the music there was comes back. When it
    /// comes back is the flow's to say: by a count of its own, or once what the fanfare was for is over
    /// (<see cref="EndFanfare"/>).
    /// </summary>
    /// <param name="fanfare">The fanfare, by name.</param>
    void AskFanfare(string fanfare);

    /// <summary>
    /// Says that what a fanfare was asked for is over, as its message closes. A flow that brings the music back by a
    /// count of its own does nothing here.
    /// </summary>
    void EndFanfare();

    /// <summary>Asks for the music to become <paramref name="music"/>, empty for silence, after a wait.</summary>
    /// <param name="music">The music, by name.</param>
    /// <param name="wait">How many updates it waits before it plays, once its turn has come; none for the shortest wait there is.</param>
    void AskMusic(string music, int wait);

    /// <summary>
    /// A room is being set up to be played: its version is chosen and nothing of the room has entered yet. Its
    /// version's music is asked for, in whatever way the flow asks for a room's music.
    /// </summary>
    void EnterRoom(Room room);

    /// <summary>Opens an update, before the mode in control plays it.</summary>
    /// <param name="musicTurn">Whether the music waiting gets its turn.</param>
    void OpenUpdate(bool musicTurn);

    /// <summary>Closes an update, after the mode in control has played it.</summary>
    /// <param name="work">Whether the music waiting gets a turn here, before the sounds', and how many turns the sounds get.</param>
    void CloseUpdate(ClosingSoundWork work);

    /// <summary>The sounds that started since they were last taken, in order. The audio director takes them once an update.</summary>
    IReadOnlyList<AcceptedSound> TakeStarted();

    /// <summary>The channels that are to fall silent at once, asked since this was last asked; asking takes them.</summary>
    IReadOnlyCollection<string> TakeSilenced();
}
