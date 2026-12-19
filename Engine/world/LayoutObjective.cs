namespace Engine.World;

/// <summary>
/// One of the objectives of a world laid out anew (<see cref="WorldLayout.Objectives"/>, #5242): done once play has
/// recorded its fact, named on the page that lists them by its words beneath its kind's, and marked on the map, until
/// it is done, on cells of its room.
/// </summary>
/// <param name="Done">The fact play records as what it asks for is done.</param>
/// <param name="Words">The words that name it.</param>
/// <param name="Kind">The words that name its kind, beneath which it is listed.</param>
/// <param name="Room">The scene of the room whose cells the map marks for it.</param>
/// <param name="Cells">The cells of that room the map marks, from its top-left one.</param>
public sealed record LayoutObjective(string Done, string Words, string Kind, string Room, IReadOnlyList<Godot.Vector2I> Cells);
