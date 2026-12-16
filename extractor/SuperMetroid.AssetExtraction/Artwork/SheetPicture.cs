using SuperMetroid.Core;
using System.Text;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// One composed picture of a sheet (#1513), with the origin, colour groups and depth its frame document names, so it can be
/// held by another sheet and drawn as it was. What it shows in each shade is its sheet's colouring over <see cref="Rows"/>,
/// which it does not hold.
/// </summary>
internal sealed partial class SheetPicture
{
    /// <summary>The picture <paramref name="frame"/> shows, drawn as it draws it.</summary>
    internal SheetPicture(SpriteSheetFrameDocument frame)
    {
        Frame = Ensure.NotNull(frame);
        ImageColourGroups rows = frame.ColourGroups;
        foreach (ComposedInk ink in frame.Picture.Inks)
        {
            if (ink != ComposedInk.None)
                rows = rows.With(ImageColourGroup.Numbered(ink.Group));
        }
        Rows = rows;
    }

    /// <summary>The frame document that shows the picture: the picture, with the origin, colour groups and depth it is drawn with.</summary>
    internal SpriteSheetFrameDocument Frame { get; }

    /// <summary>
    /// The colour groups whose colours a draw of the picture shows: those its pixels ink and those its frame names. Its
    /// sheet's colours and shades of every other group say nothing about it.
    /// </summary>
    internal ImageColourGroups Rows { get; }

    /// <summary>
    /// What a draw of the picture shows in <paramref name="colouring"/>, its sprite sheet's colouring over <see cref="Rows"/>
    /// (#1544): its size, origin and depth, how each pixel shows its colour once extracted, the colour
    /// named by the order the picture first shows its colours, and the colouring's colours and shades over those colours. Its palette indices and colour groups are left out, as the extracted image names its own colours.
    /// </summary>
    internal SheetPictureLook LookIn(SheetPictureColouring colouring)
    {
        Ensure.NotNull(colouring);
        var shown = new List<int>();
        var orderOf = new Dictionary<int, int>();
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
        {
            InkedPicture picture = Frame.Picture;
            writer.Write(picture.Size.X);
            writer.Write(picture.Size.Y);
            writer.Write(Frame.Origin.X);
            writer.Write(Frame.Origin.Y);
            writer.Write(Frame.Depth?.ToString() ?? "none");
            foreach (ComposedInk painted in picture.Inks)
            {
                int ink = painted.PlaceIn(SpriteImageColours.Sprite);
                ComposedPixelKind kind = SheetConversion.KindOf(SpriteImageColours.Sprite, ink);
                writer.Write((byte)kind);
                if (kind == ComposedPixelKind.Transparent)
                    continue;
                if (!orderOf.TryGetValue(ink, out int order))
                {
                    orderOf.Add(ink, order = shown.Count);
                    shown.Add(ink);
                }
                writer.Write((byte)order);
            }
            colouring.WriteShown(writer, shown);
        }
        return new SheetPictureLook(Convert.ToHexString(Sha256Hash.HashData(stream.GetBuffer().AsSpan(0, checked((int)stream.Length)))), [.. shown]);
    }
}
