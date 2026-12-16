namespace Rebirth.Values;

/// <summary>A release as GitHub lists it: its tag, its page, its notes and its files, of all it gives.</summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
public sealed partial class GitHubReleaseData
{
    /// <summary>Its tag.</summary>
    public string TagName { get; set; } = "";

    /// <summary>Its page.</summary>
    public string HtmlUrl { get; set; } = "";

    /// <summary>Its notes, in Markdown, as its page shows them; null where it has none.</summary>
    public string? Body { get; set; }

    /// <summary>The files it carries.</summary>
    public List<GitHubReleaseAssetData> Assets { get; set; } = [];
}

/// <summary>A file a release carries: its name, where it is downloaded from and its size.</summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Json.JsonTolerant]
public sealed partial class GitHubReleaseAssetData
{
    /// <summary>Its file name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Where it is downloaded from.</summary>
    public string BrowserDownloadUrl { get; set; } = "";

    /// <summary>Its size in bytes, which a download of it is measured against.</summary>
    public long Size { get; set; }
}
