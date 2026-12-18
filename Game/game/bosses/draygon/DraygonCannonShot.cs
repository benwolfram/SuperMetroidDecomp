using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A shot from one of the cannons in Draygon's walls. It gathers at the muzzle until the cue "fire" of its timeline,
/// and then flies the way it was aimed when it appeared, until it has left the chamber. Its first move is the one after
/// the cue, which comes once the update's move is made.
/// </summary>
public partial class DraygonCannonShot : Projectile
{
    private DraygonCannonShotValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public DraygonCannonShotValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    private PixelVelocity _aimed;

    /// <summary>Whether its timeline has let it loose: it flies from its next move.</summary>
    private bool _flying;

    /// <summary>Whether its timeline has let it loose, or it still gathers at its cannon's muzzle.</summary>
    public bool IsLetLoose => _flying;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        LoadValues(room.Content);
        // It moves itself, so that it is gone as soon as it has moved out of the chamber.
        _aimed = Velocity;
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue == "fire")
            _flying = true;
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (!_flying)
            return;

        Position += _aimed.OverOneUpdate;
        int x = Position.X.Whole, y = Position.Y.Whole;
        // A place before the room's corner counts as beyond its far side, as the old game's unsigned test has it.
        if (x < 0 || y < 0 || x >= Values.ChamberSize || y >= Values.ChamberSize)
            Leave(room);
    }

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new DraygonCannonShotValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
    }
}
