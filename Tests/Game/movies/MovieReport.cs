namespace Game.Tests.Movies;

/// <summary>
/// What a movie's play comes to, told as it is played: the first update on which the game and the cartridge differ,
/// with the updates before it and the room, or that every update played agreed. The movie runner
/// (<see cref="MovieRunner"/>) and the movie on a device (<see cref="AndroidMovie"/>) both tell it so, on the standard
/// output, and end with the code it gives: 0 when the movie agrees as far as it was played, 1 at the first difference,
/// and 3 when every update agrees but kinds of enemy the movie met are not compared yet (<see cref="CartridgeEnemies"/>).
/// </summary>
public sealed class MovieReport(MoviePlayback movie, int until)
{
    /// <summary>How many of the latest updates a difference is reported with.</summary>
    private const int Remembered = 12;

    private readonly Queue<string> _latest = new();

    /// <summary>
    /// Takes a step of the movie's play: gives the exit code once the movie is done with it, at a difference or at the
    /// update it was asked to stop at; null while it plays on.
    /// </summary>
    public int? After(MovieStep step)
    {
        ArgumentNullException.ThrowIfNull(step);
        if (!step.Ends)
            return null;
        MovieUpdate update = step.Update;
        _latest.Enqueue($"  update {update.Number} (movie frame {update.SourceFrame}, {update.Kind}) buttons {update.Buttons:X4} new {update.Pressed:X4}: {MovieCheck.Describe(movie.Session)}");
        if (_latest.Count > Remembered)
            _latest.Dequeue();

        if (step.Differences.Count > 0)
        {
            Console.WriteLine($"DIFFERENCE at update {update.Number} of {movie.Trace.Name} (movie frame {update.SourceFrame}, {update.Kind}):");
            foreach (string difference in step.Differences)
                Console.WriteLine("  " + difference);
            Console.WriteLine("The latest updates, as the game played them:");
            foreach (string line in _latest)
                Console.WriteLine(line);
            Console.WriteLine("The room, as the game has it:");
            foreach (string line in MovieCheck.DescribeRoom(movie.Session))
                Console.WriteLine(line);
            ReportUndecided();
            return 1;
        }

        if (update.Number >= until)
        {
            Console.WriteLine($"AGREED through update {update.Number} of {movie.Trace.Name}, as far as was asked.");
            ReportUndecided();
            return 0;
        }

        return null;
    }

    /// <summary>Tells that the movie has been played to its end, every update agreeing, and gives the exit code.</summary>
    public int Ended()
    {
        Console.WriteLine($"AGREED on all {movie.Trace.Updates.Count} updates of {movie.Trace.Name}.");
        if (ReportUndecided())
            return 3;
        Console.WriteLine($"PASSED {movie.Trace.Name}.");
        return 0;
    }

    /// <summary>Prints the kinds of enemy the movie has met that are not compared yet, and returns whether there are any.</summary>
    private bool ReportUndecided()
    {
        MovieCheck check = movie.Check;
        if (check.UndecidedEnemyKinds.Count == 0)
            return false;
        Console.WriteLine($"NOT COMPARED: {check.UndecidedEnemyKinds.Count} kinds of enemy met in play are not decided in CartridgeEnemies.cs: " +
            string.Join(" ", check.UndecidedEnemyKinds.Select(kind => $"${kind:X4}")));
        return true;
    }
}
