namespace Engine.World;

/// <summary>
/// The escape of a world laid out anew (<see cref="WorldLayout.Escape"/>, #5242), which may lead through any room of it:
/// what is so of the world from its beginning on, whether its stations save through it, what more the player's beam
/// opens through it, and how long it lasts.
/// </summary>
/// <param name="RecordsAsItBegins">The facts recorded as it begins, so that no room the way out leads through is held shut.</param>
/// <param name="StationsSave">Whether a station saves while it is under way.</param>
/// <param name="BeamAlsoCarries">The kinds of hit the player's strongest beam carries besides its own while it is under way, by name.</param>
/// <param name="Time">How long it lasts, in hundredths of a second; null for the game's own time.</param>
public sealed record LayoutEscape(IReadOnlyList<string> RecordsAsItBegins, bool StationsSave, IReadOnlyList<string> BeamAlsoCarries, int? Time);
