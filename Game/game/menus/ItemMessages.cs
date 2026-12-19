using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World.Objects;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// The item messages written out (#4480 to #4500): an item's name over the instruction manual's description of it and,
/// where a button uses it, how, in the control scheme played with (#4295, #5088) and with the buttons the player has
/// (#4294). The words are the game's (<c>&lt;message&gt;_title</c>, <c>_description</c>, a line apiece, and
/// <c>_controls</c>, or <c>_controls_</c> and the scheme's name where the schemes differ, which a mod gives for its own, and
/// <c>_controls_auto_run</c> where AUTO RUN, #4290, changes them, <c>_controls_morph</c> where MORPH has a button, #5255, and so
/// down rolls her up nowhere); in braces in them is what is drawn in place of words:
/// <c>{icon}</c>, the item's icon, and the name of an input of the scheme's, the button it is on: the glyph of the cartridge's
/// control it is on, as the cartridge's
/// messages draw a button, or, on a control the cartridge's messages draw none of (an item's own button, confirming),
/// the button bound to it, named and drawn as the options' Mapping page names and draws it (the cartridge's lettering has
/// not every character a button's name can hold, as an axis's "+"). The tanks of ammunition, the Energy Tank and the
/// Reserve Tank are written out so for the first of each kind alone; every later one shows the cartridge's message
/// (#4523, #4569, #4588). With the player's ITEM DESCRIPTIONS off, every item message is the cartridge's (#4787).
/// </summary>
public static class ItemMessages
{
    /// <summary>
    /// The messages whose description is written out only for the first of their kind, each with its item's type; a
    /// later one is the cartridge's own line under the title (#4523).
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string> FirstOnly = new Dictionary<string, string>
    {
        ["missile_tank"] = "items/missile_tank.json",
        ["super_missile_tank"] = "items/super_missile_tank.json",
        ["power_bomb_tank"] = "items/power_bomb_tank.json",
        ["energy_tank"] = "items/energy_tank.json",
        ["reserve_tank"] = "items/reserve_tank.json",
    };

    /// <summary>What an item's message says: its title, the lines that describe it, and how it is used now.</summary>
    private sealed record Said(string Title, IReadOnlyList<string> Description, IReadOnlyList<string> Use);

    /// <summary>
    /// What the message named <paramref name="message"/> says, or null for one that is no item's. With ITEM DESCRIPTIONS
    /// off, and for a tank after the first of its kind, it is the cartridge's: its line,
    /// <c>&lt;message&gt;_cartridge</c>, under its title, or the title alone for one whose cartridge message has no line.
    /// </summary>
    private static Said? SaidBy(GameSession session, string message)
    {
        GameText text = session.Text;
        if (!text.Has(message + "_description"))
            return null;
        string title = text.Get(message + "_title");
        if (!session.Configuration.Get<TextSettings>().ItemDescriptions
            || (FirstOnly.TryGetValue(message, out string? typeFile) && !FirstOfItsKind(session, typeFile)))
        {
            return new Said(title, [], text.Has(message + "_cartridge") ? [text.Get(message + "_cartridge")] : []);
        }

        return new Said(title, text.Get(message + "_description").Split('\n'), ControlsOf(session, message) is { } controls ? [text.Get(controls)] : []);
    }

    /// <summary>The message named <paramref name="message"/> written out for the cartridge's box, or null for a message that is no item's.</summary>
    public static WrittenMessage? Write(GameSession session, string message, MessageLettering lettering)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(lettering);
        return SaidBy(session, message) is { } said ? new WrittenMessage(said.Title, [.. said.Description.Concat(said.Use).Select(Line)]) : null;

        // A direction is its word, as the cartridge writes it.
        IReadOnlyList<WrittenPiece> Line(string line) =>
        [
            .. Parts(message, line).Select(part => part.Named.Length == 0 ? WrittenPiece.Of(part.Words)
                : part.Named == IconName ? WrittenPiece.PictureAt(lettering.IconOf(message))
                : Directions.Contains(part.Named) ? WrittenPiece.Of(session.Text.Get($"word_{part.Named}"))
                : Glyph(session, lettering, part.Named) is { } glyph ? WrittenPiece.PictureAt(glyph)
                : NamedButton(session, part.Named) is { } button ? WrittenPiece.Of(button.Drawn, button.Size) : null).OfType<WrittenPiece>(),
        ];
    }

    /// <summary>
    /// The message named <paramref name="message"/> for the visor's band, or null for a message that is no item's: the item's
    /// picture with it, each button as the key <paramref name="look"/> gives its glyph, and a direction as its arrow's.
    /// </summary>
    public static BandMessage? ForBand(GameSession session, string message, MessageLettering lettering, VisorMessagesData look)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(lettering);
        ArgumentNullException.ThrowIfNull(look);
        return SaidBy(session, message) is { } said
            ? new BandMessage(said.Title, [.. said.Use.Select(Line)], [.. said.Description.Select(Line)], PictureOf(session, message)) : null;

        IReadOnlyList<BandPiece> Line(string line) =>
        [
            .. Parts(message, line).Select(part => part.Named.Length == 0 ? new BandPiece(part.Words)
                : part.Named == IconName ? Picture(lettering.IconOf(message))
                : Glyph(session, lettering, part.Named) is { } glyph ? Picture(look.Keys.TryGetValue(glyph, out string? key) ? key
                    : throw new Engine.Content.ContentException(VisorBand.DataFile, $"has no key for the button {glyph}."))
                : NamedButton(session, part.Named) is { } button ? new BandPiece("", button.Drawn, button.Size) : new BandPiece("")),
        ];

        BandPiece Picture(string path)
        {
            Godot.Texture2D picture = session.Content.LoadTexture(path);
            return new BandPiece("", new Godot.TextureRect { Texture = picture, MouseFilter = Godot.Control.MouseFilterEnum.Ignore }, (Godot.Vector2I)picture.GetSize());
        }
    }

    /// <summary>
    /// The picture of the item <paramref name="message"/> announces as it lay in the room, in the room's set of
    /// graphics: its type's one picture, or the first of the timeline that shows it. None for a message no item's type
    /// names (its type's file is <c>items/&lt;message&gt;.json</c>) or for an item with no picture.
    /// </summary>
    private static Godot.Texture2D? PictureOf(GameSession session, string message)
    {
        // An item's pictures are named for the graphics of the room it lies in: with no room in play there are none to name.
        if (session.RoomInPlay?.Content is not { } content)
            return null;
        string typeFile = $"items/{message}.json";
        if (!content.Has(typeFile))
            return null;
        ItemType type = ItemType.Read(content, typeFile);
        string picture = type.Picture.Length > 0 ? type.Picture
            : type.Timeline.Length > 0 && FrameTimeline.Read(content, type.Timeline).Steps is [var first, ..] ? first.Picture : "";
        return picture.Length > 0 ? content.LoadTexture(picture) : null;
    }

    /// <summary>
    /// Whether the item of the type in <paramref name="typeFile"/>, its message showing as it has just been collected, is the
    /// first of its kind: the amount it expands holds no more than Samus starts with and it added. She starts with energy
    /// alone (<see cref="Engine.Actors.Player.StartingEnergy"/>).
    /// </summary>
    private static bool FirstOfItsKind(GameSession session, string typeFile)
    {
        ItemType type = ItemType.Read(session.Content, typeFile);
        int starting = type.Expands == Engine.Actors.Inventory.Energy ? session.Player.Values.StartingEnergy : 0;
        return session.Player.Inventory.Capacity(type.Expands) <= starting + type.ExpandsBy;
    }

    /// <summary>
    /// The name of the words that say how the item <paramref name="message"/> announces is used now; null where none do, as
    /// where those there are name an input the scheme played with has not.
    /// </summary>
    private static string? ControlsOf(GameSession session, string message)
    {
        GameText text = session.Text;
        ControlScheme scheme = session.Schemes.Play;
        string autoRun = message + "_controls_auto_run", morph = message + "_controls_morph";
        string[] names =
        [
            .. CartridgePlay.Allows(session, session.Configuration.Get<Game.Settings.ControlSettings>().AutoRun) ? [autoRun] : (string[])[],
            .. scheme is Schemes.SamusScheme { MorphIsMapped: true } ? [morph] : (string[])[],
            $"{message}_controls_{scheme.Name.ToLowerInvariant()}", message + "_controls",
        ];
        return names.FirstOrDefault(name => text.Has(name) && Named(text.Get(name)).All(input => input == IconName || scheme.Has(input) || session.Schemes.Menus.Has(input)));
    }

    /// <summary>What stands in words for the item's icon.</summary>
    private const string IconName = "icon";

    /// <summary>What <paramref name="words"/> name in braces.</summary>
    private static IEnumerable<string> Named(string words) => words.Split('{').Skip(1).Select(part => part.Split('}')[0]);

    /// <summary>The buttons that give the input named <paramref name="input"/>, of the scheme played with or of the menus'.</summary>
    private static IReadOnlyList<string> ButtonsOf(GameSession session, string input)
    {
        ControlSchemes schemes = session.Schemes;
        return schemes.Play.Has(input) ? schemes.Mapping.ButtonsOf(schemes.Play, input) : schemes.Mapping.MenuButtonsOf(schemes.Play, schemes.Menus, input);
    }

    /// <summary>The ways a direction may be, by name.</summary>
    private static readonly string[] Directions = ["up", "down", "left", "right"];

    /// <summary>The parts of a line of <paramref name="message"/>'s words: words, and the name of each thing in braces.</summary>
    /// <exception cref="InvalidOperationException">A brace is not closed.</exception>
    private static List<(string Words, string Named)> Parts(string message, string line)
    {
        var parts = new List<(string, string)>();
        for (int at = 0; at < line.Length;)
        {
            int open = line.IndexOf('{', at);
            if (open != at)
                parts.Add((open < 0 ? line[at..] : line[at..open], ""));
            if (open < 0)
                break;
            int close = line.IndexOf('}', open);
            if (close < 0)
                throw new InvalidOperationException($"The words of the message \"{message}\" open a brace they do not close: \"{line}\".");
            parts.Add(("", line[(open + 1)..close]));
            at = close + 1;
        }

        return parts;
    }

    /// <summary>The button the input named <paramref name="named"/> is on, named as the options name it; none for a face button bound before #4896, which is named nothing (#5046).</summary>
    private static (Godot.Control Drawn, Godot.Vector2I Size)? NamedButton(GameSession session, string named)
    {
        string button = ButtonMapping.NameOf(session.Options, session.Text, ButtonsOf(session, named), onController: Controllers.Played is not null);
        return button.Length == 0 ? null
            : (OptionsMenuLook.Words("Button", button, OptionsMenuLook.Lettering.Small, 0, 0),
                new Godot.Vector2I(button.Length * OptionsMenuLook.CellWidth, OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small)));
    }

    /// <summary>
    /// The glyph a message draws for the input named <paramref name="action"/>: played on a controller, that of
    /// the controller button bound to it as the controller played on prints it (<see cref="FaceButtons.GlyphOf"/>), none where
    /// no button it has a glyph for is bound; without one, and where its control has a face button bound before #4896
    /// (<see cref="Options.IsOldFaceButton"/>) and none since, the cartridge's glyph of the control the action is on, as long as
    /// the scheme played with has it on the same buttons as the cartridge's controls do.
    /// Confirming is not bound to a controller's button: its glyph is of the button the menus confirm on
    /// (<see cref="FaceButtons.MenuButton"/>), whatever an options file from before #4896 binds it to. A direction is
    /// always its arrow.
    /// </summary>
    private static string? Glyph(GameSession session, MessageLettering lettering, string action)
    {
        // A direction is its arrow however it is given: a pad's way, a stick's, or a key.
        if (action is "up" or "down" or "left" or "right")
            return lettering.GlyphOf(action);
        IReadOnlyList<string> bound = ButtonsOf(session, action);
        string? cartridges = !session.Schemes.Play.Has(action) || bound.SequenceEqual(session.Schemes.Mapping.ButtonsOf(session.Definition.FirstScheme(session), action))
            ? lettering.GlyphOf(session.Options.ControlOf(action)) : null;
        if (Controllers.Played is not int controller)
            return cartridges;
        FaceLabels labels = ControllerInput.LabelsOf(session.Options, controller);
        IReadOnlyList<string> buttons = FaceButtons.MenuButton(new GameAction(action), labels) is { } menu ? [menu] : bound;
        if (buttons.Any(Options.IsOldFaceButton) && !buttons.Any(button => Options.FacePlaceOf(button) is not null))
            return cartridges;
        return buttons
            .Select(button => ControllerNumberOf(button) is int number ? FaceButtons.GlyphOf(labels, number) : null)
            .Select(name => name is null ? null : lettering.GlyphOf(name))
            .FirstOrDefault(glyph => glyph is not null);
    }

    /// <summary>
    /// The controller button <paramref name="button"/> binds, where it lies: a face button's place, or any other
    /// button's number; none for a key, an axis or a face button bound before #4896.
    /// </summary>
    private static int? ControllerNumberOf(string button) =>
        Options.FacePlaceOf(button) ?? (button.StartsWith("pad:", StringComparison.Ordinal) && !Options.IsOldFaceButton(button)
            && int.TryParse(button["pad:".Length..], System.Globalization.CultureInfo.InvariantCulture, out int number) ? number : null);
}
