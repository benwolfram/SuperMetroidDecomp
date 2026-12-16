using Engine.Content;
using Engine.Core;
using Engine.Input;
using Game.Data;

namespace Game.Settings;

/// <summary>
/// The control style (#4295), set on the Controls page: one of the schemes of <see cref="SchemesFolder"/>, the game's own
/// CLASSIC, GBA and MODERN and any a mod adds (<see cref="Rebirth.Values.ControlSchemeData"/>). Where play is held to
/// the cartridge's (<see cref="CartridgePlay.Holds"/>) the controls are the cartridge's, whatever is set: <see cref="Cartridge"/>.
/// </summary>
public static class ControlStyle
{
    /// <summary>The folder of the control styles offered, a file for each, named as the style.</summary>
    public const string SchemesFolder = "controls/schemes";

    /// <summary>The cartridge's controls, which play held to the cartridge's goes by: no hands, no rules, the item chosen in hand.</summary>
    public static ControlScheme Cartridge { get; } = new("classic", "menu_control_style_classic", ItemChoice.Toggle, [], []);

    /// <summary>The scheme in force for <paramref name="session"/> now: the one set, or the first offered where the one set is none of them.</summary>
    public static ControlScheme Of(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (CartridgePlay.Holds(session))
            return Cartridge;
        IReadOnlyList<ControlScheme> schemes = Schemes(session.Content);
        string set = PlayerSettings.ControlStyle.In(session.Settings);
        return schemes.FirstOrDefault(scheme => scheme.Name == set) ?? schemes[0];
    }

    /// <summary>
    /// The control styles <paramref name="content"/> offers, in order of their <c>order</c>, then of their names; the
    /// cartridge's alone where it has none.
    /// </summary>
    /// <exception cref="InvalidDataException">A style cannot be taken: the message says which, and why.</exception>
    public static IReadOnlyList<ControlScheme> Schemes(ContentLibrary content) => ReadMods(content).Schemes;

    /// <summary>
    /// The hands in force for <paramref name="session"/>, tried in turn: the scheme's, then the mods' (<see cref="ModHands"/>);
    /// none where play is held to the cartridge's.
    /// </summary>
    public static IReadOnlyList<ItemHand> Hands(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return CartridgePlay.Holds(session) ? [] : [.. Of(session).Hands, .. ModHands(session.Content)];
    }

    /// <summary>The items that can be in her hand, by the names hands give them.</summary>
    public static IReadOnlySet<string> HandItems { get; } = new HashSet<string>(Actions.ItemButtons.Select(button => button.Item));

    /// <summary>Whether the item buttons do anything now: not where play is held to the cartridge's.</summary>
    public static bool ItemButtonsWork(GameSession session) => !CartridgePlay.Holds(session);

    /// <summary>
    /// The input play goes by, from what the player is doing (<paramref name="input"/>): as the scheme in force has it,
    /// then as the rules the mods switched on give (<see cref="ModRules"/>) have it, which play held to the cartridge's
    /// has none of.
    /// </summary>
    public static GameInput Interprets(GameSession session, GameInput input)
    {
        ArgumentNullException.ThrowIfNull(session);
        InputPlay play = session.Player is Samus samus ? samus.RulePlay() : new InputPlay();
        input = Of(session).Interprets(input, play);
        if (CartridgePlay.Holds(session))
            return input;
        foreach (InputRule rule in ModRules(session.Content))
            input = rule.Apply(input, play);
        return input;
    }

    /// <summary>
    /// The file in which mods give actions of their own and rules over the input of play (<see cref="Rebirth.Values.ControlsData"/>),
    /// which the game's own assets have none of.
    /// </summary>
    public const string RulesFile = "controls/controls.json";

    /// <summary>What the mods last read give, and the library and the laying of mods over it they were read from.</summary>
    private static (ContentLibrary? Content, int Layings, IReadOnlyList<AddedAction> Actions, IReadOnlyList<ItemHand> Hands, IReadOnlyList<InputRule> Rules, IReadOnlyList<ControlScheme> Schemes) _mods;

    /// <summary>
    /// The actions the mods laid over <paramref name="content"/> give in <see cref="RulesFile"/>, in order of their names,
    /// one given as null left out; none where no mod gives the file.
    /// </summary>
    /// <exception cref="InvalidDataException">An action has a name the game's actions have, or one a control could not be.</exception>
    public static IReadOnlyList<AddedAction> ModActions(ContentLibrary content) => ReadMods(content).Actions;

    /// <summary>
    /// The hands the mods laid over <paramref name="content"/> give in <see cref="RulesFile"/>, in order of their
    /// <c>order</c>, then of their names, a hand given as null left out; none where no mod gives the file.
    /// </summary>
    /// <exception cref="InvalidDataException">A hand names an action neither the game nor a mod gives, or an item that cannot be in hand.</exception>
    public static IReadOnlyList<ItemHand> ModHands(ContentLibrary content) => ReadMods(content).Hands;

    /// <summary>
    /// Reads what the mods laid over <paramref name="content"/> give in <see cref="RulesFile"/> and the styles of
    /// <see cref="SchemesFolder"/>, so that what cannot be taken is found as they are switched on rather than in play.
    /// </summary>
    /// <exception cref="InvalidDataException">An action, a hand or a rule cannot be taken; the message says which.</exception>
    public static void Check(ContentLibrary content) => ReadMods(content);

    /// <summary>
    /// The rules the mods laid over <paramref name="content"/> give in <see cref="RulesFile"/>, in order of their
    /// <c>order</c>, then of their names, a rule given as null left out; none where no mod gives the file.
    /// </summary>
    /// <exception cref="InvalidDataException">A rule names an action neither the game nor a mod gives.</exception>
    public static IReadOnlyList<InputRule> ModRules(ContentLibrary content) => ReadMods(content).Rules;

    /// <summary>What the mods give in <see cref="RulesFile"/>, and the styles offered, read again only as what is laid over the assets changes, as play asks for it every update.</summary>
    private static (ContentLibrary? Content, int Layings, IReadOnlyList<AddedAction> Actions, IReadOnlyList<ItemHand> Hands, IReadOnlyList<InputRule> Rules, IReadOnlyList<ControlScheme> Schemes) ReadMods(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (ReferenceEquals(_mods.Content, content) && _mods.Layings == content.Layings)
            return _mods;
        IReadOnlyList<AddedAction> actions = [];
        IReadOnlyList<ItemHand> hands = [];
        IReadOnlyList<InputRule> rules = [];
        var data = new Rebirth.Values.ControlsData();
        if (content.Has(RulesFile))
        {
            content.ReadData(RulesFile, data.Deserialize);
            actions = ActionsIn(data);
        }

        HashSet<string> known = [.. GameActions, .. actions.Select(added => added.Action.Name)];
        hands = HandsIn(data.Hands, known);
        rules = RulesIn(data.Rules, known);
        IReadOnlyList<ControlScheme> schemes = [.. content.FilesWithin(SchemesFolder)
            .Where(file => !file.Contains('/', StringComparison.Ordinal) && file.EndsWith(".json", StringComparison.Ordinal))
            .Select(file => SchemeIn(content, file[..^".json".Length], known))
            .OrderBy(each => each.Order).ThenBy(each => each.Scheme.Name, StringComparer.Ordinal)
            .Select(each => each.Scheme)];
        _mods = (content, content.Layings, actions, hands, rules, schemes.Count > 0 ? schemes : [Cartridge]);
        return _mods;
    }

    /// <summary>The style <paramref name="name"/>'s file in <paramref name="content"/> gives, and where it stands among the styles.</summary>
    /// <exception cref="InvalidDataException">It names an action or an item the game does not know, or a way of choosing items it has not.</exception>
    private static (int Order, ControlScheme Scheme) SchemeIn(ContentLibrary content, string name, IReadOnlySet<string> known)
    {
        var data = new Rebirth.Values.ControlSchemeData();
        content.ReadData($"{SchemesFolder}/{name}.json", data.Deserialize);
        ItemChoice choice = data.ItemChoice switch
        {
            null or "toggle" => ItemChoice.Toggle,
            "armed" => ItemChoice.Armed,
            string other => throw new InvalidDataException($"The control style \"{name}\" chooses items by \"{other}\", which is neither \"toggle\" nor \"armed\"."),
        };
        return (data.Order ?? 0, new ControlScheme(name, data.Words ?? $"menu_control_style_{name}", choice,
            HandsIn(data.Hands, known), RulesIn(data.Rules, known), data.FreeAim is { } aim ? FreeAim.From(name, aim, known) : null));
    }

    /// <summary>The hands <paramref name="given"/> by name, in order of their <c>order</c>, then of their names, one given as null left out.</summary>
    private static IReadOnlyList<ItemHand> HandsIn(Dictionary<string, Rebirth.Values.ItemHandData?>? given, IReadOnlySet<string> known) =>
        [.. (given ?? []).Where(hand => hand.Value is not null)
            .OrderBy(hand => hand.Value!.Order ?? 0).ThenBy(hand => hand.Key, StringComparer.Ordinal)
            .Select(hand => ItemHand.From(hand.Key, hand.Value!, known, HandItems))];

    /// <summary>The rules <paramref name="given"/> by name, in order of their <c>order</c>, then of their names, one given as null left out.</summary>
    private static IReadOnlyList<InputRule> RulesIn(Dictionary<string, Rebirth.Values.InputRuleData?>? given, IReadOnlySet<string> known) =>
        [.. (given ?? []).Where(rule => rule.Value is not null)
            .OrderBy(rule => rule.Value!.Order ?? 0).ThenBy(rule => rule.Key, StringComparer.Ordinal)
            .Select(rule => InputRule.From(rule.Key, rule.Value!, known))];

    /// <summary>The names of the game's own actions, the morph among them, which only rules give.</summary>
    private static IEnumerable<string> GameActions => GameAction.Standard.Concat(Actions.All).Append(Actions.Morph).Select(action => action.Name);

    /// <summary>The actions <paramref name="data"/> gives, in order of their names, one given as null left out.</summary>
    /// <exception cref="InvalidDataException">An action has a name the game's actions or controls have, or one a control could not be.</exception>
    public static IReadOnlyList<AddedAction> ActionsIn(Rebirth.Values.ControlsData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        HashSet<string> games = [.. GameActions];
        return [.. (data.Actions ?? []).Where(action => action.Value is not null)
            .OrderBy(action => action.Key, StringComparer.Ordinal)
            .Select(action => Added(action.Key, action.Value!, games))];
    }

    /// <summary>
    /// The action a mod gives as <paramref name="name"/>: on a control of its own, which no action of <paramref name="games"/>
    /// may be on, nor one of the cartridge's controls; words, where the mod names none, its name.
    /// </summary>
    /// <exception cref="InvalidDataException">The name is one of the game's, or not lower-case letters, digits and underscores.</exception>
    private static AddedAction Added(string name, Rebirth.Values.ModActionData data, IReadOnlySet<string> games)
    {
        if (games.Contains(name) || Controls.All.Contains(name))
            throw new InvalidDataException($"The mods' action \"{name}\" has the name of one of the game's.");
        if (name.Length == 0 || !name.All(letter => letter is (>= 'a' and <= 'z') or (>= '0' and <= '9') or '_'))
            throw new InvalidDataException($"The mods' action \"{name}\" is named with other than lower-case letters, digits and underscores.");
        return new AddedAction(new GameAction(name), data.Words ?? name, [.. data.Buttons ?? []]);
    }

    /// <summary>The action that uses <paramref name="item"/> once it is in hand: the run for the X-ray scope, the shot for every other.</summary>
    public static GameAction UsedBy(string item) => item == Equipment.XrayScope ? Actions.Run : GameAction.Attack;
}
