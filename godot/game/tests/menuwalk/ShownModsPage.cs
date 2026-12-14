using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What the page of mods shows, read from what it draws, as the player reads it: the page, by its heading's words, none
/// while a preview fills the screen; the rows, by their names, and what each shows beside it; the row the cursor is on,
/// and whether that row is drawn, not scrolled out; the lines beneath the rows; a mod's details; and whether a preview
/// picture is shown; and, while words are asked for, what the box they are typed in holds, null while none is shown.
/// </summary>
public sealed record ShownModsPage(string? Page, IReadOnlyList<string> Rows, IReadOnlyList<string> Values, int Row, bool RowDrawn,
    IReadOnlyList<string> Lines, IReadOnlyList<string> Details, bool Preview, string? Typed)
{
    /// <summary>Where the rows end, above the lines beneath them.</summary>
    private const int RowsBottom = 184;

    /// <summary>The name of the row the cursor is on.</summary>
    public string RowName => Rows[Row];

    /// <summary>Reads what <paramref name="page"/> shows.</summary>
    public static ShownModsPage Of(ModsMode page)
    {
        Node2D cursor = Live<Node2D>(page).Single(node => node.Name == "Cursor");
        Label? heading = Live<Label>(page).SingleOrDefault(label => label.Name == "Words");
        bool preview = Live<TextureRect>(page).Any(picture => picture.Name == "Preview" && picture.IsVisibleInTree());
        // The lines written straight on the screen, top to bottom: a mod's details above where the rows end, and beneath
        // it what the row the cursor is on is, or what came of what was done.
        Label[] written = [.. Live<Label>(page).Where(label => label.GetParent() is Engine.Ui.ScreenLayer && label.Visible)
            .OrderBy(label => label.GetGlobalTransformWithCanvas().Origin.Y)];
        string[] Words(bool beneath) => [.. written.Where(label => label.GetGlobalTransformWithCanvas().Origin.Y >= RowsBottom == beneath).Select(label => label.Text)];
        string? typed = Live<LineEdit>(page).SingleOrDefault(box => box.IsVisibleInTree())?.Text;
        if (preview)
            return new ShownModsPage(heading?.Text, [], [], -1, false, Words(beneath: true), Words(beneath: false), preview, typed);

        MenuRows drawn = Live<MenuRows>(page).Single();
        (Label[] names, int row, bool rowDrawn) = Listed(drawn, cursor, RowsBottom);
        string[] values = [.. names.Select((_, at) => Live<Label>(drawn).SingleOrDefault(label => label.Name == $"Value{at + 1}")?.Text ?? "")];
        return new ShownModsPage(heading?.Text, [.. names.Select(name => name.Text)], values, row, rowDrawn, Words(beneath: true), Words(beneath: false), preview, typed);
    }

    /// <summary>
    /// The rows of the menu <paramref name="drawn"/>, top to bottom; the one <paramref name="cursor"/> stands beside; and
    /// whether that one is drawn, shown and wholly above <paramref name="bottom"/>, with the cursor shown beside it.
    /// </summary>
    private static (Label[] Names, int Row, bool RowDrawn) Listed(MenuRows drawn, Node2D cursor, float bottom)
    {
        Label[] names = [.. Live<Label>(drawn).Where(label => label.Name.ToString().StartsWith("Name", StringComparison.Ordinal))
            .OrderBy(label => int.Parse(label.Name.ToString()["Name".Length..]))];
        float y = cursor.GetGlobalTransformWithCanvas().Origin.Y;
        int row = Enumerable.Range(0, names.Length).MinBy(at => Math.Abs(names[at].GetGlobalRect().GetCenter().Y - y));
        Rect2 shown = names[row].GetGlobalRect();
        return (names, row, names[row].IsVisibleInTree() && cursor.IsVisibleInTree() && shown.Position.Y >= 0 && shown.End.Y <= bottom);
    }

    /// <summary>Every node of <paramref name="root"/>'s of <typeparamref name="T"/>, but those going, with all beneath them.</summary>
    public static IEnumerable<T> Live<T>(Node root) where T : Node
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
