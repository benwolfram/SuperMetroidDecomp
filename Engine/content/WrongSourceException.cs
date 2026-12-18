namespace Engine.Content;

/// <summary>
/// The file given to an <see cref="AssetsMaker"/> is not one its assets can be made from: another game's, another
/// revision of it, or no such file at all. Its message is written for the player, who chose the file and may choose
/// another (#4672), in the setup's words (<see cref="AssetsMaker.Words"/>, #4834).
/// </summary>
public sealed class WrongSourceException(string message) : Exception(message);
