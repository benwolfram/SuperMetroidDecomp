namespace Rebirth.Values;

/// <summary>How an item held in a shell is heard as it is collected, where that differs from its kind's own.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ItemInShellData
{
    /// <summary>Its sound; its kind's own when not given.</summary>
    public string? Sound { get; set; }

    /// <summary>Its fanfare; its kind's own when not given.</summary>
    public string? Fanfare { get; set; }
}
