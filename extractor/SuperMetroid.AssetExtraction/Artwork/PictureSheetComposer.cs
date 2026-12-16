using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Composes a sprite sheet of pictures already composed (#1513): each picture once, under the frame names that show it, and
/// coloured in one colouring that covers every colour group the pictures use. A picture composed for one sheet and held by
/// this one is drawn as it was, because the colouring agrees with its own sheet's over those groups.
/// </summary>
internal static partial class PictureSheetComposer
{
    /// <summary>Composes the sheet of <paramref name="pictures"/>, in order, coloured in <paramref name="colouring"/>.</summary>
    /// <param name="pictures">The pictures, each with the frame names that show it; no name shows two of them.</param>
    /// <param name="colouring">The colouring, which covers every colour group each picture uses.</param>
    /// <param name="sheet">Names the sheet in failures.</param>
    /// <exception cref="InvalidDataException">
    /// The sheet holds no picture, a frame name shows two pictures, or the colouring leaves out a group a picture uses.
    /// </exception>
    internal static ComposedSpriteSheet Compose(NamedSheetPicture[] pictures, SheetPictureColouring colouring, string sheet)
    {
        Ensure.NotNull(pictures);
        Ensure.NotNull(colouring);
        if (pictures.Length == 0)
            throw new InvalidDataException($"Sheet {sheet} holds no picture.");
        // Frames that show the same pixels share one picture, each keeping its own origin, colour groups and depth (#1513).
        var held = new Dictionary<InkedPicture, InkedPicture>();
        var distinct = new List<InkedPicture>();
        var frames = new Dictionary<string, SpriteSheetFrameDocument>(StringComparer.Ordinal);
        foreach (NamedSheetPicture picture in pictures)
        {
            if (picture.Names.Count == 0)
                throw new InvalidDataException($"Sheet {sheet} holds a picture no frame shows.");
            if (ImageColourGroup.Every.Any(group => picture.Picture.Rows.Contains(group) && !colouring.Groups.Contains(group)))
                throw new InvalidDataException($"Sheet {sheet}'s colouring leaves out a colour group frame {picture.Names[0]} uses.");
            SpriteSheetFrameDocument frame = picture.Picture.Frame;
            if (!held.TryGetValue(frame.Picture, out InkedPicture? shared))
            {
                shared = frame.Picture;
                held.Add(shared, shared);
                distinct.Add(shared);
            }
            foreach (string name in picture.Names)
            {
                if (!frames.TryAdd(name, frame with { Picture = shared }))
                    throw new InvalidDataException($"Sheet {sheet} shows two pictures as frame {name}.");
            }
        }
        return new ComposedSpriteSheet(distinct, new SpriteSheetDocument
        {
            Palette = SpriteImageColours.Sprite, Colours = colouring.Colours(), PaletteBits = colouring.PaletteBits,
            Frames = frames, Shades = colouring.ShadeDocuments(),
        });
    }
}
