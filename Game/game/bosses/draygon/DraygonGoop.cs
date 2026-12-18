using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A gob of Draygon's goop. It flies straight; coming near Samus it sticks to her, and each one stuck halves her
/// speed across again. A stuck one wears off after a while, or is thrown off by anything her body alone can hurt
/// with. A power bomb's blast clears every one it reaches and frees her of them all. Its settings say what a shot
/// does to it in flight and what it may leave.
/// </summary>
public partial class DraygonGoop : Projectile
{
    private DraygonGoopValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public DraygonGoopValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    private bool _stuck;
    private int _place;
    private int _left;

    /// <inheritdoc/>
    protected override bool DeliversHitNow => !_stuck && base.DeliversHitNow;

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part) =>
        // Shots pass through one that is stuck to her.
        _stuck ? HitResult.Ignored : base.TakeHit(hit, part);

    /// <inheritdoc/>
    protected override void OnLaunched(Room room) => LoadValues(room.Content);

    /// <summary>
    /// It moves itself, each update before it looks about it: the cartridge's gob flies and is then tried against
    /// Samus and against the chamber's edge where that move left it. One spat from just outside the chamber, as
    /// Draygon turns at its edge, is inside it by then.
    /// </summary>
    protected override bool MovesItself => true;

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        // It asks first whether a power bomb's blast has caught it, as the cartridge's goop does in its own turn:
        // caught, it frees her of every goop's slowing, and is gone once this turn is played, though it moves, and
        // may stick to her, on it.
        bool caught = room.Projectiles.OfType<PowerBomb>().Any(bomb => bomb.Catches(Position));
        if (caught)
            room.Player.SpeedHalvings = 0;
        PlayTurn(room);
        if (caught && !HasEnded)
            Leave(room);
    }

    /// <summary>Its own turn: following her while stuck, or flying on and sticking where it comes near her.</summary>
    private void PlayTurn(Room room)
    {
        Player samus = room.Player;
        if (_stuck)
        {
            if (samus.BodyPowers.Any(power => power.IsActive) || --_left <= 0)
            {
                samus.SpeedHalvings = Math.Max(0, samus.SpeedHalvings - 1);
                Leave(room);
                return;
            }

            Position = PixelPosition.FromWhole(samus.Position.X.Whole, samus.Position.Y.Whole + _place * Values.StackSpacing + Values.StackTop);
            return;
        }

        // One a shot has burst has no speed left and stays where it is.
        Position += Velocity.OverOneUpdate;
        if (Math.Abs(samus.Position.X.Whole - Position.X.Whole) < Values.ReachAcross && Math.Abs(samus.Position.Y.Whole - Position.Y.Whole) < Values.ReachDown)
        {
            if (samus.SpeedHalvings >= Values.MostStuck)
                return;
            samus.SpeedHalvings++;
            _place = samus.SpeedHalvings;
            _left = Values.StuckUpdates;
            _stuck = true;

            // Sticking ends what a hit left her of being safe from the next, as the cartridge's goop clears her hurt
            // timers: what touches her on the next update hurts her again.
            samus.BeInvincibleFor(0);
            Velocity = PixelVelocity.Zero;
            PlayTimeline(Values.StuckTimeline);
            return;
        }

        if (Position.X.Whole < 0 || Position.X.Whole >= Values.ChamberSize || Position.Y.Whole < 0 || Position.Y.Whole >= Values.ChamberSize)
            Leave(room);
    }

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new DraygonGoopValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
    }
}
