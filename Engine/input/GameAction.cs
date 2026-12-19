namespace Engine.Input;

/// <summary>
/// Something the player can ask for, such as jumping, by name: an intent. Play and the menus read these, never buttons; a
/// control scheme says which the player's inputs ask for (<see cref="ControlScheme"/>). The engine names the ones its own
/// states and menus need, and a game adds its own.
/// </summary>
/// <param name="Name">The intent's name.</param>
[Engine.Mods.ModNames("Actions")]
public readonly record struct GameAction(string Name)
{
    /// <summary>Move or aim left.</summary>
    public static GameAction Left { get; } = new("left");

    /// <summary>Move or aim right.</summary>
    public static GameAction Right { get; } = new("right");

    /// <summary>Aim up, or move up where that means something, in play.</summary>
    public static GameAction Up { get; } = new("up");

    /// <summary>Crouch or aim down, or move down where that means something.</summary>
    public static GameAction Down { get; } = new("down");

    /// <summary>Jump.</summary>
    public static GameAction Jump { get; } = new("jump");

    /// <summary>Use the selected weapon.</summary>
    public static GameAction Attack { get; } = new("attack");

    /// <summary>To roll up into the ball (#5254): the command a control scheme gives where the player means it, which the player's states carry out.</summary>
    public static GameAction Morph { get; } = new("morph");

    /// <summary>Pause the game.</summary>
    public static GameAction Pause { get; } = new("pause");

    /// <summary>Accept, in a menu or a message.</summary>
    public static GameAction Confirm { get; } = new("confirm");

    /// <summary>Go back, in a menu or a message.</summary>
    public static GameAction Cancel { get; } = new("cancel");

    /// <summary>
    /// Move up in a menu. The menus read their own directions, never the player's (#4747): a player may put the
    /// player's directions on other buttons, and the menus are still moved about (<see cref="InputMapping.MenuButtonsOf"/>).
    /// </summary>
    public static GameAction MenuUp { get; } = new("menu_up");

    /// <summary>Move down in a menu.</summary>
    public static GameAction MenuDown { get; } = new("menu_down");

    /// <summary>Move left in a menu.</summary>
    public static GameAction MenuLeft { get; } = new("menu_left");

    /// <summary>Move right in a menu.</summary>
    public static GameAction MenuRight { get; } = new("menu_right");

    /// <summary>
    /// Turn to face left without moving, as the on-screen stick's inner zone asks (#4814).
    /// </summary>
    public static GameAction FaceLeft { get; } = new("face_left");

    /// <summary>Turn to face right without moving (<see cref="FaceLeft"/>).</summary>
    public static GameAction FaceRight { get; } = new("face_right");

    /// <summary>The intents the engine itself names.</summary>
    public static IReadOnlyList<GameAction> Standard { get; } =
        [Left, Right, Up, Down, Jump, Attack, Morph, Pause, Confirm, Cancel, MenuUp, MenuDown, MenuLeft, MenuRight, FaceLeft, FaceRight];

    /// <summary>What the name of an intent only the menus read begins with, but for confirming and going back.</summary>
    public const string MenuPrefix = "menu_";

    /// <summary>The intents a control scheme that moves about the menus answers, every one or none.</summary>
    public static IReadOnlyList<GameAction> MenuControls { get; } = [MenuUp, MenuDown, MenuLeft, MenuRight, Confirm, Cancel];

    /// <summary>
    /// Whether only menus and messages read it. Each such intent is on buttons that give play one of its own as well, so what
    /// play is asked for is what is held besides them (<see cref="GameInput.HoldsSameAs"/>).
    /// </summary>
    public bool IsOfMenus => this == Confirm || this == Cancel || Name.StartsWith(MenuPrefix, StringComparison.Ordinal);

    /// <summary>The player's directions, each a control the player may put on any button.</summary>
    public static IReadOnlyList<GameAction> Directions { get; } = [Up, Down, Left, Right];

    /// <summary>The action's name.</summary>
    public override string ToString() => Name;
}
