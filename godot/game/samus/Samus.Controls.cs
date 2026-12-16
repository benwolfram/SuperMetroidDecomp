using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Game.Data;
using Game.Settings;

namespace Game;

/// <summary>
/// Samus's part of the player's control options: the item buttons of the control style (#4295).
/// Where play is held to the cartridge's (<see cref="CartridgePlay.Holds"/>) none of it does anything.
/// </summary>
public partial class Samus
{
    /// <summary>How an item came into her hand under the control scheme in force as she last chose.</summary>
    private ItemChoice _choice;

    /// <summary>The item chosen in the GBA style, which ARM held puts in her hand; the HUD shows it.</summary>
    private string _chosen = "";

    /// <summary>What was in her hand before a hand (<see cref="ItemHand"/>) put its item there, given back as it is let go.</summary>
    private string? _beforeItemButton;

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
    /// The input of a played update as she plays it: while the way away from a wall is held for her
    /// (<see cref="HoldAwayFromWall"/>), that way is held in place of whatever the player holds across. Asked once each
    /// played update, which counts the hold down.
    /// </summary>
    internal GameInput HeldAwayIn(GameInput input)
    {
        if (_heldAway.Updates <= 0)
            return input;
        _heldAway.Updates--;
        GameAction away = _heldAway.Away == Facing.Right ? GameAction.Right : GameAction.Left;
        return input.Without(GameAction.Left).Without(GameAction.Right).With([away], []);
    }

    /// <summary>What the HUD shows as selected: in the GBA style the item chosen, otherwise the one in her hand.</summary>
    public string ShownSelected => _choice == ItemChoice.Armed ? _chosen : Selected;

    /// <summary>The next thing she can select after <paramref name="from"/>, round the cartridge's ring of them.</summary>
    private string NextOnRing(string from)
    {
        string[] ring = ["", Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs, Equipment.GrappleBeam, Equipment.XrayScope];
        int at = Array.IndexOf(ring, from);
        do
        {
            at = (at + 1) % ring.Length;
        }
        while (!CanSelect(ring[at]));
        return ring[at];
    }

    /// <summary>
    /// The GBA style's choice: cancel, select and the SELECT buttons choose the item, which is in her hand only while ARM
    /// is held; letting go of ARM puts it away. A hand in force (<see cref="ItemHand"/>) puts its item there in place of
    /// either. A change of what is in her hand forgets the charge, as the cartridge's choice does, unless the grapple beam
    /// stays in hand with its line out.
    /// </summary>
    private void ChooseArmed()
    {
        string before = Selected;
        if (Input.WasPressed(Actions.ItemCancel))
            _chosen = "";
        else if (Input.WasPressed(Actions.ItemSelect))
            _chosen = NextOnRing(_chosen);
        else if ((PressedItemButton() ?? ChosenOnHud()) is { } item)
            _chosen = _chosen == item ? "" : CanSelect(item) ? item : _chosen;
        Selected = HandItem() ?? (Input.IsHeld(Actions.Arm) && CanSelect(_chosen) ? _chosen : "");
        _autoCancel = false;
        if (Selected != before && (Selected != Equipment.GrappleBeam || Grapple is not { IsOut: true }))
            ForgetCharge();
    }

    /// <summary>
    /// The hands and the item buttons, when neither the cartridge's cancel nor its select was pressed. A hand in force
    /// (<see cref="ItemHand"/>, as the Modern style's item buttons are) puts its item in her hand, and as it is let go what
    /// was there before comes back. Otherwise a press of an item button no hand names is a quick toggle, as in the
    /// Classic: its item into her hand, or, in her hand already, the beam. Returns whether what is in her hand changed.
    /// </summary>
    private bool UseItemButtons()
    {
        if (!ControlStyle.ItemButtonsWork(Room.Session))
            return false;
        string before = Selected;
        if (HandItem() is { } held)
        {
            _beforeItemButton ??= Selected;
            Selected = held;
        }
        else if (_beforeItemButton is { } back)
        {
            Selected = CanSelect(back) ? back : "";
            _beforeItemButton = null;
        }
        else if (PressedItemButton() is { } item)
        {
            Selected = Selected == item ? "" : CanSelect(item) ? item : Selected;
        }

        if (Selected == before)
            return false;
        _autoCancel = false;
        return true;
    }

    /// <summary>
    /// The item whose button was pressed this update, the first of them that no hand names (<see cref="ItemHand.Held"/>);
    /// none when none was, or they do nothing now.
    /// </summary>
    private string? PressedItemButton()
    {
        if (!ControlStyle.ItemButtonsWork(Room.Session))
            return null;
        IReadOnlyList<ItemHand> hands = ControlStyle.Hands(Room.Session);
        return Actions.ItemButtons.Where(button => Input.WasPressed(button.Action) && !hands.Any(hand => hand.Held.Contains(button.Action)))
            .Select(button => button.Item).FirstOrDefault();
    }

    /// <summary>Whether she is in the morph ball, as the hands and the rules over her input ask.</summary>
    private bool IsMorphed => State is CrawlingState or BombJumpingState { Pose: BombJumpingState.ThrowPose.Ball };

    /// <summary>The latching rules turned on (<see cref="Settings.InputPlay"/>), which last as long as she does.</summary>
    private readonly InputPlay _inputPlay = new();

    /// <summary>What the rules over her input read of her as her last update left her: on the ground or not, in the ball or not, and the latches on.</summary>
    internal InputPlay RulePlay()
    {
        _inputPlay.OnGround = IsOnGround;
        _inputPlay.Morphed = IsMorphed;
        return _inputPlay;
    }

    /// <summary>The item the first hand in force puts in her hand, the first of its items she can select; none where no hand is.</summary>
    private string? HandItem()
    {
        bool morphed = IsMorphed;
        foreach (ItemHand hand in ControlStyle.Hands(Room.Session))
        {
            if (hand.IsInForce(Input, morphed) && hand.Items.FirstOrDefault(CanSelect) is { } item)
                return item;
        }

        return null;
    }
}
