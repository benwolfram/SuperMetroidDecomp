namespace Rebirth.Values;

/// <summary>A move across the floor, which ends where it says.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TitlePanData : TitleSceneData
{
    /// <summary>How far it moves across each update.</summary>
    public Pixels MoveX { get; set; }

    /// <summary>How far it moves down each update.</summary>
    public Pixels MoveY { get; set; }

    /// <summary>How it ends: "x_below" or "y_at_least".</summary>
    public string Ends { get; set; } = "";

    /// <summary>Where it ends.</summary>
    public int At { get; set; }
}
