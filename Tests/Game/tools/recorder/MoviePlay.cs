using Engine.Audio;
using Engine.Core;
using Game.Tests.Movies;
using Godot;

namespace Game.Tools;

/// <summary>
/// A recorded movie, as the recorder plays it: as the movie runner plays it (<see cref="MoviePlayback"/>), the game
/// checked against the cartridge on every update of the movie, one update of the game a frame. Its last update to
/// record is the one that ends the movie's last update, or its update <c>until</c>. Where the game differs from the
/// cartridge it plays on, as the recording is of what the game does; each update of the movie it differed on is
/// counted, and the first is told of as it happens and in its account.
/// </summary>
public sealed class MoviePlay : IRecordedPlay
{
    private readonly MoviePlayback _movie;
    private readonly IEnumerator<MovieStep> _steps;
    private readonly int _until;
    private MovieUpdate? _update;
    private string? _firstDifference;
    private int _differing;

    /// <summary>
    /// Begins the movie whose trace is the folder <paramref name="folder"/> under <paramref name="host"/>, its sound
    /// played into <paramref name="sound"/>, to record through its update <paramref name="until"/>, drawn in
    /// <paramref name="look"/>.
    /// </summary>
    public MoviePlay(Node host, ISoundOutput sound, string folder, int until, RecordedLook look)
    {
        ArgumentNullException.ThrowIfNull(sound);
        _movie = new MoviePlayback(host, folder, MovieFolders.OfProject(), session => new AudioDirector(session, sound), loop => loop.FitToWindow(), look);
        _steps = _movie.Play().GetEnumerator();
        _until = until;
    }

    /// <inheritdoc/>
    public GameSession Session => _movie.Session;

    /// <inheritdoc/>
    public string Place => _update is { } update ? $"movie update {update.Number}" : "";

    /// <inheritdoc/>
    public string Account =>
        $"The movie {_movie.Trace.Name} " + (_firstDifference is null
            ? "agreed with the cartridge on every update recorded."
            : $"differed from the cartridge on {_differing} updates recorded, the first {_firstDifference}");

    /// <inheritdoc/>
    public bool Step()
    {
        if (!_steps.MoveNext())
            throw new InvalidOperationException("The movie was played past its last update.");
        MovieStep step = _steps.Current;
        _update = step.Update;
        if (!step.Ends)
            return false;
        if (step.Differences.Count > 0)
        {
            _differing++;
            if (_firstDifference is null)
            {
                _firstDifference = $"at update {step.Update.Number} (movie frame {step.Update.SourceFrame}): {string.Join("; ", step.Differences)}";
                GD.Print($"DIFFERENCE {_firstDifference}");
            }
        }

        return step.Last || step.Update.Number >= _until;
    }

    /// <summary>Ends the game and closes the movie.</summary>
    public void Dispose()
    {
        _steps.Dispose();
        _movie.Dispose();
    }
}
