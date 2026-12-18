namespace Rebirth.Values;

/// <summary>A step of the opening: a card, a pan or a zoom.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TitleStepData
{
    /// <summary>A card.</summary>
    public TitleCardData? Card { get; set; }

    /// <summary>A pan.</summary>
    public TitlePanData? Pan { get; set; }

    /// <summary>A zoom.</summary>
    public TitleZoomData? Zoom { get; set; }
}
