using Engine.Core;
using Engine.Ui;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What the pause screen shows, read from what it draws, as the player reads it: the page, "map", "equipment" or
/// "options" (its CONFIGURATION page), or "play" once it has been left; the pages the left and the right of the bar name,
/// which L and R turn to; and on the equipment page the words of every line shown and of the one the selector is on.
/// </summary>
public sealed record ShownPause(string Page, string? Left, string? Right, IReadOnlyList<string> Lines, string? Selected)
{
    /// <summary>The page each button of the bar names, by its words.</summary>
    private static readonly Dictionary<string, string> Named = new(StringComparer.Ordinal)
    {
        ["MAP"] = "map", ["SAMUS"] = "equipment", ["CONFIG"] = "options",
    };

    /// <inheritdoc/>
    public override string ToString() =>
        $"the {Page} page, the bar naming {Left ?? "nothing"} and {Right ?? "nothing"}, the lines {string.Join(", ", Lines)}, the selector on {Selected ?? "none"}";

    /// <summary>Reads what <paramref name="mode"/>, the screen in control, shows.</summary>
    public static ShownPause Of(GameMode mode)
    {
        ArgumentNullException.ThrowIfNull(mode);
        if (mode is PlayingMode)
            return new ShownPause("play", null, null, [], null);
        (string? left, string? right) = BarOf(mode);
        if (mode is OptionsMenuMode)
            return new ShownPause("options", left, right, [], null);
        if (mode is not PauseScreen)
            return new ShownPause(mode.GetType().Name, left, right, [], null);

        bool map = Live<ScrollingMap>(mode).Any(shown => shown.IsVisibleInTree());
        Node2D? equipment = Live<Node2D>(mode).FirstOrDefault(node => node.Name == "Equipment" && node.IsVisibleInTree());
        if (equipment is null)
            return new ShownPause(map ? "map" : "dark", left, right, [], null);
        if (map)
            return new ShownPause("map and equipment", left, right, [], null);

        PixelText[] lines = [.. Live<PixelText>(equipment).Where(line => line.Name.ToString().StartsWith(StandInPauseAssets.LinePrefix, StringComparison.Ordinal))];
        string? selected = null;
        if (Live<Sprite2D>(equipment).FirstOrDefault(sprite => sprite.Name == "Selector" && sprite.Visible) is { } selector && lines.Length > 0)
        {
            Vector2 at = selector.GetGlobalTransformWithCanvas().Origin;
            selected = lines.MinBy(line => line.GetGlobalTransformWithCanvas().Origin.DistanceSquaredTo(at))!.Text;
        }

        return new ShownPause("equipment", left, right, [.. lines.Select(line => line.Text)], selected);
    }

    /// <summary>The pages the bar's left and right name, read from the words on its buttons, left to right; none where it shows none.</summary>
    private static (string? Left, string? Right) BarOf(Node mode)
    {
        string[] named = [.. Live<Control>(mode)
            .Where(words => words.IsVisibleInTree() && Text(words) is { } text && Named.ContainsKey(text))
            .OrderBy(words => words.GetGlobalTransformWithCanvas().Origin.X)
            .Select(words => Named[Text(words)!])];
        return named.Length == 2 ? (named[0], named[1]) : (null, null);
    }

    /// <summary>The words <paramref name="words"/> writes: a line of pixel letters, or a label but one of the lines of those.</summary>
    private static string? Text(Control words) => words switch
    {
        PixelText pixels => pixels.Text,
        Label label when label.GetParent() is not PixelText => label.Text,
        _ => null,
    };

    /// <summary>Every node of <paramref name="root"/>'s of <typeparamref name="T"/>, but those going, with all beneath them.</summary>
    private static IEnumerable<T> Live<T>(Node root) where T : Node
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
