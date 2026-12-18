namespace Rebirth.Values;

/// <summary>The brackets about a field of the options page.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OptionsBracketsData
{
    /// <summary>The opening bracket.</summary>
    public string Open { get; set; } = "";

    /// <summary>The closing bracket.</summary>
    public string Close { get; set; } = "";
}
