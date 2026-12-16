using Rebirth.Json;

namespace Rebirth.Values;

/// <summary>
/// SpriteSomething's layout of a sprite sheet of Samus: its images, row by row, and the border about each. Its own
/// file, it holds more than the game reads, which is passed over.
/// </summary>
[JsonSerializable]
[JsonTolerant]
[Rebirth.Shared.NotForMods("How a SpriteSomething sheet is laid out, which the import reads.")]
public sealed partial class SpriteSheetLayoutData
{
    /// <summary>The width of the border about each image, in pixels.</summary>
    public int BorderSize { get; set; }

    /// <summary>Its rows of images, from the top, each by name.</summary>
    public List<List<string>> Layout { get; set; } = [];

    /// <summary>Its images, by name.</summary>
    public Dictionary<string, SpriteSheetImageData> Images { get; set; } = [];
}
