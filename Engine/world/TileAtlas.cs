using Engine.Content;
using Godot;

namespace Engine.World;

/// <summary>
/// The pictures of a room's tiles packed into a few large textures, so that the room is drawn in a few draw calls
/// rather than one for each tile: every picture the room shows, as each tile shows it, and the part of it drawn in front
/// of the room's things. Each page is one texture as a picture of the game is (<see cref="ContentLibrary.LoadTexture"/>):
/// the pictures, the maps of how their surfaces face, and their maps of regions, laid out alike. A picture is packed the
/// first time it is asked for; a room packs what it will show as it is loaded, and a picture asked for later (a block
/// as it breaks) is packed then, its page sent to the graphics card again once, before the next frame is drawn.
/// </summary>
/// <remarks>
/// A page has a density: the pixels of a picture's file to one of the game's. A picture redrawn larger is packed on a
/// page of its own density, with its file's every pixel (#5100), and those as extracted on pages of density one. A page's
/// textures are given its size in the game's pixels, as any picture's are (#4759), so whatever draws from one, or finds
/// a picture's cell in it, does so in the game's pixels whatever its density.
/// <para>
/// Each picture lies in a cell of its own, with a border of one pixel of its own edge pixels around it, so that a
/// tile drawn at a place between pixels never reads its neighbour's. Whatever reads past a picture's edge on purpose
/// finds where its cell lies (<see cref="Cell"/>, <see cref="Inset"/>) rather than reading the border.
/// </para>
/// </remarks>
public sealed class TileAtlas
{
    /// <summary>The most of the game's pixels across a page, and down it.</summary>
    private const int PageSize = 512;

    /// <summary>
    /// The most pixels across a page's textures, and down them, unless one picture alone takes more: a dense page holds
    /// fewer pictures, as the whole of it is sent to the graphics card again for each picture packed in play.
    /// </summary>
    private const int MostTexels = 1024;

    /// <summary>The game's pixels of border about each picture.</summary>
    public const int Inset = 1;

    private readonly ContentLibrary _content;
    private readonly int _pictureSize;
    private readonly List<Page> _pages = [];
    private readonly Dictionary<string, (Page Page, Rect2 Region)> _placed = new(StringComparer.Ordinal);
    private bool _sending;

    /// <summary>An atlas of pictures <paramref name="pictureSize"/> pixels square, read from <paramref name="content"/>.</summary>
    public TileAtlas(ContentLibrary content, int pictureSize)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pictureSize);
        _content = content;
        _pictureSize = pictureSize;
        Cell = pictureSize + 2 * Inset;
        if (Cell > PageSize)
            throw new ArgumentOutOfRangeException(nameof(pictureSize), $"Pictures {pictureSize} pixels square do not fit a page of {PageSize}.");
    }

    /// <summary>The game's pixels across each picture's cell, its border included: the cells lie in a grid of them from each page's corner.</summary>
    public int Cell { get; }

    /// <summary>
    /// The page the picture at <paramref name="path"/> lies on, as a texture to draw with, and the part of it the
    /// picture is, in the game's pixels; packed now if it never was.
    /// </summary>
    /// <exception cref="ContentException">The picture is not the atlas's size.</exception>
    public (Texture2D Page, Rect2 Region) Get(string path)
    {
        if (_placed.TryGetValue(path, out (Page Page, Rect2 Region) known))
            return (known.Page.Texture, known.Region);
        ContentLibrary.PictureSurfaces surfaces = _content.TileSurfaces(path);
        if (surfaces.Picture.GetWidth() != _pictureSize || surfaces.Picture.GetHeight() != _pictureSize)
            throw new ContentException(path, $"is {surfaces.Picture.GetWidth()} by {surfaces.Picture.GetHeight()}, not a tile's {_pictureSize} square.");

        ContentLibrary.PictureSurfaces drawn = _content.TileSurfacesDrawn(path);
        int density = Mathf.CeilToInt(Math.Max(drawn.Picture.GetWidth(), drawn.Picture.GetHeight()) / (float)_pictureSize);
        Page? page = _pages.Find(each => each.Density == density && each.Used < each.CellsAcross * each.CellsAcross);
        if (page is null)
        {
            page = new Page(density, Math.Clamp(MostTexels / density, Cell, PageSize), Cell);
            _pages.Add(page);
        }

        int cell = page.Used++;
        var at = new Vector2I(cell % page.CellsAcross * Cell, cell / page.CellsAcross * Cell);
        Put(page.Picture, drawn.Picture, at, density);
        Put(page.Surface, drawn.Surface, at, density);
        if (drawn.Regions is { } regions)
            Put(page.Regions, regions, at, density);
        page.Changed = true;
        Send();

        var region = new Rect2(at.X + Inset, at.Y + Inset, _pictureSize, _pictureSize);
        _placed[path] = (page, region);
        return (page.Texture, region);
    }

    /// <summary>Packs every picture of <paramref name="paths"/> not yet packed.</summary>
    public void Pack(IEnumerable<string> paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        foreach (string path in paths)
            Get(path);
    }

    /// <summary>
    /// Puts <paramref name="picture"/>, four bytes a pixel as every picture of a tile is read
    /// (<see cref="ContentLibrary.TileSurfacesDrawn"/>), on <paramref name="page"/>, of <paramref name="density"/> pixels to
    /// one of the game's, in the cell at <paramref name="at"/> in the game's pixels, its cell's border its own edge
    /// pixels. A picture that is not as many pixels across and down as its place there is stretched to it.
    /// </summary>
    private void Put(Image page, Image picture, Vector2I at, int density)
    {
        int size = _pictureSize * density, last = size - 1, border = Inset * density;
        if (picture.GetWidth() != size || picture.GetHeight() != size)
        {
            picture = (Image)picture.Duplicate();
            picture.Resize(size, size, Image.Interpolation.Nearest);
        }

        Vector2I corner = at * density, inside = corner + new Vector2I(border, border);
        page.BlitRect(picture, new Rect2I(0, 0, size, size), inside);
        for (int line = 0; line < border; line++)
        {
            page.BlitRect(picture, new Rect2I(0, 0, size, 1), new Vector2I(inside.X, corner.Y + line));
            page.BlitRect(picture, new Rect2I(0, last, size, 1), new Vector2I(inside.X, inside.Y + size + line));
            page.BlitRect(picture, new Rect2I(0, 0, 1, size), new Vector2I(corner.X + line, inside.Y));
            page.BlitRect(picture, new Rect2I(last, 0, 1, size), new Vector2I(inside.X + size + line, inside.Y));
        }

        var square = new Vector2I(border, border);
        page.FillRect(new Rect2I(corner, square), picture.GetPixel(0, 0));
        page.FillRect(new Rect2I(new Vector2I(inside.X + size, corner.Y), square), picture.GetPixel(last, 0));
        page.FillRect(new Rect2I(new Vector2I(corner.X, inside.Y + size), square), picture.GetPixel(0, last));
        page.FillRect(new Rect2I(new Vector2I(inside.X + size, inside.Y + size), square), picture.GetPixel(last, last));
    }

    /// <summary>Has the pages changed since they were last sent sent to the graphics card before the next frame is drawn, once.</summary>
    private void Send()
    {
        if (_sending)
            return;
        _sending = true;
        RenderingServer.FramePreDraw += SendChanged;
    }

    /// <summary>Sends every page changed since it was last sent to the graphics card.</summary>
    private void SendChanged()
    {
        RenderingServer.FramePreDraw -= SendChanged;
        _sending = false;
        foreach (Page page in _pages)
        {
            if (!page.Changed)
                continue;
            page.Changed = false;
            page.Show();
        }
    }

    /// <summary>One page: its three images, the textures made of them, and how many of its cells are taken.</summary>
    private sealed class Page
    {
        private readonly int _size;
        private readonly ImageTexture _pictureTexture = new(), _surfaceTexture = new(), _regionsTexture = new();

        /// <summary>A page of <paramref name="density"/> pixels to one of the game's, <paramref name="size"/> of the game's across, in cells of <paramref name="cell"/> of them.</summary>
        public Page(int density, int size, int cell)
        {
            (Density, _size, CellsAcross) = (density, size, size / cell);
            int texels = size * density;
            Picture = Image.CreateEmpty(texels, texels, false, Image.Format.Rgba8);
            Surface = Image.CreateEmpty(texels, texels, false, Image.Format.Rgba8);
            Regions = Image.CreateEmpty(texels, texels, false, Image.Format.Rgba8);
            // A picture without a map of regions lies all in the first, which a map shows as white.
            Regions.Fill(Colors.White);
            Show();
            Texture = new CanvasTexture
            {
                DiffuseTexture = _pictureTexture,
                NormalTexture = _surfaceTexture,
                SpecularTexture = _regionsTexture,
                SpecularColor = Colors.Black,
            };
        }

        /// <summary>How many pixels of its images are one of the game's, across and down.</summary>
        public int Density { get; }

        /// <summary>How many cells lie across it, and down it.</summary>
        public int CellsAcross { get; }

        /// <summary>Whether its textures have been made: once, as the page is.</summary>
        private bool _made;

        /// <summary>
        /// Sends its images as they are now to the graphics card, each drawn at the page's size in the game's pixels. The
        /// textures are made once, and a page sent again has its images put into them: made anew, they were freed under
        /// the page's <see cref="Texture"/>, whose look on the graphics card was then freed twice ("Attempted to free
        /// invalid ID", #5237), on every room's packing and every block broken that showed a picture first. The images go
        /// in through the rendering server: a texture drawn at a size not its own refuses an image of its own size by its
        /// own update.
        /// </summary>
        public void Show()
        {
            foreach ((ImageTexture texture, Image image) in ((ImageTexture, Image)[])[(_pictureTexture, Picture), (_surfaceTexture, Surface), (_regionsTexture, Regions)])
            {
                if (_made)
                {
                    RenderingServer.Texture2DUpdate(texture.GetRid(), image, 0);
                    continue;
                }

                texture.SetImage(image);
                texture.SetSizeOverride(new Vector2I(_size, _size));
            }

            _made = true;
        }

        public Image Picture { get; }

        public Image Surface { get; }

        public Image Regions { get; }

        public CanvasTexture Texture { get; }

        public int Used { get; set; }

        public bool Changed { get; set; }
    }
}
