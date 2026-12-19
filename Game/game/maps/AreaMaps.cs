using System.Runtime.CompilerServices;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Maps;

/// <summary>
/// The areas' maps as a world's layout lays its rooms (#4886): the one place the HUD, the pause screen, the save
/// stations' map and the cartridge's kept explored maps read a map from. The authored world's maps are the area files
/// as they are. Any other world's map of an area is made of the pieces of the rooms the layout puts on it: each room's
/// cells there (<see cref="WorldLayout.Shapes"/>, its own <see cref="Room.MapCells"/> where the layout gives none) as its own area's file draws them, in that area's sheets, with the markers
/// on them and the labels nearest them, moved by as far as the room has moved. A half of a door the layout walls off
/// comes off (<see cref="AreaMarker.Edge"/>), and a label that names the area a way leads to names the area it leads
/// to now, or is not drawn where it now leads nowhere, within the map, or to an area no label of the look names. A door is
/// drawn in the colour of what the layout says stands there (<see cref="WorldLayout.Heads"/>, #4956). An X marks the cells of
/// the rooms of the game's objectives until each is done (<see cref="WorldLayout.Objectives"/>, #5068).
/// </summary>
/// <remarks>
/// Each look of the maps (the pause screen's, the HUD's, the save stations') is a folder of area files laid out alike;
/// a map is asked for by its look's folder and its area's name. In a world whose rooms all lie on one map
/// (<see cref="WorldLayout.JoinedAt"/>, #4928), the pause screen and the HUD show that one map (<see cref="Shown"/>):
/// every area's map joined where it lies on the whole, without the labels that name an area a way leads to, as no way
/// leads off the map; the save stations' map and the cartridge's kept explored maps keep each area's own.
/// </remarks>
public static class AreaMaps
{
    /// <summary>The words of a label that names the area a way leads to: these, then the area's name.</summary>
    private const string AreaWordsPrefix = "map_";

    /// <summary>The folder of the pictures of a half of a door, each its colour's, upright in a wall ("side") or lying in a floor or ceiling ("floor").</summary>
    private const string DoorPictures = "areas/doors/";

    /// <summary>The picture of the X that marks a cell of an objective's room.</summary>
    private const string ObjectivePicture = "areas/objective.png";

    /// <summary>The maps made so far, by the layout and then by the look's folder, the area and the objectives marked on it.</summary>
    private static readonly ConditionalWeakTable<WorldLayout, Dictionary<string, Area>> Made = [];

    /// <summary>The map of <paramref name="area"/> in the look whose files are in <paramref name="folder"/>, as the session's world lies.</summary>
    public static Area Of(GameSession session, string folder, string area)
    {
        ArgumentNullException.ThrowIfNull(session);
        return Of(session, session.Layout, folder, area);
    }

    /// <summary>The map of <paramref name="area"/> in the look whose files are in <paramref name="folder"/>, as <paramref name="layout"/> lays the world.</summary>
    public static Area Of(GameSession session, WorldLayout layout, string folder, string area)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(layout);
        if (layout.IsAuthored)
            return session.AreaAt(FileOf(folder, area));
        Dictionary<string, Area> made = Made.GetOrCreateValue(layout);
        IReadOnlyList<LayoutObjective> objectives = layout.Objectives;
        string key = KeyOf(folder, area, objectives);
        lock (made)
        {
            if (made.TryGetValue(key, out Area? map))
                return map;
        }

        Area composed = Compose(session, session.WorldIndex, layout, folder, area, objectives);
        lock (made)
            made[key] = composed;
        return composed;
    }

    /// <summary>
    /// The map the pause screen and the HUD show for <paramref name="area"/> in the look whose files are in
    /// <paramref name="folder"/>, as the session's world lies: where the world lies on one map with the area joined in it,
    /// the whole map, named for the area (<see cref="Area.Joined"/>); otherwise the area's own (<see cref="Of(GameSession, string, string)"/>).
    /// </summary>
    public static Area Shown(GameSession session, string folder, string area)
    {
        ArgumentNullException.ThrowIfNull(session);
        WorldLayout layout = session.Layout;
        if (!layout.JoinedAt.ContainsKey(area))
            return Of(session, layout, folder, area);
        Dictionary<string, Area> made = Made.GetOrCreateValue(layout);
        string key = "joined:" + KeyOf(folder, area, layout.Objectives);
        lock (made)
        {
            if (made.TryGetValue(key, out Area? map))
                return map;
        }

        Area joined = Area.Joined(area, layout.JoinedAt.OrderBy(each => each.Key, StringComparer.Ordinal).Select(each =>
        {
            Area own = Of(session, layout, folder, each.Key);
            return (Area.Composed(own.Name, own.RevealedBy, own.TileSize, own.Cells, own.Markers, own.Labels.Where(label => NamedArea(label) is null)), each.Value);
        }));
        lock (made)
            made[key] = joined;
        return joined;
    }

    /// <summary>
    /// Where the cell at <paramref name="place"/>'s corner lies on the map <see cref="Shown"/> gives for its area: on the
    /// whole map where its area is joined in one, as far from its own map's as the area lies; otherwise where it is.
    /// </summary>
    public static Vector2I ShownCell(GameSession session, RoomPlace place)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Layout.JoinedAt.TryGetValue(place.Area, out Vector2I joinedAt) ? place.MapCell + joinedAt : place.MapCell;
    }

    /// <summary>What a map is kept by: its look's folder, its area and the objectives marked on it.</summary>
    private static string KeyOf(string folder, string area, IReadOnlyList<LayoutObjective> objectives) => $"{folder}/{area} {string.Join(',', objectives.Select(objective => objective.Done))}";

    /// <summary>The file of <paramref name="area"/>'s map in the look whose files are in <paramref name="folder"/>.</summary>
    private static string FileOf(string folder, string area) => $"{folder}/{area}.json";

    /// <summary>The map of <paramref name="area"/> made of the pieces of the rooms <paramref name="layout"/> puts on it.</summary>
    private static Area Compose(GameSession session, WorldIndex index, WorldLayout layout, string folder, string area, IReadOnlyList<LayoutObjective> objectives)
    {
        Area own = session.AreaAt(FileOf(folder, area));
        var cells = new List<AreaCell>();
        var markers = new List<AreaMarker>();
        var labels = new List<AreaLabel>();
        var sources = new Dictionary<string, Source>(StringComparer.Ordinal);
        foreach (string room in index.Rooms.Order(StringComparer.Ordinal))
        {
            RoomPlace placed = layout.PlaceOf(room);
            if (placed.Area != area)
                continue;
            RoomPlace authored = index.PlaceOf(room);
            if (!sources.TryGetValue(authored.Area, out Source? source))
                sources[authored.Area] = source = new Source(session.AreaAt(FileOf(folder, authored.Area)), index, authored.Area);
            Vector2I moved = placed.MapCell - authored.MapCell;
            Vector2I movedPixels = moved * source.Map.TileSize;
            var shape = new HashSet<Vector2I>(index.ShapeOf(room, layout.Shapes).Select(cell => authored.MapCell + cell));
            HashSet<(Vector2I Cell, AreaCellEdge Edge)> walled = WalledOff(index, layout, room, authored);
            foreach (Vector2I cell in shape.OrderBy(cell => cell.Y).ThenBy(cell => cell.X))
            {
                // A look draws only the cells its file has; a door walled up has its gap closed (#4933).
                if (source.Map.CellAt(cell.X, cell.Y) is { } drawn)
                {
                    HashSet<AreaCellEdge> closed = [.. walled.Where(each => each.Cell == cell).Select(each => each.Edge)];
                    cells.Add(closed.Count == 0 ? drawn with { Place = drawn.Place + moved } : drawn with { Place = drawn.Place + moved, Walled = closed });
                }
            }

            markers.AddRange(Recoloured(index, layout, room, authored, source.Map.Markers)
                .Where(marker => shape.Contains(marker.Place) && !(marker.Edge is { } edge && walled.Contains((marker.Place, edge))))
                .Select(marker => marker with { Place = marker.Place + moved, At = marker.Picture.Length > 0 ? marker.At + movedPixels : marker.At }));
            foreach (AreaLabel label in source.LabelsOf(room))
            {
                if (Relabelled(session, index, layout, folder, source, room, label, area, own) is { } relabelled)
                    labels.Add(relabelled with { Place = relabelled.Place + movedPixels });
            }
        }

        markers.AddRange(objectives.SelectMany(objective => CrossesOf(objective, layout, area, own.TileSize, cells)));
        return Area.Composed(own.Name, own.RevealedBy, own.TileSize, cells, markers, labels);
    }

    /// <summary>The X on each of <paramref name="cells"/>, the map of <paramref name="area"/>'s, that is one <paramref name="objective"/> is marked on, over what else is marked there, until it is done.</summary>
    private static IEnumerable<AreaMarker> CrossesOf(LayoutObjective objective, WorldLayout layout, string area, int tileSize, List<AreaCell> cells)
    {
        RoomPlace placed = layout.PlaceOf(objective.Room);
        return placed.Area != area ? [] : cells.Where(cell => objective.Cells.Contains(cell.Place - placed.MapCell)).Select(cell => new AreaMarker(
            cell.Place, "", ObjectivePicture, cell.Place * tileSize, AreaMarkerShows.WithCell, [], "", objective.Done) { Sheet = cell.Sheet });
    }

    /// <summary>
    /// <paramref name="markers"/> with the halves of <paramref name="room"/>'s doors in the colours of what
    /// <paramref name="layout"/> says stands at them (<see cref="WorldLayout.Heads"/>): a door with a cap that a head stands at is
    /// drawn blue, and over it, until its head is opened, in the colour its head's file names, the grey of one its scene holds
    /// among them (#5242). A door no head stands at is drawn as it was.
    /// </summary>
    private static IReadOnlyList<AreaMarker> Recoloured(WorldIndex index, WorldLayout layout, string room, RoomPlace authored, IReadOnlyList<AreaMarker> markers)
    {
        if (layout.Heads.Count == 0)
            return markers;
        var drawn = new List<AreaMarker>(markers);
        foreach (AuthoredDoor door in index.Exits.OfType<AuthoredDoor>().Where(door => door.Ref.Room == room && door.Caps.Count > 0 && layout.Heads.ContainsKey(door.Ref)))
        {
            Vector2I cell = authored.MapCell + door.LeftFrom(index.CellSizeOf(room));
            AreaCellEdge edge = EdgeOf(door);
            List<AreaMarker> halves = [.. drawn.Where(marker => marker.Place == cell && marker.Edge == edge && marker.Picture.StartsWith(DoorPictures, StringComparison.Ordinal))];
            if (halves.Count == 0)
                continue;
            _ = drawn.RemoveAll(halves.Contains);
            string lying = edge is AreaCellEdge.Left or AreaCellEdge.Right ? "side" : "floor";
            AreaMarker blue = halves[0] with { Picture = $"{DoorPictures}blue_{lying}.png", Unless = "" };
            drawn.Add(blue);
            ExitHead head = layout.Heads[door.Ref];
            if (head.RememberedAs.Length > 0)
                drawn.Add(blue with { Picture = $"{DoorPictures}{ColourOf(head.DataFile)}_{lying}.png", Unless = head.RememberedAs });
        }

        return drawn;
    }

    /// <summary>The colour a door cap's data file <paramref name="file"/> names: its name's after <c>door_cap_</c> and before its way, as <c>objects/door_cap_grey_up.json</c> names grey.</summary>
    /// <exception cref="InvalidDataException">It is no door cap's file.</exception>
    private static string ColourOf(string file)
    {
        const string Cap = "door_cap_";
        string name = System.IO.Path.GetFileNameWithoutExtension(file);
        int way = name.LastIndexOf('_');
        return name.StartsWith(Cap, StringComparison.Ordinal) && way > Cap.Length
            ? name[Cap.Length..way]
            : throw new InvalidDataException($"{file} is no door cap's file, whose name says its colour: \"door_cap_\", the colour and its way.");
    }

    /// <summary>The edge of its cell a door leaves by, where the map draws its half and its gap.</summary>
    private static AreaCellEdge EdgeOf(AuthoredDoor door) => door.Travel switch
    {
        Door.Way.Left => AreaCellEdge.Left,
        Door.Way.Right => AreaCellEdge.Right,
        Door.Way.Up => AreaCellEdge.Top,
        Door.Way.Down => AreaCellEdge.Bottom,
        _ => throw new InvalidOperationException($"The door {door.Ref} leaves by {door.Travel}, which is no way a door has."),
    };

    /// <summary>
    /// The cells and edges of <paramref name="room"/>'s doors that <paramref name="layout"/> walls off: those that lead
    /// somewhere as authored and nowhere in the layout, each at the cell of its own room it stands in (its node's place, as
    /// the randomizer's maps join doors), on the edge it leaves by, as the map draws its half and its gap there.
    /// </summary>
    private static HashSet<(Vector2I Cell, AreaCellEdge Edge)> WalledOff(WorldIndex index, WorldLayout layout, string room, RoomPlace authored)
    {
        var walled = new HashSet<(Vector2I, AreaCellEdge)>();
        foreach (AuthoredDoor door in index.Exits.OfType<AuthoredDoor>().Where(door => door.Ref.Room == room))
        {
            if (door.LeadsTo is null || layout.LeadsTo(door.Ref) is not null)
                continue;
            walled.Add((authored.MapCell + door.CellAt(index.CellSizeOf(room)), EdgeOf(door)));
        }

        return walled;
    }

    /// <summary>
    /// <paramref name="label"/> as the map of <paramref name="area"/> draws it: a label that names the area a way of
    /// <paramref name="room"/> leads to names the area the way leads to in <paramref name="layout"/>, in the picture
    /// and words of the look's label for it, and is not drawn where the way leads nowhere, to a room on the same map,
    /// or to an area no label of the look names (no way of the cartridge's leads into Wrecked Ship by a labelled
    /// elevator); a label shown once its own area's map is revealed shows once this map is. Null for one not drawn.
    /// </summary>
    private static AreaLabel? Relabelled(
        GameSession session, WorldIndex index, WorldLayout layout, string folder, Source source, string room, AreaLabel label, string area, Area own)
    {
        AreaLabel shown = label.When.Length > 0 && label.When == source.Map.RevealedBy ? label with { When = own.RevealedBy } : label;
        if (NamedArea(label) is not { } named || source.WayNamed(room, label, named) is not { } way)
            return shown;
        if (layout.LeadsTo(way) is not { } to)
            return null;
        string now = layout.PlaceOf(to.Room).Area;
        if (now == area || now.Length == 0)
            return null;
        if (now == named)
            return shown;
        AreaLabel? template = index.Rooms.Select(other => index.PlaceOf(other).Area).Distinct().Where(other => other.Length > 0)
            .SelectMany(other => session.AreaAt(FileOf(folder, other)).Labels)
            .FirstOrDefault(other => NamedArea(other) == now);
        return template is null ? null : shown with { Picture = template.Picture, Words = template.Words };
    }

    /// <summary>The area <paramref name="label"/> names, as a label that names the area a way leads to does; null for any other label.</summary>
    private static string? NamedArea(AreaLabel label) =>
        label.Words.Count == 1 && label.Words[0].Words.StartsWith(AreaWordsPrefix, StringComparison.Ordinal)
            ? label.Words[0].Words[AreaWordsPrefix.Length..]
            : null;

    /// <summary>One area's file in a look, with each of its labels given to the room nearest it.</summary>
    private sealed class Source
    {
        private readonly Dictionary<string, List<AreaLabel>> _labels = new(StringComparer.Ordinal);
        private readonly WorldIndex _index;
        private readonly string _area;

        public Source(Area map, WorldIndex index, string area)
        {
            (Map, _index, _area) = (map, index, area);
            var cells = new List<(Vector2I Cell, string Room)>();
            foreach (string room in index.Rooms.Where(room => index.PlaceOf(room).Area == area).Order(StringComparer.Ordinal))
            {
                Vector2I corner = index.PlaceOf(room).MapCell;
                cells.AddRange(index.ShapeOf(room).Select(cell => (corner + cell, room)));
            }

            foreach (AreaLabel label in map.Labels)
            {
                if (cells.Count == 0)
                    break;
                var at = new Vector2I(Mathf.FloorToInt((float)label.Place.X / map.TileSize), Mathf.FloorToInt((float)label.Place.Y / map.TileSize));
                string nearest = cells.MinBy(cell => (Math.Abs(cell.Cell.X - at.X) + Math.Abs(cell.Cell.Y - at.Y), cell.Room)).Room;
                if (!_labels.TryGetValue(nearest, out List<AreaLabel>? list))
                    _labels[nearest] = list = [];
                list.Add(label);
            }
        }

        /// <summary>The area's map in the look.</summary>
        public Area Map { get; }

        /// <summary>The labels nearest <paramref name="room"/>'s cells.</summary>
        public IReadOnlyList<AreaLabel> LabelsOf(string room) => _labels.TryGetValue(room, out List<AreaLabel>? labels) ? labels : [];

        /// <summary>
        /// The way of <paramref name="room"/> that <paramref name="label"/> names as leading to <paramref name="named"/>:
        /// of its exits that lead into that area as authored, the one nearest the label; null where none does.
        /// </summary>
        public ExitRef? WayNamed(string room, AreaLabel label, string named)
        {
            Vector2I corner = _index.PlaceOf(room).MapCell * Map.TileSize;
            return _index.Exits
                .Where(exit => exit.Ref.Room == room && exit.LeadsTo is { } to && _index.PlaceOf(to.Room).Area == named && named != _area)
                .OrderBy(exit => Distance(corner + MapPixels(exit.ArrivalPoint, _index.CellSizeOf(room)), label.Place))
                .ThenBy(exit => exit.Ref.Exit, StringComparer.Ordinal)
                .Select(exit => (ExitRef?)exit.Ref)
                .FirstOrDefault();
        }

        /// <summary>Where on the map, in its pixels from the room's corner, a place in a room lies.</summary>
        private Vector2I MapPixels(PixelPosition place, Vector2I cellSize) =>
            new(place.X.Whole * Map.TileSize / cellSize.X, place.Y.Whole * Map.TileSize / cellSize.Y);

        private static int Distance(Vector2I one, Vector2I other) => Math.Abs(one.X - other.X) + Math.Abs(one.Y - other.Y);
    }
}
