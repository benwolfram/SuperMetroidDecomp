using Rebirth.Json;

namespace Rebirth.Values;

/// <summary>
/// An image of SpriteSomething's layout: its boxes, how it is drawn, and the poses that draw it. What it does not give, it
/// takes from its parent. SpriteSomething's own file, it holds more than the game reads, which is passed over.
/// </summary>
[JsonSerializable]
[JsonTolerant]
[Rebirth.Shared.NotForMods("How a SpriteSomething sheet is laid out, which the import reads.")]
public sealed partial class SpriteSheetImageData
{
    /// <summary>Its box about Samus's middle: left, top, right and bottom.</summary>
    public List<int>? Dimensions { get; set; }

    /// <summary>How far it is shifted on the sheet, across and down.</summary>
    public List<int>? Shift { get; set; }

    /// <summary>The attributes of its sprites, in hexadecimal ("0x28"), whose palette it is drawn in.</summary>
    public string? Palette { get; set; }

    /// <summary>The colours of the sheet's palette block it is drawn in: the first, and the one past the last.</summary>
    [JsonName("import palette interval")]
    public List<int>? ImportPaletteInterval { get; set; }

    /// <summary>The poses and animation frames that draw it.</summary>
    [JsonName("used by")]
    public List<PoseFrame>? UsedBy { get; set; }

    /// <summary>The image it takes what it does not give from.</summary>
    public string? Parent { get; set; }

    /// <summary>Its boxes beyond its first, each left, top, right and bottom.</summary>
    [JsonName("extra area")]
    public List<List<int>>? ExtraArea { get; set; }

    /// <summary>"lower" for an image drawn under the images drawn with it.</summary>
    public string? Force { get; set; }

    /// <summary>How many times larger it is drawn on the sheet.</summary>
    public int? Scale { get; set; }

    /// <summary>The space it keeps before it (a negative spacer) or after it (a positive one); none where it gives none.</summary>
    public int? Spacer { get; set; }
}
