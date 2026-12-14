using Engine.Ui;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What the map of where a game was saved shows, read from what it draws, as the player reads it: whether the whole
/// screen shows the planet, or the area's own map; the names of the areas the planet shows; where the marker of the
/// place the game was saved at stands on the screen; and how dark the screen is, 0 lit to 1 black.
/// </summary>
public sealed record ShownSaveMap(bool Planet, bool AreaMap, IReadOnlyList<string> Names, Vector2 Marker, float Dark)
{
    /// <summary>The size of the screen, which the planet or the area's map fills once it has opened.</summary>
    private static readonly Vector2 Screen = new(256, 224);

    /// <summary>What the screen shows, in a word.</summary>
    public string Showing => Planet ? "the planet" : AreaMap ? "the area's map" : "neither the planet nor the area's map";

    /// <summary>Reads what <paramref name="screen"/> shows.</summary>
    public static ShownSaveMap Of(SaveMapMode screen)
    {
        Node layer = screen.GetNode("Screen");
        Control planet = layer.GetNode<Control>("AreaWindow"), area = layer.GetNode<Control>("RoomWindow");
        bool showsPlanet = Fills(planet) && !area.Visible, showsArea = Fills(area) && !planet.Visible;
        string[] names = [.. planet.GetNode("World").GetChildren().OfType<Sprite2D>()
            .Where(sprite => sprite.Name.ToString().StartsWith("Label", StringComparison.Ordinal))
            .SelectMany(label => label.GetNode(PlacedWords.WordsNode).GetChildren().OfType<PixelText>())
            .Select(words => words.Text)];
        Node2D marker = area.GetNode("AreaMap").GetNode("Marks").GetNode<Node2D>("Pulse");
        return new ShownSaveMap(showsPlanet, showsArea, names, marker.GlobalPosition, screen.GetNode<ScreenFade>("Fade").Covering);
    }

    private static bool Fills(Control window) => window.Visible && window.Position == Vector2.Zero && window.Size == Screen;
}
