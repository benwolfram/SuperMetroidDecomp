using Engine.Actors;
using Engine.Core;
using Engine.World;
using Game.Data;

namespace Game;

/// <summary>
/// Being refilled from the reserve tanks after her energy ran out: energy comes back a little each update until she
/// is full, which empties the tanks of what is left, or the tanks are empty. Where her values say her reserves keep the
/// rest (<see cref="Rebirth.Values.SamusValues.ReservesKeepTheRest"/>), being full leaves in them what she did not
/// need, and the refill ends on the update after its last, the first that gives her nothing. She neither moves nor can
/// be hit meanwhile, and everything else in the room waits. Her safety from a hurt runs down beneath it, unless her
/// values say the refill holds it (<see cref="Rebirth.Values.SamusValues.RefillHoldsInvincibility"/>): then every
/// update of it, its last too, keeps what is left of it.
/// What she was doing is kept beneath it, neither left nor played, and she goes on in it once the refill is over.
/// The energy is given as each update begins: on the update that leaves the tanks empty she is her own again before
/// anything of it is decided, and that whole update is played, she and the enemies moving, as the cartridge's refill
/// lets time run again before its last update's play.
/// </summary>
public sealed class RefillingFromReservesState : PlayerState, IUntouchable, ISamusLook
{
    private string _look = "standing";

    /// <inheritdoc/>
    public string Look => _look;

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <inheritdoc/>
    public override bool InControl => false;

    /// <summary>A refill is not paused.</summary>
    public override bool LetsPause => false;

    /// <inheritdoc/>
    public override bool InAnothersHands => true;

    /// <summary>
    /// Time stands still for the enemies, her own shots and the room itself. What the enemies had launched goes on
    /// moving, and strikes no one: the cartridge's refill freezes play's time, which its enemies' shots do not go by.
    /// </summary>
    public override Stopped Stops => Stopped.Enemies | Stopped.PlayerShots | Stopped.Room;

    /// <inheritdoc/>
    public override void Enter(Player owner) =>
        _look = owner.Form == Player.Crawling ? "morph_ball" : owner.IsOnGround ? "standing" : "falling";

    /// <summary>She does not move while she is refilled.</summary>
    public override PlayerState? Move(Player owner) => null;

    /// <summary>
    /// She is held still: a throw carrying her moves her no further, its time running on, as the cartridge's refill
    /// stops her movement while the counts of her hurt go on.
    /// </summary>
    public override bool HoldsStill => true;

    /// <inheritdoc/>
    public override PlayerState? AsUpdateBegins(Player owner)
    {
        var samus = (Samus)owner;
        Inventory inventory = owner.Inventory;
        bool keepsTheRest = samus.Values.ReservesKeepTheRest;
        if (samus.Values.RefillHoldsInvincibility)
            owner.HoldInvincibleAnUpdate();
        int wanted = Math.Min(samus.Values.ReserveRefillPerUpdate, inventory.Capacity(Amounts.Energy) - inventory.Amount(Amounts.Energy));
        int given = Math.Min(wanted, inventory.Amount(Amounts.ReserveEnergy));
        // Tanks that keep the rest ask for the refill's sound on every update of it, its last too: such a refill sounds
        // before it looks at the tanks.
        if (keepsTheRest)
            SoundRefill(owner);
        if (given <= 0)
        {
            End(samus);
            return null;
        }

        inventory.Spend(Amounts.ReserveEnergy, given);
        inventory.Add(Amounts.Energy, given);
        // Once she is full, whatever is left in the tanks is lost, unless they keep it.
        if (!keepsTheRest && inventory.Amount(Amounts.Energy) >= inventory.Capacity(Amounts.Energy))
            inventory.Spend(Amounts.ReserveEnergy, inventory.Amount(Amounts.ReserveEnergy));
        if (!keepsTheRest)
            SoundRefill(owner);

        // The refill is over on the update that leaves the tanks empty: she is her own again, and the room goes on,
        // on this same update. Tanks that keep the rest end it on the next, which gives her nothing: such a refill ends
        // only once it finds the tanks empty or her full.
        if (!keepsTheRest && inventory.Amount(Amounts.ReserveEnergy) == 0)
            End(samus);
        return null;
    }

    /// <summary>Asks for the refill's sound on every eighth update of the game's clock.</summary>
    private static void SoundRefill(Player owner)
    {
        if (owner.Room.Session.Clock.IsEvery(8))
            owner.Room.Session.Sounds.Request(Sounds.EnergyRefill, channel: "samus", priority: SoundPriority.Low);
    }

    /// <summary>
    /// Whether the X-ray scope's beam, ending while the refill holds time still, stood her up beneath it
    /// (<see cref="StandHerUpBeneath"/>).
    /// </summary>
    private bool _stoodUp;

    /// <summary>
    /// Stands her up beneath the refill, as the end of an X-ray scope's beam stranded open does as the refill holds time
    /// still: what she was doing is left for standing, or a crouch in a crouching body, at its end, as the cartridge's
    /// end of the scope puts her pose and her movement at rest whatever she was doing, and keeps her boost and her speed
    /// across: Reserve Mode's way into the Blue Suit (https://wiki.supermetroid.run/Shinespark_Suit#Reserve_Mode).
    /// </summary>
    public void StandHerUpBeneath() => _stoodUp = true;

    /// <summary>
    /// Ends the refill as an update begins: she goes on in what she was doing as it began, as she was then, a landing
    /// she was settling from among it, as the cartridge's refill leaves her pose and its count where they were. The
    /// X-ray scope does not take her back: the refill gave her its hold, and she is her own again at rest, with time
    /// running, while the scope's beam goes on with its course (<see cref="SamusXray.StepBeam"/>). Stood up beneath the
    /// refill, she stands, or crouches in a crouching body (<see cref="StandHerUpBeneath"/>).
    /// </summary>
    private void End(Samus samus)
    {
        samus.NoteRefillEnded();
        samus.Release();
        if (samus.State is XrayState scope)
        {
            scope.LeaveBeamOn();
            samus.ChangeState(XrayState.AtRest(samus));
        }
        else if (_stoodUp)
        {
            // Stood up, never let fall: the cartridge sets a standing pose, or a crouch for a crouching one, wherever
            // she is, and her movement finds the ground gone afterwards.
            samus.ChangeState(samus.Form == Player.Crouching ? new CrouchingState() : new StandingState());
        }
    }
}
