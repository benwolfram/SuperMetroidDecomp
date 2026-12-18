using Engine.Actors;
using Engine.Input;
using Engine.Shared;

namespace Engine.Tests.Core;

/// <summary>
/// The stand-in game's player: the plainest answer to each thing the engine's player leaves to a game. Gravity is
/// capped at the medium's fall limit; the aim is up, down in the air, or a diagonal with a direction held; a hurt
/// knocks them back while they are in control; a wall leaves a runner standing; ongoing damage is kept in hundredths
/// until they make a point; a shot fired the way they are moving has their speed across added to its own; a hit
/// takes the energy it says; and the state they are about to be in is the one they are in next.
/// </summary>
public partial class StandInPlayer : Player
{
    /// <summary>The data file a stand-in player reads its values from, which every check's assets folder holds.</summary>
    public const string ValuesFile = "stand_in_player.json";

    private int _ongoingHundredths;

    /// <summary>A stand-in player, reading its values from <see cref="ValuesFile"/>.</summary>
    public StandInPlayer() => DataFile = ValuesFile;

    /// <summary>
    /// The values a stand-in player has unless a check says otherwise: the engine's own, with its three forms a
    /// standing, crouching and crawling body's halves of height.
    /// </summary>
    public static PlayerValues StandardValues() => new() { Forms = new() { [Standing] = 20, [Crouching] = 14, [Crawling] = 7 } };

    /// <inheritdoc/>
    protected override Pixels AfterGravity(Pixels speed, PlayerMedium medium)
    {
        Pixels limit = Pixels.FromNumber(medium.FallSpeedLimit);
        Pixels faster = speed + Pixels.FromNumber(medium.Gravity);
        return faster > limit ? limit : faster;
    }

    /// <inheritdoc/>
    public override void AimFromInput()
    {
        bool up = Input.IsHeld(GameAction.Up), down = Input.IsHeld(GameAction.Down) && !IsOnGround;
        Aim = up ? (Intent != 0 ? Aim.DiagonalUp : Aim.Up) : down ? (Intent != 0 ? Aim.DiagonalDown : Aim.Down) : Aim.Forward;
    }

    /// <inheritdoc/>
    public override void ResumeSoundsAfterSilence()
    {
    }

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Facing from)
    {
        if (State.InControl)
            KnockBack(from);
    }

    /// <inheritdoc/>
    protected internal override PlayerState StoppedByWall() => new StandingState();

    /// <summary>A stand-in has no body of its own for facing out: it stays as it is.</summary>
    public override void TurnToFaceOut()
    {
    }

    /// <inheritdoc/>
    protected override void WhileShownUnplayed()
    {
    }

    /// <inheritdoc/>
    protected override void OnMovementSettled()
    {
    }

    /// <inheritdoc/>
    protected internal override bool StaysInStateThisUpdate => false;

    /// <inheritdoc/>
    protected internal override void DropIntoSmallerForm(int drop) =>
        MoveBodyDown(Pixels.FromWhole(drop), BodyMoves with { StoppedBySolids = false });

    /// <inheritdoc/>
    protected override PlayerState Entering(PlayerState from, PlayerState to, bool unasked) => to;

    /// <inheritdoc/>
    protected override int DamageFrom(Hit hit) => hit.Damage;

    /// <inheritdoc/>
    protected override int LiquidDamageAdded(int gathered, int hundredths) => hundredths;

    /// <inheritdoc/>
    /// <remarks>A knockback's movement here is always its throw's: it carries none without one.</remarks>
    protected override bool RenewsKnockbackCarried(int updates) => false;

    /// <inheritdoc/>
    public override bool MovedAgainstWall => MovedAs is RunningState;

    /// <inheritdoc/>
    public override Facing PoseFacing => Facing;

    /// <inheritdoc/>
    protected override int OngoingPointsTaken(int hundredths)
    {
        _ongoingHundredths += hundredths;
        int points = _ongoingHundredths / 100;
        _ongoingHundredths %= 100;
        return points;
    }

    /// <inheritdoc/>
    public override PixelVelocity ShotVelocity(WeaponStats weapon, PixelVelocity own, int across, int down) =>
        across != 0 && !SpeedAcross.IsZero && SpeedAcross.IsNegative == across < 0 ? own.WithX(own.X + SpeedAcross) : own;
}
