namespace Rebirth.Values;

/// <summary>One pattern of Phantoon's flame rain.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PhantoonRainData
{
    /// <summary>The place on its path it rains from.</summary>
    public int PathPlace { get; set; }

    /// <summary>How far across it rains from.</summary>
    public int X { get; set; }

    /// <summary>How far down it rains from.</summary>
    public int Y { get; set; }
}
