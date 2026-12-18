namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// The escape animals' rescue walls (#1862, #2034): the column each of the four draws lays, from
/// <see cref="EscapeAnimalObjectDrawDefinitions"/>, and the extracted picture each shows.
/// </summary>
internal static partial class EscapeAnimalWalls
{
    /// <summary>The wall's four frames, pictured by the extracted reveals and walls.</summary>
    internal static RoomObjectDrawFamily<EscapeAnimalDraw> Family { get; } =
        new RoomObjectDrawFamily<EscapeAnimalDraw>("reveal and wall",
            frame => RoomObjectDrawFamily<EscapeAnimalDraw>.Defined(EscapeAnimalObjectDrawDefinitions.Shapes, frame));
}
