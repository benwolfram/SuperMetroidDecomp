namespace Rebirth.Values;

/// <summary>The box a walking statue's footsteps throw dust about in.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ChozoFootstepScatterData
{
    /// <summary>How wide it is.</summary>
    public int Width { get; set; }

    /// <summary>How tall it is.</summary>
    public int Height { get; set; }

    /// <summary>How far across its middle lies from the statue's place.</summary>
    public int MiddleX { get; set; }

    /// <summary>How far down its middle lies from the statue's place.</summary>
    public int MiddleY { get; set; }
}
