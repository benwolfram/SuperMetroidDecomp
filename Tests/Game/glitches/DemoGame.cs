using Engine.Core;

namespace Game.Tests.Glitches;

/// <summary>The game as a check of the title's demos begins it: the game's own definition, with one of the demos shown at once and none of the tester's assists.</summary>
public partial class DemoGame : SuperMetroid
{
    private string _demo = "";

    /// <summary>The definition <paramref name="game"/>, everything it was given kept, with the demo in the file <paramref name="demo"/> shown first.</summary>
    public static DemoGame Of(GameDefinition game, string demo)
    {
        DemoGame shown = GameHosting.Of<DemoGame>(game);
        shown._demo = demo;
        return shown;
    }

    /// <inheritdoc/>
    public override GameMode CreateFirstMode() => Menus.AttractDemoMode.Of(Engine.Content.ContentLibrary.ForProject(), _demo);

    /// <inheritdoc/>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();
}
