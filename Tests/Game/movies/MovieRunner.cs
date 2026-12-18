using Godot;

namespace Game.Tests.Movies;

/// <summary>
/// Plays one recorded movie through the game and checks the game against the cartridge on every update: the scene
/// <c>godot/movie.ps1</c> runs. The movie is played as <see cref="MoviePlayback"/> plays it, straight through, and it
/// stops at the first update on which the game and the cartridge differ.
/// </summary>
/// <remarks>
/// Arguments, after Godot's <c>--</c>: the trace's folder, and optionally <c>--until N</c> to stop, as agreeing, once
/// the movie's update N has been played and found to agree. It ends with the code its report gives
/// (<see cref="MovieReport"/>), or 2 on an error.
/// </remarks>
public partial class MovieRunner : Node
{
    /// <inheritdoc/>
    public override void _Ready()
    {
        int exitCode;
        try
        {
            exitCode = Run(OS.GetCmdlineUserArgs());
        }
        catch (Exception exception)
        {
            // The process boundary: nothing may escape to the engine, which would log it and carry on.
            Console.Error.WriteLine(exception.ToString());
            exitCode = 2;
        }

        GetTree().Quit(exitCode);
    }

    private int Run(string[] arguments)
    {
        (string folder, int until) = MovieArguments.Read(arguments);
        using var movie = new MoviePlayback(this, folder, MovieFolders.OfProject(), session => new Engine.Audio.AudioDirector(session), _ => { }, new Game.Tools.RecordedLook(Lights: true, Effects3D: true));
        var report = new MovieReport(movie, until);
        foreach (MovieStep step in movie.Play())
        {
            if (report.After(step) is { } exitCode)
                return exitCode;
        }

        return report.Ended();
    }
}
