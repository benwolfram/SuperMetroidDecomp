namespace Rebirth.Values;

/// <summary>A release as GitHub lists it: its tag, its page and its files, of all it gives.</summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
public sealed partial class GitHubReleaseData
{
    /// <summary>Its tag.</summary>
    public string TagName { get; set; } = "";

    /// <summary>Its page.</summary>
    public string HtmlUrl { get; set; } = "";

    /// <summary>The files it carries.</summary>
    public List<GitHubReleaseAssetData> Assets { get; set; } = [];
}

/// <summary>A file a release carries: its name and where it is downloaded from.</summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
public sealed partial class GitHubReleaseAssetData
{
    /// <summary>Its file name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Where it is downloaded from.</summary>
    public string BrowserDownloadUrl { get; set; } = "";
}
