namespace Game.Tests.Movies;

/// <summary>
/// A game of the checks' that may be played as a movie (#5102): begun by what plays a recording of the cartridge or renders
/// one (<see cref="Settings.CartridgePlay.PlaysMovie"/>).
/// </summary>
public interface IPlaysMovie
{
    /// <summary>Whether it is played as a movie.</summary>
    bool PlaysMovie { get; }
}
