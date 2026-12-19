using Engine.Core;
using Engine.Input;
using Game.Data;

namespace Game.Schemes;

/// <summary>
/// The inputs of the game's own control schemes (#5088): those named as the intents they give are named so, and each item has
/// one of its own, which CLASSIC chooses the item by and MODERN uses it by. The player's buttons are kept by these names, and
/// recordings write them.
/// </summary>
public static class PlayInputs
{
    /// <summary>The items' own inputs.</summary>
    public const string Missile = "missile", SuperMissile = "super_missile", PowerBomb = "power_bomb", Xray = "xray", Grapple = "grapple";

    /// <summary>The items' inputs, each with the intents of choosing its item and of using it at once, in the order the Mapping page lists them.</summary>
    public static IReadOnlyList<(string Input, GameAction Chooses, GameAction Uses)> Items { get; } =
    [
        (Missile, Actions.ChooseMissile, Actions.UseMissile), (SuperMissile, Actions.ChooseSuperMissile, Actions.UseSuperMissile),
        (PowerBomb, Actions.ChoosePowerBomb, Actions.UsePowerBomb), (Xray, Actions.ChooseXray, Actions.UseXray),
        (Grapple, Actions.ChooseGrapple, Actions.UseGrapple),
    ];

    /// <summary>The player's directions, the shot, the jump and the run, which every scheme of the game's own has, as the Mapping page lists them.</summary>
    internal static IReadOnlyList<SchemeInput> Moves { get; } =
    [
        Direction("mapping_up", GameAction.Up), Direction("mapping_down", GameAction.Down), Direction("mapping_left", GameAction.Left), Direction("mapping_right", GameAction.Right),
        OfPlay("mapping_shot", GameAction.Attack), OfPlay("mapping_jump", GameAction.Jump), OfPlay("mapping_dash", Actions.Run),
    ];

    /// <summary>The diagonals she aims by.</summary>
    internal static IReadOnlyList<SchemeInput> Angles { get; } = [OfPlay("mapping_angle_up", Actions.AngleUp), OfPlay("mapping_angle_down", Actions.AngleDown)];

    /// <summary>MORPH, which rolls her up or out at a press: on no button until the player gives it one.</summary>
    internal static SchemeInput Morph { get; } = new(GameAction.Morph.Name, "mapping_morph", []);

    /// <summary>An input for <paramref name="action"/>, one of play, on its control's standard buttons until the player chooses others.</summary>
    internal static SchemeInput OfPlay(string words, GameAction action) => new(action.Name, words, Actions.StandardBindings[Actions.StandardControls[action.Name]]);

    private static SchemeInput Direction(string words, GameAction action) => new(action.Name, words, Options.StandardBindings[action.Name]);

    /// <summary>Answers the intent each of <paramref name="inputs"/> is named as.</summary>
    internal static void Pass(IEnumerable<SchemeInput> passed, SchemeInputs inputs, SchemeIntents intents)
    {
        foreach (SchemeInput input in passed)
            intents.Give(new GameAction(input.Name), inputs[input.Name]);
    }

    /// <summary>
    /// The menus' own controls: the directions, which are never only the player's (#4747), confirming and going back, the
    /// cartridge's START, and its L, R and SELECT as the pause screen and others read them. Those three are the controller's
    /// own L, R and Select, and their standard keys, whatever any scheme's buttons are (#5227): a controller has one of each.
    /// </summary>
    public static ControlScheme Menus { get; } = new DirectScheme(
        "MENUS",
        [
            .. new[] { GameAction.MenuUp, GameAction.MenuDown, GameAction.MenuLeft, GameAction.MenuRight, GameAction.Confirm, GameAction.Cancel, GameAction.Pause }
                .Select(action => new SchemeInput(action.Name, action.Name, [])),
            .. new[] { (Actions.MenuPageLeft, Controls.L), (Actions.MenuPageRight, Controls.R), (Actions.MenuOther, Controls.Select) }
                .Select(menu => new SchemeInput(menu.Item1.Name, menu.Item1.Name, Actions.StandardBindings[menu.Item2], Fixed: true)),
        ]);
}
