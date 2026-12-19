using Engine.Configuration;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Godot;
using Rebirth.Scripting;
using Rebirth.Shared;
using Rebirth.Values;

namespace Game.Schemes;

/// <summary>
/// A way to play with the controls that is a mod's code (#5088). Its data says which inputs it has; once an update its code is
/// given what each is doing, and gives what the player wants. What you keep in <c>self</c> is there on the next update.
/// </summary>
[ModKind("scheme")]
[ModCodeTypes("""
    -- What an input of the scheme is doing: whether it is down, whether it went down on this update, and for a stick how far it is pulled each way, from -1 to 1, right and down being more.
    export type SchemeInput = { held: boolean, pressed: boolean, x: number, y: number }

    -- What the player wants, by the names of the game's intents: an input passed on as it is, or true or false. One left out is not answered.
    export type SchemeIntents = { [string]: SchemeInput | boolean }

    -- Samus as she stands as the update's input is read (#5254): her state ("standing", "crouching", "spin_jumping" and the rest, "" with no one in play), her form, her aim ("forward", "up", "down", "diagonal_up" or "diagonal_down"), the way she faces ("left" or "right"), whether she is on the ground, in another's hands or boosting, whether she may crawl, which she needs to roll up, the item in her hand ("" for none), whether she spins toward a wall within reach, and whether play is held to the cartridge's.
    export type SchemeSituation = { state: string, form: string, aim: string, facing: string, on_ground: boolean, in_anothers_hands: boolean, boosting: boolean, may_crawl: boolean, in_hand: string, spins_toward_wall: boolean, held_to_cartridge: boolean }

    -- The player's settings of the controls (#5253): the control style and the touch screen's scheme, how solid the touch controls are, the sticks' deadzone and diagonal, AUTO RUN, MOONWALK, HAPTICS and BACKGROUND INPUT.
    export type SchemeConfiguration = { control_style: string, touch_scheme: string, touch_opacity: number, deadzone: number, diagonal: number, auto_run: boolean, moonwalk: boolean, haptics: boolean, background_input: boolean }

    -- What the code of a control scheme gives.
    export type SchemeCode = {
        -- One update: what the player wants, by what the scheme's own inputs are doing, each by its name. One the scheme does not declare is an error to ask for.
        -- It is given Samus as she stands and the player's settings of the controls too, and what it answers is settled into what Samus does as the game's own schemes' answers are: AUTO RUN and MOONWALK by the player's settings, unless it answers auto_run or no_moonwalk.
        step: (self: Scheme, inputs: { [string]: SchemeInput }, situation: SchemeSituation, configuration: SchemeConfiguration) -> SchemeIntents,
        [string]: any,
    }
    """)]
internal sealed class SchemeCode
{
    /// <summary>
    /// What calls a scheme's code, in its own language, as tables do not cross to it: <c>input</c> notes what an input is
    /// doing, and <c>step</c> has the scheme's own <c>step</c> answer, its answer written as words: each intent's name and, after
    /// a colon, <c>y</c> for true, <c>n</c> for false, and for an input's state <c>s</c> with <c>h</c> where held and <c>p</c> where pressed.
    /// </summary>
    private const string Caller = """
        --!strict
        local inputs: { [any]: any } = setmetatable({}, { __mode = "k" }) :: any
        local Caller = {}

        function Caller.input(self: any, name: string, held: boolean, pressed: boolean, x: number, y: number)
            if not inputs[self] then
                inputs[self] = setmetatable({}, { __index = function(_, asked)
                    error(`the scheme declares no input "{asked}"`, 2)
                end })
            end
            rawset(inputs[self], name, { held = held, pressed = pressed, x = x, y = y })
        end

        function Caller.step(self: any, file: string, situation: any, configuration: any): string
            local answered = self:step(inputs[self], situation, configuration)
            if type(answered) ~= "table" then
                error(`{file}:1: step gives no table of intents`, 0)
            end
            local words = {}
            for name, state in answered do
                local word
                if type(state) == "boolean" then
                    word = if state then "y" else "n"
                elseif type(state) == "table" and type(state.held) == "boolean" and type(state.pressed) == "boolean" then
                    word = "s" .. (if state.held then "h" else "") .. (if state.pressed then "p" else "")
                else
                    error(`{file}:1: step answers "{name}" with neither true, false nor an input`, 0)
                end
                table.insert(words, `{name}:{word}`)
            end
            return table.concat(words, " ")
        end

        return Caller
        """;

    /// <summary>The caller's file, as an error in it would name it, and its functions in each mod's code it has been loaded into.</summary>
    private const string CallerFile = "the game's caller of control schemes";
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<LuauMod, Tuple<int, int>> Callers = [];

    private readonly string _file;
    private readonly ModPart _part;
    private readonly Tuple<int, int> _caller;
    private readonly Dictionary<string, InputState> _given = new(StringComparer.Ordinal);
    private readonly HeldIntents _asked = new();

    /// <summary>The code in <paramref name="content"/>'s file <paramref name="file"/>.</summary>
    /// <exception cref="ModCodeException">It cannot be run, or gives no <c>step</c>.</exception>
    public SchemeCode(ContentLibrary content, string file)
    {
        _file = file;
        _part = new ModPart(content, file, this, forControls: true);
        if (_part.Find("step") is null)
            throw _part.Lacks("step");
        LuauMod code = _part.Things.Code;
        if (!Callers.TryGetValue(code, out Tuple<int, int>? caller))
        {
            int module = code.Load(CallerFile, Caller);
            Callers.Add(code, caller = Tuple.Create(
                code.Find(module, "input") ?? throw new InvalidOperationException("The caller of control schemes has no \"input\"."),
                code.Find(module, "step") ?? throw new InvalidOperationException("The caller of control schemes has no \"step\".")));
        }

        _caller = caller;
    }

    /// <summary>The names of the intents there are.</summary>
    private static readonly HashSet<string> Intents = [.. GameAction.Standard.Concat(Data.Actions.All).Select(action => action.Name)];

    /// <summary>
    /// One update: gives the code what each of <paramref name="declared"/> is doing, Samus's <paramref name="situation"/> and
    /// the player's settings of the controls in <paramref name="configuration"/>, and answers in <paramref name="intents"/> as it does.
    /// </summary>
    /// <exception cref="ModCodeException">The code failed, or answered what is no intent.</exception>
    public void Step(IReadOnlyList<SchemeInput> declared, SchemeInputs inputs, SchemeSituation situation, IConfiguration configuration, SchemeIntents intents)
    {
        LuauMod code = _part.Things.Code;
        foreach (SchemeInput input in declared)
        {
            InputState state = inputs[input.Name];
            if (_given.TryGetValue(input.Name, out InputState before) && before == state)
                continue;
            _given[input.Name] = state;
            code.Call(_caller.Item1, [_part.Self, ModValue.Of(input.Name), ModValue.Of(state.Held), ModValue.Of(state.Pressed), ModValue.Of(state.X), ModValue.Of(state.Y)], []);
        }

        Span<ModValue> answer = new ModValue[1];
        code.Call(_caller.Item2, [_part.Self, ModValue.Of(_file), TableOf(situation), TableOf(configuration.Get<Settings.ControlSettings>())], answer);
        var held = new List<GameAction>();
        foreach (string word in answer[0].Text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            int colon = word.LastIndexOf(':');
            string name = word[..colon], state = word[(colon + 1)..];
            if (!Intents.Contains(name))
                throw new ModCodeException(code.Mod, $"{_file}:1: step answers \"{name}\", which is none of the game's intents");
            var intent = new GameAction(name);
            if (state == "y")
                held.Add(intent);
            else
                intents.Give(intent, new InputState(state.Contains('h', StringComparison.Ordinal), state.Contains('p', StringComparison.Ordinal)));
        }

        _asked.Give(intents, held);
    }

    /// <summary>The scheme is left, and what its code kept with it.</summary>
    public void LetGo() => _part.LetGo();

    /// <summary>Samus's situation as the code is given it (<c>SchemeSituation</c>).</summary>
    private static ModValue TableOf(SchemeSituation situation) => Table(
        ("state", ModValue.Of(situation.State is { } state ? Words(state.GetType().Name.EndsWith("State", StringComparison.Ordinal) ? state.GetType().Name[..^"State".Length] : state.GetType().Name) : "")),
        ("form", ModValue.Of(situation.Form)),
        ("aim", ModValue.Of(Words(situation.Aim.ToString()))),
        ("facing", ModValue.Of(Words(situation.Facing.ToString()))),
        ("on_ground", ModValue.Of(situation.OnGround)),
        ("in_anothers_hands", ModValue.Of(situation.InAnothersHands)),
        ("boosting", ModValue.Of(situation.Boosting)),
        ("may_crawl", ModValue.Of(situation.MayCrawl)),
        ("in_hand", ModValue.Of(situation.InHand)),
        ("spins_toward_wall", ModValue.Of(situation.SpinsTowardWall)),
        ("held_to_cartridge", ModValue.Of(situation.HeldToCartridge)));

    /// <summary>The player's settings of the controls as the code is given them (<c>SchemeConfiguration</c>).</summary>
    private static ModValue TableOf(Settings.ControlSettings controls) => Table(
        ("control_style", ModValue.Of(controls.ControlStyle)),
        ("touch_scheme", ModValue.Of(controls.TouchScheme)),
        ("touch_opacity", ModValue.Of(controls.TouchOpacity)),
        ("deadzone", ModValue.Of(controls.Deadzone)),
        ("diagonal", ModValue.Of(controls.Diagonal)),
        ("auto_run", ModValue.Of(controls.AutoRun)),
        ("moonwalk", ModValue.Of(controls.Moonwalk)),
        ("haptics", ModValue.Of(controls.Haptics)),
        ("background_input", ModValue.Of(controls.BackgroundInput)));

    private static ModValue Table(params (string Name, ModValue Value)[] fields) =>
        ModValue.Of([.. fields.Select(field => new KeyValuePair<ModValue, ModValue>(ModValue.Of(field.Name), field.Value))]);

    /// <summary>A name written as its words are in the code, its parts in lower case parted by "_": SpinJumping is "spin_jumping".</summary>
    private static string Words(string name) =>
        string.Concat(name.Select((letter, at) => char.IsUpper(letter) ? (at > 0 ? "_" : "") + char.ToLowerInvariant(letter) : letter.ToString()));
}

/// <summary>A control scheme of a mod's for the player's buttons: its data in <see cref="ControlScheme.Folder"/>, and its code (<see cref="SchemeCode"/>).</summary>
public sealed class ScriptedScheme : SamusScheme
{
    private const string Ending = ".json";
    private readonly SchemeCode _code;
    private readonly IConfiguration _configuration;

    /// <summary>The scheme named <paramref name="name"/> that <paramref name="content"/> has, given the player's <paramref name="configuration"/> and buttons (<paramref name="mapping"/>).</summary>
    public ScriptedScheme(ContentLibrary content, string name, IConfiguration configuration, InputMapping mapping)
        : base(configuration, mapping)
    {
        _configuration = configuration;
        ControlSchemeData data = Read(content, name);
        Name = name;
        Inputs = InputsOf(data);
        _code = new SchemeCode(content, data.Code);
    }

    /// <inheritdoc/>
    public override string Name { get; }

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs { get; }

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        _code.Step(Inputs, inputs, situation, _configuration, intents);
    }

    /// <summary>The scheme is left, and what its code kept with it.</summary>
    public void LetGo() => _code.LetGo();

    /// <summary>The inputs <paramref name="data"/> declares.</summary>
    internal static IReadOnlyList<SchemeInput> InputsOf(ControlSchemeData data) => [.. data.Inputs.Select(input => new SchemeInput(input.Key, input.Value.Name, input.Value.Buttons ?? []))];

    /// <summary>The names of the schemes <paramref name="content"/> has: their files', in order.</summary>
    public static IReadOnlyList<string> NamesIn(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return [.. content.FilesWithin(Folder).Where(file => file.EndsWith(Ending, StringComparison.Ordinal)).Select(file => file[..^Ending.Length])];
    }

    /// <summary>The data of the scheme named <paramref name="name"/>.</summary>
    /// <exception cref="ContentException">It cannot be read, or what it says cannot be played.</exception>
    public static ControlSchemeData Read(ContentLibrary content, string name) => ReadFile(content, $"{Folder}/{name}{Ending}");

    /// <summary>The data of the scheme the file at <paramref name="path"/> gives.</summary>
    /// <exception cref="ContentException">It cannot be read, or what it says cannot be played.</exception>
    public static ControlSchemeData ReadFile(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(path);
        ControlSchemeData data = content.Data<ControlSchemeData>(path);
        if (WrongWith(data, Path.GetFileNameWithoutExtension(path)) is { } wrong)
            throw new ContentException(path, wrong);
        return data;
    }

    /// <summary>What keeps <paramref name="data"/>, of the scheme named <paramref name="name"/>, from being played; null where nothing does.</summary>
    private static string? WrongWith(ControlSchemeData data, string name)
    {
        if (data.Name.Length == 0 || data.Code.Length == 0 || data.Inputs.Count == 0)
            return "gives no name, no code or no inputs.";
        if (name.Equals(ClassicScheme.Called, StringComparison.OrdinalIgnoreCase) || name.Equals(ModernScheme.Called, StringComparison.OrdinalIgnoreCase))
            return $"is named as the game's own {name.ToUpperInvariant()}.";
        if (!data.Code.StartsWith(Folder + "/", StringComparison.Ordinal))
            return $"names its code \"{data.Code}\", which is not in {Folder}/: a control scheme's code is kept there, apart from what changes play.";
        if (data.Inputs.FirstOrDefault(input => input.Value.Name.Length == 0).Key is { } nameless)
            return $"gives the input \"{nameless}\" no name.";
        string[] lacking = [.. GameAction.MenuControls.Select(action => action.Name).Where(action => !data.Inputs.ContainsKey(action))];
        if (lacking.Length > 0 && lacking.Length < GameAction.MenuControls.Count)
            return $"has inputs for the menus, and none for \"{lacking[0]}\": a scheme that moves about the menus has every one of them.";
        if (data.For == SchemeFor.Physical)
        {
            if (data.Screen is not null)
                return "is physical, and gives controls on the screen.";
            if (data.Inputs.FirstOrDefault(input => input.Value.Kind == SchemeInputKind.Stick).Key is { } stick)
                return $"is physical, and its input \"{stick}\" is a stick: only a touch screen has those.";
            foreach (string button in data.Inputs.Values.SelectMany(input => input.Buttons ?? []))
            {
                try
                {
                    InputMapping.Read(button);
                }
                catch (InvalidDataException exception)
                {
                    return exception.Message;
                }
            }

            return null;
        }

        if (data.Inputs.FirstOrDefault(input => input.Value.Buttons is not null).Key is { } bound)
            return $"is for a touch screen, and gives \"{bound}\" buttons.";
        if (data.Inputs.Keys.FirstOrDefault(input => data.Screen?.ContainsKey(input) != true) is { } unplaced)
            return $"lays its input \"{unplaced}\" nowhere on the screen.";
        if (data.Screen!.Keys.FirstOrDefault(placed => !data.Inputs.ContainsKey(placed)) is { } unknown)
            return $"lays \"{unknown}\" on the screen, which is none of its inputs.";
        return data.Screen.FirstOrDefault(placed => placed.Value.Size <= 0).Key is { } nothing ? $"gives \"{nothing}\" no size on the screen." : null;
    }
}

/// <summary>A control scheme of a mod's for a touch screen, with controls of its own laid over play (<see cref="ScriptedScheme"/>).</summary>
public sealed class ScriptedTouchScheme : TouchScheme
{
    private readonly SchemeCode _code;

    private readonly IConfiguration _configuration;

    /// <summary>The scheme named <paramref name="name"/> that <paramref name="content"/> has, given the player's <paramref name="configuration"/>.</summary>
    public ScriptedTouchScheme(ContentLibrary content, string name, IConfiguration configuration)
    {
        _configuration = configuration;
        ControlSchemeData data = ScriptedScheme.Read(content, name);
        Name = name;
        Inputs = ScriptedScheme.InputsOf(data);
        Screen = [.. (data.Screen ?? []).Select(placed => new TouchPlace(
            placed.Key, data.Inputs[placed.Key].Name, data.Inputs[placed.Key].Kind == SchemeInputKind.Stick ? TouchShape.Stick : TouchShape.Round,
            placed.Value.Corner, new Vector2(placed.Value.At.X, placed.Value.At.Y), placed.Value.Size))];
        _code = new SchemeCode(content, data.Code);
    }

    /// <inheritdoc/>
    public override string Name { get; }

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs { get; }

    /// <inheritdoc/>
    public override IReadOnlyList<TouchPlace> Screen { get; }

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        _code.Step(Inputs, inputs, situation, _configuration, intents);
    }

    /// <summary>The scheme is left, and what its code kept with it.</summary>
    public void LetGo() => _code.LetGo();
}
