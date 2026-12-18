using Engine.Core;
using Engine.World;

namespace Game.Tests.Glitches;

/// <summary>
/// The game as a glitch check begins it: the game's own definition, with play begun at once in the room the check
/// names, Samus arriving at its place, and none of the tester's assists, whatever they last kept.
/// </summary>
public partial class GlitchGame : SuperMetroid, Movies.IPlaysMovie
{
    private string _room = "";
    private RoomEntry? _entry;

    /// <summary>The mode the game begins in instead, for a check that begins on a page; none to begin in the
    /// room.</summary>
    private Func<GameMode>? _first;

    /// <summary>The synthetic room play is begun in, with its layout's path within the assets; none for a scene of the game's.</summary>
    private (GlitchRoom Room, string Layout)? _synthetic;

    /// <summary>Whether it is played as a movie, for a check of what is held to the cartridge's play in one.</summary>
    public bool Movie { get; set; }

    /// <inheritdoc/>
    public bool PlaysMovie => Movie;

    /// <summary>
    /// The definition <paramref name="game"/>, everything it was given kept, with play begun in <paramref name="room"/>
    /// as <paramref name="entry"/> says.
    /// </summary>
    public static GlitchGame Of(GameDefinition game, string room, RoomEntry entry,
        (GlitchRoom Room, string Layout)? synthetic = null, Func<GameMode>? first = null)
    {
        GlitchGame glitch = GameHosting.Of<GlitchGame>(game);
        (glitch._room, glitch._entry, glitch._synthetic, glitch._first) = (room, entry, synthetic, first);
        return glitch;
    }

    /// <summary>The game's rooms, and the synthetic one, which is a room of its world, with a place on the maps as any other has.</summary>
    public override IReadOnlyList<string> RoomsIn(Engine.Content.ContentLibrary content) =>
        _synthetic is null ? base.RoomsIn(content) : [.. base.RoomsIn(content), GlitchRoom.ScenePath];

    /// <summary>The synthetic room, built where play names it (<see cref="GlitchRoom.ScenePath"/>); any other, from its scene.</summary>
    public override Room CreateRoom(string scenePath, Engine.Content.ContentLibrary content) =>
        scenePath == GlitchRoom.ScenePath && _synthetic is { } synthetic
            ? synthetic.Room.Build(synthetic.Layout)
            : base.CreateRoom(scenePath, content);

    /// <summary>The synthetic room's outline from the room built; any other's, from its file.</summary>
    public override RoomOutline OutlineOf(string path, Engine.Content.ContentLibrary content)
    {
        if (path != GlitchRoom.ScenePath)
            return base.OutlineOf(path, content);
        Room room = CreateRoom(path, content);
        RoomOutline outline = OutlineOf(path, room);
        room.Free();
        return outline;
    }

    /// <summary>The outline of <paramref name="room"/>, known as <paramref name="scene"/>, as it is built, its doors the game's.</summary>
    public static RoomOutline OutlineOf(string scene, Room room) => Engine.Tests.World.BuiltRooms.OutlineOf(scene, room, (exit, plain) => exit is Door door
        ? new AuthoredDoor(plain.Ref, plain.LeadsTo, plain.ArrivalPoint, door.Travel, door.SamusStep, door.ShowsTilesThrough,
            Engine.Shared.PixelPosition.FromWhole(door.Area.Left, door.Area.Top), door.Size,
            [.. door.HeadsOf(room.GetChildren().OfType<Engine.World.Objects.Barrier>(), 16).Select(cap => cap.DataFile)])
        : plain);

    /// <summary>
    /// A door met in the synthetic room is noted (<see cref="Room.ExitEntered"/>) and gone no further through: there is
    /// no room beyond it, and a check ends its case where it is met. Play stays in the room, so that the play can be
    /// restarted for the next case. A scene of the game's has its doors' passages.
    /// </summary>
    public override GameMode CreateRoomTransition(PlayingMode playing, RoomExit exit) =>
        _synthetic is not null ? playing : base.CreateRoomTransition(playing, exit);

    /// <summary>Play, at once, in the room the check names; or the mode it begins in instead.</summary>
    public override GameMode CreateFirstMode() => _first?.Invoke()
        ?? new PlayingMode(_room,
            _entry ?? throw new InvalidOperationException("The glitch check names no room to begin in."));

    /// <summary>A check plays as the cartridge plays: with none of the tester's assists.</summary>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();
}
