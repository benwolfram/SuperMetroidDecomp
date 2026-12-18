namespace Rebirth.Values;

/// <summary>Where the pictures of the charge flare of some beams lie.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FlarePicturesData
{
    /// <summary>The folder of the pictures.</summary>
    public string Folder { get; set; } = "";

    /// <summary>How far across they lie.</summary>
    public int X { get; set; }

    /// <summary>How far down they lie.</summary>
    public int Y { get; set; }
}
