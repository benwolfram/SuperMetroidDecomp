using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What the equipment page shows of her reserves, read from what it draws, as the player reads it: the figures of how
/// much they hold, and the bar of their tanks, left to right, each "full", "part" or "empty", and the cap after the
/// last (<see cref="StandInPauseMaps"/>); none of either where the page is not shown.
/// </summary>
public sealed record ShownReserves(string Figures, IReadOnlyList<string> Bar)
{
    /// <summary>The words each colour of the bar's pictures is read as.</summary>
    private static readonly (Color Colour, string Words)[] Tanks =
        [(StandInPauseMaps.Full, "full"), (StandInPauseMaps.Part, "part"), (StandInPauseMaps.Empty, "empty"), (StandInPauseMaps.Cap, "cap")];

    /// <inheritdoc/>
    public override string ToString() => $"reserves of {Figures}, the bar {string.Join(" ", Bar)}";

    /// <summary>Reads what <paramref name="mode"/>, the screen in control, shows of her reserves.</summary>
    public static ShownReserves Of(GameMode mode)
    {
        ArgumentNullException.ThrowIfNull(mode);
        if (Live<Node2D>(mode).FirstOrDefault(node => node.Name == "Equipment" && node.IsVisibleInTree()) is not { } page)
            return new ShownReserves("", []);
        // The figures are the page's own lines of letters, not those of the words of its pictures.
        string figures = string.Concat(page.GetChildren().OfType<PixelText>().Where(figure => !figure.IsQueuedForDeletion())
            .OrderBy(figure => figure.Position.X).Select(figure => figure.Text));
        string[] bar = [.. Live<Sprite2D>(page)
            .Where(sprite => sprite.Texture is not null)
            .Select(sprite => (sprite.Position.X, Words: Tanks.FirstOrDefault(tank => tank.Colour.IsEqualApprox(sprite.Texture.GetImage().GetPixel(0, 0))).Words))
            .Where(tank => tank.Words is not null)
            .OrderBy(tank => tank.X)
            .Select(tank => tank.Words!)];
        return new ShownReserves(figures, bar);
    }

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
