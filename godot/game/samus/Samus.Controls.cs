using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Game.Data;
using Game.Settings;

namespace Game;

/// <summary>
/// Samus's part of how the player asks for things (#5088): what she settles of an intent that a control scheme could not,
/// which knows nothing of her, AUTO RUN (#4290), and the items chosen and used by more than the cartridge's item select
/// (#4295). Where play is held to the cartridge's (<see cref="CartridgePlay.Holds"/>) none of those does anything.
/// </summary>
public partial class Samus
{
    /// <summary>
    /// Whether the scheme keeps what she has chosen apart from her hand, as one with a button for having it out does
    /// (<see cref="Actions.ReadyItem"/>), as she last chose; and the item chosen so, which that button puts in her hand.
    /// </summary>
    private bool _choosesApart;
    private string _chosen = "";

    /// <summary>What was in her hand before an item used at once took its place, given back as that is let go.</summary>
    private string? _beforeUsed;

    /// <summary>Whether a jump toward a wall jumps off it on this update, as a touch scheme asks with its jump (#4853).</summary>
    internal bool WallJumpsEasily { get; private set; }

    /// <summary>
    /// Whether the run action is held: as the player holds it, or always with AUTO RUN, which is a Game Boy Advance
    /// game's run. The X-ray scope still goes by the run button itself.
    /// </summary>
    public override bool DashIsHeld => base.DashIsHeld || CartridgePlay.Allows(Room.Session, PlayerSettings.AutoRun);

    /// <summary>For how many updates the touch controls' wall jump holds the way away from its wall for her: 300 ms (#4854).</summary>
    private const int HeldAwayUpdates = 18;

    /// <summary>The way away from the wall the touch controls' wall jump launched her from, and the played updates left that it is held for her.</summary>
    private (Facing Away, int Updates) _heldAway;

    /// <summary>
    /// Holds the way she now faces, away from the wall the touch controls' wall jump launched her from, for her next
    /// <see cref="HeldAwayUpdates"/> played updates (#4854): a hold toward the wall, which a thumb on the stick cannot let
    /// go of in time, does not steer her back into it, and the player has that long to choose the way on.
    /// </summary>
    internal void HoldAwayFromWall() => _heldAway = (Facing, HeldAwayUpdates);

    /// <summary>
    /// The input of a played update as she plays it, from what is wanted: what she settles is an intent her states know. Using
    /// an item at once, or whatever is in her hand, is the shot, or for the X-ray scope the run it is looked through by.
    /// Standing still, on the ground, makes a way held a turn to face it, and a way held with up or down an aim that way. And
    /// the way away from a wall is held where it is held for her (<see cref="HeldAwayIn"/>). Asked once each played update.
    /// </summary>
    internal GameInput Settles(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        WallJumpsEasily = input.IsHeld(Actions.EasyWallJump);
        input = input.Without(Actions.EasyWallJump);
        foreach ((GameAction uses, string item) in Actions.ItemUses)
            input = Meaning(input, uses, UsedBy(item));
        input = Meaning(input, Actions.UseInHand, UsedBy(Selected)).Without(Actions.UseInHand);
        return HeldAwayIn(input.IsHeld(Actions.StandStill) && StandsOnHerFeet ? StandingStill(input) : input);
    }

    /// <summary><paramref name="input"/> with <paramref name="means"/> held and pressed as <paramref name="intent"/> is.</summary>
    private static GameInput Meaning(GameInput input, GameAction intent, GameAction means)
    {
        bool held = input.IsHeld(intent), pressed = input.WasPressed(intent);
        return held || pressed ? input.With(held ? [means] : [], pressed ? [means] : []) : input;
    }

    /// <summary>What uses <paramref name="item"/> once it is in hand: the run for the X-ray scope, the shot for every other.</summary>
    private static GameAction UsedBy(string item) => item == Equipment.XrayScope ? Actions.Run : GameAction.Attack;

    /// <summary>Whether she is on the ground and on her feet, where she can stand still: not in the ball, nor in the air, nor in another's hands.</summary>
    private bool StandsOnHerFeet => IsOnGround && State is not CrawlingState && !State.InAnothersHands;

    /// <summary><paramref name="input"/> with the ways held as she stands still: turning her, and aiming with up or down, and never walking her.</summary>
    private static GameInput StandingStill(GameInput input)
    {
        bool left = input.IsHeld(GameAction.Left), right = input.IsHeld(GameAction.Right);
        if (left != right)
        {
            input = Meaning(input, left ? GameAction.Left : GameAction.Right, left ? GameAction.FaceLeft : GameAction.FaceRight);
            if (input.IsHeld(GameAction.Up))
                input = Meaning(input, GameAction.Up, Actions.AngleUp).Without(GameAction.Up);
            else if (input.IsHeld(GameAction.Down))
                input = Meaning(input, GameAction.Down, Actions.AngleDown).Without(GameAction.Down);
        }

        return input.Without(GameAction.Left).Without(GameAction.Right);
    }

    /// <summary>
    /// The input of a played update as she plays it: while the way away from a wall is held for her
    /// (<see cref="HoldAwayFromWall"/>), that way is held in place of whatever the player holds across. Asked once each
    /// played update, which counts the hold down.
    /// </summary>
    private GameInput HeldAwayIn(GameInput input)
    {
        if (_heldAway.Updates <= 0)
            return input;
        _heldAway.Updates--;
        GameAction away = _heldAway.Away == Facing.Right ? GameAction.Right : GameAction.Left;
        return input.Without(GameAction.Left).Without(GameAction.Right).With([away], []);
    }

    /// <summary>What the HUD shows as selected: the item chosen where that is kept apart from her hand, otherwise the one in it.</summary>
    public string ShownSelected => _choosesApart ? _chosen : Selected;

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

    /// <summary>
    /// The choice kept apart from her hand: cancel, select and the choosing of an item choose, and what is chosen is in her
    /// hand only while the scheme has it readied; let go, it is put away. A change of what is in her hand forgets the charge,
    /// as the cartridge's choice does, unless the grapple beam stays in hand with its line out.
    /// </summary>
    private void ChooseApart()
    {
        string before = Selected;
        if (Input.WasPressed(Actions.ItemCancel))
            _chosen = "";
        else if (Input.WasPressed(Actions.ItemSelect))
            _chosen = NextOnRing(_chosen);
        else if (ChosenItem() is { } item)
            _chosen = _chosen == item ? "" : CanSelect(item) ? item : _chosen;
        Selected = Input.IsHeld(Actions.ReadyItem) && CanSelect(_chosen) ? _chosen : "";
        _autoCancel = false;
        if (Selected != before && (!InHand(Abilities.Grapple) || Grapple is not { IsOut: true }))
            ForgetCharge();
    }

    /// <summary>
    /// The items used at once: one whose use is held is in her hand, and as it is let go what was there before comes back.
    /// Returns whether what is in her hand changed.
    /// </summary>
    private bool UseItems()
    {
        if (CartridgePlay.Holds(Room.Session))
            return false;
        string before = Selected;
        if (Actions.ItemUses.Where(use => Input.IsHeld(use.Action) && CanSelect(use.Item)).Select(use => use.Item).FirstOrDefault() is { } held)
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
