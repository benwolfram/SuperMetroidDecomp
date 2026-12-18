namespace Rebirth.Values;

/// <summary>The pictures and colours the pause screen's options page is cut into.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OptionsPageData
{
    /// <summary>Its frame.</summary>
    public string Frame { get; set; } = "";

    /// <summary>Its title.</summary>
    public string Title { get; set; } = "";

    /// <summary>The colour of its letters.</summary>
    public string Letters { get; set; } = "";

    /// <summary>A box of options.</summary>
    public string Box { get; set; } = "";

    /// <summary>A heading of a box.</summary>
    public string Heading { get; set; } = "";

    /// <summary>How its labels look.</summary>
    public OptionsLabelsData Label { get; set; } = new();

    /// <summary>The brackets about a field.</summary>
    public OptionsBracketsData Brackets { get; set; } = new();

    /// <summary>A slider's knob.</summary>
    public string Knob { get; set; } = "";

    /// <summary>The selector.</summary>
    public string Selector { get; set; } = "";
}
