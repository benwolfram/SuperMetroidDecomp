namespace Engine.World;

/// <summary>
/// A named point of a room's update at which something has just happened, which rules answer (<see cref="MomentRule"/>,
/// #4978). Each is called where it happens, at once (<see cref="Room.Happens"/>), and its rules act before anything else is
/// played. The engine's are <see cref="RoomMoments"/>; a game has its own beside them
/// (<see cref="Core.GameDefinition.Moments"/>).
/// </summary>
/// <param name="Name">What data calls it, in lower-case words joined by underscores.</param>
public sealed record Moment(string Name);
