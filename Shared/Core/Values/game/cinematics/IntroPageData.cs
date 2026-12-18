namespace Rebirth.Values;

/// <summary>A page of the opening's narration.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class IntroPageData
{
    /// <summary>The name of its words in the game's text.</summary>
    public string Text { get; set; } = "";

    /// <summary>The scene it leads to; none for the last page.</summary>
    public string? Scene { get; set; }

    /// <summary>Whether, subtitled, it waits for a second press.</summary>
    public bool? AwaitsSecondPress { get; set; }
}
