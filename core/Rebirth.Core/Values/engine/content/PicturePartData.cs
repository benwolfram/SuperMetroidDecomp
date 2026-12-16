namespace Rebirth.Values;

/// <summary>A part of a picture drawn from parts: another picture, by name, or a piece of one, where it lies and its turn.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PicturePartData
{
    /// <summary>The name of the picture drawn, one stored in a file of its own.</summary>
    public string Picture { get; set; } = "";

    /// <summary>How far its left edge lies from the left edge of the whole, in the game's pixels.</summary>
    public int X { get; set; }

    /// <summary>How far its top edge lies from the top edge of the whole, in the game's pixels.</summary>
    public int Y { get; set; }

    /// <summary>
    /// The piece of the picture it is, as where its corner lies in it across and down and its width and height, in the game's
    /// pixels; the whole of it when not given.
    /// </summary>
    public List<int>? From { get; set; }

    /// <summary>The turn it is drawn by, as the number of its flags, over its own name's; none, unturned.</summary>
    public int? Turn { get; set; }
}
