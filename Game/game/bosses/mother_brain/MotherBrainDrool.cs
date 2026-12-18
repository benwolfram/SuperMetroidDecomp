using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Something that hangs from Mother Brain's head and goes where it goes: a drop of her drool, which lets go, falls
/// and splashes on the floor, or one of the sparks of the beam she is gathering, which stays with her until it ends.
/// </summary>
/// <remarks>
/// Its timeline gives the cue "drop" when it lets go, "fall" when it starts to fall, and "end" to take it away. Its
/// data names its "splash_timeline".
/// </remarks>
public partial class MotherBrainDrool : Projectile
{
    private MotherBrainDroolValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public MotherBrainDroolValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    private static readonly Pixels Gravity = Pixels.FromNumber(3 / 64.0);

    private MotherBrain? _owner;
    private PixelOffset _point;
    private bool _hanging = true;
    private bool _falling;
    private Pixels _fall;

    /// <summary>Hangs it from <paramref name="owner"/>'s head, at <paramref name="point"/> from it.</summary>
    public void HangFrom(MotherBrain owner, PixelOffset point) => (_owner, _point) = (owner, point);

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        LoadValues(room.Content);
        Velocity = PixelVelocity.Zero;
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        switch (cue)
        {
            case "drop":
                _hanging = false;
                Position += PixelOffset.FromWhole(0, Values.ReleaseDrop);
                break;
            case "fall":
                _hanging = false;
                _falling = true;
                break;
            case "end":
                Leave(room);
                break;
            default:
                throw new InvalidOperationException($"What hangs from Mother Brain does not know the cue \"{cue}\".");
        }
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (_hanging)
        {
            if (_owner is not { } owner || !IsInstanceValid(owner) || owner.IsDead)
            {
                Leave(room);
                return;
            }

            Position = owner.HeadPosition + _point;
            return;
        }

        if (!_falling)
            return;
        _fall += Gravity;
        Position += new PixelOffset(Pixels.Zero, _fall);
        if (Position.Y.Whole < Values.Floor)
            return;
        _falling = false;
        Position -= PixelOffset.FromWhole(0, Values.SplashRise);
        PlayTimeline(Values.SplashTimeline);
    }

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new MotherBrainDroolValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
    }
}
