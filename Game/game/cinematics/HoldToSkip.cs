using Godot;

namespace Game.Cinematics;

/// <summary>
/// A cinematic's hold to skip (#3034): a small circle in the screen's lower right corner that fills while shoot or
/// start is held, and once it has been held for <see cref="HeldUpdates"/> updates says the cinematic is to be skipped.
/// Let go before then, the circle goes and the count begins again. Its cinematic says each update whether the hold goes
/// on, and how long it takes.
/// </summary>
public partial class HoldToSkip : Node2D
{
    /// <summary>How many updates in a row the hold takes to skip.</summary>
    public required int HeldUpdates { get; init; }

    /// <summary>Where the circle's middle is on the standard screen, and its size, in pixels.</summary>
    private static readonly Vector2 Middle = new(240, 208);

    private const float Radius = 6, Thickness = 2;

    private static readonly Color Track = new(1, 1, 1, 0.3f);
    private static readonly Color Fill = new(1, 1, 1);

    /// <summary>How many updates in a row the hold has gone on.</summary>
    public int Held { get; private set; }

    /// <summary>Takes one update, the hold going on or not, and returns whether it has lasted long enough to skip.</summary>
    public bool Step(bool holding)
    {
        Held = holding ? Held + 1 : 0;
        Visible = Held > 0;
        QueueRedraw();
        return Held >= HeldUpdates;
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (Held == 0)
            return;
        const float top = -Mathf.Pi / 2;
        DrawArc(Middle, Radius, 0, Mathf.Tau, 32, Track, Thickness);
        DrawArc(Middle, Radius, top, top + (Mathf.Tau * Held / HeldUpdates), 32, Fill, Thickness);
    }
}
