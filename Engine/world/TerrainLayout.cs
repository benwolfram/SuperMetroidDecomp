using Engine.Content;

namespace Engine.World;

/// <summary>
/// A room's tile layout as its file gives it: the tile size, what each letter stands for, the grid of letters, and
/// any named patches. The file is a grid a person can read: one line of text per row of tiles, one letter per tile.
/// </summary>
/// <remarks>
/// <code>
/// {
///   "tile_size": 16,
///   "backdrop": "000000",
///   "tiles": {
///     ".": { "kind": "empty" },
///     "#": { "kind": "solid", "picture": "tiles/rock.png" },
///     "/": { "kind": "slope", "solid": [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16], "share": 192, "holds": "middle" },
///     "S": { "kind": "block", "block": "blocks/shot.json" },
///     "~": { "kind": "empty", "pictures": ["tiles/lava_1.png", "tiles/lava_2.png"], "updates": 10 },
///     "z": { "kind": "solid", "pictures": ["tiles/zap_1.png", "tiles/zap_2.png"], "updates": 4, "lights": true },
///     "w": { "kind": "empty", "picture": "tiles/rock.png", "seen": "" },
///     "e": { "kind": "empty", "continues": [1, 0] }
///   },
///   "rows": [
///     "........",
///     "...../##",
///     "########"
///   ],
///   "patches": {
///     "bridge gone": { "column": 2, "row": 2, "rows": ["...."] }
///   },
///   "halfway": [
///     { "column": 5, "row": 0, "block": "blocks/shot.json" }
///   ]
/// }
/// </code>
/// </remarks>
public sealed class TerrainLayout
{
    private TerrainLayout(int tileSize, TileDefinition[][] tiles, IReadOnlyDictionary<string, TerrainPatch> patches, string graphics, Godot.Color? backdrop,
        IReadOnlyDictionary<(int Column, int Row), string> halfway)
    {
        TileSize = tileSize;
        Tiles = tiles;
        Patches = patches;
        Halfway = halfway;
        Graphics = graphics;
        Backdrop = backdrop;
    }

    /// <summary>
    /// The colour shown wherever nothing of the room is drawn, which its data gives as "backdrop" in six hexadecimal
    /// digits; null for a layout that gives none, behind which nothing is drawn at all.
    /// </summary>
    public Godot.Color? Backdrop { get; }

    /// <summary>
    /// The name of the set of graphics the layout is drawn with, which its data gives as "graphics"; empty when it
    /// gives none. Things in the room that look different from one set to another are drawn with this one.
    /// </summary>
    public string Graphics { get; }

    /// <summary>The width and height of a tile, in pixels.</summary>
    public int TileSize { get; }

    /// <summary>The tiles, by row then column.</summary>
    public TileDefinition[][] Tiles { get; }

    /// <summary>The named patches.</summary>
    public IReadOnlyDictionary<string, TerrainPatch> Patches { get; }

    /// <summary>
    /// The blocks a read halfway through a tile finds, by the tile's column and row, each the data file of its block
    /// type ("halfway"): what a game's scan that lands halfway through a tile reacts to there (<see cref="Terrain.TakeHitHalfway"/>).
    /// </summary>
    public IReadOnlyDictionary<(int Column, int Row), string> Halfway { get; }

    /// <summary>How many columns of tiles the layout has.</summary>
    public int Columns => Tiles[0].Length;

    /// <summary>How many rows of tiles the layout has.</summary>
    public int Rows => Tiles.Length;

    /// <summary>Reads a layout from its data file.</summary>
    /// <exception cref="ContentException">The file is missing something or holds something wrong.</exception>
    /// <summary>The layout the data file at <paramref name="path"/> writes.</summary>
    /// <exception cref="ContentException">The file cannot be read, or its values cannot make one.</exception>
    public static TerrainLayout Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new TerrainLayoutData();
        content.ReadData(path, data.Deserialize);
        return ContentLibrary.Made(path, () => From(data));
    }

    /// <summary>The layout <paramref name="data"/> writes.</summary>
    /// <exception cref="InvalidDataException">A tile, a row, a patch or a read halfway through is not one the layout can hold.</exception>
    public static TerrainLayout From(TerrainLayoutData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        int tileSize = data.TileSize;
        if (tileSize <= 0)
            throw new InvalidDataException($"A layout gives its tile size as {tileSize}, where it must be a positive number of pixels.");

        var legend = new Dictionary<char, TileDefinition>();
        foreach ((string letter, TileData tile) in data.Tiles)
        {
            if (letter.Length != 1)
                throw new InvalidDataException($"The tile \"{letter}\" is named by more than one letter; a tile is named by exactly one.");
            TileDefinition read = ReadTile(letter, tile, tileSize);
            if (tile.Pictures is { } pictures)
            {
                // A tile that moves as it is looked at names its pictures in turn, and how long each shows.
                int updates = tile.Updates ?? 0;
                if (updates <= 0 || pictures.Count == 0)
                    throw new InvalidDataException($"The tile \"{letter}\" names pictures to step through, but none, or no positive number of updates for each.");
                read = read with { Frames = pictures, FrameUpdates = updates };
            }

            // A tile's glow may light the room about it: an elevator platform's zaps and lamps (#4570).
            if (tile.Lights is { } lights)
                read = read with { Lights = lights };

            // A tile may look otherwise to a revealing ability: a wall that is air shows as nothing.
            if (tile.Seen is { } seen)
                read = read with { SeenPicture = seen };

            // An open tile may continue another, as the cartridge's extension cells do: met as the tile it leads to.
            if (tile.Continues is { } way)
            {
                if (read.Kind != TileKind.Empty || way.Count != 2 || (way[0] == 0 && way[1] == 0))
                    throw new InvalidDataException($"The tile \"{letter}\" continues another, and must be an open tile's two steps, across and down, to it.");
                read = read with { Continues = new Godot.Vector2I(way[0], way[1]) };
            }

            legend[letter[0]] = read;
        }

        TileDefinition[][] tiles = ReadRows(data.Rows, legend);
        if (tiles.Length == 0)
            throw new InvalidDataException("A layout has no rows.");

        var patches = new Dictionary<string, TerrainPatch>(StringComparer.Ordinal);
        foreach ((string name, TerrainPatchData patch) in data.Patches ?? [])
        {
            var read = new TerrainPatch(patch.Column, patch.Row, ReadRows(patch.Rows, legend));
            if (read.Tiles.Length == 0 || read.Column < 0 || read.Row < 0 ||
                read.Row + read.Tiles.Length > tiles.Length || read.Column + read.Tiles[0].Length > tiles[0].Length)
                throw new InvalidDataException($"The patch \"{name}\" does not lie inside the layout.");
            patches[name] = read;
        }

        Godot.Color? backdrop = data.Backdrop is { } colour ? Ui.ColourChange.ReadColour(colour) : null;

        var halfway = new Dictionary<(int Column, int Row), string>();
        foreach (HalfwayReadData read in data.Halfway ?? [])
        {
            (int column, int row) = (read.Column, read.Row);
            if (column < 0 || row < 0 || row >= tiles.Length || column >= tiles[0].Length)
                throw new InvalidDataException($"The read halfway through at column {column}, row {row} does not lie inside the layout.");
            if (!halfway.TryAdd((column, row), read.Block))
                throw new InvalidDataException($"The read halfway through at column {column}, row {row} names a tile another already names.");
        }

        return new TerrainLayout(tileSize, tiles, patches, data.Graphics ?? "", backdrop, halfway);
    }

    /// <summary>Reads what one letter stands for.</summary>
    private static TileDefinition ReadTile(string letter, TileData tile, int tileSize)
    {
        TileKind kind = tile.Kind;
        string picture = tile.Picture ?? "";
        switch (kind)
        {
            case TileKind.Empty:
            case TileKind.Solid:
                return new TileDefinition(kind, null, "", 1, 1, picture);
            case TileKind.Slope:
                int[] solid = [.. tile.Solid ?? throw Problem("is a slope that gives no solid columns")];
                if (solid.Length != tileSize)
                    throw Problem($"must list {tileSize} solid columns, one per pixel of a tile's width");
                if (solid.Any(pixels => pixels < -tileSize || pixels > tileSize))
                    throw Problem($"must hold up to {tileSize} in each solid column, or as far as {-tileSize} for a surface beyond the tile");
                bool fromTop = tile.From == SlopeAnchor.Top;
                int share = tile.Share ?? SlopeShape.WholeShare;
                if (share is < 1 or > SlopeShape.WholeShare)
                    throw Problem($"must give a share of 1 through {SlopeShape.WholeShare}, the 256ths of a move along the slope that get through");
                bool holdsMiddle = tile.Holds is not null;
                if (holdsMiddle && tile.Holds != "middle")
                    throw Problem("must hold \"middle\", for a slope that holds things up by their middle, or leave holds out");
                int step = tile.Step ?? 1;
                if (step < 1 || step > tileSize)
                    throw Problem($"must give a step of 1 through {tileSize}, the pixels of each step the shape is cut in");
                return new TileDefinition(kind, new SlopeShape(solid, fromTop, share, holdsMiddle, step), "", 1, 1, picture);
            case TileKind.Block:
                int width = tile.Width ?? 1;
                int height = tile.Height ?? 1;
                if (width < 1 || height < 1)
                    throw Problem("is a block of no tiles: its width and height are each at least 1");
                return new TileDefinition(kind, null, tile.Block ?? throw Problem("is a block that names no block"), width, height, picture);
            default:
                throw Problem("is not a kind of tile");
        }

        InvalidDataException Problem(string what) => new($"The tile \"{letter}\" {what}.");
    }

    /// <summary>Reads a grid of letters into tiles.</summary>
    private static TileDefinition[][] ReadRows(List<string> rows, Dictionary<char, TileDefinition> legend)
    {
        var read = new List<TileDefinition[]>();
        foreach (string letters in rows)
        {
            if (read.Count > 0 && letters.Length != read[0].Length)
                throw new InvalidDataException($"Row {read.Count} is {letters.Length} tiles wide, but the first row is {read[0].Length}.");
            read.Add(letters.Select(letter => legend.TryGetValue(letter, out TileDefinition? tile)
                ? tile
                : throw new InvalidDataException($"Row {read.Count} uses the letter \"{letter}\", which \"tiles\" does not define.")).ToArray());
        }

        return [.. read];
    }
}
