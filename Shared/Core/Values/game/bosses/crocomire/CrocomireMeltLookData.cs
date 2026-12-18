namespace Rebirth.Values;

/// <summary>The look of a row of Crocomire melting.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrocomireMeltLookData
{
    /// <summary>The height it holds from.</summary>
    public int FromY { get; set; }

    /// <summary>Its timeline.</summary>
    public string Timeline { get; set; } = "";
}
