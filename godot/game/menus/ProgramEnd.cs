using Engine.Core;
using Godot;

namespace Game.Menus;

/// <summary>
/// How the program ends where the player asks it to, by the title's QUIT: Godot's tree quits. The game makes it for
/// each session (<see cref="SuperMetroid.CreateServices"/>), so that a game made for a check notes the ask and goes on,
/// the check's program not ended with it.
/// </summary>
public class ProgramEnd : ISessionService
{
    /// <summary>Ends the program that <paramref name="tree"/> is the tree of.</summary>
    public virtual void Ask(SceneTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        tree.Quit();
    }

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
