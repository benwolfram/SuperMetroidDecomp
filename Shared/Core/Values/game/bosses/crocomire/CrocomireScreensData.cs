namespace Rebirth.Values;

/// <summary>The screens of Crocomire's rooms.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrocomireScreensData
{
    /// <summary>The screens behind the wall.</summary>
    public List<Point> BehindWall { get; set; } = [];

    /// <summary>The screens of the arena.</summary>
    public List<Point> Arena { get; set; } = [];

    /// <summary>The screen of the hidden wall.</summary>
    public Point HiddenWall { get; set; } = new();

    /// <summary>The screen left of the bridge.</summary>
    public Point BridgeLeft { get; set; } = new();

    /// <summary>The screen of the bridge.</summary>
    public Point Bridge { get; set; } = new();

    /// <summary>Where across the screen left of the bridge is shut from.</summary>
    public int BridgeLeftShutFromX { get; set; }
}
