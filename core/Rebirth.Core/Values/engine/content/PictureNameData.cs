namespace Rebirth.Values;

/// <summary>
/// A name of a picture: the file that holds what it shows, how that is turned, and its size; or the parts it is drawn
/// from, in place of a file.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PictureNameData
{
    /// <summary>The id of the file, as sixteen hexadecimal digits; none for a picture drawn from parts.</summary>
    public string? Id { get; set; }

    /// <summary>
    /// The turn that makes what it shows from the file, as the number of its flags; none for one drawn from parts.
    /// </summary>
    public int? Turn { get; set; }

    /// <summary>Its width and height in the game's pixels.</summary>
    public List<int> Size { get; set; } = [];

    /// <summary>
    /// The pictures it is drawn from, each over those before it, within its size; none for a picture stored in a file.
    /// </summary>
    public List<PicturePartData>? Parts { get; set; }
}
