namespace Engine.World;

/// <summary>
/// The range a player's place across their screen is held into as they arrive through an exit, in a world laid out anew
/// (<see cref="WorldLayout.ArrivalClamps"/>, #5242): a sand fall joined to another room's than its own lets the player
/// through at their place within their screen, which may lie in the rock beside the shaft they fall into. Both are pixels
/// within the screen, as the cartridge's low byte of a place across it counts them.
/// </summary>
/// <param name="Least">The least place across the screen.</param>
/// <param name="Most">The most.</param>
public readonly record struct ArrivalClamp(int Least, int Most)
{
    private const char Bar = '|';

    /// <summary>It as a save keeps it: the least and the most, a bar between them.</summary>
    public string Written => $"{Least}{Bar}{Most}";

    /// <summary>The one <paramref name="written"/> writes.</summary>
    /// <exception cref="InvalidDataException">It writes none.</exception>
    public static ArrivalClamp Read(string written)
    {
        ArgumentNullException.ThrowIfNull(written);
        string[] parts = written.Split(Bar);
        return parts.Length == 2
            && int.TryParse(parts[0], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int least)
            && int.TryParse(parts[1], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int most)
            && least <= most
            ? new ArrivalClamp(least, most)
            : throw new InvalidDataException($"\"{written}\" is not the range a place across the screen is held into: the least and the most, a bar between them.");
    }
}
