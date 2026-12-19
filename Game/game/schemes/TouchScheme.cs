using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Game.Data;
using Game.Settings;
using Godot;
using Rebirth.Shared;

namespace Game.Schemes;

/// <summary>What a control laid over play is shaped as, and so what it gives.</summary>
public enum TouchShape
{
    /// <summary>A round button, held while a finger is on it.</summary>
    Round,

    /// <summary>A long button, as the cartridge's shoulders are, wide enough for its words.</summary>
    Long,

    /// <summary>The cartridge's d-pad: the inputs up, down, left and right, pushed any of eight ways from its middle.</summary>
    Pad,

    /// <summary>A stick, pulled some way from its middle, and so far.</summary>
    Stick,
}

/// <summary>Where a control laid over play stands until the player moves it (<see cref="TouchLayout"/>), and what it is.</summary>
/// <param name="Name">The control's name: the input it gives, but for a pad and CLASSIC's buttons, which are mapped.</param>
/// <param name="Words">The words on it: the name of some of the game's words, or the words themselves; empty for none.</param>
/// <param name="Shape">What it is shaped as.</param>
/// <param name="Corner">Where on the display's edge it is placed from.</param>
/// <param name="At">How far its middle is from there, across and down or up, inward, in the display's pixels.</param>
/// <param name="Size">How wide it is, and how tall but for a long one.</param>
/// <param name="Rings">For a stick, the rings drawn on it, each by its share of the stick's reach.</param>
public sealed record TouchPlace(string Name, string Words, TouchShape Shape, ScreenCorner Corner, Vector2 At, float Size, IReadOnlyList<float>? Rings = null);

/// <summary>
/// A way to play by a touch screen (#4814, #5088): a control scheme with controls of its own laid over play
/// (<see cref="Hud.TouchOverlay"/>). It is read beside the scheme the player's buttons go by, and what both want is wanted.
/// </summary>
public abstract class TouchScheme : ControlScheme
{
    /// <summary>The controls it lays over play.</summary>
    public abstract IReadOnlyList<TouchPlace> Screen { get; }

    /// <summary>Whether the player puts what they like on its buttons, on the Touch Mapping page.</summary>
    public virtual bool IsMapped => false;

    /// <summary>The inputs its control <paramref name="control"/> gives now, as <paramref name="session"/>'s player has them: the one of its own name, unless it is mapped.</summary>
    public virtual IEnumerable<string> InputsOf(GameSession session, string control) => [control];
}

/// <summary>What an intent is newly asked for by: held now and not in the update before. For a scheme whose answers are no input's own.</summary>
internal sealed class HeldIntents
{
    private HashSet<GameAction> _before = [];

    /// <summary>Answers each of <paramref name="now"/> in <paramref name="intents"/>, held, and newly pressed where it was not held in the update before.</summary>
    public void Give(SchemeIntents intents, IEnumerable<GameAction> now)
    {
        HashSet<GameAction> held = [.. now];
        foreach (GameAction intent in held)
            intents.Give(intent, new InputState(Held: true, Pressed: !_before.Contains(intent)));
        _before = held;
    }
}

/// <summary>
/// CLASSIC on a touch screen: the cartridge's controller laid over play, its d-pad, A, B, X, Y, L, R, SELECT and START. Each
/// button gives what the player mapped it to, or what they have on that control of the cartridge's
/// (<see cref="PlayerSettings.TouchActionOf"/>); A confirms and B goes back as well, as the cartridge's menus read them.
/// </summary>
public sealed class ClassicTouchScheme : TouchScheme
{
    /// <summary>The d-pad's name, and START's, which are not mapped.</summary>
    public const string Pad = "pad", Start = "start";

    private static readonly IReadOnlyList<SchemeInput> Menus = [.. new[] { GameAction.Confirm, GameAction.Cancel, GameAction.Pause }.Select(action => new SchemeInput(action.Name, action.Name, []))];

    /// <summary>The one there is.</summary>
    public static ClassicTouchScheme Instance { get; } = new();

    private ClassicTouchScheme()
    {
    }

    /// <inheritdoc/>
    public override string Name => ClassicScheme.Called;

    /// <inheritdoc/>
    public override bool IsMapped => true;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs { get; } = [.. ClassicScheme.AllInputs, .. Menus];

    /// <inheritdoc/>
    /// <remarks>The d-pad and the four buttons stand as the cartridge's do, its shoulders below the strip, and SELECT and START between.</remarks>
    public override IReadOnlyList<TouchPlace> Screen { get; } =
    [
        new(Pad, "", TouchShape.Pad, ScreenCorner.BottomLeft, new Vector2(42, 42), 68),
        new(Controls.A, WordsOf(Controls.A), TouchShape.Round, ScreenCorner.BottomRight, new Vector2(22, 48), 26),
        new(Controls.B, WordsOf(Controls.B), TouchShape.Round, ScreenCorner.BottomRight, new Vector2(48, 22), 26),
        new(Controls.X, WordsOf(Controls.X), TouchShape.Round, ScreenCorner.BottomRight, new Vector2(48, 74), 26),
        new(Controls.Y, WordsOf(Controls.Y), TouchShape.Round, ScreenCorner.BottomRight, new Vector2(74, 48), 26),
        new(Controls.L, WordsOf(Controls.L), TouchShape.Long, ScreenCorner.TopLeft, new Vector2(36, 17), 40),
        new(Controls.R, WordsOf(Controls.R), TouchShape.Long, ScreenCorner.TopRight, new Vector2(36, 17), 40),
        new(Controls.Select, WordsOf(Controls.Select), TouchShape.Long, ScreenCorner.BottomMiddle, new Vector2(-30, 17), 40),
        new(Start, WordsOf(Start), TouchShape.Long, ScreenCorner.BottomMiddle, new Vector2(30, 17), 40),
    ];

    /// <summary>The name of the words the button for the cartridge's control <paramref name="control"/> is shown by, as the Touch Mapping page names it too.</summary>
    public static string WordsOf(string control) => "touch_" + control;

    /// <inheritdoc/>
    public override IEnumerable<string> InputsOf(GameSession session, string control)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (control == Start)
            return [GameAction.Pause.Name];
        if (!Controls.All.Contains(control))
            return [control];
        string? menus = control == Controls.A ? GameAction.Confirm.Name : control == Controls.B ? GameAction.Cancel.Name : null;
        return new[] { session.Configuration.Get<ControlSettings>().TouchActionOf(session.Options, control), menus }.OfType<string>();
    }

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ClassicScheme.Answer(inputs, intents);
        PlayInputs.Pass(Menus, inputs, intents);
        intents.Give(Actions.EasyWallJump, inputs[GameAction.Jump.Name]);
    }
}

/// <summary>
/// MODERN on a touch screen: a stick on the left, and SHOT and JUMP on the right; the rest of play is the HUD's own controls
/// (#4627). The stick has three zones by how far it is pulled, each a share of its reach: the inner turns Samus to face the
/// way pulled and aims, without moving her (straight up aims up, straight down crouches, a diagonal aims diagonally that
/// way); the middle moves her, as the d-pad held that way does; the outer moves her and runs. SHOT uses whatever is in her
/// hand, the X-ray scope among them (#4858).
/// </summary>
public sealed class ModernTouchScheme : TouchScheme
{
    private const string StickInput = "stick", ShotInput = "shot", JumpInput = "jump";

    /// <summary>
    /// How near its middle the stick holds nothing, how far the inner zone reaches (a fifth wider, twice over, for aiming
    /// without moving: #4847, #4852) and how far the middle zone, as shares of the stick's reach.
    /// </summary>
    private const float Still = 3 / 44f, Inner = 19 / 44f, Middle = 28 / 44f;

    private readonly HeldIntents _pulled = new();

    /// <inheritdoc/>
    public override string Name => ModernScheme.Called;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs { get; } = [new(StickInput, "", []), new(ShotInput, "touch_shot", []), new(JumpInput, "touch_jump", [])];

    /// <inheritdoc/>
    /// <remarks>SHOT and JUMP are half as large again as they first were (#4851).</remarks>
    public override IReadOnlyList<TouchPlace> Screen { get; } =
    [
        new(StickInput, "", TouchShape.Stick, ScreenCorner.BottomLeft, new Vector2(52, 52), 88, [Inner, Middle]),
        new(ShotInput, "touch_shot", TouchShape.Round, ScreenCorner.BottomRight, new Vector2(100, 30), 54),
        new(JumpInput, "touch_jump", TouchShape.Round, ScreenCorner.BottomRight, new Vector2(34, 52), 66),
    ];

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        InputState stick = inputs[StickInput], jump = inputs[JumpInput];
        _pulled.Give(intents, WantedBy(new Vector2(stick.X, stick.Y)));
        intents.Give(Actions.UseInHand, inputs[ShotInput]);
        intents.Give(GameAction.Jump, jump);
        intents.Give(Actions.EasyWallJump, jump);
    }

    /// <summary>What the stick pulled by <paramref name="pull"/>, a share of its reach each way, wants.</summary>
    public static IEnumerable<GameAction> WantedBy(Vector2 pull)
    {
        float far = pull.Length();
        if (far < Still)
            return [];
        int way = TouchWays.Of(pull);
        if (far >= Inner)
            return far < Middle ? TouchWays.Directions(way) : [.. TouchWays.Directions(way), Actions.Run];

        // The inner zone: turned to face the way, aiming as it points, never moved.
        return way switch
        {
            0 => [GameAction.FaceRight],
            1 => [GameAction.FaceRight, Actions.AngleUp],
            2 => [GameAction.Up],
            3 => [GameAction.FaceLeft, Actions.AngleUp],
            4 => [GameAction.FaceLeft],
            5 => [GameAction.FaceLeft, Actions.AngleDown],
            6 => [GameAction.Down],
            _ => [GameAction.FaceRight, Actions.AngleDown],
        };
    }
}

/// <summary>The eight ways a finger can push from a middle, each 45 degrees about its own (#4814).</summary>
internal static class TouchWays
{
    /// <summary>The way <paramref name="push"/> points, counted round from right: 0 right, 1 up and right, 2 up, on to 7 down and right.</summary>
    public static int Of(Vector2 push) => ((int)Mathf.Round(Mathf.Atan2(-push.Y, push.X) / (Mathf.Pi / 4)) + 8) % 8;

    /// <summary>The player's directions a way holds, as the cartridge's d-pad held that way does.</summary>
    public static IEnumerable<GameAction> Directions(int way) => way switch
    {
        0 => [GameAction.Right],
        1 => [GameAction.Right, GameAction.Up],
        2 => [GameAction.Up],
        3 => [GameAction.Left, GameAction.Up],
        4 => [GameAction.Left],
        5 => [GameAction.Left, GameAction.Down],
        6 => [GameAction.Down],
        _ => [GameAction.Right, GameAction.Down],
    };
}
