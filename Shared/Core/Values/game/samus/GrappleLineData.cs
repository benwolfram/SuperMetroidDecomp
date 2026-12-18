namespace Rebirth.Values;

/// <summary>The pictures of the grapple beam's line.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GrappleLineData
{
    /// <summary>How far apart its pictures lie.</summary>
    public int Spacing { get; set; }

    /// <summary>How many updates each picture is held.</summary>
    public int PictureUpdates { get; set; }

    /// <summary>How many updates the first picture is held.</summary>
    public int FirstPictureUpdates { get; set; }

    /// <summary>The sets of pictures of the rope.</summary>
    public List<List<string>> Rope { get; set; } = [];

    /// <summary>The set of pictures of the rope at each angle.</summary>
    public List<int> RopeOfAngle { get; set; } = [];

    /// <summary>The pictures of its end.</summary>
    public List<string> End { get; set; } = [];

    /// <summary>How many updates each picture of its end is held.</summary>
    public int EndUpdates { get; set; }

    /// <summary>Where its pictures lie from its points.</summary>
    public Point Offset { get; set; } = new();
}
