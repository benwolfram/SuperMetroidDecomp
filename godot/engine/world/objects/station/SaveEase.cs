namespace Engine.World.Objects;

/// <summary>How a game eases the saves its stations make, apart from the cartridge's way.</summary>
[Flags]
public enum SaveEase
{
    /// <summary>As the cartridge saves.</summary>
    None = 0,

    /// <summary>
    /// The station works for its fast span (<see cref="Station.FastSaveUpdates"/>) in place of its usual one.
    /// </summary>
    Fast = 1,

    /// <summary>
    /// The station asks nothing, and saves as its work ends; a player who presses left, right or jump before then is
    /// let go with nothing saved.
    /// </summary>
    NoPrompt = 2,

    /// <summary>
    /// That the save is done is told in a notice play goes on under (<see cref="Core.GameSession.RequestNotice"/>), not
    /// a message the player must dismiss.
    /// </summary>
    NoPause = 4,

    /// <summary>
    /// A no to the station's question holds only while the player stays in it: one who steps out and back in is asked
    /// again. The cartridge's station asks nothing more until its room is entered again.
    /// </summary>
    AsksAgain = 8,
}
