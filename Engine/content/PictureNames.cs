namespace Engine.Content;

/// <summary>
/// The pictures of an assets tree by their names (#4749): each picture is stored once, with every flip and rotation of
/// it, in a file named by its id, and every name the game asks for a picture by is listed, with the id of the file that
/// holds what it shows, the turn that makes it from the file (<see cref="PictureTurn"/>, as its number) and its size in the
/// game's pixels (<see cref="SizeOf"/>), in one data file at the tree's root (<see cref="File"/>):
/// <c>{ "pictures": { name: { "id": id, "turn": turn, "size": [width, height] } } }</c>. It is read
/// whole, once, as the first library of the
/// tree is made, and kept in memory: a name is turned into its file and its turn without a look at the disk. The mods laid
/// over the tree lay their own lists over it as any data file's are laid (<see cref="LaidOver"/>, #4860): a name's id,
/// turn and size each come from the first that gives them, and the tree's where none does. A name may be given the
/// pictures it is drawn from in place of a file (<c>"parts"</c>, each a picture stored in a file or a piece of one, where its corner lies
/// and its turn, <see cref="PartsOf"/>), as a mod draws a picture the tree does not hold from the tree's own; the first
/// list that gives a name an id or parts says which of them it has.
/// </summary>
public sealed class PictureNames
{
    /// <summary>The data file of the pictures' names, at the root of the assets tree: which stored picture each name shows.</summary>
    [Mods.ModFile(typeof(PictureNamesData))]
    public const string File = "pictures.json";

    /// <summary>
    /// The pictures' tags the extractor writes beside their names, for a tool to edit sprites with (#4755): the game never
    /// reads it, and nothing of it is read as the assets are flattened (<see cref="AssetTree"/>).
    /// </summary>
    public const string TagsFile = "pictures.tags.json";

    /// <summary>How many hexadecimal digits a picture's id is.</summary>
    private const int IdDigits = 16;

    /// <summary>Each name's id, as a number, and the turn that makes what it shows from the file of the id.</summary>
    private readonly Dictionary<string, (ulong Id, PictureTurn Turn)> _ids;

    /// <summary>Each name's size in the game's pixels.</summary>
    private readonly Dictionary<string, Godot.Vector2I> _sizes;

    /// <summary>The parts of each name drawn from parts, in the order they are drawn, each over the last.</summary>
    private readonly Dictionary<string, PicturePart[]> _parts;

    /// <summary>
    /// The names showing each file turned each way, made the first time the names sharing a picture are asked for
    /// (<see cref="Sharing"/>).
    /// </summary>
    private readonly Lazy<Dictionary<(ulong Id, PictureTurn Turn), string[]>> _named;

    /// <summary>
    /// The names read of each tree, by its folder, with when its file was last written: every library of a tree, and the
    /// editor makes one for each thing it shows, reads them once, and again only once the extractor has written them anew.
    /// </summary>
    private static readonly Dictionary<string, (DateTime Written, PictureNames Names)> Read = new(StringComparer.Ordinal);

    private PictureNames(Dictionary<string, (ulong Id, PictureTurn Turn)> ids, Dictionary<string, Godot.Vector2I> sizes,
        Dictionary<string, PicturePart[]> parts, string source)
    {
        _ids = ids;
        _sizes = sizes;
        _parts = parts;
        foreach ((string name, PicturePart[] drawn) in parts)
        {
            if (drawn.FirstOrDefault(part => !ids.ContainsKey(part.Picture)) is { } unstored)
                throw new ContentException(source, $"draws {name} from {unstored.Picture}, stored in no file.");
            if (drawn.FirstOrDefault(part => part.From is { } from && !new Godot.Rect2I(Godot.Vector2I.Zero, sizes[part.Picture]).Encloses(from)) is { } beyond)
                throw new ContentException(source, $"draws {name} from a piece of {beyond.Picture} that is not within it.");
        }

        _named = new Lazy<Dictionary<(ulong Id, PictureTurn Turn), string[]>>(() => _ids.GroupBy(pair => pair.Value, pair => pair.Key)
            .ToDictionary(group => group.Key, group => group.Order(StringComparer.Ordinal).ToArray()));
    }

    /// <summary>The pictures' names of the assets tree in the folder <paramref name="root"/>, an absolute path.</summary>
    /// <exception cref="ContentException">The tree has no list of its pictures' names, or one the game cannot read.</exception>
    public static PictureNames Of(string root)
    {
        string file = Path.Combine(root, File);
        if (!System.IO.File.Exists(file))
            throw new ContentException(File, "does not exist in the assets folder: the assets were made by an extractor that stores no picture by its name.");
        DateTime written = System.IO.File.GetLastWriteTimeUtc(file);
        lock (Read)
        {
            if (Read.TryGetValue(root, out var known) && known.Written == written)
                return known.Names;
            (var ids, var sizes, var parts) = ReadIds(System.IO.File.ReadAllText(file), File);
            var names = new PictureNames(ids, sizes, parts, File);
            Read[root] = (written, names);
            return names;
        }
    }

    /// <summary>
    /// These names with the lists <paramref name="layers"/> laid over them, the first over the rest, each the text of a
    /// mod's <see cref="File"/>: each name's values, its id, turn, size and parts, each from the first list that gives it,
    /// and the tree's where none does, as data files are laid (<see cref="Rebirth.Json.JsonLayers"/>). Only the names the
    /// layers give are laid, so a mod's list costs what it holds, however many names the tree's has. These names
    /// themselves where no layer gives a list.
    /// </summary>
    /// <exception cref="ContentException">A list is not one, or a name it gives has not, with the tree's, an id, a turn and a size the game can read.</exception>
    public PictureNames LaidOver(IReadOnlyList<string> layers)
    {
        ArgumentNullException.ThrowIfNull(layers);
        if (layers.Count == 0)
            return this;
        var given = new HashSet<string>(StringComparer.Ordinal);
        // Whether each name's picture is stored in a file or drawn from parts is the first list's to say that gives an
        // id or parts for it: a higher list's id is not drawn from a lower one's parts, nor its parts from a lower id.
        var stored = new Dictionary<string, bool>(StringComparer.Ordinal);
        var lists = new List<PictureNamesLayer>();
        foreach (string layer in layers)
        {
            try
            {
                foreach ((string name, bool? byId) in NamesIn(layer))
                {
                    given.Add(name);
                    if (byId is { } id)
                        stored.TryAdd(name, id);
                }

                var list = new PictureNamesLayer();
                list.Deserialize(layer);
                lists.Add(list);
            }
            catch (Rebirth.Json.JsonReadException exception)
            {
                throw new ContentException(File, $"of a mod cannot be read: {exception.Message}", exception);
            }
        }

        // Each name given, its values from the first list that gives each, and the tree's own for those the mods leave out.
        var laid = new PictureNamesData();
        foreach (string name in given)
        {
            PictureNameLayer[] each = [.. lists.Select(list => list.Pictures?.GetValueOrDefault(name)).OfType<PictureNameLayer>()];
            PictureNameData? own = Own(name);
            laid.Pictures[name] = new PictureNameData
            {
                Id = each.Select(picture => picture.Id).FirstOrDefault(id => id is not null) ?? own?.Id,
                Turn = each.Select(picture => picture.Turn).FirstOrDefault(turn => turn is not null) ?? own?.Turn,
                Size = each.Select(picture => picture.Size).FirstOrDefault(size => size is not null) ?? own?.Size ?? [],
                Parts = each.Select(picture => picture.Parts).FirstOrDefault(parts => parts is not null) ?? own?.Parts,
            };
        }

        string source = $"{File} laid over by the mods";
        (var ids, var sizes, var drawn) = ReadIds(laid, source, stored);
        var allIds = new Dictionary<string, (ulong Id, PictureTurn Turn)>(_ids, StringComparer.Ordinal);
        var allSizes = new Dictionary<string, Godot.Vector2I>(_sizes, StringComparer.Ordinal);
        var allParts = new Dictionary<string, PicturePart[]>(_parts, StringComparer.Ordinal);
        foreach ((string name, var shown) in ids)
        {
            allIds[name] = shown;
            allParts.Remove(name);
        }

        // A name given parts is drawn from them, whatever file the tree holds it in.
        foreach ((string name, PicturePart[] parts) in drawn)
        {
            allParts[name] = parts;
            allIds.Remove(name);
        }

        foreach ((string name, Godot.Vector2I size) in sizes)
            allSizes[name] = size;
        return new PictureNames(allIds, allSizes, allParts, source);
    }

    /// <summary>
    /// The names a list <paramref name="layer"/> gives, whatever of each it gives, and whether it gives each an id
    /// (true), the parts it is drawn from (false) or neither: a mod's list may give a name its id alone, the rest of it
    /// the tree's.
    /// </summary>
    /// <exception cref="Rebirth.Json.JsonReadException">The list is not JSON.</exception>
    private static List<(string Name, bool? ById)> NamesIn(string layer)
    {
        var names = new List<(string Name, bool? ById)>();
        var reader = new Rebirth.Json.JsonReader(layer);
        reader.BeginObject();
        while (reader.NextProperty(out string key))
        {
            if (key != "pictures")
            {
                reader.SkipValue();
                continue;
            }

            reader.BeginObject();
            while (reader.NextProperty(out string name))
            {
                bool? byId = null;
                reader.BeginObject();
                while (reader.NextProperty(out string value))
                {
                    if (value is "id" or "parts")
                        byId ??= value == "id";
                    reader.SkipValue();
                }

                names.Add((name, byId));
            }
        }

        reader.End();
        return names;
    }

    /// <summary>The tree's own values of the name <paramref name="name"/>, as its list gives them; null for a name it has not.</summary>
    private PictureNameData? Own(string name)
    {
        if (_ids.TryGetValue(name, out var shown))
        {
            return new PictureNameData
            {
                Id = shown.Id.ToString("x16", System.Globalization.CultureInfo.InvariantCulture),
                Turn = (int)shown.Turn,
                Size = [_sizes[name].X, _sizes[name].Y],
            };
        }

        if (!_parts.TryGetValue(name, out PicturePart[]? parts))
            return null;
        return new PictureNameData
        {
            Size = [_sizes[name].X, _sizes[name].Y],
            Parts = [.. parts.Select(part => new PicturePartData
            {
                Picture = part.Picture, X = part.At.X, Y = part.At.Y, Turn = (int)part.Turn,
                From = part.From is { } from ? [from.Position.X, from.Position.Y, from.Size.X, from.Size.Y] : null,
            })],
        };
    }

    /// <summary>Reads each name's id and turn, or the parts it is drawn from, and its size from the list file <paramref name="text"/>, named <paramref name="source"/>.</summary>
    private static (Dictionary<string, (ulong Id, PictureTurn Turn)> Ids, Dictionary<string, Godot.Vector2I> Sizes,
        Dictionary<string, PicturePart[]> Parts) ReadIds(string text, string source)
    {
        var data = new PictureNamesData();
        try
        {
            data.Deserialize(text);
        }
        catch (Rebirth.Json.JsonReadException exception)
        {
            throw new ContentException(source, exception.Message, exception);
        }

        return ReadIds(data, source);
    }

    /// <summary>
    /// Reads each name's id and turn, or the parts it is drawn from, and its size from <paramref name="data"/>, the list
    /// named <paramref name="source"/>, each name in <paramref name="stored"/> stored in a file or drawn from parts as it says.
    /// </summary>
    private static (Dictionary<string, (ulong Id, PictureTurn Turn)> Ids, Dictionary<string, Godot.Vector2I> Sizes,
        Dictionary<string, PicturePart[]> Parts) ReadIds(PictureNamesData data, string source, IReadOnlyDictionary<string, bool>? stored = null)
    {
        var ids = new Dictionary<string, (ulong Id, PictureTurn Turn)>(StringComparer.Ordinal);
        var sizes = new Dictionary<string, Godot.Vector2I>(StringComparer.Ordinal);
        var drawn = new Dictionary<string, PicturePart[]>(StringComparer.Ordinal);
        foreach ((string name, PictureNameData picture) in data.Pictures)
        {
            if (picture.Size is not [int wide, int high] || wide <= 0 || high <= 0)
            {
                throw new ContentException(source,
                    $"gives the picture {name} a size that is not its width and height, each a whole number above 0.");
            }

            sizes[name] = new Godot.Vector2I(wide, high);
            if (picture.Parts is { Count: > 0 } parts && stored?.GetValueOrDefault(name, false) != true)
            {
                drawn[name] = [.. parts.Select(part => PartOf(name, part, source))];
                continue;
            }

            if (picture.Id is not { Length: IdDigits } id
                || !ulong.TryParse(id, System.Globalization.NumberStyles.AllowHexSpecifier, null, out ulong number))
            {
                throw new ContentException(source,
                    $"gives the picture {name} the id \"{picture.Id}\", not {IdDigits} hexadecimal digits.");
            }

            if (picture.Turn is not { } turn || (turn & ~(int)PictureTurns.Every) != 0)
            {
                throw new ContentException(source,
                    $"gives the picture {name} the turn {picture.Turn}, which is not the turns' three flags.");
            }

            ids[name] = (number, (PictureTurn)turn);
        }

        return (ids, sizes, drawn);
    }

    /// <summary>A part of the picture <paramref name="name"/> as the list <paramref name="source"/> gives it.</summary>
    private static PicturePart PartOf(string name, PicturePartData part, string source)
    {
        if (part.Picture.Length == 0)
            throw new ContentException(source, $"draws the picture {name} from a part that names no picture.");
        int turn = part.Turn ?? 0;
        if ((turn & ~(int)PictureTurns.Every) != 0)
        {
            throw new ContentException(source,
                $"turns a part of the picture {name} by {part.Turn}, which holds more than the turns' three flags.");
        }

        Godot.Rect2I? from = part.From switch
        {
            null => null,
            [int left, int top, int wide and > 0, int high and > 0] => new Godot.Rect2I(left, top, wide, high),
            _ => throw new ContentException(source,
                $"draws the picture {name} from a piece of {part.Picture} that is not given as its left, top, width and height."),
        };
        return new PicturePart(part.Picture, new Godot.Vector2I(part.X, part.Y), (PictureTurn)turn, from);
    }

    /// <summary>Whether a picture is named <paramref name="name"/>.</summary>
    public bool Has(string name) => _ids.ContainsKey(name) || _parts.ContainsKey(name);

    /// <summary>
    /// The parts the picture named <paramref name="name"/> is drawn from, in the order they are drawn, each over those
    /// before it; null for a picture stored in a file, or where no picture is named so.
    /// </summary>
    public IReadOnlyList<PicturePart>? PartsOf(string name) =>
        _parts.TryGetValue(name, out PicturePart[]? parts) ? parts : null;

    /// <summary>Every name a picture is shown by.</summary>
    public IEnumerable<string> All => _ids.Keys;

    /// <summary>
    /// The file, a path within the tree, of the picture named <paramref name="name"/>, which a mod laid over the tree may
    /// hold in its place; null where none is.
    /// </summary>
    public string? FileOf(string name) => _ids.TryGetValue(name, out var shown) ? FileOf(shown.Id) : null;

    /// <summary>
    /// The size, in the game's pixels, the picture named <paramref name="name"/> is drawn at, whatever size its file is
    /// (#4759): a file redrawn at a higher resolution shows its finer detail at the size of the picture it was drawn over.
    /// Null where no picture is named so.
    /// </summary>
    public Godot.Vector2I? SizeOf(string name) => _sizes.TryGetValue(name, out Godot.Vector2I size) ? size : null;

    /// <summary>The turn that makes the picture named <paramref name="name"/> from its file (<see cref="FileOf(string)"/>); none where no picture is named so.</summary>
    public PictureTurn TurnOf(string name) => _ids.TryGetValue(name, out var shown) ? shown.Turn : PictureTurn.None;

    /// <summary>The file of the picture whose id is <paramref name="id"/>, in a folder of the ids beginning with its first two digits.</summary>
    private static string FileOf(ulong id)
    {
        string digits = id.ToString("x16", System.Globalization.CultureInfo.InvariantCulture);
        return $"pictures/{digits[..2]}/{digits}.png";
    }

    /// <summary>
    /// The names of the picture named <paramref name="name"/>: every name that shows its pixels, the same way round, itself
    /// among them; itself alone where it is the only one, or where no picture is named so.
    /// </summary>
    public IReadOnlyList<string> Sharing(string name) => _ids.TryGetValue(name, out var shown) ? _named.Value[shown] : [name];
}

/// <summary>
/// One part of a picture drawn from parts: the picture drawn, stored in a file, where its corner lies from the
/// whole's in the game's pixels, the turn it is drawn by on top of its own, and the piece of the picture it is, all of it
/// when null.
/// </summary>
public sealed record PicturePart(string Picture, Godot.Vector2I At, PictureTurn Turn, Godot.Rect2I? From);

/// <summary>A mod's list of the pictures' names, laid over the tree's (<see cref="PictureNames.LaidOver"/>): each name with what of it the mod gives.</summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Shared.NotForMods("A mod's list of names is the list's own form (PictureNamesData), every part of it given or not; this is how a part of one is read, to lay it over the lists beneath.")]
internal sealed partial class PictureNamesLayer
{
    /// <summary>The names it gives, each with what of it it gives.</summary>
    public Dictionary<string, PictureNameLayer>? Pictures { get; set; }
}

/// <summary>What a mod's list gives of a name (<see cref="PictureNameData"/>): any of it, the rest the lists' beneath.</summary>
[Rebirth.Json.JsonSerializable]
[Rebirth.Shared.NotForMods("A name in a mod's list is the list's own form (PictureNameData), every part of it given or not; this is how a part of one is read, to lay it over the lists beneath.")]
internal sealed partial class PictureNameLayer
{
    /// <summary>The id of its file, where it is stored in one.</summary>
    public string? Id { get; set; }

    /// <summary>The turns of its file it is shown by.</summary>
    public int? Turn { get; set; }

    /// <summary>Its width and height.</summary>
    public List<int>? Size { get; set; }

    /// <summary>The parts it is drawn from, where it is drawn from parts.</summary>
    public List<PicturePartData>? Parts { get; set; }
}
