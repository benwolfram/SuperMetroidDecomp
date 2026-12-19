using Engine.World;
using Rebirth.Json;

namespace Engine.Core;

/// <summary>
/// A layout of the world as a save keeps it (<see cref="SaveData.Layout"/>): all of it, every exit, every place an
/// item lies and every room's place on the maps, so that a game laid out otherwise than its scenes plays the same however the scenes or what made the
/// layout change after.
/// </summary>
[JsonSerializable]
[JsonNaming(JsonCase.Pascal)]
[Rebirth.Shared.NotForMods("A saved game holds it.")]
public sealed partial class SavedLayout
{
    /// <summary>Where every exit leads, each as <see cref="ExitRef.Written"/> writes it: empty for nowhere.</summary>
    public Dictionary<string, string> Exits { get; set; } = [];

    /// <summary>The item type file at every place an item lies, by the name the place is remembered by.</summary>
    public Dictionary<string, string> Items { get; set; } = [];

    /// <summary>Where every room lies on the maps, each as <see cref="RoomPlace.Written"/> writes it, by the room's scene.</summary>
    public Dictionary<string, string> Places { get; set; } = [];

    /// <summary>
    /// Where each area joined in one map of the world lies on it, by the area, its column and row with a bar between
    /// them (<see cref="WorldLayout.JoinedAt"/>, #4928); none for a world whose areas each have a map apart.
    /// </summary>
    public Dictionary<string, string>? Joined { get; set; }

    /// <summary>
    /// The cells of the map each room takes that takes others than its own, as <see cref="RoomCells"/> writes them, by the
    /// room's scene (<see cref="WorldLayout.Shapes"/>, #4956); none for a world whose rooms all take their own.
    /// </summary>
    public Dictionary<string, string>? Shapes { get; set; }

    /// <summary>What stands at each exit where it is not what its room's scene puts there, each as <see cref="ExitHead.Written"/> writes it, by the exit (<see cref="WorldLayout.Heads"/>, #4956); none where there is none.</summary>
    public Dictionary<string, string>? Heads { get; set; }

    /// <summary>What stands at each exit whose scene holds it (<see cref="ExitHead.SceneHolds"/>, #5242), written as <see cref="Heads"/> are; none where there is none.</summary>
    public Dictionary<string, string>? SceneHeads { get; set; }

    /// <summary>Where a player arriving through each exit that holds them is held across their screen, each as <see cref="ArrivalClamp.Written"/> writes it, by the exit (<see cref="WorldLayout.ArrivalClamps"/>, #5242); none where there is none.</summary>
    public Dictionary<string, string>? Clamps { get; set; }

    /// <summary>The objectives of its game, in their order (<see cref="WorldLayout.Objectives"/>, #5242); none where there are none.</summary>
    public List<SavedObjective>? Objectives { get; set; }

    /// <summary>Its escape (<see cref="WorldLayout.Escape"/>, #5242); none where its escape is the game's own.</summary>
    public SavedEscape? Escape { get; set; }

    /// <summary><paramref name="layout"/> as a save keeps it.</summary>
    public static SavedLayout Of(WorldLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return new SavedLayout
        {
            Exits = layout.Leads.ToDictionary(lead => lead.Key.Written, lead => lead.Value?.Written ?? ""),
            Items = new Dictionary<string, string>(layout.Items),
            Places = layout.Places.ToDictionary(place => place.Key, place => place.Value.Written),
            Joined = layout.JoinedAt.Count == 0 ? null : layout.JoinedAt.ToDictionary(joined => joined.Key, joined => $"{joined.Value.X}|{joined.Value.Y}"),
            Shapes = layout.Shapes.Count == 0 ? null : layout.Shapes.ToDictionary(shape => shape.Key, shape => RoomCells.Written(shape.Value)),
            Heads = Written(layout.Heads.Where(head => !head.Value.SceneHolds)),
            SceneHeads = Written(layout.Heads.Where(head => head.Value.SceneHolds)),
            Clamps = layout.ArrivalClamps.Count == 0 ? null : layout.ArrivalClamps.ToDictionary(clamp => clamp.Key.Written, clamp => clamp.Value.Written),
            Objectives = layout.Objectives.Count == 0 ? null : [.. layout.Objectives.Select(objective => new SavedObjective
            {
                Done = objective.Done, Words = objective.Words, Kind = objective.Kind, Room = objective.Room, Cells = RoomCells.Written(objective.Cells),
            })],
            Escape = layout.Escape is not { } escape ? null : new SavedEscape
            {
                Records = [.. escape.RecordsAsItBegins], StationsSave = escape.StationsSave, BeamAlsoCarries = [.. escape.BeamAlsoCarries], Time = escape.Time,
            },
        };
    }

    /// <summary>The layout kept here, of the world <paramref name="index"/> gives.</summary>
    /// <exception cref="InvalidDataException">An exit, what stands at one, a hold of a player arriving through one, a room's place or its cells are not written as such.</exception>
    /// <exception cref="InvalidOperationException">It does not fit the world (<see cref="WorldIndex.Laid"/>).</exception>
    public WorldLayout Restore(WorldIndex index)
    {
        ArgumentNullException.ThrowIfNull(index);
        return index.Laid(
            Exits.ToDictionary(lead => ExitRef.Read(lead.Key), lead => lead.Value.Length == 0 ? (ExitRef?)null : ExitRef.Read(lead.Value)),
            Items,
            Places.ToDictionary(place => place.Key, place => RoomPlace.Read(place.Value)),
            (Joined ?? []).ToDictionary(joined => joined.Key, joined => ReadJoined(joined.Key, joined.Value)),
            (Shapes ?? []).ToDictionary(shape => shape.Key, shape => RoomCells.Read(shape.Value)),
            (Heads ?? []).Select(head => (head.Key, Head: ExitHead.Read(head.Value)))
                .Concat((SceneHeads ?? []).Select(head => (head.Key, Head: ExitHead.Read(head.Value, sceneHolds: true))))
                .ToDictionary(head => ExitRef.Read(head.Key), head => head.Head),
            (Clamps ?? []).ToDictionary(clamp => ExitRef.Read(clamp.Key), clamp => ArrivalClamp.Read(clamp.Value)),
            [.. (Objectives ?? []).Select(objective => new LayoutObjective(objective.Done, objective.Words, objective.Kind, objective.Room, RoomCells.Read(objective.Cells)))],
            Escape is not { } escape ? null : new LayoutEscape(escape.Records, escape.StationsSave, escape.BeamAlsoCarries, escape.Time));
    }

    /// <summary><paramref name="heads"/> as a save writes them; null for none.</summary>
    private static Dictionary<string, string>? Written(IEnumerable<KeyValuePair<ExitRef, ExitHead>> heads)
    {
        Dictionary<string, string> written = heads.ToDictionary(head => head.Key.Written, head => head.Value.Written);
        return written.Count == 0 ? null : written;
    }

    /// <summary>Where the area <paramref name="area"/> lies on one map of the world, as <paramref name="written"/> writes it.</summary>
    /// <exception cref="InvalidDataException">It is not a column and a row with a bar between them.</exception>
    private static Godot.Vector2I ReadJoined(string area, string written)
    {
        string[] parts = written.Split('|');
        return parts.Length == 2 && int.TryParse(parts[0], System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out int column)
            && int.TryParse(parts[1], System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out int row)
            ? new Godot.Vector2I(column, row)
            : throw new InvalidDataException($"The area \"{area}\" is joined at \"{written}\", which is not a column and a row with a bar between them.");
    }
}

/// <summary>An objective as a save keeps it with its layout (<see cref="LayoutObjective"/>).</summary>
[JsonSerializable]
[JsonNaming(JsonCase.Pascal)]
[Rebirth.Shared.NotForMods("A saved game holds it.")]
public sealed partial class SavedObjective
{
    /// <summary>The fact play records as it is done.</summary>
    public string Done { get; set; } = "";

    /// <summary>The words that name it.</summary>
    public string Words { get; set; } = "";

    /// <summary>The words that name its kind.</summary>
    public string Kind { get; set; } = "";

    /// <summary>The scene of the room the map marks for it.</summary>
    public string Room { get; set; } = "";

    /// <summary>The cells of that room the map marks, as <see cref="RoomCells"/> writes them.</summary>
    public string Cells { get; set; } = "";
}

/// <summary>An escape as a save keeps it with its layout (<see cref="LayoutEscape"/>).</summary>
[JsonSerializable]
[JsonNaming(JsonCase.Pascal)]
[Rebirth.Shared.NotForMods("A saved game holds it.")]
public sealed partial class SavedEscape
{
    /// <summary>The facts recorded as it begins.</summary>
    public List<string> Records { get; set; } = [];

    /// <summary>Whether a station saves while it is under way.</summary>
    public bool StationsSave { get; set; }

    /// <summary>The kinds of hit the player's strongest beam carries besides its own while it is under way.</summary>
    public List<string> BeamAlsoCarries { get; set; } = [];

    /// <summary>How long it lasts, in hundredths of a second; none for the game's own time.</summary>
    public int? Time { get; set; }
}
