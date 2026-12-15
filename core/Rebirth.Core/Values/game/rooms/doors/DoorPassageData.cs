namespace Rebirth.Values;

/// <summary>
/// The pace of a passage through a door, <c>rooms/door_passage.json</c>, a file the game itself does not have: where it
/// or a value of it is missing, the passage goes at the cartridge's pace. A mod gives it to change the pace, as VARIA's
/// fast doors do (#3025). The fades, the door's own opening and closing and the room's load are as they are.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DoorPassageData
{
    /// <summary>The pixels an update the view is brought to a screen's boundary before the scroll; 1 where not given.</summary>
    public int? SquarePixelsPerUpdate { get; set; }

    /// <summary>The steps of the scroll taken each update, the last of them where one ends it; 1 where not given.</summary>
    public int? ScrollStepsPerUpdate { get; set; }
}
