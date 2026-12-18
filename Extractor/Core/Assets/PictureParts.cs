namespace SuperMetroid.Core.Assets;

/// <summary>
/// Names the two parts a picture of a room's or a screen's tiles is extracted as (#1634): what of it is drawn behind the
/// actors that pass in front of the room's back tiles, under the picture's own name, and what is drawn in front of them,
/// under <see cref="InFront"/>'s. Which tiles lie in front is level design; the extractor decides it once and installs each
/// part as a picture of its own, so a picture is only pixels and a layer's passes choose pictures, not pixels. A part that
/// shows nothing is not extracted at all (#1636): a picture with no in-front part has nothing in front, and one with no
/// part behind has nothing behind. A picture that shows nothing at all is named by the sheet as one that shows nothing,
/// so the draw that chooses it draws nothing, and a picture the sheet neither installs nor names is missing
/// (<c>SpriteSheet.HoldsPicture</c>, <c>SpriteSheet.Picture</c>).
/// </summary>
public static partial class PictureParts
{
    /// <summary>The mark that ends the name of a picture's in-front part.</summary>
    private const string InFrontMark = "^front";

    /// <summary>The written name of the in-front part of the picture named <paramref name="name"/>.</summary>
    /// <exception cref="ArgumentException">The name is empty.</exception>
    public static string InFront(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        return name + InFrontMark;
    }
}
