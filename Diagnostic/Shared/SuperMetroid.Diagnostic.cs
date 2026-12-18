using Engine.Core;

namespace Game;

/// <summary>
/// What the diagnostic shows around play (#4907): no title, but every set of the title's demos from the first, straight
/// through, those of a completed game too (<see cref="Menus.DemoReel"/>, <see cref="Menus.DemoSchedule.StraightThrough"/>),
/// until the last has played out. Nothing is pressed in it, so it is never paused, never begins a new game and never
/// sees Samus die; a mod that fails ends the run, which has no one to show it to.
/// </summary>
public partial class SuperMetroid
{
    /// <summary>It begins on the first demo.</summary>
    public override GameMode CreateFirstMode() => new Menus.DemoReel();

    /// <summary>A diagnostic run is over once the last of the title's demos has played out.</summary>
    public override bool HasDiagnosed(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Service<Menus.DemoSchedule>().HasShownAll;
    }

    /// <inheritdoc/>
    public override GameMode CreateModFailureMode(Engine.Content.ModFailure failure) =>
        throw new InvalidOperationException($"A mod failed in the diagnostic run: {failure}");

    /// <inheritdoc/>
    public override GameMode CreatePauseMode(PlayingMode playing, PauseAsker askedBy) =>
        throw new InvalidOperationException("A diagnostic run is never paused: nothing is pressed in it.");

    /// <inheritdoc/>
    public override GameMode CreateModeForNewGame(GameSession session) =>
        throw new InvalidOperationException("A diagnostic run never begins a new game: it plays the title's demos.");

    /// <inheritdoc/>
    public override GameMode CreateDeathMode(PlayingMode playing) =>
        throw new InvalidOperationException("Samus never dies in the title's demos, which a diagnostic run plays.");

    /// <summary>Its demos go straight through.</summary>
    private partial IEnumerable<ISessionService> ServicesAroundPlay() => [Menus.DemoSchedule.StraightThrough()];
}
