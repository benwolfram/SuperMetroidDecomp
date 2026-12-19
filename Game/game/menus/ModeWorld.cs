using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Menus;

/// <summary>
/// The world as its rooms' scenes give it, as a way to play's code reads it (#5242, <c>mode:world()</c>): its rooms, its
/// exits, the places items lie and what each item type gives. Read-only: code that lays the world out anew gives the
/// game a layout (<see cref="ModeLayout"/>).
/// </summary>
/// <param name="Rooms">Every room.</param>
/// <param name="Exits">Every exit.</param>
/// <param name="ItemPlaces">Every place an item lies, with the item type that lies there.</param>
/// <param name="ItemTypes">Every item type that lies anywhere, with what it gives.</param>
[ModRecord("world")]
public sealed record ModeWorld(IReadOnlyList<ModeRoom> Rooms, IReadOnlyList<ModeExit> Exits, IReadOnlyList<ModeItemPlace> ItemPlaces, IReadOnlyList<ModeItemType> ItemTypes)
{
    /// <summary>The world of <paramref name="index"/>, its item types read from <paramref name="content"/>.</summary>
    /// <exception cref="ContentException">An item type cannot be read.</exception>
    public static ModeWorld Of(WorldIndex index, ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(index);
        ArgumentNullException.ThrowIfNull(content);
        ModeRoom[] rooms = [.. index.Rooms.Order(StringComparer.Ordinal).Select(room =>
        {
            RoomPlace place = index.PlaceOf(room);
            Vector2I size = index.CellSizeOf(room);
            return new ModeRoom(room, place.Area, place.MapCell.X, place.MapCell.Y, size.X, size.Y, [.. index.ShapeOf(room).Select(ModeCell.Of)]);
        })];
        ModeExit[] exits = [.. index.Exits.OrderBy(exit => exit.Ref.Room, StringComparer.Ordinal).ThenBy(exit => exit.Ref.Exit, StringComparer.Ordinal).Select(exit =>
        {
            if (exit is not AuthoredDoor door)
                return new ModeExit(exit.Ref.Room, exit.Ref.Exit, exit.LeadsTo?.Room, exit.LeadsTo?.Exit, null, 0, [], null, null);
            Vector2I size = index.CellSizeOf(door.Ref.Room);
            return new ModeExit(door.Ref.Room, door.Ref.Exit, door.LeadsTo?.Room, door.LeadsTo?.Exit, door.Travel, door.SamusStep, door.Caps,
                ModeCell.Of(door.CellAt(size)), ModeCell.Of(door.LeftFrom(size)));
        })];
        ModeItemPlace[] places = [.. index.ItemTypes.OrderBy(item => item.Key, StringComparer.Ordinal).Select(item => new ModeItemPlace(item.Key, item.Value))];
        ModeItemType[] types = [.. index.ItemTypes.Values.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).Select(file =>
        {
            ItemType type = ItemType.Read(content, file);
            return new ModeItemType(file, type.GrantsEquipment, type.Expands, type.ExpandsBy);
        })];
        return new ModeWorld(rooms, exits, places, types);
    }
}

/// <summary>A room of the world (<see cref="ModeWorld"/>).</summary>
/// <param name="Scene">Its scene's path, as "rooms/crateria/landing_site.room".</param>
/// <param name="Area">The area it is in as authored; empty for a room on no map.</param>
/// <param name="MapX">The column of its map's top-left cell, as authored.</param>
/// <param name="MapY">The row of its map's top-left cell, as authored.</param>
/// <param name="CellWidth">How wide a cell of its map is, in pixels.</param>
/// <param name="CellHeight">How high a cell of its map is, in pixels.</param>
/// <param name="Cells">The cells of its map it takes, each from its top-left one.</param>
[ModRecord("room")]
public sealed record ModeRoom(string Scene, string Area, int MapX, int MapY, int CellWidth, int CellHeight, IReadOnlyList<ModeCell> Cells);

/// <summary>A cell of a map, as a column and a row.</summary>
/// <param name="X">Its column.</param>
/// <param name="Y">Its row.</param>
[ModRecord("cell")]
public sealed record ModeCell(int X, int Y)
{
    /// <summary>The cell <paramref name="cell"/> is.</summary>
    public static ModeCell Of(Vector2I cell) => new(cell.X, cell.Y);

    /// <summary>It as the game holds a cell.</summary>
    public Vector2I ToCell() => new(X, Y);
}

/// <summary>An exit of the world (<see cref="ModeWorld"/>): a door, or another way out of a room, as a fall through sand.</summary>
/// <param name="Room">Its room's scene.</param>
/// <param name="Name">Its name in its room.</param>
/// <param name="LeadsToRoom">The room of the exit it leads to as authored; nil for one that only leads in.</param>
/// <param name="LeadsToExit">That exit's name.</param>
/// <param name="Way">The way Samus leaves by it, for a door; nil for another exit.</param>
/// <param name="SamusStep">How far Samus is moved on each update of the scroll as she arrives through a door, in pixels; 0 for an elevator's.</param>
/// <param name="Caps">The data files of the caps that stand at a door, in its room's order; none for one without.</param>
/// <param name="CellAt">The cell of its room's map a door's place is in; nil for another exit.</param>
/// <param name="LeftFrom">The cell of its room's map a door is left from, its room being on that side of it; nil for another exit.</param>
[ModRecord("exit")]
public sealed record ModeExit(
    string Room, string Name, string? LeadsToRoom, string? LeadsToExit, Door.Way? Way, double SamusStep, IReadOnlyList<string> Caps, ModeCell? CellAt, ModeCell? LeftFrom);

/// <summary>A place an item lies, and the item type that lies there.</summary>
/// <param name="Place">The place, by the name it is remembered by.</param>
/// <param name="Type">The item type, by its data file.</param>
[ModRecord("item_place")]
public sealed record ModeItemPlace(string Place, string Type);

/// <summary>What an item type gives the one who takes it.</summary>
/// <param name="File">The item type's data file.</param>
/// <param name="GrantsEquipment">The equipment it grants, by its name; empty for none.</param>
/// <param name="Expands">The amount whose capacity it raises, by its name; empty for none.</param>
/// <param name="ExpandsBy">How much it raises that capacity by.</param>
[ModRecord("item_type")]
public sealed record ModeItemType(string File, string GrantsEquipment, string Expands, int ExpandsBy);

/// <summary>
/// The world laid out anew, as a way to play's code gives it as its game begins (#5242, <c>mode:begin_game</c>): what
/// play reads of it (<see cref="WorldLayout"/>). The game reads only this, and never calls the code during play.
/// </summary>
/// <param name="Leads">Where every exit leads.</param>
/// <param name="Items">The item type that lies at every place an item lies.</param>
/// <param name="Places">Where every room lies on the maps.</param>
/// <param name="JoinedAt">Where each area lies on one map of the world (<see cref="WorldLayout.JoinedAt"/>); none for a world whose areas have maps apart.</param>
/// <param name="Shapes">The cells each room takes that takes others than its own (<see cref="WorldLayout.Shapes"/>); none for every room its own.</param>
/// <param name="Heads">What stands at the exits where it is not what their rooms' scenes put there (<see cref="WorldLayout.Heads"/>); none for nowhere.</param>
/// <param name="Clamps">Where Samus arriving through an exit is held across her screen (<see cref="WorldLayout.ArrivalClamps"/>); none for nowhere.</param>
/// <param name="Objectives">What must be done before the way to Mother Brain opens, in order (<see cref="WorldLayout.Objectives"/>); none for nothing.</param>
/// <param name="Escape">The escape from Zebes, where it is not the game's own (<see cref="WorldLayout.Escape"/>).</param>
[ModRecord("layout")]
public sealed record ModeLayout(
    IReadOnlyList<ModeLead> Leads, IReadOnlyList<ModeItemPlace> Items, IReadOnlyList<ModePlace> Places, IReadOnlyList<ModeJoined>? JoinedAt,
    IReadOnlyList<ModeShape>? Shapes, IReadOnlyList<ModeHead>? Heads, IReadOnlyList<ModeClamp>? Clamps, IReadOnlyList<ModeObjective>? Objectives,
    ModeEscape? Escape)
{
    /// <summary>It as play reads it, checked to cover <paramref name="index"/>'s world (<see cref="WorldIndex.Laid"/>).</summary>
    /// <exception cref="InvalidOperationException">It does not cover the world, or names twice what it says once of.</exception>
    public WorldLayout LaidIn(WorldIndex index)
    {
        ArgumentNullException.ThrowIfNull(index);
        return index.Laid(
            Once(Leads, lead => new ExitRef(lead.Room, lead.Exit), lead => lead.ToRoom is { } room ? new ExitRef(room, lead.ToExit ?? "") : (ExitRef?)null, "leads"),
            Once(Items, item => item.Place, item => item.Type, "items", StringComparer.Ordinal),
            Once(Places, place => place.Room, place => new RoomPlace(place.Area, new Vector2I(place.MapX, place.MapY)), "places", StringComparer.Ordinal),
            Once(JoinedAt ?? [], joined => joined.Area, joined => new Vector2I(joined.X, joined.Y), "joined_at", StringComparer.Ordinal),
            Once(Shapes ?? [], shape => shape.Room, shape => (IReadOnlyList<Vector2I>)[.. shape.Cells.Select(cell => cell.ToCell())], "shapes", StringComparer.Ordinal),
            Once(Heads ?? [], head => new ExitRef(head.Room, head.Exit), head => new ExitHead(head.DataFile, head.RememberedAs, head.PlainOnce, head.SceneHolds), "heads"),
            Once(Clamps ?? [], clamp => new ExitRef(clamp.Room, clamp.Exit), clamp => new ArrivalClamp(clamp.Least, clamp.Most), "clamps"),
            [.. (Objectives ?? []).Select(objective => new LayoutObjective(objective.Done, objective.Words, objective.Kind, objective.Room, [.. objective.Cells.Select(cell => cell.ToCell())]))],
            Escape is { } escape ? new LayoutEscape(escape.RecordsAsItBegins, escape.StationsSave, escape.BeamAlsoCarries, escape.Time) : null);
    }

    private static Dictionary<TKey, TValue> Once<T, TKey, TValue>(IEnumerable<T> each, Func<T, TKey> key, Func<T, TValue> value, string what, IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
    {
        var laid = new Dictionary<TKey, TValue>(comparer);
        foreach (T one in each)
        {
            if (!laid.TryAdd(key(one), value(one)))
                throw new InvalidOperationException($"The layout's {what} name {key(one)} twice.");
        }

        return laid;
    }
}

/// <summary>Where an exit leads in a layout (<see cref="ModeLayout"/>).</summary>
/// <param name="Room">The exit's room's scene.</param>
/// <param name="Exit">The exit's name.</param>
/// <param name="ToRoom">The room of the exit it leads to; nil for nowhere.</param>
/// <param name="ToExit">That exit's name.</param>
[ModRecord("lead")]
public sealed record ModeLead(string Room, string Exit, string? ToRoom, string? ToExit);

/// <summary>Where a room lies on the maps in a layout (<see cref="ModeLayout"/>).</summary>
/// <param name="Room">The room's scene.</param>
/// <param name="Area">The area it is in; empty for none.</param>
/// <param name="MapX">The column of its map's top-left cell.</param>
/// <param name="MapY">The row of its map's top-left cell.</param>
[ModRecord("place")]
public sealed record ModePlace(string Room, string Area, int MapX, int MapY);

/// <summary>Where an area lies on one map of the world (<see cref="ModeLayout.JoinedAt"/>): how far its own map's cells are moved there.</summary>
/// <param name="Area">The area.</param>
/// <param name="X">How many columns they are moved.</param>
/// <param name="Y">How many rows they are moved.</param>
[ModRecord("joined")]
public sealed record ModeJoined(string Area, int X, int Y);

/// <summary>The cells a room takes in a layout (<see cref="ModeLayout.Shapes"/>).</summary>
/// <param name="Room">The room's scene.</param>
/// <param name="Cells">The cells it takes, each from its top-left one.</param>
[ModRecord("shape")]
public sealed record ModeShape(string Room, IReadOnlyList<ModeCell> Cells);

/// <summary>What stands at an exit in a layout (<see cref="ModeLayout.Heads"/>, <see cref="ExitHead"/>).</summary>
/// <param name="Room">The exit's room's scene.</param>
/// <param name="Exit">The exit's name.</param>
/// <param name="DataFile">The barrier's data file.</param>
/// <param name="RememberedAs">What its opening is remembered by; empty for one shut again on each visit.</param>
/// <param name="PlainOnce">The fact that, once recorded, has it set up as one opened and remembered; empty for none.</param>
/// <param name="SceneHolds">Whether the barrier the exit's scene puts there stands as the scene has it, and this only says how the maps draw it.</param>
[ModRecord("head")]
public sealed record ModeHead(string Room, string Exit, string DataFile, string RememberedAs, string PlainOnce, bool SceneHolds);

/// <summary>Where Samus arriving through an exit is held across her screen in a layout (<see cref="ModeLayout.Clamps"/>, <see cref="ArrivalClamp"/>).</summary>
/// <param name="Room">The exit's room's scene.</param>
/// <param name="Exit">The exit's name.</param>
/// <param name="Least">The least X within her screen she arrives at.</param>
/// <param name="Most">The most.</param>
[ModRecord("clamp")]
public sealed record ModeClamp(string Room, string Exit, int Least, int Most);

/// <summary>An objective of a layout (<see cref="ModeLayout.Objectives"/>, <see cref="LayoutObjective"/>).</summary>
/// <param name="Done">The fact play records as it is done.</param>
/// <param name="Words">The words that name it on the page that lists them.</param>
/// <param name="Kind">The words that name its kind, beneath which the page lists it.</param>
/// <param name="Room">The room whose map marks it.</param>
/// <param name="Cells">The cells of that room's map it marks.</param>
[ModRecord("objective")]
public sealed record ModeObjective(string Done, string Words, string Kind, string Room, IReadOnlyList<ModeCell> Cells);

/// <summary>The escape from Zebes in a layout (<see cref="ModeLayout.Escape"/>, <see cref="LayoutEscape"/>).</summary>
/// <param name="RecordsAsItBegins">The facts recorded as it begins.</param>
/// <param name="StationsSave">Whether a save station saves through it.</param>
/// <param name="BeamAlsoCarries">The hit kinds the hyper beam carries besides its own through it.</param>
/// <param name="Time">How long it lasts, in hundredths of a second; nil for the game's own time.</param>
[ModRecord("escape")]
public sealed record ModeEscape(IReadOnlyList<string> RecordsAsItBegins, bool StationsSave, IReadOnlyList<string> BeamAlsoCarries, int? Time);
