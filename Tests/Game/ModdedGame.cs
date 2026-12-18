using Engine.Core;

namespace Game.Tests;

/// <summary>The game begun in the mode a check of a mod makes, with none of the tester's assists, whatever they last kept.</summary>
public partial class ModdedGame : SuperMetroid
{
    private Func<GameMode>? _first;

    /// <summary>The project's game, begun in the mode <paramref name="first"/> makes.</summary>
    public static ModdedGame Of(Func<GameMode> first)
    {
        ModdedGame game = GameHosting.Of<ModdedGame>(ProjectDefinition.Loaded);
        game._first = first;
        return game;
    }

    /// <inheritdoc/>
    public override GameMode CreateFirstMode() => _first?.Invoke() ?? base.CreateFirstMode();

    /// <inheritdoc/>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();
}
