using Engine.Actors;
using Engine.Shared;

namespace Game;

/// <summary>
/// Collecting a suit: she is put at a fixed place of the screen and held there, bathed in light, while the suit
/// is put on, and then let go from there, still facing the screen (<see cref="StandingForwardState"/>). Laid over a
/// crystal flash, it gives her back to the flash; laid over a spark's windup, the windup goes on beneath her poses. It lasts as
/// long as the light (<see cref="SamusSuitLight"/>), as the cartridge's pickup does, and the suit is first seen on her
/// on the update the light shows it. Nothing can hurt her meanwhile, and everything else in the room waits.
/// </summary>
public sealed class CollectingSuitState : PlayerState, IUntouchable, ISamusLook
{
    /// <summary>Where on the screen she is put, in pixels from the view's corner.</summary>
    private static readonly Godot.Vector2I ScreenPlace = new(120, 136);

    /// <inheritdoc/>
    public string Look => "collecting_suit";

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <inheritdoc/>
    public override bool InControl => false;

    /// <summary>The taking of a suit is not paused.</summary>
    public override bool LetsPause => false;

    /// <inheritdoc/>
    public override bool InAnothersHands => true;

    /// <summary>
    /// The front view's body, taken with no feeling for room and hers at once, as the cartridge sets the front pose and
    /// its size outright as the pickup begins: she is then put at her place of the screen.
    /// </summary>
    public override FormAsked? EntersIn(Player owner) => new FormAsked(Samus.FacingForward, Unfitted: true, AtOnce: true);

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        owner.StopAcross();
        owner.Velocity = PixelVelocity.Zero;

        // She is put at a fixed place of the screen, by her whole pixels alone, and the view is told she stood there:
        // it follows none of the move.
        Engine.World.Camera view = owner.Room.Session.Camera;
        int across = view.View.Left + ScreenPlace.X, down = view.View.Top + ScreenPlace.Y;
        owner.Position = new PixelPosition(owner.Position.X.WithWhole(across), owner.Position.Y.WithWhole(down));
        view.TakePlayerToHaveStoodAtX(across);
        view.TakePlayerToHaveStoodAtY(down);

        // The suit's own sound is asked for as she is put there.
        owner.Room.Session.Sounds.Request(Game.Data.Sounds.SuitAcquired, channel: "samus");
        var samus = (Samus)owner;
        samus.SuitLight.Begin(samus.SuitBeingPutOn);
        Compatibility.EscapeAndDrainCount.Of(owner.Room.Session).TakeSuitLightStage(samus.SuitLight.StageNumber);
    }

    /// <summary>
    /// Moves the light on, which keeps its stage in the count a crystal flash drains on, and once it has gone out lets her
    /// go as the update ends. Laid over a crystal flash, it gives her back to the flash, which goes on where it was held
    /// from her next update; otherwise she stands in the front view in her own hands until she is turned, as an elevator
    /// leaves her.
    /// </summary>
    public override PlayerState? Move(Player owner)
    {
        var samus = (Samus)owner;
        if (samus.SuitLight.Step())
            samus.ShowSuitPutOn();
        Compatibility.EscapeAndDrainCount.Of(owner.Room.Session).TakeSuitLightStage(samus.SuitLight.StageNumber);
        if (!samus.SuitLight.IsDone)
            return null;
        if (owner.Covered is CrystalFlashState flash)
        {
            flash.LeaveInTheFrontView();
            owner.Release();
            return null;
        }

        // Laid over a spark's windup, it lets her go in the front view all the same, the windup going on beneath the
        // poses her input gives her, as the cartridge's suit leaves the windup's movement in place and her input free.
        // She is let go in the front view's body she was put in, nothing of her place changed.
        if (owner.Covered is ShinesparkState windup)
        {
            samus.CarryOnWindupBeneath(windup);
            return new StandingForwardState(turns: false);
        }

        return new StandingForwardState();
    }

    /// <summary>However she leaves it, the suit is seen on her from then.</summary>
    public override void Exit(Player owner) => ((Samus)owner).ShowSuitPutOn();
}
