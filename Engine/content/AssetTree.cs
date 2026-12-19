using Rebirth.Json;

namespace Engine.Content;

/// <summary>
/// The assets tree with the folders laid over it flattened, worked out whole before anything of it is read (#4883): the
/// one file every path reads, from the first folder laid over the tree that holds it, or else the tree's; every data
/// file's values, read and laid key by key (<see cref="JsonLayers"/>); and the pictures' names, the tree's
/// with the folders' laid over them (<see cref="PictureNames"/>). What a path reads is never looked for on the disk once
/// it is made. The tree alone is made as the first library is made (<see cref="Of"/>); the folders are laid over it as
/// they are laid over the library (<see cref="LaidOver"/>), the tree itself not read again.
/// </summary>
/// <remarks>
/// Beneath the tree lie the project's own files (<see cref="OwnFiles"/>): the rooms and the definitions, which are the
/// game's and not the cartridge's. They are data files like any other, laid over the same way.
/// <para>
/// A data file may be made from another, which <c>made_from</c> names: it has all that one has, with its own values laid
/// over them, so that what differs a little from what there is says only how (#4975).
/// </para>
/// </remarks>
internal sealed class AssetTree
{
    /// <summary>The file a path reads, as an absolute path, and whether a folder laid over the tree holds it.</summary>
    internal readonly record struct Entry(string File, bool Laid);

    /// <summary>The key by which a data file names the one it is made from.</summary>
    private const string MadeFrom = "made_from";

    /// <summary>The file each path reads, by its path in the tree, its folders parted by "/".</summary>
    private readonly Dictionary<string, Entry> _files;

    /// <summary>Each data file's values as the tree and the folders laid over it give them, as the text of one JSON document, by its path, what it is made from not laid under it.</summary>
    private readonly Dictionary<string, string> _given;

    /// <summary>Each data file's values whole, with those of what it is made from.</summary>
    private readonly Dictionary<string, string> _data;

    /// <summary>The folders laid over the tree that hold each data file any of them holds, first first, by its path.</summary>
    private readonly Dictionary<string, List<string>> _holders;

    /// <summary>The tree alone, which folders are laid over; null for the tree alone itself.</summary>
    private readonly AssetTree? _tree;

    /// <summary>What each data file has been read as, once, by its path and the type it was read as (<see cref="Read"/>).</summary>
    private readonly System.Collections.Concurrent.ConcurrentDictionary<(string Path, Type Type), object> _read = new();

    private AssetTree(Dictionary<string, Entry> files, Dictionary<string, string> given, PictureNames pictures, Dictionary<string, List<string>> holders, AssetTree? tree)
    {
        (_files, _given, Pictures, _holders, _tree) = (files, given, pictures, holders, tree);
        _data = WithWhatTheyAreMadeFrom();
    }

    /// <summary>
    /// The pictures by their names: the tree's list (<see cref="PictureNames.File"/>) with the folders' lists laid over it.
    /// The list is the pictures' own form, the index every picture is asked through, and not a data file's values.
    /// </summary>
    public PictureNames Pictures { get; }

    /// <summary>The tree at <paramref name="root"/>, an absolute path, alone, over <paramref name="own"/>, the project's own data files by their paths: every file of it found, every data file read, and its pictures' names.</summary>
    /// <exception cref="ContentException">The pictures' names cannot be read, or a data file cannot be laid over the project's own.</exception>
    public static AssetTree Of(string root, IReadOnlyDictionary<string, string> own)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        ArgumentNullException.ThrowIfNull(own);
        var files = new Dictionary<string, Entry>(StringComparer.Ordinal);
        var data = new Dictionary<string, string>(own, StringComparer.Ordinal);
        foreach (string path in own.Keys)
            files[path] = new Entry(OwnFiles.Folder + "/" + path, Laid: false);
        foreach ((string path, string file) in FilesOf(root))
        {
            files[path] = new Entry(file, Laid: false);
            if (IsData(path))
                data[path] = data.TryGetValue(path, out string? under) ? Laid(path, [File.ReadAllText(file), under], []) : File.ReadAllText(file);
        }

        return new AssetTree(files, data, PictureNames.Of(root), [], tree: null);
    }

    /// <summary>
    /// The tree with the folders at <paramref name="folders"/>, absolute paths, laid over it, the first over the rest, in
    /// place of any laid over it before: every file of each found, and every data file each holds laid over the tree's.
    /// </summary>
    /// <exception cref="ContentException">A data file's layers are not JSON documents that lay over one another, or a folder's pictures' names cannot be read.</exception>
    public AssetTree LaidOver(IReadOnlyList<string> folders)
    {
        ArgumentNullException.ThrowIfNull(folders);
        AssetTree tree = _tree ?? this;
        var holders = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (string folder in folders)
        {
            foreach ((string path, _) in FilesOf(folder))
            {
                if (!holders.TryGetValue(path, out List<string>? held))
                    holders[path] = held = [];
                held.Add(folder);
            }
        }

        var files = new Dictionary<string, Entry>(tree._files, StringComparer.Ordinal);
        var data = new Dictionary<string, string>(tree._given, StringComparer.Ordinal);
        IReadOnlyList<string> names = [];
        foreach ((string path, List<string> held) in holders)
        {
            files[path] = new Entry(Path.GetFullPath(Path.Combine(held[0], path)), Laid: true);
            if (path == PictureNames.File)
            {
                names = [.. held.Select(folder => File.ReadAllText(Path.Combine(folder, path)))];
                continue;
            }

            if (!IsData(path))
                continue;
            List<string> layers = [.. held.Select(folder => File.ReadAllText(Path.Combine(folder, path)))];
            if (tree._given.TryGetValue(path, out string? under))
                layers.Add(under);
            data[path] = Laid(path, layers, held);
        }

        return new AssetTree(files, data, tree.Pictures.LaidOver(names), holders, tree);
    }

#if TOOLS
    /// <summary>The values of the data file at <paramref name="path"/> as the tree alone gives them; null where it has none.</summary>
    internal string? BeneathLayers(string path) => (_tree ?? this)._given.GetValueOrDefault(path);

    /// <summary>The tree alone, its file at <paramref name="path"/>, which is the project's own, being <paramref name="text"/>.</summary>
    internal AssetTree WithOwn(string path, string text)
    {
        AssetTree tree = _tree ?? this;
        return new AssetTree(new(tree._files, StringComparer.Ordinal) { [path] = new Entry(OwnFiles.Folder + "/" + path, Laid: false) },
            new(tree._given, StringComparer.Ordinal) { [path] = text }, tree.Pictures, [], tree: null);
    }
#endif

    /// <summary>The values of the data file at <paramref name="path"/>, <paramref name="layers"/> laid over one another, the first of them held by <paramref name="folders"/>.</summary>
    private static string Laid(string path, IReadOnlyList<string> layers, IReadOnlyList<string> folders)
    {
        try
        {
            return JsonLayers.Merge(layers);
        }
        catch (JsonReadException exception)
        {
            throw new ContentException(path, exception.Message, exception)
            {
                InMod = exception.Layer is { } layer && layer < folders.Count ? new ModPlace(folders[layer], path, exception.Line) : null,
            };
        }
    }

    /// <summary>Every data file's values, those of what it is made from laid under its own.</summary>
    /// <exception cref="ContentException">A file is made from one there is not, or from itself.</exception>
    private Dictionary<string, string> WithWhatTheyAreMadeFrom()
    {
        var whole = new Dictionary<string, string>(_given, StringComparer.Ordinal);
        var made = new HashSet<string>(StringComparer.Ordinal);
        foreach (string path in _given.Keys)
            Make(path, []);
        return whole;

        string Make(string path, HashSet<string> making)
        {
            string text = whole[path];
            if (made.Contains(path) || !text.Contains($"\"{MadeFrom}\"", StringComparison.Ordinal))
                return text;
            JsonObject given = Parsed(path);
            if (given[MadeFrom] is not { } named)
                return text;
            string from = (named as JsonText)?.Value ?? throw Wrong(path, MadeFrom, $"\"{MadeFrom}\" is not the path of a data file");
            if (!whole.ContainsKey(from))
                throw Wrong(path, MadeFrom, $"it is made from \"{from}\", which there is not");
            if (!making.Add(path))
                throw Wrong(path, MadeFrom, $"it is made from itself, by way of {string.Join(", ", making)}");
            var own = new JsonObject();
            foreach ((string key, JsonValue value) in given.Members)
            {
                if (key != MadeFrom)
                    own.Add(key, value);
            }

            whole[path] = WithoutNulls(JsonLayers.Merge([own.ToString(), Make(from, making)]));
            made.Add(path);
            return whole[path];
        }
    }

    /// <summary>What a data file made from another is once both are laid together: a value it gives as null, which the other has, it is without.</summary>
    private static string WithoutNulls(string text)
    {
        var kept = new JsonObject();
        foreach ((string key, JsonValue value) in ((JsonObject)JsonValue.Parse(text)).Members)
        {
            if (value is not JsonNull)
                kept.Add(key, value);
        }

        return kept.ToString();
    }

    private JsonObject Parsed(string path)
    {
        try
        {
            return JsonValue.Parse(_given[path]) as JsonObject ?? new JsonObject();
        }
        catch (JsonReadException exception)
        {
            throw Wrong(path, exception.Path, exception.Message, exception);
        }
    }

    /// <summary>
    /// The failure of the value at <paramref name="at"/> of the data file <paramref name="path"/>, a path of names and
    /// indexes in it: where a mod laid over the tree gives the value, or the nearest object that should, it says where.
    /// </summary>
    public ContentException Wrong(string path, string at, string problem, Exception? cause = null) =>
        new(path, problem, cause) { InMod = WhereGiven(path, at) };

    private ModPlace? WhereGiven(string path, string at)
    {
        (int Depth, ModPlace? Place) best = (-1, null);
        string[] names = at.Split(['.', '['], StringSplitOptions.RemoveEmptyEntries);
        foreach (string folder in _holders.TryGetValue(path, out List<string>? held) ? held : [])
        {
            JsonValue value = JsonValue.Parse(File.ReadAllText(Path.Combine(folder, path)));
            int depth = 0;
            foreach (string name in names)
            {
                JsonValue? next = value switch
                {
                    JsonObject members => members[name],
                    JsonArray items when int.TryParse(name.TrimEnd(']'), out int index) && index < items.Items.Count => items.Items[index],
                    _ => null,
                };
                if (next is null)
                    break;
                (value, depth) = (next, depth + 1);
            }

            if (depth > best.Depth)
                best = (depth, new ModPlace(folder, path, value.Line));
        }

        // A value the mods leave out is the game's own, and wrong of itself, unless all of the file is a mod's.
        return best.Depth == names.Length || !(_tree ?? this)._given.ContainsKey(path) ? best.Place : null;
    }

    /// <summary>
    /// Whether the file at <paramref name="path"/> is a data file: one written as JSON, but the pictures' names, which are
    /// the pictures' own form, and the pictures' tags, which are for tools and never read (<see cref="PictureNames.TagsFile"/>).
    /// </summary>
    internal static bool IsData(string path) =>
        (path.EndsWith(".json", StringComparison.Ordinal) && path is not (PictureNames.File or PictureNames.TagsFile))
        || path.EndsWith(World.RoomBuilder.Ending, StringComparison.Ordinal);

    /// <summary>Every file under <paramref name="folder"/>, by its path below the folder, its folders parted by "/", with its absolute path.</summary>
    private static IEnumerable<(string Path, string File)> FilesOf(string folder) =>
        Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
            .Select(file => (Path.GetRelativePath(folder, file).Replace(Path.DirectorySeparatorChar, '/'), file));

    /// <summary>The file <paramref name="path"/> reads, if any does.</summary>
    public bool TryGetFile(string path, out Entry entry) => _files.TryGetValue(path, out entry);

    /// <summary>The values of the data file at <paramref name="path"/>, as the text of one JSON document, if there is one.</summary>
    public bool TryGetData(string path, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out string text) => _data.TryGetValue(path, out text);

    /// <summary>
    /// The data file at <paramref name="path"/> as <paramref name="read"/> makes it of its values, a <paramref name="type"/>:
    /// read once, as it is first asked for, and the same every time after, from any thread. A tree laid over anew
    /// (<see cref="LaidOver"/>) reads again.
    /// </summary>
    /// <exception cref="ContentException">There is no such data file.</exception>
    /// <exception cref="JsonReadException">Its values are not what <paramref name="read"/> reads.</exception>
    public T Read<T>(string path, Type type, Func<string, T> read)
        where T : notnull =>
        (T)_read.GetOrAdd((path, type), _ => _data.TryGetValue(path, out string? text) ? read(text) : throw new ContentException(path, "does not exist in the assets folder."));

    /// <summary>
    /// What the data file at <paramref name="path"/> holds in the tree and in each folder laid over it, the tree's first and
    /// the folder laid over all the rest last: for what is made of all of them in turn and not of their values laid together.
    /// </summary>
    public IEnumerable<(string Text, string? Folder)> LayersOf(string path)
    {
        if ((_tree ?? this)._given.TryGetValue(path, out string? own))
            yield return (own, null);
        if (!_holders.TryGetValue(path, out List<string>? held))
            yield break;
        foreach (string folder in Enumerable.Reverse(held))
            yield return (File.ReadAllText(Path.Combine(folder, path)), folder);
    }

    /// <summary>The data files that have <paramref name="text"/> in them, by their paths.</summary>
    public IEnumerable<string> DataHolding(string text) => _data.Where(file => file.Value.Contains(text, StringComparison.Ordinal)).Select(file => file.Key);

    /// <summary>The paths below <paramref name="folder"/> of every file under it, its folders parted by "/".</summary>
    public IEnumerable<string> FilesWithin(string folder)
    {
        string prefix = folder.TrimEnd('/') + "/";
        return _files.Keys.Where(path => path.StartsWith(prefix, StringComparison.Ordinal)).Select(path => path[prefix.Length..]);
    }
}
