using Engine.Ui;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What the title shows, read from what it draws, as the player reads it: the choices its menu offers, top to bottom,
/// and the one the cursor stands beside; whether the menu is shown; and how dark the screen is drawn, 0 where it is lit
/// through. The title is at rest where its menu shows on a screen lit through.
/// </summary>
public sealed record ShownTitle(IReadOnlyList<string> Choices, int Row, bool Offered, float Darkness)
{
    /// <summary>The title's choices, as the game's English words give them.</summary>
    public static readonly string Play = Words("title_menu_play"), Options = Words("title_menu_options"), Mods = Words("title_menu_mods"),
        Quit = Words("title_menu_quit");

    /// <summary>The choice the cursor is on.</summary>
    public string Chosen => Choices[Row];

    /// <summary>Whether the title is at rest: its menu shown, the screen lit through.</summary>
    public bool AtRest => Offered && Darkness == 0;

    /// <summary>Reads what <paramref name="title"/> shows.</summary>
    public static ShownTitle Of(TitleMode title)
    {
        MenuRows menu = ShownMenu.Live<MenuRows>(title).Single();
        Label[] names = [.. ShownMenu.Live<Label>(menu).Where(label => label.Name.ToString().StartsWith("Name", StringComparison.Ordinal))
            .OrderBy(label => int.Parse(label.Name.ToString()["Name".Length..]))];
        Node2D cursor = ShownMenu.Live<Node2D>(title).Single(node => node.Name == "Cursor");
        float y = cursor.GetGlobalTransformWithCanvas().Origin.Y;
        int row = Enumerable.Range(0, names.Length).MinBy(at => Math.Abs(names[at].GetGlobalRect().GetCenter().Y - y));
        float darkness = ShownMenu.Live<ScreenFade>(title).Single().Covering;
        return new ShownTitle([.. names.Select(name => name.Text)], row, menu.IsVisibleInTree() && cursor.IsVisibleInTree(), darkness);
    }

    /// <summary>The game's own words named <paramref name="name"/>, in English, as the stand-in assets give them.</summary>
    private static string Words(string name) => Rebirth.Shared.OwnWords.English[name];
}
