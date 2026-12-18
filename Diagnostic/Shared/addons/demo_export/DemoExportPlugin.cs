using System.Text.Json;
using Godot;

namespace Addons.DemoExport;

/// <summary>What the Windows diagnostic's export leaves out: the folders of the game's things none of the title's demos uses.</summary>
[Tool]
public partial class DemoExportPlugin : EditorExportPlugin
{
    /// <summary>
    /// The rooms the title's demos are played in, every set's, as the cartridge's demo table has them (the extractor
    /// writes each demo, naming its room, into the assets' menus/demos). A demo stays in its room.
    /// </summary>
    private static readonly string[] DemoRooms =
    [
        "rooms/brinstar/below_spazer.room", "rooms/brinstar/big_pink.room", "rooms/brinstar/caterpillar.room",
        "rooms/brinstar/construction_zone.room", "rooms/brinstar/dachora.room", "rooms/brinstar/green_brinstar_firefleas.room",
        "rooms/brinstar/green_brinstar_main_shaft.room", "rooms/brinstar/green_hill_zone.room", "rooms/brinstar/kraid.room",
        "rooms/brinstar/kraid_eye_door.room", "rooms/brinstar/spore_spawn_kihunters.room", "rooms/crateria/flyway.room",
        "rooms/crateria/landing_site.room", "rooms/crateria/statues.room", "rooms/maridia/mt_everest.room",
        "rooms/norfair/frog_speedway.room", "rooms/norfair/lava_dive.room", "rooms/norfair/spiky_acid_snakes_tunnel.room",
        "rooms/wrecked_ship/basement.room",
    ];

    /// <summary>
    /// The folders whose folders are each one thing's, its scenes and what they are made of: the export carries a thing's
    /// folder only where a demo uses it. A thing's code makes its other scenes by their paths (an eye door its sweat), so
    /// the whole folder goes with the scene a room names.
    /// </summary>
    private static readonly string[] ThingFolders = ["res://game/enemies/", "res://game/bosses/", "res://game/objects/", "res://game/cinematics/"];

    /// <summary>The game's own data files, in which a room names a definition by its path.</summary>
    private const string World = "res://game/world/";

    /// <summary>The folders of the things the demos use, found as the export begins.</summary>
    private readonly HashSet<string> _used = new(StringComparer.Ordinal);

    /// <inheritdoc/>
    public override string _GetName() => nameof(DemoExport);

    /// <inheritdoc/>
    public override void _ExportBegin(string[] features, bool isDebug, string path, uint flags)
    {
        _used.Clear();
        var files = new Queue<string>(DemoRooms.Select(room => World + room));
        var read = new HashSet<string>(StringComparer.Ordinal);
        var resources = new HashSet<string>(StringComparer.Ordinal);
        while (files.TryDequeue(out string? file))
        {
            if (!read.Add(file))
                continue;
            using JsonDocument data = JsonDocument.Parse(Godot.FileAccess.GetFileAsString(file) is { Length: > 0 } text
                ? text
                : throw new InvalidOperationException($"{file}, which a demo uses, cannot be read: {Godot.FileAccess.GetOpenError()}."));
            foreach (string named in Named(data.RootElement))
            {
                // A definition names another as a path from the world's files, a scene as its res:// path. A door's room
                // is not followed: a demo stays in its own.
                if (named.EndsWith(".json", StringComparison.Ordinal) && Godot.FileAccess.FileExists(World + named))
                    files.Enqueue(World + named);
                else if (named.StartsWith("res://", StringComparison.Ordinal))
                    UseWithDependencies(named, resources);
            }
        }
    }

    /// <inheritdoc/>
    public override void _ExportFile(string path, string type, string[] features)
    {
        if (ThingOf(path) is { } thing && !_used.Contains(thing))
            Skip();
    }

    /// <summary>The folder of the thing <paramref name="path"/> is of, none for a file of no thing's.</summary>
    private static string? ThingOf(string path)
    {
        string? folder = ThingFolders.FirstOrDefault(each => path.StartsWith(each, StringComparison.Ordinal));
        if (folder is null)
            return null;
        int end = path.IndexOf('/', folder.Length);
        return end < 0 ? null : path[..(end + 1)];
    }

    /// <summary>Every string a data file holds, in its objects' values and its arrays, at any depth.</summary>
    private static IEnumerable<string> Named(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.String => [element.GetString()!],
        JsonValueKind.Object => element.EnumerateObject().SelectMany(property => Named(property.Value)),
        JsonValueKind.Array => element.EnumerateArray().SelectMany(Named),
        _ => [],
    };

    /// <summary>A resource a demo uses, the folder of the thing it is of, and every resource it depends on, at any depth.</summary>
    private void UseWithDependencies(string resource, HashSet<string> resources)
    {
        if (!resources.Add(resource))
            return;
        if (!ResourceLoader.Exists(resource))
            throw new InvalidOperationException($"{resource}, which a demo uses, is not in the project.");
        if (ThingOf(resource) is { } thing)
            _used.Add(thing);
        foreach (string dependency in ResourceLoader.GetDependencies(resource))
        {
            // Each is given with its uid and type before its path, parted by "::"; one known by its uid alone has no path.
            int at = dependency.IndexOf("res://", StringComparison.Ordinal);
            UseWithDependencies(at >= 0 ? dependency[at..] : ResourceUid.UidToPath(dependency.Split("::")[0]), resources);
        }
    }
}
