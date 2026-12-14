using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What the options menu shows, read from what it draws, as the player reads it: the page, by its heading's words, or
/// on the pause screen's CONFIGURATION page the tab open; the rows, by their names, and which are dim; the row the
/// cursor is on, -1 while it is on the row of tabs; whether that row is drawn within the page, not scrolled out; and,
/// drawn as a list, whether every row shown stands on the screen clear of the heading and of every other row.
/// </summary>
public sealed record ShownMenu(string Page, IReadOnlyList<string> Rows, IReadOnlyList<bool> Dim, int Row, bool RowDrawn, bool RowsClear = true)
{
    /// <summary>Whether the cursor is on the row of tabs.</summary>
    public bool OnTabs => Row < 0;

    /// <summary>Reads what <paramref name="menu"/> shows.</summary>
    public static ShownMenu Of(OptionsMenuMode menu) =>
        Live<MenuRows>(menu).FirstOrDefault() is { } listed ? Listed(menu, listed) : OnPauseScreen(menu);

    /// <summary>Drawn as a list (<see cref="ListedOptionsLook"/>): the cursor's row is the one it stands beside.</summary>
    private static ShownMenu Listed(OptionsMenuMode menu, MenuRows drawn)
    {
        Label[] names = [.. Live<Label>(drawn).Where(label => label.Name.ToString().StartsWith("Name", StringComparison.Ordinal))
            .OrderBy(label => int.Parse(label.Name.ToString()["Name".Length..]))];
        Label heading = Live<Label>(menu).Single(label => label.Name == "Words");
        Node2D cursor = Live<Node2D>(menu).Single(node => node.Name == "Cursor");
        float y = cursor.GetGlobalTransformWithCanvas().Origin.Y;
        int row = Enumerable.Range(0, names.Length).MinBy(at => Math.Abs(MiddleOf(names[at]) - y));
        return new ShownMenu(heading.Text, [.. names.Select(name => name.Text)], [.. names.Select(name => name.Modulate != Colors.White)], row, Drawn(names, row), Clear(names, heading));
    }

    /// <summary>
    /// Drawn as a page of the pause screen (<see cref="PauseOptionsLook"/>): the cursor's row is the one with the bullet,
    /// and the page a tab is the tab open, under the CONFIGURATION heading.
    /// </summary>
    private static ShownMenu OnPauseScreen(OptionsMenuMode menu)
    {
        Color dim = new(StandInMenuAssets.PausePage.Label.Dim.Field);
        Control[] holders = [.. Live<Control>(menu).Where(node => node.Name.ToString().StartsWith("Row", StringComparison.Ordinal) && node.Name != "Rows")
            .OrderBy(node => int.Parse(node.Name.ToString()["Row".Length..]))];
        Label[] names = [.. holders.Select(holder => Live<Label>(holder).Single(label => label.Name == "Name"))];
        int row = Array.FindIndex(holders, holder => Live<Node>(holder).Any(part => part.Name == "Cursor"));
        Control clip = Live<Control>(menu).Single(node => node.Name == "Rows");
        bool drawn = row < 0 || Within(clip, names[row]);
        // The title's words stand straight on the screen's layer, which keeps them as the page is laid out again.
        string heading = Live<Label>(menu).Single(label => label.GetParent() is Engine.Ui.ScreenLayer).Text;
        if (heading == Rebirth.Shared.OwnWords.English["menu_configuration"])
            heading = Live<Label>(menu).Single(label => label.Name.ToString().StartsWith("TabWords", StringComparison.Ordinal) && label.LabelSettings.FontColor != dim).Text;
        return new ShownMenu(heading, [.. names.Select(name => name.Text)], [.. names.Select(name => name.LabelSettings.FontColor == dim)], row, drawn);
    }

    /// <summary>Whether the line of <paramref name="words"/> stands wholly within the height <paramref name="clip"/> shows of what it holds.</summary>
    private static bool Within(Control clip, Label words)
    {
        float top = clip.GetGlobalTransformWithCanvas().Origin.Y, at = words.GetGlobalTransformWithCanvas().Origin.Y;
        return at >= top && at + OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small) <= top + clip.Size.Y;
    }

    /// <summary>
    /// Whether the row <paramref name="row"/> of <paramref name="names"/> is shown, wholly on the screen, and clear of
    /// every other row shown: a row scrolled out, or laid over another, is not drawn as the player can read it.
    /// </summary>
    private static bool Drawn(Label[] names, int row)
    {
        Rect2 at = names[row].GetGlobalRect();
        return names[row].IsVisibleInTree() && at.Position.Y >= 0 && at.End.Y <= OptionsMenuLook.ScreenHeight
            && !names.Where((other, index) => index != row && other.IsVisibleInTree()).Any(other => other.GetGlobalRect().Intersects(at));
    }

    /// <summary>Whether every row of <paramref name="names"/> shown stands wholly on the screen, clear of <paramref name="heading"/> and of every other row shown.</summary>
    private static bool Clear(Label[] names, Label heading)
    {
        Rect2[] shown = [.. names.Where(name => name.IsVisibleInTree()).Select(name => name.GetGlobalRect())];
        Rect2 above = heading.GetGlobalRect();
        return shown.All(at => at.Position.Y >= 0 && at.End.Y <= OptionsMenuLook.ScreenHeight && !at.Intersects(above))
            && !shown.Where((at, index) => shown.Skip(index + 1).Any(other => other.Intersects(at))).Any();
    }

    private static float MiddleOf(Label label) => label.GetGlobalRect().GetCenter().Y;

    /// <summary>Every node of <paramref name="root"/>'s of <typeparamref name="T"/>, but those going, with all beneath them.</summary>
    internal static IEnumerable<T> Live<T>(Node root) where T : Node
    {
        foreach (Node child in root.GetChildren())
        {
            if (child.IsQueuedForDeletion())
                continue;
            if (child is T found)
                yield return found;
            foreach (T deeper in Live<T>(child))
                yield return deeper;
        }
    }
}
