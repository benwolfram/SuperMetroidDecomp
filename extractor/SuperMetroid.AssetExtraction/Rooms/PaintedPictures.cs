using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Gathers the pictures of one background sheet as its composer paints them, each on a canvas of its own, with the frame that
/// shows each. Pictures that are the same, pixel for pixel, are held once (#1513).
/// </summary>
/// <param name="kind">How the sheet is coloured.</param>
internal sealed partial class PaintedPictures(SpriteImageColours kind)
{
    /// <summary>Each distinct picture, by itself.</summary>
    private readonly Dictionary<InkedPicture, InkedPicture> held = [];

    /// <summary>The pictures in the order they were painted, but for the parts in front of pictures extracted as two.</summary>
    private readonly List<InkedPicture> pictures = [];

    /// <summary>The parts in front of the pictures extracted as two, which come after every other picture.</summary>
    private readonly List<InkedPicture> inFront = [];

    /// <summary>The frames by name.</summary>
    private readonly Dictionary<string, SpriteSheetFrameDocument> frames = new(StringComparer.Ordinal);

    /// <summary>The names of the frames that show nothing.</summary>
    private readonly List<string> blank = [];

    /// <summary>Takes what <paramref name="canvas"/> holds as the whole picture of the frame <paramref name="name"/>, placed from <paramref name="origin"/>.</summary>
    /// <exception cref="InvalidDataException">A frame of the name was taken before.</exception>
    internal void Add(string name, RoomTileCanvas canvas, Offset16<ImagePixels> origin = default) =>
        AddFrame(name, pictures, new InkedPicture(Ensure.NotNull(canvas).Size, canvas.Inks), origin);

    /// <summary>
    /// Takes what <paramref name="canvas"/> holds as the picture of the frame <paramref name="name"/> in its two parts
    /// (#1634, <see cref="PictureParts"/>): the pixels painted from back tiles under the frame's own name and those painted
    /// from front tiles under <see cref="PictureParts.InFront"/>'s. A part that inks no pixel is not extracted at all (#1636),
    /// neither as a frame nor by name; a frame neither part of which inks a pixel is named once, by its own name, as one that
    /// shows nothing.
    /// </summary>
    /// <remarks>
    /// A part shows nothing at the pixels of the other part's tiles. Of a four-bit picture such a pixel is transparent. A
    /// two-bit picture keeps a colour at every pixel, its clear pixels showing their group's first colour where their layer is
    /// drawn opaque, so there each part keeps every clear pixel of the picture and shows the other part's opaque pixels as
    /// clear pixels of their own group: the parts differ only where one of them is opaque. A two-bit picture that inks no
    /// opaque pixel is extracted whole, as its clear pixels still show where its layer is drawn opaque.
    /// </remarks>
    /// <param name="name">The frame's name.</param>
    /// <param name="canvas">The painted picture.</param>
    /// <param name="keepsEmpty">
    /// Whether a picture that inks no opaque pixel is extracted whole rather than named as one that shows nothing, as a picture
    /// written over a room's layer is, which covers the layer wherever it lies.
    /// </param>
    /// <param name="origin">The frame's origin, from the picture's top-left pixel.</param>
    /// <exception cref="InvalidDataException">A frame of the name was taken before.</exception>
    internal void AddParts(string name, RoomTileCanvas canvas, bool keepsEmpty = false, Offset16<ImagePixels> origin = default)
    {
        Ensure.NotNull(canvas);
        bool twoBit = Ensure.Listed(SpriteImageColourDefinitions.Colourings, kind).TwoBitCharacters;
        bool behind = false, front = false;
        for (int pixel = 0; pixel < canvas.Inks.Length; pixel++)
        {
            if (canvas.Inks[pixel].IsClear)
                continue;
            if (canvas.FrontTiles[pixel])
                front = true;
            else
                behind = true;
        }
        if (behind && front)
        {
            var backInks = new ComposedInk[canvas.Inks.Length];
            var frontInks = new ComposedInk[canvas.Inks.Length];
            for (int pixel = 0; pixel < canvas.Inks.Length; pixel++)
            {
                ComposedInk ink = canvas.Inks[pixel];
                ComposedInk nothing = ink.IsClear ? ink : twoBit ? ink.GroupClear : ComposedInk.None;
                (backInks[pixel], frontInks[pixel]) = canvas.FrontTiles[pixel] ? (nothing, ink) : (ink, nothing);
            }
            AddFrame(name, pictures, new InkedPicture(canvas.Size, backInks), origin);
            AddFrame(PictureParts.InFront(name), inFront, new InkedPicture(canvas.Size, frontInks), origin);
        }
        else if (front)
            AddFrame(PictureParts.InFront(name), pictures, new InkedPicture(canvas.Size, canvas.Inks), origin);
        else if (behind || twoBit || keepsEmpty)
            Add(name, canvas, origin);
        else
        {
            pictures.Add(Held(new InkedPicture(canvas.Size, canvas.Inks)));
            blank.Add(name);
        }
    }

    /// <summary>The sheet of every picture taken, coloured in <paramref name="colours"/>.</summary>
    internal ComposedSpriteSheet ToSheet(RgbColor[] colours) => new([.. pictures, .. inFront], new SpriteSheetDocument
    {
        Palette = kind,
        Colours = [.. Ensure.NotNull(colours)],
        Frames = frames,
        Blank = blank.Count == 0 ? null : [.. blank],
    });

    /// <summary>Adds <paramref name="picture"/> to <paramref name="order"/>, shown by the frame <paramref name="name"/>.</summary>
    /// <exception cref="InvalidDataException">A frame of the name was taken before.</exception>
    private void AddFrame(string name, List<InkedPicture> order, InkedPicture picture, Offset16<ImagePixels> origin)
    {
        InkedPicture shared = Held(picture);
        order.Add(shared);
        if (!frames.TryAdd(name, new SpriteSheetFrameDocument { Picture = shared, Origin = origin }))
            throw new InvalidDataException($"A sheet pictures {name} twice.");
    }

    /// <summary>The picture held that is the same as <paramref name="picture"/>, which is held from now on where none is.</summary>
    private InkedPicture Held(InkedPicture picture)
    {
        if (held.TryGetValue(picture, out InkedPicture? same))
            return same;
        held.Add(picture, picture);
        return picture;
    }
}
