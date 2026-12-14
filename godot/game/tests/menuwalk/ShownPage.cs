using Engine.Core;
using Engine.Ui;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What a page a new game opens on shows, the page of difficulties or of the randomizer, read from what it draws, as the
/// player reads it: its heading's words; its rows top to bottom, each by its name and, where it has one, what it is set
/// to; the row the cursor stands beside; and the lines beneath the rows, which say what that row is.
/// </summary>
public sealed record ShownPage(string Heading, IReadOnlyList<string> Rows, int Row, string Said)
{
    /// <summary>The words of the row the cursor is on.</summary>
    public string OnRow => Rows[Row];

    /// <summary>Reads what <paramref name="page"/> shows.</summary>
    public static ShownPage Of(GameMode page)
    {
        Node rows = ShownCartridgePage.Live<Node>(page).Single(node => node.Name == "Rows");
        Label[] names = [.. Numbered(rows, "Name")];
        Label?[] values = [.. Enumerable.Range(0, names.Length).Select(row => ShownCartridgePage.Live<Label>(rows).SingleOrDefault(label => label.Name == $"Value{row + 1}"))];
        Label heading = ShownCartridgePage.Live<Label>(page).Single(label => label.Name == "Words");
        Node2D cursor = ShownCartridgePage.Live<Node2D>(page).Single(node => node.Name == "Cursor");
        float y = cursor.GetGlobalTransformWithCanvas().Origin.Y;
        int row = Enumerable.Range(0, names.Length).MinBy(at => Math.Abs(names[at].GetGlobalRect().GetCenter().Y - y));

        // The lines beneath the rows stand straight on the screen's layer, apart from the heading and the rows.
        string said = string.Join("\n", ShownCartridgePage.Live<Label>(page).Where(label => label.GetParent() is ScreenLayer)
            .OrderBy(label => label.GetGlobalRect().Position.Y).Select(label => label.Text.Trim()));
        string Row(int at) => values[at] is { Text.Length: > 0 } value ? $"{names[at].Text.Trim()} {value.Text.Trim()}" : names[at].Text.Trim();
        return new ShownPage(heading.Text, [.. Enumerable.Range(0, names.Length).Select(Row)], row, said);
    }

    /// <summary>The labels under <paramref name="rows"/> named <paramref name="name"/> and a number, in the order of their numbers.</summary>
    private static IEnumerable<Label> Numbered(Node rows, string name) =>
        ShownCartridgePage.Live<Label>(rows).Where(label => label.Name.ToString().StartsWith(name, StringComparison.Ordinal))
            .OrderBy(label => int.Parse(label.Name.ToString()[name.Length..], System.Globalization.CultureInfo.InvariantCulture));

    /// <inheritdoc/>
    public override string ToString() => $"{Heading} [{string.Join(", ", Rows.Select((row, at) => at == Row ? $">{row}" : row))}]";
}
