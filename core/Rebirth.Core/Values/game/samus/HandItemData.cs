namespace Rebirth.Values;

/// <summary>Something Samus can take in her hand: what firing with it fires.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HandItemData
{
    /// <summary>The weapon fired with it in her hand; empty for none, and the beam when not given.</summary>
    public string? Fires { get; set; }

    /// <summary>The weapon laid with it chosen in the morph ball; empty for none, and the bomb when not given.</summary>
    public string? FiresInBall { get; set; }
}
