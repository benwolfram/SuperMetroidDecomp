namespace Rebirth.Values;

/// <summary>How the options page's labels look, lit and dim.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OptionsLabelsData
{
    /// <summary>A label lit.</summary>
    public OptionsLabelData Lit { get; set; } = new();

    /// <summary>A label dim.</summary>
    public OptionsLabelData Dim { get; set; } = new();
}
