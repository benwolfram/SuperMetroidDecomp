using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Game.Data;
using Game.Settings;
using Rebirth.Shared;

namespace Game;

/// <summary>
/// Samus's part of how the player asks for things: she carries out the commands the control scheme gives (#5254), which
/// settles them from the player's intents, her situation (<see cref="SituationOf"/>) and the player's configuration; and she
/// keeps the items chosen and used by more than the cartridge's item select (#4295).
/// </summary>
public partial class Samus
{
    /// <summary>Which of the Missiles and the Super Missiles a button that readies ammunition has out when she is not in the ball.</summary>
    private string _missiles = Amounts.Missiles;

    /// <summary>What was in her hand before an item used at once, or ammunition readied, took its place, given back as that is let go.</summary>
    private string? _beforeUsed;

    /// <summary>The way she was launched away from a wall by the jump off it the scheme asked for, on this update; none otherwise.</summary>
    private Facing? _launchedAway;

    /// <summary>Whether the scheme has a button that readies ammunition (<see cref="Actions.ReadyAmmunition"/>).</summary>
    private bool CanReady => Input.Answers(Actions.ReadyAmmunition);

    /// <summary>Whether the scheme's button that readies ammunition is held.</summary>
    private bool Readies => Input.IsHeld(Actions.ReadyAmmunition);

    /// <summary>Whether a shot out of a spin leaves the way she is asked to aim (<see cref="Actions.ShootAsAimed"/>).</summary>
    internal bool ShootsAsAimed => Input.IsHeld(Actions.ShootAsAimed);

    /// <summary>Whether she may walk backwards: the scheme's command, given while the player's MOONWALK has her (<see cref="Actions.Moonwalk"/>).</summary>
    internal bool MayMoonwalk => Input.IsHeld(Actions.Moonwalk);

    /// <summary>Whether a jump off the wall she spins toward is asked for, as the touch controls' jump asks (#4853, <see cref="Actions.WallJump"/>).</summary>
    internal bool WallJumpsEasily => Input.IsHeld(Actions.WallJump);

    /// <summary>
    /// Whether the run action is held: as the player holds it, or unasked, as the scheme commands where the player's AUTO RUN or
    /// the scheme itself has her run (<see cref="Actions.AutoRun"/>). The X-ray scope still goes by the run button itself.
    /// </summary>
    public override bool DashIsHeld => base.DashIsHeld || Input.IsHeld(Actions.AutoRun);

    /// <summary>
    /// Notes that the jump off a wall the scheme asked for launched her away from it, the way she now faces: the scheme holds that
    /// way for her for a while (#4854), from what it is told of her on the next update.
    /// </summary>
    internal void HoldAwayFromWall() => _launchedAway = Facing;

    /// <summary>
    /// What the control schemes are given of her as she stands now (#5254), with play held to the cartridge's where
    /// <paramref name="heldToCartridge"/>: asked as each update's input is read, and as her update begins.
    /// </summary>
    internal SchemeSituation SituationOf(bool heldToCartridge) => new()
    {
        State = State,
        Form = Form,
        Aim = Aim,
        Facing = Facing,
        OnGround = IsOnGround,
        InAnothersHands = State.InAnothersHands,
        Boosting = IsBoosting,
        MayCrawl = MayCrawl,
        InHand = Selected,
        QuickMorphs = QuickMorphs(State),
        SpinsTowardWall = State is SpinJumpingState && !heldToCartridge && SpinJumpingState.SpinsTowardWall(this),
        LaunchedAway = _launchedAway,
        HeldToCartridge = heldToCartridge,
    };

    /// <summary>Forgets the launch away from a wall noted on the update before, which the scheme has been told of as this one began.</summary>
    private void ForgetLaunch() => _launchedAway = null;

    /// <summary>What the HUD shows as selected: what is in her hand, or with nothing there, the missiles a button of the scheme's would ready.</summary>
    public string ShownSelected => Selected.Length == 0 && CanReady && CanSelect(_missiles) ? _missiles : Selected;

    /// <summary>The next thing she can select after <paramref name="from"/>, round the ring of them.</summary>
    private string NextOnRing(string from)
    {
        string[] ring = ["", .. HandItems.Keys];
        int at = Array.IndexOf(ring, from);
        do
        {
            at = (at + 1) % ring.Length;
        }
        while (!CanSelect(ring[at]));
        return ring[at];
    }

    /// <summary>The other of the two kinds of missiles.</summary>
    private string OtherMissiles => _missiles == Amounts.Missiles ? Amounts.SuperMissiles : Amounts.Missiles;

    /// <summary>
    /// Which missiles a button that readies ammunition has out: the next item is the other kind, an item chosen that is one of them
    /// is that one, and a kind she has none of gives way to the other for good, as in Zero Mission.
    /// </summary>
    private void ChooseMissiles()
    {
        if (ChosenItem() is Amounts.Missiles or Amounts.SuperMissiles)
            _missiles = ChosenItem()!;
        if ((Input.WasPressed(Actions.ItemSelect) || !CanSelect(_missiles)) && CanSelect(OtherMissiles))
            _missiles = OtherMissiles;
    }

    /// <summary>The ammunition readied now: in the ball the Power Bombs, otherwise her missiles; none where none is asked for, or she has none.</summary>
    private string? ReadiedAmmunition()
    {
        string ammunition = Form == Crawling ? Amounts.PowerBombs : _missiles;
        return Readies && CanSelect(ammunition) ? ammunition : null;
    }

    /// <summary>
    /// The next item, asked for with a full charge by a scheme that readies ammunition, puts the Power Bombs in her hand for the
    /// update, which lets loose the special attack of the one beam she carries, and keeps the charge for it: no choice of such a scheme's has them in
    /// her hand as she stands. Returns whether it did: not where she has no such attack, or no Power Bomb.
    /// </summary>
    private bool AsksSpecialAttack()
    {
        if (!Input.WasPressed(Actions.ItemSelect) || !Input.IsHeld(GameAction.Attack) || Form == Crawling || WeaponInHand() != Arsenal.Beam
            || Weapons.ChargedFor < Values.SpecialAttackUpdates || !CanSelect(Amounts.PowerBombs) || SpecialAttackBeam() is null)
            return false;
        _beforeUsed ??= Selected;
        Selected = Amounts.PowerBombs;
        return true;
    }

    /// <summary>
    /// The items used at once: one whose use is held, or ammunition readied, is in her hand, and as it is let go what was there
    /// before comes back. Returns whether what is in her hand changed.
    /// </summary>
    private bool UseItems()
    {
        if (CartridgePlay.Holds(Room.Session))
            return false;
        string before = Selected;
        if ((Actions.ItemUses.Where(use => Input.IsHeld(use.Action) && CanSelect(use.Item)).Select(use => use.Item).FirstOrDefault() ?? ReadiedAmmunition()) is { } held)
        {
            _beforeUsed ??= Selected;
            Selected = held;
        }
        else if (_beforeUsed is { } back)
        {
            Selected = CanSelect(back) ? back : "";
            _beforeUsed = null;
        }

        if (Selected == before)
            return false;
        _autoCancel = false;
        return true;
    }
}
