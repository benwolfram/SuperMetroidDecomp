using System.Globalization;

namespace Game.Tests.Movies;

/// <summary>
/// The arguments a movie is played with, on a computer's command line after Godot's <c>--</c> (<see cref="MovieRunner"/>)
/// or in a device's file of them (<see cref="AndroidMovie"/>): the trace's folder, and optionally <c>--until N</c> to
/// stop, as agreeing, once the movie's update N has been played and found to agree.
/// </summary>
public static class MovieArguments
{
    /// <summary>The trace's folder, and the update to stop at (<see cref="int.MaxValue"/> for the movie's end).</summary>
    /// <exception cref="ArgumentException">No folder is given, or an argument is not one of these.</exception>
    public static (string Folder, int Until) Read(IReadOnlyList<string> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        if (arguments.Count == 0)
            throw new ArgumentException("Give the folder of the movie's trace.");
        int until = int.MaxValue;
        for (int index = 1; index < arguments.Count; index++)
        {
            if (arguments[index] == "--until" && index + 1 < arguments.Count)
                until = int.Parse(arguments[++index], CultureInfo.InvariantCulture);
            else
                throw new ArgumentException($"The argument \"{arguments[index]}\" is not known.");
        }

        return (arguments[0], until);
    }
}
