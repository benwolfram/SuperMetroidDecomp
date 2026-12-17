using Rebirth.Shared;

namespace Rebirth.Values;

/// <summary>Where an input of a touch scheme is laid over play, until the player moves it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ScreenControlData
{
    /// <summary>Where on the display's edge it is placed from.</summary>
    public ScreenCorner Corner { get; set; }

    /// <summary>How far its middle is from there, across and down or up, inward, in the game's pixels.</summary>
    public Point At { get; set; } = new();

    /// <summary>How wide and tall it is, in the game's pixels.</summary>
    public int Size { get; set; }
}
