using Engine.Core;

namespace Game.Tools;

/// <summary>
/// The game as the recorder runs it to record the ending by itself (<see cref="EndingPlay"/>): it begins on the ending,
/// the game cleared in an hour with every item and the animals saved, and plays as the cartridge plays, with none of the
/// tester's assists.
/// </summary>
public partial class EndingGame : SuperMetroid, Tests.Movies.IPlaysMovie
{
    /// <inheritdoc/>
    public bool PlaysMovie => true;

    /// <summary>It begins on the ending.</summary>
    public override GameMode CreateFirstMode() =>
        new Cinematics.Ending { ClearTime = TimeSpan.FromHours(1), ItemsFound = 100, AnimalsEscaped = true };

    /// <summary>It plays as the cartridge plays: with none of the tester's assists, whatever they last kept.</summary>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();
}
