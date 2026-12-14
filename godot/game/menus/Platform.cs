using Engine.Core;

namespace Game.Menus;

/// <summary>
/// The machine the game runs on, as the options menu and the controls laid over play ask it: Android or Windows, its
/// window the player's to set, its renderer chosen in the game, and the renderer it is drawn with now. Godot answers
/// each. The game makes it for each session (<see cref="SuperMetroid.CreateServices"/>), so that a game made for a check
/// is any machine, and the rows a menu shows on another machine alone are walked on this one.
/// </summary>
public class Platform : ISessionService
{
    /// <summary>Whether the game runs on Android, which lays its controls over play on the touch screen.</summary>
    public virtual bool IsAndroid => Godot.OS.HasFeature("android");

    /// <summary>Whether the game runs on Windows, where a layout of the player's own is made for a controller Godot reads wrongly (#4753).</summary>
    public virtual bool IsWindows => Godot.OS.GetName() == "Windows";

    /// <summary>Whether the game's window is the player's to set (<see cref="GameLoop.WindowIsSettable"/>).</summary>
    public virtual bool WindowIsSettable => GameLoop.WindowIsSettable;

    /// <summary>Whether the renderer is chosen in the game (<see cref="Renderer.AreChosen"/>).</summary>
    public virtual bool RenderersChosen => Renderer.AreChosen;

    /// <summary>The renderer the game is drawn with now (<see cref="Renderer.Running"/>).</summary>
    public virtual Renderer RendererRunning => Renderer.Running;

    /// <summary>The renderers the game offers on this machine, as RENDERER steps through them (<see cref="Renderer.Offered"/>).</summary>
    public virtual IReadOnlyList<Renderer> RenderersOffered => Renderer.Offered;

    /// <summary>
    /// Whether <paramref name="chosen"/>, or the machine's own where none is, is other than the renderer the game started
    /// with, and so is drawn with from its next start (<see cref="Renderer.AwaitsStart"/>).
    /// </summary>
    public virtual bool RendererAwaitsStart(Renderer? chosen) => Renderer.AwaitsStart(chosen);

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
