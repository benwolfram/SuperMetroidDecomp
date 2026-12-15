using Engine.Content;
using Engine.Core;
using Engine.Input;
using Game.Data;

namespace Game.Settings;

/// <summary>
/// The control style (#4295), set on the Controls page: CLASSIC, the cartridge's controls with a SELECT button for each
/// item beside its item select; GBA, the same, with the ARM button held putting the chosen item in her hand and its
/// letting go putting it away; or MODERN, each item on a button of its own that uses it at once. Where play is held to the
/// cartridge's (<see cref="CartridgePlay.Holds"/>) the controls are the cartridge's, whatever is set: Classic with none of
/// the item buttons.
/// </summary>
public static class ControlStyle
{
    /// <summary>CLASSIC: the cartridge's controls, and the item buttons as quick toggles.</summary>
    public static ControlScheme Classic { get; } = new("classic", ItemChoice.Toggle, [], []);

    /// <summary>GBA: Classic's, with the chosen item in her hand only while ARM is held.</summary>
    public static ControlScheme Gba { get; } = new("gba", ItemChoice.Armed, [], []);

    /// <summary>
    /// MODERN: item select and item cancel do nothing, each item having its button (#4455, #4456); an item's button held
    /// puts its item in her hand, and holds the action that uses it, the shot or, for the X-ray scope, the run, and pressed presses it.
    /// </summary>
    public static ControlScheme Modern { get; } = new("modern", ItemChoice.Toggle,
    [.. Actions.ItemButtons.Select(button => ItemHand.Button(button.Action, button.Item))],
    [
        InputRule.Drop(Actions.ItemSelect),
        InputRule.Drop(Actions.ItemCancel),
        .. Actions.ItemButtons.Select(button => InputRule.Maps(button.Action, UsedBy(button.Item))),
    ]);

    /// <summary>The scheme in force for <paramref name="session"/> now.</summary>
    public static ControlScheme Of(GameSession session) => CartridgePlay.Holds(session)
        ? Classic
        : PlayerSettings.ControlStyle.In(session.Settings) switch
        {
            "CLASSIC" => Classic,
            "GBA" => Gba,
            "MODERN" => Modern,
            string other => throw new InvalidOperationException($"No control style is called \"{other}\"."),
        };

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
        input = Of(session).Interprets(input);
        if (CartridgePlay.Holds(session))
            return input;
        foreach (InputRule rule in ModRules(session.Content))
            input = rule.Apply(input);
        return input;
    }

    /// <summary>
    /// The file in which mods give actions of their own and rules over the input of play (<see cref="Rebirth.Values.ControlsData"/>),
    /// which the game's own assets have none of.
    /// </summary>
    public const string RulesFile = "controls/controls.json";

    /// <summary>What the mods last read give, and the library and the laying of mods over it they were read from.</summary>
    private static (ContentLibrary? Content, int Layings, IReadOnlyList<AddedAction> Actions, IReadOnlyList<ItemHand> Hands, IReadOnlyList<InputRule> Rules) _mods;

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
    /// Reads what the mods laid over <paramref name="content"/> give in <see cref="RulesFile"/>, so that what cannot be
    /// taken is found as they are switched on rather than in play.
    /// </summary>
    /// <exception cref="InvalidDataException">An action, a hand or a rule cannot be taken; the message says which.</exception>
    public static void Check(ContentLibrary content) => ReadMods(content);

    /// <summary>
    /// The rules the mods laid over <paramref name="content"/> give in <see cref="RulesFile"/>, in order of their
    /// <c>order</c>, then of their names, a rule given as null left out; none where no mod gives the file.
    /// </summary>
    /// <exception cref="InvalidDataException">A rule names an action neither the game nor a mod gives.</exception>
    public static IReadOnlyList<InputRule> ModRules(ContentLibrary content) => ReadMods(content).Rules;

    /// <summary>What the mods give in <see cref="RulesFile"/>, read again only as what is laid over the assets changes, as play asks for it every update.</summary>
    private static (ContentLibrary? Content, int Layings, IReadOnlyList<AddedAction> Actions, IReadOnlyList<ItemHand> Hands, IReadOnlyList<InputRule> Rules) ReadMods(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (ReferenceEquals(_mods.Content, content) && _mods.Layings == content.Layings)
            return _mods;
        IReadOnlyList<AddedAction> actions = [];
        IReadOnlyList<ItemHand> hands = [];
        IReadOnlyList<InputRule> rules = [];
        if (content.Has(RulesFile))
        {
            var data = new Rebirth.Values.ControlsData();
            content.ReadData(RulesFile, data.Deserialize);
            actions = ActionsIn(data);
            HashSet<string> known = [.. GameActions, .. actions.Select(added => added.Action.Name)];
            hands = [.. (data.Hands ?? []).Where(hand => hand.Value is not null)
                .OrderBy(hand => hand.Value!.Order ?? 0).ThenBy(hand => hand.Key, StringComparer.Ordinal)
                .Select(hand => ItemHand.From(hand.Key, hand.Value!, known, HandItems))];
            rules = [.. (data.Rules ?? []).Where(rule => rule.Value is not null)
                .OrderBy(rule => rule.Value!.Order ?? 0).ThenBy(rule => rule.Key, StringComparer.Ordinal)
                .Select(rule => InputRule.From(rule.Key, rule.Value!, known))];
        }

        _mods = (content, content.Layings, actions, hands, rules);
        return _mods;
    }

    /// <summary>The names of the game's own actions.</summary>
    private static IEnumerable<string> GameActions => GameAction.Standard.Concat(Actions.All).Select(action => action.Name);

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
