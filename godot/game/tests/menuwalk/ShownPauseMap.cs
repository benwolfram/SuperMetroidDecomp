using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What the pause screen's map page shows, read from what it draws, as the player reads it: the name of the area its
/// frame shows (<see cref="StandInPauseMaps"/>), the areas whose pictures its cells are drawn from, where on the screen
/// the corner of the map lies, the ways its arrows show it can be moved, and whether the sign of where Samus is shows.
/// </summary>
public sealed record ShownPauseMap(string? Name, IReadOnlyList<string> Drawn, Vector2 Corner, IReadOnlyList<string> Arrows, bool Here)
{
    /// <summary>The size of a cell of the map, as the stand-in pause data has it.</summary>
    private const int Cell = 8;

    /// <inheritdoc/>
    public override string ToString() =>
        $"the map named {Name ?? "nothing"}, drawn from {(Drawn.Count == 0 ? "nothing" : string.Join(", ", Drawn))}, its corner at {Corner}, "
        + $"the arrows {(Arrows.Count == 0 ? "none" : string.Join(", ", Arrows))}, {(Here ? "" : "no ")}sign of where Samus is";

    /// <summary>Reads what <paramref name="mode"/>, the screen in control, shows of the map: nothing but the name where it shows none.</summary>
    public static ShownPauseMap Of(GameMode mode)
    {
        ArgumentNullException.ThrowIfNull(mode);
        string[] names = [.. Live<PixelText>(mode)
            .Where(words => words.IsVisibleInTree() && words.Name.ToString().StartsWith(StandInPauseMaps.NamePrefix, StringComparison.Ordinal))
            .Select(words => words.Text)];
        string? name = names.Length == 1 ? names[0] : names.Length == 0 ? null : string.Join(" and ", names);
        string[] arrows = [.. Live<Sprite2D>(mode)
            .Where(arrow => arrow.IsVisibleInTree() && arrow.Name.ToString().StartsWith("Arrow", StringComparison.Ordinal))
            .Select(arrow => arrow.Name.ToString()["Arrow".Length..]).Order(StringComparer.Ordinal)];
        bool here = Live<CinematicSprite>(mode).Any(sign => sign.Name == "Here" && sign.IsVisibleInTree());
        if (Live<ScrollingMap>(mode).FirstOrDefault(map => map.IsVisibleInTree()) is not { } shown)
            return new ShownPauseMap(name, [], Vector2.Zero, arrows, here);

        // The cells are drawn from the window's first cell on, wherever the view lies: the map's own corner lies as many
        // cells before it.
        MapView cells = shown.GetNode<MapView>("Opening/Cells");
        Vector2 corner = cells.GetGlobalTransformWithCanvas().Origin - (Vector2)((cells.Centre - cells.Window / 2) * Cell);
        string[] drawn = [.. cells.CellsDrawn().Select(cell => AreaOf(cell.Sheet.Sheet)).Distinct().Order(StringComparer.Ordinal)];
        return new ShownPauseMap(name, drawn, corner, arrows, here);
    }

    /// <summary>The area whose picture <paramref name="sheet"/> is.</summary>
    private static string AreaOf(string sheet) =>
        StandInPauseMaps.Switched.FirstOrDefault(area => StandInPauseMaps.SheetOf(area) == sheet) ?? sheet;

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
