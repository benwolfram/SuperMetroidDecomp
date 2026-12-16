namespace Rebirth.Values;

/// <summary>A release as GitHub lists it: its tag and its page, of all it gives.</summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
[Rebirth.Shared.NotForMods("What GitHub answers.")]
public sealed partial class GitHubReleaseData
{
    /// <summary>Its tag.</summary>
    public string TagName { get; set; } = "";

    /// <summary>Its page.</summary>
    public string HtmlUrl { get; set; } = "";
}
