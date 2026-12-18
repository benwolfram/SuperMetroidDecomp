namespace Rebirth.Values;

/// <summary>The floor drawing back to its own size.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TitleZoomData : TitleSceneData
{
    /// <summary>How much it grows each time.</summary>
    public Pixels GrowsBy { get; set; }

    /// <summary>How many updates pass between growths.</summary>
    public int Every { get; set; }
}
