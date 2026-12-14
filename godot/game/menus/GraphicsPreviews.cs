using Engine.Core;

namespace Game.Menus;

/// <summary>
/// Makes the picture of the game the options menu's Graphics page shows at home, a new one each time the options are
/// come to from the title: as the game makes it, play of the Landing Site (<see cref="GraphicsPreview"/>); a game hosted
/// another way may make another in its place.
/// </summary>
/// <param name="make">Makes a picture.</param>
public sealed class GraphicsPreviews(Func<IGraphicsPreview> make) : ISessionService
{
    private readonly Func<IGraphicsPreview> _make = make ?? throw new ArgumentNullException(nameof(make));

    /// <summary>A new picture, for the options come to now.</summary>
    public IGraphicsPreview Make() => _make();

    /// <inheritdoc/>
    public void BeginAgain()
    {
    }

    /// <inheritdoc/>
    public void Step(GameSession session)
    {
    }

    /// <inheritdoc/>
    public bool WantsToTakeOver => false;

    /// <inheritdoc/>
    public GameMode? TakesOver(PlayingMode playing) => null;
}
