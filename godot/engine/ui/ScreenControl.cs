using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A control on the screen (#4627): a place over play that the pointer presses, a click or a tap, for the update it is
/// pressed in, pressing the intents it stands for. What is shown over play lays them out (<see cref="GameHud"/>), and play is
/// played with what they press (<see cref="GameHud.WithControlsHeld"/>). It reads no device.
/// </summary>
public abstract partial class ScreenControl : Control
{
    /// <summary>A control the pointer and the fingers reach through, Godot's own handling of them left aside.</summary>
    protected ScreenControl() => MouseFilter = MouseFilterEnum.Ignore;

    /// <summary>
    /// The intents pressed, for the update, by the pointer pressed at <paramref name="at"/>, in this control's own
    /// coordinates.
    /// </summary>
    public abstract IReadOnlySet<GameAction> PressedBy(Vector2 at);
}

/// <summary>A control the pointer presses anywhere in its rectangle, pressing its actions: a part of the HUD (#4627).</summary>
public partial class AreaControl : ScreenControl
{
    /// <summary>The actions it presses.</summary>
    public IReadOnlySet<GameAction> Presses { get; init; } = new HashSet<GameAction>();

    /// <inheritdoc/>
    public override IReadOnlySet<GameAction> PressedBy(Vector2 at) => new Rect2(Vector2.Zero, Size).HasPoint(at) ? Presses : new HashSet<GameAction>();
}
