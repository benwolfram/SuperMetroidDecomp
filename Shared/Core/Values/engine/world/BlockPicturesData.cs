namespace Rebirth.Values;

/// <summary>The pictures of a block.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BlockPicturesData
{
    /// <summary>Its picture intact.</summary>
    public string? Intact { get; set; }

    /// <summary>The pictures of its parts intact, for a block drawn in parts.</summary>
    public List<string>? IntactParts { get; set; }

    /// <summary>Its picture hidden.</summary>
    public string? Hidden { get; set; }
}
