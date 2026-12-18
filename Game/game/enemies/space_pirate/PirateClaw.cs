using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A claw thrown by a ninja Space Pirate: it flies out, slowing to a stop, and comes back the way it went, gathering
/// speed, sinking a pixel each update all the while. Its settings let it through terrain. Its flight begins with the
/// move after the cue "throw" of its timeline, which comes once it has moved; and it is gone once a move of its flight
/// leaves it outside the enemies' view, which only its flight asks, so one thrown from outside the view lasts the turn
/// after it is thrown.
/// </summary>
public partial class PirateClaw : Projectile
{
    private PirateClawValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public PirateClawValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    /// <summary>The speeds a returning claw counts through before it starts again from rest.</summary>
    private static readonly Pixels SpeedSpan = Pixels.FromWhole(256);

    private Facing _thrown;
    private Pixels _speed;
    private bool _comingBack;

    /// <summary>Whether its timeline has thrown it: it flies from its next move.</summary>
    private bool _flying;

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        LoadValues(room.Content);
        _thrown = Velocity.X.IsNegative ? Facing.Left : Facing.Right;
        _speed = Velocity.X.Abs();
        // It moves itself, by whole pixels; its settings' own travel has nothing to add.
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue == "throw")
            _flying = true;
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (!_flying)
            return;

        int pixels = _comingBack ? -_speed.Whole : _speed.Whole;
        Pixels change = Pixels.FromNumber(Values.SpeedChange);
        if (_comingBack)
        {
            // The cartridge counts the speed within 256 pixels an update: one past that starts again from rest.
            _speed += change;
            if (_speed >= SpeedSpan)
                _speed -= SpeedSpan;
        }
        else
        {
            _speed -= change;
            if (_speed.IsZero || _speed.IsNegative)
            {
                _speed = Pixels.Zero;
                _comingBack = true;
            }
        }

        Position += PixelOffset.FromWhole(_thrown == Facing.Left ? -pixels : pixels, Values.Sink);
        if (!Compatibility.EnemyView.ContainsBeforeFarEdges(room, Position.X.Whole, Position.Y.Whole))
            Leave(room);
    }

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new PirateClawValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
    }
}
