using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// What the eye of an eye door spits. It forms in front of the eye, then flies at where Samus was, gathering speed
/// all the way, and bursts on terrain, its eye destroyed or not. A shot stops it where it is in a cloud of fire, which its settings play as its
/// end. It harms her at a touch from the update it is spat, forming, flying and bursting alike, as the cartridge's
/// does, which is never told to pass her by.
/// </summary>
/// <remarks>
/// Its timeline gives the cue "aim" to take aim, "fly" to set off, "stop" to come to rest, and "end" to take it
/// away. Its data names its "burst_timeline".
/// </remarks>
public partial class EyeDoorSpit : Projectile
{
    private EyeDoorSpitValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public EyeDoorSpitValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    private PixelVelocity _speed;
    private PixelVelocity _gain;
    private bool _flying;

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
            case "aim":
                // As the cartridge has it: a speed of one pixel along its aim, by the sine in whole 256ths, and a sixteenth
                // of that gained each update, rounded down, so leftward and upward a little more.
                int heading = CartridgeAngles.AimAngle(room.Player.Position.X.Whole - Position.X.Whole, room.Player.Position.Y.Whole - Position.Y.Whole);
                int across = CartridgeAngles.SignedSine(heading + Turns.PerTurn / 4), down = CartridgeAngles.SignedSine(heading + Turns.PerTurn / 2);
                _speed = new PixelVelocity(TwoFiftySixths(across), TwoFiftySixths(down));
                _gain = new PixelVelocity(TwoFiftySixths(Math.DivRem(across, 16, out int acrossLeft) - (acrossLeft < 0 ? 1 : 0)),
                    TwoFiftySixths(Math.DivRem(down, 16, out int downLeft) - (downLeft < 0 ? 1 : 0)));
                break;
            case "fly":
                _flying = true;
                break;
            case "stop":
                _flying = false;
                break;
            case "end":
                Leave(room);
                break;
            default:
                throw new InvalidOperationException($"The spit of an eye door does not know the cue \"{cue}\".");
        }
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (!_flying)
            return;
        if (MoveAcrossMeetingTerrain(room, _speed.X) || MoveDownMeetingTerrain(room, _speed.Y))
        {
            Burst();
            return;
        }

        _speed = new PixelVelocity(_speed.X + _gain.X, _speed.Y + _gain.Y);

        // The cartridge's spit flies on once its eye is gone, until it meets terrain: its handler, finding its door's
        // bit set, writes the burst to $1B47+X and $1B8F+X with X the door's bit's byte, not its own index ($86:B6B9):
        // another shot's fields, or with an odd X the halves of two. With the decision it bursts as its eye is
        // destroyed, as Redux's fix of that write has it ($86:B704).
        if (Launcher is EyeDoorEye { IsDestroyed: true } && room.Session.Decisions.To(Decisions.SpitBurstsWithItsEye, room))
            Burst();
    }

    private void Burst()
    {
        _flying = false;
        PlayTimeline(Values.BurstTimeline);
    }

    /// <summary>So many 256ths of a pixel.</summary>
    private static Pixels TwoFiftySixths(int count) => Pixels.FromWhole(count).Share(1, 256);

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        EyeDoorSpitValues values = content.Data<EyeDoorSpitValues>(DataFile);
        _values = values;
    }
}
