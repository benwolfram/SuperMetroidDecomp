using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// A placed, interactive fixture of a room that is not an enemy. It owns its place, its colliders, its own state and
/// its settings, and manages its own reaction to the player, to hits and to progress. It changes nothing else except
/// through that thing's own methods.
/// </summary>
/// <remarks>
/// Its data may give "picture_offset": where the top-left corner of its pictures lies from each of its visuals, as an
/// enemy's does.
/// <code>
/// "picture_offset": { "x": -8, "y": -8 }
/// </code>
/// </remarks>
[ModKind("object")]
public abstract partial class RoomObject : Node2D, IRoomEntity, IPlaced, IReadsDefinition, IRemembered, Core.ISoundSource
{
    /// <inheritdoc/>
    public virtual bool MustBeRemembered => false;

    /// <summary>
    /// The data file its values are read from (<see cref="Values"/>); none for a kind that takes nothing from one, as
    /// an item, which reads its item type, and a map station do: it keeps its kind's own values and reads nothing.
    /// </summary>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    private RoomObjectValues? _values;

    /// <summary>The values its data file gives it, of the class its own kind reads (<see cref="NewValues"/>).</summary>
    public virtual RoomObjectValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <summary>A set of values of the class its kind reads its data file as: a kind with values of its own makes its own.</summary>
    protected virtual RoomObjectValues NewValues() => new();

    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>
    /// The name this thing is remembered by in progress, when what happens to it must outlast the room; empty when
    /// nothing about it is remembered. Unique across the whole game.
    /// </summary>
    [Export]
    public string RememberedAs { get; set; } = "";

    private Room? _room;

    /// <summary>Where it is, exactly.</summary>
    [ForMods(Settable = true)]
    public new PixelPosition Position { get; set; }

    /// <summary>The room it is in.</summary>
    [ForMods]
    public Room Room => _room ?? throw new InvalidOperationException($"The room object \"{Name}\" is not in a room.");

    /// <summary>Whether progress remembers this thing's fact.</summary>
    [ForMods]
    protected bool IsRemembered => RememberedAs.Length > 0 && Room.Session.Progress.Has(RememberedAs);

    /// <inheritdoc/>
    void IReadsDefinition.ReadDefinition(ContentLibrary content, string path)
    {
        DataFile = path;
        RoomObjectValues values = NewValues();
        content.ReadData(path, values.Deserialize);
        _values = values;
        ContentLibrary.Made(path, () => ReadValues(content));
    }

    /// <inheritdoc/>
    public void EnterRoom(Room room)
    {
        _room = room;
        Position = EntityNode.StartingPlace(this, Position);
        if (DataFile.Length > 0)
            ((IReadsDefinition)this).ReadDefinition(room.Content, DataFile);
        else
            _values = NewValues();

        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
        {
            visual.Bind(room.Content);
            if (GlowsFaintly)
                SurfaceEmission.AddFaintTo(visual, SurfaceEmission.CreatureGlow);
        }

        OnEnterRoom();
    }

    /// <summary>
    /// Whether its visuals glow faintly all over, but for what glows of them already (<see
    /// cref="SurfaceEmission.AddFaintTo"/>), as an enemy's do: a creature's.
    /// </summary>
    protected virtual bool GlowsFaintly => false;

    /// <summary>
    /// Takes from its values, once they are read, what it keeps of them in forms of its own. A kind that keeps more of
    /// its own values takes them here too, after its base.
    /// </summary>
    /// <exception cref="InvalidDataException">The values cannot be used.</exception>
    protected virtual void ReadValues(ContentLibrary content)
    {
        EntityNode.SizeColliders(this, Values.Colliders);
        if (Values.PictureOffset is not { } offset)
            return;
        foreach (ActorVisual visual in GetChildren().OfType<ActorVisual>())
            visual.PictureOffset = new Vector2I(offset.X, offset.Y);
    }

    /// <summary>Called once as the object enters its room, after its values are loaded: it asks progress about itself and sets itself up.</summary>
    [AsksMods]
    protected virtual void OnEnterRoom()
    {
    }

    /// <summary>Whether this one takes its turn among the enemies, as where it is placed says.</summary>
    [Export]
    public bool TurnsWithEnemies { get; set; }

    /// <summary>
    /// Whether, taking its turn among the enemies, it takes one only while its place lies within the window the
    /// room's enemies take their turns in (the view widened as the game's definition says, and to either side by
    /// <see cref="TurnHalfWidth"/>), as an enemy that is not always active does: outside it, it stands as it was.
    /// </summary>
    [Export]
    public bool TurnsOnlyInView { get; set; }

    /// <summary>For one that takes its turn only in view: how far to either side of its place the window is widened for it.</summary>
    [Export]
    public int TurnHalfWidth { get; set; }

    /// <summary>
    /// Whether it takes its turn among the enemies, in the order all joined the room: before the player moves, and
    /// held still with the enemies. Every other object takes its turn with the room's objects, after the player and
    /// the projectiles. A kind that always does says so itself; any other does where its placing says so.
    /// </summary>
    public virtual bool ActsWithEnemies => TurnsWithEnemies;

    /// <summary>Plays one update of the object.</summary>
    internal void Step() => OnStep();

    /// <summary>
    /// Finds what the player has done to the object on this update, as the room's objects are about to take their
    /// turns, whether or not they are held still (<see cref="Stopped.Objects"/>): a touch the cartridge finds in
    /// her movement at once, though what follows from it waits for the object's own turn.
    /// </summary>
    internal void MeetPlayer() => OnMeetPlayer();

    /// <summary>What this object finds of the player on this update (<see cref="MeetPlayer"/>): nothing, unless a kind says so.</summary>
    [AsksMods]
    protected virtual void OnMeetPlayer()
    {
    }

    /// <summary>This object's own behaviour for one update.</summary>
    protected virtual void OnStep()
    {
    }

    /// <summary>Records this thing's fact in progress, if it is remembered.</summary>
    protected void Remember()
    {
        if (RememberedAs.Length > 0)
            Room.Session.Progress.Record(RememberedAs);
    }

    /// <inheritdoc/>
    public void ShowPosition() => EntityNode.Show(this, Position);
}
