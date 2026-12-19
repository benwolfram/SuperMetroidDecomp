using System.Globalization;
using Rebirth.Json;

namespace MapMaker;

/// <summary>
/// The maps MAP draws from (#4886), the Randomizer mod's <see cref="File"/>: made ahead of time by this map maker, as Map
/// Rando makes its own, which owns their format (#5242); the mod's code reads them. Each puts every
/// room of the world on the map of an area, any area, and says where every exit leads; a door it joins to none leads
/// nowhere, and the room walls it up.
/// </summary>
/// <remarks>
/// The file names every room, area and exit once, and writes each map as one line of text that numbers them by where they
/// stand in those lists, from 0: its places, then its leads, parted by ";". Its places are each room's in
/// <see cref="Rooms"/>' order, parted by "/", each its area's number, its column and its row parted by ","; a room it does not
/// place is left empty. Its leads are each exit's in <see cref="Exits"/>' order, parted by "/", each the number of the exit
/// it leads to, or empty where it leads nowhere. Written as one object of every room and exit by its name, the maps were
/// 31 MB, which every world of MAP made took seconds to read whole on a phone and held in memory meanwhile; the mod's code
/// reads this text of the one map it draws.
/// </remarks>
[JsonSerializable]
[JsonNaming(JsonCase.Snake)]
public sealed partial class MapPool
{
    /// <summary>The file the maps are in, within a version of the Randomizer mod.</summary>
    public const string File = "randomizer/maps.json";

    /// <summary>
    /// The cells of the map each room takes on these maps that takes others than its scene gives it, by the room's name
    /// (<see cref="PoolMap.NameOf"/>): its rows from its top-left screen, parted by "/", each cell taken a "#" and each not
    /// a ".". Map Rando's rooms take their own screens; on the cartridge's maps some are given a passage or an elevator's
    /// shaft besides, or share a cell. A pool laid with the rooms' own cells gives none (#4956).
    /// </summary>
    public Dictionary<string, string> Shapes { get; set; } = [];

    /// <summary>Every room the maps place, by its name, in order.</summary>
    public List<string> Rooms { get; set; } = [];

    /// <summary>Every area the maps place a room in, in order.</summary>
    public List<string> Areas { get; set; } = [];

    /// <summary>Every exit the maps lead from or to, each its room's name and its own parted by "|", in order.</summary>
    public List<string> Exits { get; set; } = [];

    /// <summary>The maps, each written as one line (see the remarks).</summary>
    public List<string> Maps { get; set; } = [];

    /// <summary>The maps the text of <see cref="File"/> <paramref name="text"/> gives.</summary>
    /// <exception cref="JsonReadException">It cannot be read.</exception>
    /// <exception cref="InvalidDataException">It gives no maps, or a map is not written as the remarks say.</exception>
    public static List<PoolMap> Read(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var pool = new MapPool();
        pool.Deserialize(text);
        if (pool.Maps.Count == 0)
            throw new InvalidDataException("It gives no maps for MAP to draw from.");
        return [.. pool.Maps.Select(pool.MapOf)];
    }

    /// <summary>The pool of <paramref name="maps"/>, whose rooms take the cells <paramref name="shapes"/> gives.</summary>
    public static MapPool Of(IReadOnlyDictionary<string, string> shapes, IReadOnlyList<PoolMap> maps)
    {
        ArgumentNullException.ThrowIfNull(shapes);
        ArgumentNullException.ThrowIfNull(maps);
        var pool = new MapPool
        {
            Shapes = new Dictionary<string, string>(shapes, StringComparer.Ordinal),
            Rooms = [.. maps.SelectMany(map => map.Places.Keys).Distinct().Order(StringComparer.Ordinal)],
            Areas = [.. maps.SelectMany(map => map.Places.Values).Select(place => place.Split('|')[0]).Distinct().Order(StringComparer.Ordinal)],
            Exits = [.. maps.SelectMany(map => map.Leads).SelectMany(lead => new[] { lead.Key, lead.Value }).Distinct().Order(StringComparer.Ordinal)],
        };
        Dictionary<string, int> exitAt = pool.Exits.Select((exit, at) => (exit, at)).ToDictionary(each => each.exit, each => each.at, StringComparer.Ordinal);
        Dictionary<string, int> areaAt = pool.Areas.Select((area, at) => (area, at)).ToDictionary(each => each.area, each => each.at, StringComparer.Ordinal);
        foreach (PoolMap map in maps)
        {
            IEnumerable<string> places = pool.Rooms.Select(room =>
            {
                if (!map.Places.TryGetValue(room, out string? written))
                    return "";
                string[] parts = written.Split('|');
                return $"{areaAt[parts[0]].ToString(CultureInfo.InvariantCulture)},{parts[1]},{parts[2]}";
            });
            IEnumerable<string> leads = pool.Exits.Select(exit => map.Leads.TryGetValue(exit, out string? to) ? exitAt[to].ToString(CultureInfo.InvariantCulture) : "");
            pool.Maps.Add($"{string.Join('/', places)};{string.Join('/', leads)}");
        }

        return pool;
    }

    /// <summary>The map <paramref name="written"/> writes.</summary>
    /// <exception cref="InvalidDataException">It is not written as the remarks say.</exception>
    private PoolMap MapOf(string written)
    {
        string[] halves = written.Split(';');
        if (halves.Length != 2)
            throw new InvalidDataException("A map is not its places and its leads parted by \";\".");
        string[] places = halves[0].Split('/'), leads = halves[1].Split('/');
        if (places.Length != Rooms.Count || leads.Length != Exits.Count)
            throw new InvalidDataException($"A map places {places.Length} rooms of {Rooms.Count} and leads {leads.Length} exits of {Exits.Count}.");
        var map = new PoolMap();
        for (int at = 0; at < places.Length; at++)
        {
            if (places[at].Length == 0)
                continue;
            string[] parts = places[at].Split(',');
            if (parts.Length != 3)
                throw new InvalidDataException($"\"{places[at]}\" is not a room's area, column and row parted by \",\".");
            map.Places[Rooms[at]] = $"{Areas[int.Parse(parts[0], CultureInfo.InvariantCulture)]}|{parts[1]}|{parts[2]}";
        }

        for (int at = 0; at < leads.Length; at++)
        {
            if (leads[at].Length > 0)
                map.Leads[Exits[at]] = Exits[int.Parse(leads[at], CultureInfo.InvariantCulture)];
        }

        return map;
    }
}

/// <summary>
/// One map of the pool (<see cref="MapPool"/>). Its rooms are named short, by their files' paths within
/// <see cref="RoomsFolder"/> without <see cref="SceneEnding"/> (<c>crateria/landing_site</c>), so that the pool the mod
/// carries is the smaller.
/// </summary>
public sealed class PoolMap
{
    /// <summary>The folder the rooms' files are in, which a map's names of rooms are within.</summary>
    public const string RoomsFolder = "rooms/";

    /// <summary>The ending of a room's file, which a map's names of rooms leave out.</summary>
    public const string SceneEnding = ".room";

    /// <summary>Where every room lies, each as the game's <c>RoomPlace.Written</c> writes it, by the room's name.</summary>
    public Dictionary<string, string> Places { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Where every exit that leads anywhere leads, each written as its room's name and the exit's, parted by "|"; an
    /// exit it does not name leads nowhere.
    /// </summary>
    public Dictionary<string, string> Leads { get; } = new(StringComparer.Ordinal);

    /// <summary>The scene of the room a map names <paramref name="room"/>.</summary>
    public static string SceneOf(string room) => RoomsFolder + room + SceneEnding;

    /// <summary>The name a map gives the room of the scene <paramref name="scene"/>.</summary>
    /// <exception cref="InvalidDataException">The scene is not one of <see cref="RoomsFolder"/>'s.</exception>
    public static string NameOf(string scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        if (!scene.StartsWith(RoomsFolder, StringComparison.Ordinal) || !scene.EndsWith(SceneEnding, StringComparison.Ordinal))
            throw new InvalidDataException($"{scene} is no room of the rooms' folder.");
        return scene[RoomsFolder.Length..^SceneEnding.Length];
    }
}
