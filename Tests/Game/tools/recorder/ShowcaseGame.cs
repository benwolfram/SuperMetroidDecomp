using Engine.Core;

namespace Game.Tools;

/// <summary>
/// The game as the recorder runs it for the showcase of the look's settings (<see cref="ShowcasePlay"/>): as switched
/// on, playing as the cartridge plays, with none of the tester's assists.
/// </summary>
public partial class ShowcaseGame : SuperMetroid
{
    /// <summary>It plays as the cartridge plays: with none of the tester's assists, whatever they last kept.</summary>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();
}
