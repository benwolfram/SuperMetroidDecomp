namespace Game.Sprites;

/// <summary>
/// The layout of a sprite sheet of Samus made for the cartridge, SpriteSomething's (#4757): where on the sheet each of
/// its images lies, and which of the cartridge's poses and animation frames draw it. The sheet is cut into its images
/// as SpriteSomething cuts it: row by row from the top, each row as tall as its tallest image and a border, its images
/// side by side in the middle of the sheet's width, each in a border. The layout is SpriteSomething's own file, shipped
/// with the game beside its licence.
/// </summary>
public sealed class SpriteSheetLayout
{
    /// <summary>The layout's file, within the game.</summary>
    public const string File = "res://game/sprites/spritesomething/layout.json";

    /// <summary>The image the sheet's colours are drawn in, a block of each, row by row.</summary>
    public const string PaletteBlock = "palette_block";

    private readonly Dictionary<string, SpriteSheetImageData> _images;
    private readonly int _border;
    private readonly string[][] _rows;

    /// <summary>Every image's name by the pose, written as the layout writes it ("0x01"), and the animation frame that draw it.</summary>
    private readonly Dictionary<(string Pose, int Frame), List<string>> _drawing = [];

    private SpriteSheetLayout(SpriteSheetLayoutData layout)
    {
        _images = layout.Images;
        _border = layout.BorderSize;
        _rows = [.. layout.Layout.Select(row => row.ToArray())];
        foreach ((string name, SpriteSheetImageData image) in _images)
        {
            if (image.UsedBy is not { } users)
                continue;
            foreach (PoseFrame user in users)
            {
                (string Pose, int Frame) key = (user.Pose, user.Frame);
                if (!_drawing.TryGetValue(key, out List<string>? names))
                    _drawing[key] = names = [];
                names.Add(name);
            }
        }
    }

    /// <summary>The layout the game ships.</summary>
    public static SpriteSheetLayout Read()
    {
        string text = Godot.FileAccess.GetFileAsString(File);
        if (text.Length == 0)
            throw new IOException($"The sprite sheet layout {File} could not be read: {Godot.FileAccess.GetOpenError()}.");
        var layout = new SpriteSheetLayoutData();
        try
        {
            layout.Deserialize(text);
        }
        catch (Rebirth.Json.JsonReadException exception)
        {
            throw new InvalidDataException($"The sprite sheet layout {File} cannot be read: {exception.Message}", exception);
        }

        return new SpriteSheetLayout(layout);
    }

    /// <summary>
    /// The images that draw the cartridge's pose <paramref name="pose"/> at its animation frame <paramref name="frame"/>,
    /// in order of their names; none for one the layout does not name, which a sheet patched into the cartridge draws as
    /// nothing.
    /// </summary>
    public IReadOnlyList<string> Drawing(int pose, int frame) =>
        _drawing.TryGetValue(($"0x{pose:X2}", frame), out List<string>? names) ? [.. names.Order(StringComparer.Ordinal)] : [];

    /// <summary>A property of an image, its own or the one it is made from's; null where neither has it.</summary>
    private T? Property<T>(string image, Func<SpriteSheetImageData, T?> property)
        where T : class
    {
        for (string? name = image; name is not null;)
        {
            SpriteSheetImageData entry = Image(name);
            if (property(entry) is { } found)
                return found;
            name = entry.Parent;
        }

        return null;
    }

    /// <inheritdoc cref="Property{T}(string, Func{SpriteSheetImageData, T})"/>
    private T? Value<T>(string image, Func<SpriteSheetImageData, T?> property)
        where T : struct
    {
        for (string? name = image; name is not null;)
        {
            SpriteSheetImageData entry = Image(name);
            if (property(entry) is { } found)
                return found;
            name = entry.Parent;
        }

        return null;
    }

    private SpriteSheetImageData Image(string name) => _images.TryGetValue(name, out SpriteSheetImageData? entry)
        ? entry
        : throw new InvalidDataException($"The sprite sheet layout has no image {name}.");

    private static Box BoxOf(List<int> box) => new(box[0], box[1], box[2], box[3]);

    /// <summary>The boxes an image is laid in, relative to Samus's middle: its dimensions, then its extra areas.</summary>
    public IReadOnlyList<Box> Boxes(string image) =>
        [BoxOf(Property(image, entry => entry.Dimensions) ?? throw new InvalidDataException($"The sprite sheet layout's image {image} has no dimensions.")),
            .. (Property(image, entry => entry.ExtraArea) ?? []).Select(BoxOf)];

    /// <summary>The top-left corner of all an image's boxes, where its cut picture lies relative to Samus's middle.</summary>
    public (int X, int Y) Corner(string image)
    {
        IReadOnlyList<Box> boxes = Boxes(image);
        return (boxes.Min(box => box.Left), boxes.Min(box => box.Top));
    }

    /// <summary>Whether the image is drawn under the images drawn with it: the cartridge's lower half of Samus.</summary>
    public bool IsLower(string image) => Property(image, entry => entry.Force)?.Equals("lower", StringComparison.OrdinalIgnoreCase) == true;

    /// <summary>The cartridge's palette row the image is drawn in: the palette of the sprite's attributes.</summary>
    public int PaletteRow(string image)
    {
        int attributes = Property(image, entry => entry.Palette) is { } palette ? Convert.ToInt32(palette[2..], 16) : 0x28;
        return (attributes >> 1) & 7;
    }

    /// <summary>The colours of the sheet's palette block the image is drawn in: the first, and the one past the last.</summary>
    public (int From, int To) Colours(string image) =>
        Property(image, entry => entry.ImportPaletteInterval) is { } interval ? (interval[0], interval[1]) : (0, 15);

    private int Scale(string image) => Value(image, entry => entry.Scale) ?? 0;

    private (int X, int Y) Shift(string image) => Property(image, entry => entry.Shift) is { } shift ? (shift[0], shift[1]) : (0, 0);

    /// <summary>An image's box on the sheet: its boxes together, scaled and shifted.</summary>
    private Box Bounds(string image)
    {
        IReadOnlyList<Box> boxes = Boxes(image);
        var all = new Box(boxes.Min(box => box.Left), boxes.Min(box => box.Top), boxes.Max(box => box.Right), boxes.Max(box => box.Bottom));
        if (Scale(image) is > 0 and int scale)
            all = new Box(all.Left * scale, all.Top * scale, all.Right * scale, all.Bottom * scale);
        (int x, int y) = Shift(image);
        return new Box(all.Left + x, all.Top + y, all.Right + x, all.Bottom + y);
    }

    /// <summary>The space an image keeps before it (a negative spacer) or after it (a positive one), its own.</summary>
    private int Spacer(string image) => Image(image).Spacer ?? 0;

    /// <summary>Cuts <paramref name="sheet"/> into its images, each by its name, as SpriteSomething cuts a sheet.</summary>
    public Dictionary<string, SheetPixels> Cut(SheetPixels sheet)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        var images = new Dictionary<string, SheetPixels>(StringComparer.Ordinal);
        int down = 0;
        foreach (string[] row in _rows)
        {
            int width = 0, top = int.MaxValue, bottom = int.MinValue;
            foreach (string name in row)
            {
                Box bounds = Bounds(name);
                width += bounds.Right - bounds.Left + 2 * _border + Math.Abs(Spacer(name));
                (top, bottom) = (Math.Min(top, bounds.Top), Math.Max(bottom, bounds.Bottom));
            }

            int left = (sheet.Width - width) / 2, across = 0;
            foreach (string name in row)
            {
                Box bounds = Bounds(name);
                int scale = Scale(name), lift = Shift(name).Y, spacer = Spacer(name);
                var image = new SheetPixels(bounds.Right - bounds.Left, bounds.Bottom - bounds.Top);
                across -= Math.Min(spacer, 0);
                foreach (Box box in Boxes(name))
                {
                    Box piece = scale > 0 ? new Box(box.Left * scale, box.Top * scale, box.Right * scale, box.Bottom * scale) : box;
                    int fromX = left + _border + across + piece.Left - bounds.Left, fromY = down + _border + lift + piece.Top - top;
                    for (int y = 0; y < piece.Bottom - piece.Top; y++)
                    {
                        for (int x = 0; x < piece.Right - piece.Left; x++)
                            image.Set(piece.Left - bounds.Left + x, piece.Top - bounds.Top + lift + y, sheet.Get(fromX + x, fromY + y));
                    }
                }

                images[name] = scale > 0 ? image.Shrunk(scale) : image;
                across += bounds.Right - bounds.Left + 2 * _border + Math.Max(spacer, 0);
            }

            down += bottom - top + 2 * _border;
        }

        return images;
    }

    /// <summary>A box, from its left and top to the column and row past its right and bottom.</summary>
    public readonly record struct Box(int Left, int Top, int Right, int Bottom);
}

/// <summary>A picture's pixels, four bytes each, red, green, blue and how opaque; outside it, clear.</summary>
public sealed class SheetPixels(int width, int height)
{
    public int Width { get; } = width;
    public int Height { get; } = height;
    public byte[] Data { get; } = new byte[width * height * 4];

    /// <summary>A picture read from a PNG file's bytes.</summary>
    public static SheetPixels FromPng(byte[] png)
    {
        ArgumentNullException.ThrowIfNull(png);
        var image = new Godot.Image();
        Godot.Error read = image.LoadPngFromBuffer(png);
        if (read != Godot.Error.Ok)
            throw new InvalidDataException($"The file is not a PNG picture: {read}.");
        image.Convert(Godot.Image.Format.Rgba8);
        var pixels = new SheetPixels(image.GetWidth(), image.GetHeight());
        image.GetData().CopyTo(pixels.Data, 0);
        return pixels;
    }

    /// <summary>The pixel at <paramref name="x"/>, <paramref name="y"/>: clear outside the picture.</summary>
    public uint Get(int x, int y) =>
        x < 0 || y < 0 || x >= Width || y >= Height ? 0 : BitConverter.ToUInt32(Data, (y * Width + x) * 4);

    /// <summary>Sets the pixel at <paramref name="x"/>, <paramref name="y"/>; one outside the picture is not set.</summary>
    public void Set(int x, int y, uint pixel)
    {
        if (x >= 0 && y >= 0 && x < Width && y < Height)
            BitConverter.TryWriteBytes(Data.AsSpan((y * Width + x) * 4), pixel);
    }

    /// <summary>The red, green, blue and opaqueness of the pixel at <paramref name="x"/>, <paramref name="y"/>.</summary>
    public (int R, int G, int B, int A) Colour(int x, int y)
    {
        uint pixel = Get(x, y);
        return ((int)(pixel & 0xFF), (int)((pixel >> 8) & 0xFF), (int)((pixel >> 16) & 0xFF), (int)(pixel >> 24));
    }

    /// <summary>
    /// The picture made <paramref name="scale"/> times smaller, each pixel the one at the middle of the block it stands
    /// for, as the nearest pixel is taken in shrinking it by the version of the imaging library SpriteSomething uses.
    /// </summary>
    public SheetPixels Shrunk(int scale)
    {
        var shrunk = new SheetPixels(Width / scale, Height / scale);
        for (int y = 0; y < shrunk.Height; y++)
        {
            for (int x = 0; x < shrunk.Width; x++)
                shrunk.Set(x, y, Get(x * scale + scale / 2, y * scale + scale / 2));
        }

        return shrunk;
    }
}
