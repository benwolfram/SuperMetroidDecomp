using Engine.Ui;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What a screen drawn as the cartridge's shows, the choice of saved game or the cartridge's options, read from what it
/// draws, as the player reads it: the page, by the words at its top; its rows top to bottom, each by its words, and with
/// what is laid on its line, a saved game's ENERGY or NO DATA or a setting's ON or OFF; and the row the cursor stands
/// beside, -1 while no cursor is shown.
/// </summary>
public sealed record ShownCartridgePage(string Page, IReadOnlyList<string> Rows, int Row)
{
    /// <summary>The words of the row the cursor is on, or none.</summary>
    public string? OnRow => Row >= 0 ? Rows[Row] : null;

    /// <summary>Reads what <paramref name="screen"/> shows, the choice of saved game or the cartridge's options.</summary>
    public static ShownCartridgePage Of(Engine.Core.GameMode screen)
    {
        string laidOver = screen is FileSelectMode ? "Fields" : "LaidOver";
        Node page = Live<Node>(screen).Single(node => node.Name == "Page");
        PixelText[] words = [.. Live<PixelText>(page).OrderBy(Y)];
        PixelText[] fields = [.. Live<PixelText>(Live<Node>(screen).Single(node => node.Name == laidOver)).OrderBy(words => words.GetGlobalTransformWithCanvas().Origin.X)];
        PixelText[] rows = words[1..];
        string Row(PixelText row) => fields.FirstOrDefault(field => Y(field) == Y(row) && field.Text.Length > 1) is { } laid ? $"{row.Text}: {laid.Text}" : row.Text;

        Node2D cursor = Live<Node2D>(screen).Single(node => node.Name == "Cursor");
        int on = !cursor.Visible || rows.Length == 0 ? -1
            : Enumerable.Range(0, rows.Length).MinBy(at => Math.Abs(Y(rows[at]) - cursor.GetGlobalTransformWithCanvas().Origin.Y));
        return new ShownCartridgePage(words[0].Text, [.. rows.Select(Row)], on);
    }

    private static float Y(CanvasItem item) => item.GetGlobalTransformWithCanvas().Origin.Y;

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

    /// <inheritdoc/>
    public override string ToString() => $"{Page} [{string.Join(", ", Rows.Select((row, at) => at == Row ? $">{row}" : row))}]";
}
