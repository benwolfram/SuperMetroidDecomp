namespace Rebirth.Values;

/// <summary>How a label of the options page looks.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OptionsLabelData
{
    /// <summary>Its bullet.</summary>
    public string Bullet { get; set; } = "";

    /// <summary>The colour of its letters.</summary>
    public string Letters { get; set; } = "";

    /// <summary>The colour of its field.</summary>
    public string Field { get; set; } = "";
}
