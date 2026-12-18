namespace Rebirth.Values;

/// <summary>The colours of Ridley's arena in Norfair.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RidleyArenaData
{
    /// <summary>Its colours hidden.</summary>
    public ColourChangeData Hidden { get; set; } = new();

    /// <summary>The steps of its reveal.</summary>
    public List<ColourChangeData> Reveal { get; set; } = [];
}
