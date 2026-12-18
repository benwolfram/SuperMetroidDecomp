using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A rock of Kraid's: one spat from its mouth, one thrown up as it breaks through the floor, or one shaken loose
/// from the ceiling. It falls faster and faster, drifting across as it goes, and is gone when it meets terrain.
/// Its settings say whether a shot breaks it and what it may leave.
/// </summary>
/// <remarks>The cue "stop" of its timeline brings it to rest.</remarks>
public partial class KraidRock : Projectile
{
    private KraidRockValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public KraidRockValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    private PixelVelocity _speed;
    private bool _stopped;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        LoadValues(room.Content);
        // It moves itself, and meets terrain its own way.
        _speed = Velocity;
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue == "stop")
            _stopped = true;
        else if (cue == "end")
            Leave(room);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (_stopped)
            return;
        if (MoveAcrossMeetingTerrain(room, _speed.X) || MoveDownMeetingTerrain(room, _speed.Y))
        {
            Leave(room);
            return;
        }

        Pixels across = _speed.X;
        if (Values.Drift != 0)
        {
            across += Pixels.FromNumber(Values.Drift);
            if (across >= Pixels.FromNumber(Values.DriftLimit))
                across = -Pixels.FromNumber(Values.DriftLimit);
        }

        _speed = new PixelVelocity(across, _speed.Y + Pixels.FromNumber(Values.Gravity));
    }

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new KraidRockValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
    }
}
