using Engine.Input;

namespace Game.Data;

/// <summary>The intents this game adds to the engine's own: what play and the menus read, never buttons.</summary>
[Engine.Mods.ModNames("Intents")]
public static class Actions
{
    /// <summary>Run.</summary>
    public static GameAction Run { get; } = new("run");

    /// <summary>Move on to the next item.</summary>
    public static GameAction ItemSelect { get; } = new("item_select");

    /// <summary>Put the selected item away.</summary>
    public static GameAction ItemCancel { get; } = new("item_cancel");

    /// <summary>Aim diagonally up.</summary>
    public static GameAction AngleUp { get; } = new("angle_up");

    /// <summary>Aim diagonally down.</summary>
    public static GameAction AngleDown { get; } = new("angle_down");

    /// <summary>Choose the Missiles, or, chosen already, put them away for the beam.</summary>
    public static GameAction ChooseMissile { get; } = new("choose_missile");

    /// <summary>Choose the Super Missiles, or, chosen already, put them away for the beam.</summary>
    public static GameAction ChooseSuperMissile { get; } = new("choose_super_missile");

    /// <summary>Choose the Power Bombs, or, chosen already, put them away for the beam.</summary>
    public static GameAction ChoosePowerBomb { get; } = new("choose_power_bomb");

    /// <summary>Choose the X-ray scope, or, chosen already, put it away for the beam.</summary>
    public static GameAction ChooseXray { get; } = new("choose_xray");

    /// <summary>Choose the grapple beam, or, chosen already, put it away for the beam.</summary>
    public static GameAction ChooseGrapple { get; } = new("choose_grapple");

    /// <summary>Choosing an item, each with the thing it chooses (#4295, #4627): pressed by a scheme's button for it, or by the pointer on its icon on the HUD.</summary>
    public static IReadOnlyList<(GameAction Action, string Item)> ItemChoices { get; } =
    [
        (ChooseMissile, Amounts.Missiles), (ChooseSuperMissile, Amounts.SuperMissiles), (ChoosePowerBomb, Amounts.PowerBombs),
        (ChooseXray, Equipment.XrayScope), (ChooseGrapple, Equipment.GrappleBeam),
    ];

    /// <summary>Fire a Missile at once, whatever is chosen.</summary>
    public static GameAction UseMissile { get; } = new("use_missile");

    /// <summary>Fire a Super Missile at once, whatever is chosen.</summary>
    public static GameAction UseSuperMissile { get; } = new("use_super_missile");

    /// <summary>Lay a Power Bomb at once, whatever is chosen.</summary>
    public static GameAction UsePowerBomb { get; } = new("use_power_bomb");

    /// <summary>Look through the X-ray scope while this is held, whatever is chosen.</summary>
    public static GameAction UseXray { get; } = new("use_xray");

    /// <summary>Fire the grapple beam, and keep it out while this is held, whatever is chosen.</summary>
    public static GameAction UseGrapple { get; } = new("use_grapple");

    /// <summary>Using an item at once, each with the thing it uses (#4295): it is in her hand while the intent is held, and what was there before comes back after.</summary>
    public static IReadOnlyList<(GameAction Action, string Item)> ItemUses { get; } =
    [
        (UseMissile, Amounts.Missiles), (UseSuperMissile, Amounts.SuperMissiles), (UsePowerBomb, Amounts.PowerBombs),
        (UseXray, Equipment.XrayScope), (UseGrapple, Equipment.GrappleBeam),
    ];

    /// <summary>Use whatever is in her hand: the shot, or, for the X-ray scope, looking through it.</summary>
    public static GameAction UseInHand { get; } = new("use_in_hand");

    /// <summary>
    /// Have ammunition out while this is held, with nothing to choose first: the Power Bombs rolled up in the ball, and otherwise the
    /// Missiles or the Super Missiles. Under a scheme that answers it, held or not, the next item is the other of those two, and
    /// asked for with a full charge it lets loose the beam's special attack.
    /// </summary>
    public static GameAction ReadyAmmunition { get; } = new("ready_ammunition");

    /// <summary>
    /// Keep to the diagonal asked for with this: up and down do not aim her away from it, but crouch her and stand her up once she
    /// aims that way already, and a spin jump goes on spinning. Rolled up in the ball it is both diagonals, as a crystal flash asks for.
    /// </summary>
    public static GameAction KeepAngle { get; } = new("keep_angle");

    /// <summary>
    /// With a way held down only aims: pressed, it does not crouch her out of a run or as she sets off. Running at full boost, she
    /// crouches and stores a shinespark as the way is let go with down held, pressed afresh then or not.
    /// </summary>
    public static GameAction AimRunning { get; } = new("aim_running");

    /// <summary>A shot out of a spin jump leaves the way she is asked to aim, and not always level.</summary>
    public static GameAction ShootAsAimed { get; } = new("shoot_as_aimed");

    /// <summary>Run wherever she moves, with no run held. Under a scheme that answers it, held or not, the player's AUTO RUN is not asked.</summary>
    public static GameAction AutoRun { get; } = new("auto_run");

    /// <summary>Turn round when the way behind her is asked for, whatever is held: she never moonwalks, though the player's MOONWALK is on.</summary>
    public static GameAction NoMoonwalk { get; } = new("no_moonwalk");

    /// <summary>On the ground, stand and not walk: the directions turn her and aim. In the air she steers as ever.</summary>
    public static GameAction StandStill { get; } = new("stand_still");

    /// <summary>With the jump, jump off a wall within reach that she spins toward, with no turn away from it first.</summary>
    public static GameAction EasyWallJump { get; } = new("easy_wall_jump");

    /// <summary>Walk backwards while aiming (#5254): the command a scheme gives while the player's MOONWALK has her, and the scheme does not say she never does.</summary>
    public static GameAction Moonwalk { get; } = new("moonwalk");

    /// <summary>With the jump, jump off the wall within reach she spins toward (#5254): the command a scheme gives for the touch screen's wall jump (<see cref="EasyWallJump"/>).</summary>
    public static GameAction WallJump { get; } = new("wall_jump");

    /// <summary>
    /// The intents that say how she is played and ask her for nothing themselves: a scheme settles them (<see cref="Schemes.SamusScheme"/>), and
    /// they are not among what is held: a code of actions held together and nothing else, as a crystal flash is, goes by the rest.
    /// </summary>
    public static IReadOnlyList<GameAction> Manners { get; } = [ReadyAmmunition, KeepAngle, AimRunning, ShootAsAimed, AutoRun, NoMoonwalk, EasyWallJump, Moonwalk, WallJump];

    /// <summary>With the pause, pause on the equipment page and not the map.</summary>
    public static GameAction PauseOnEquipment { get; } = new("pause_on_equipment");

    /// <summary>Turn the pause screen's page back.</summary>
    public static GameAction MenuPageLeft { get; } = new("menu_page_left");

    /// <summary>Turn the pause screen's page on.</summary>
    public static GameAction MenuPageRight { get; } = new("menu_page_right");

    /// <summary>The menus' other button, the cartridge's SELECT: what it does is each screen's own.</summary>
    public static GameAction MenuOther { get; } = new("menu_other");

    /// <summary>Whether <paramref name="input"/> asks a menu for its other button's doing, but not with confirm, as one button the player put both on gives them: that press is confirm's.</summary>
    public static bool AsksOtherInMenu(GameInput input) => input.WasPressed(MenuOther) && !input.WasPressed(GameAction.Confirm);

    /// <summary>Every one of them.</summary>
    public static IReadOnlyList<GameAction> All { get; } =
    [
        Run, ItemSelect, ItemCancel, AngleUp, AngleDown, .. ItemChoices.Select(choice => choice.Action), .. ItemUses.Select(use => use.Action),
        UseInHand, StandStill, .. Manners, PauseOnEquipment, MenuPageLeft, MenuPageRight, MenuOther,
    ];

    /// <summary>
    /// The seven actions of play, which the player puts on the controller's buttons, one on each, in the order the options
    /// page lists them: the shot, the jump, and this game's own.
    /// </summary>
    public static IReadOnlyList<GameAction> Play { get; } = [GameAction.Attack, GameAction.Jump, Run, ItemSelect, ItemCancel, AngleUp, AngleDown];

    /// <summary>
    /// The control each action of play is on in a new game: the cartridge's own layout of its controller's seven
    /// buttons that can be given an action. The cartridge keeps which is on which with each saved game; this game keeps it
    /// with the player's settings, one set shared by every game (#4647).
    /// </summary>
    public static Dictionary<string, string> StandardControls => new()
    {
        [GameAction.Attack.Name] = Controls.X,
        [GameAction.Jump.Name] = Controls.A,
        [Run.Name] = Controls.B,
        [ItemSelect.Name] = Controls.Select,
        [ItemCancel.Name] = Controls.Y,
        [AngleUp.Name] = Controls.R,
        [AngleDown.Name] = Controls.L,
    };

    /// <summary>
    /// The buttons each of the cartridge's controls is bound to until the player chooses otherwise: a key, and the
    /// button of a controller that lies where the control lies on the cartridge's own (its A to the right, its B at
    /// the bottom, its X at the top, its Y to the left). The menus' confirming and cancelling are the engine's actions,
    /// on the cartridge's keys for A and B; on a controller they follow the letters printed on it, confirming on its A
    /// and cancelling on its B wherever those lie (<see cref="FaceButtons.MenuButton"/>). (Start, the engine's pause,
    /// confirms too, as the menus themselves say.)
    /// </summary>
    public static Dictionary<string, List<string>> StandardBindings => new()
    {
        [GameAction.Confirm.Name] = ["key:X"],
        [GameAction.Cancel.Name] = ["key:Z"],
        [Controls.A] = ["key:X", "face:1"],
        [Controls.B] = ["key:C", "face:0"],
        [Controls.X] = ["key:Z", "face:3"],
        [Controls.Y] = ["key:S", "face:2"],
        [Controls.Select] = ["key:A", "pad:4"],
        [Controls.R] = ["key:D", "pad:10"],
        [Controls.L] = ["key:F", "pad:9"],
    };
}

/// <summary>
/// The buttons of the cartridge's controller that an action of play can be on, by the names the options keep them
/// under. The directions and Start are not among them: the cartridge keeps those as they are.
/// </summary>
[NotForMods("The player's options name the cartridge's buttons by these; data and code go by the actions.")]
public static class Controls
{
    /// <summary>The A button.</summary>
    public const string A = "a";

    /// <summary>The B button.</summary>
    public const string B = "b";

    /// <summary>The X button.</summary>
    public const string X = "x";

    /// <summary>The Y button.</summary>
    public const string Y = "y";

    /// <summary>The Select button.</summary>
    public const string Select = "select";

    /// <summary>The left shoulder button.</summary>
    public const string L = "l";

    /// <summary>The right shoulder button.</summary>
    public const string R = "r";

    /// <summary>Every one of them.</summary>
    public static IReadOnlyList<string> All { get; } = [A, B, X, Y, Select, L, R];
}
