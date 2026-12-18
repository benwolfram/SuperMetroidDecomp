using Engine.Core;
using Game.Compatibility;
using Godot;

namespace Game.Tests.Movies;

/// <summary>
/// The game as a movie's host begins it: the game's own definition, with the one thing a host of a recording
/// supplies in place of the game's own, the timing of the hardware the recording was made on. Its sound program
/// answers when the cartridge's answered (<see cref="CapturedSoundProgram"/>), its doors load their rooms at the
/// pace the console did (<see cref="CapturedRoomLoadPace"/>), and its sets of music take the frames the console's
/// did (<see cref="CapturedMusicLoadTime"/>).
/// </summary>
public partial class MovieGame : SuperMetroid, IPlaysMovie
{
    /// <summary>The pace its doors load their rooms at.</summary>
    internal CapturedRoomLoadPace Loads { get; } = new();

    /// <summary>How long its sets of music take to load.</summary>
    internal CapturedMusicLoadTime MusicLoads { get; } = new();

    /// <inheritdoc/>
    public bool PlaysMovie => true;

    /// <inheritdoc/>
    protected override IRoomLoadPace RoomLoadPace => Loads;

    /// <summary>A recording plays as the cartridge played it: with none of the tester's assists, whatever they last kept.</summary>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();

    /// <summary>The sound program of the game last begun; null before one is.</summary>
    internal CapturedSoundProgram? Program { get; private set; }

    /// <summary>The definition <paramref name="game"/>, everything it was given kept, as a movie's host begins it.</summary>
    public static MovieGame Of(GameDefinition game) => GameHosting.Of<MovieGame>(game);

    /// <inheritdoc/>
    public override ISoundFlow CreateSoundFlow(Engine.Content.ContentLibrary content)
    {
        Program = new CapturedSoundProgram(new SoundProgramClock(CartridgeSounds.Libraries));
        return new CartridgeSounds(content, Program, MusicLoads);
    }
}
