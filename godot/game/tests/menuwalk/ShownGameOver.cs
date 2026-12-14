using Engine.Ui;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What the game over screen shows, read from what it draws, as the player reads it: the answers on its page, top to
/// bottom; the answer the cursor stands beside; and how dark the screen is, 0 lit to 1 black.
/// </summary>
public sealed record ShownGameOver(IReadOnlyList<string> Answers, string Pointed, float Dark)
{
    /// <summary>Reads what <paramref name="screen"/> shows.</summary>
    public static ShownGameOver Of(GameOverMode screen)
    {
        Node layer = screen.GetNode("Screen");
        PixelText[] answers = [.. layer.GetNode("Page").GetNode(PlacedWords.WordsNode).GetChildren().OfType<PixelText>().OrderBy(words => words.Position.Y)];
        // The cursor is the picture that stands in the cursor's column, the larva and its egg standing elsewhere.
        Node2D cursor = layer.GetChildren().OfType<CinematicSprite>().Single(sprite => (int)sprite.GlobalPosition.X == StandInContinueAssets.CursorYes.X);
        PixelText pointed = answers.MinBy(words => Math.Abs(words.GlobalPosition.Y - cursor.GlobalPosition.Y))
            ?? throw new InvalidOperationException("The game over screen shows no answers.");
        return new ShownGameOver([.. answers.Select(words => words.Text)], pointed.Text, screen.GetNode<ScreenFade>("Fade").Covering);
    }
}
