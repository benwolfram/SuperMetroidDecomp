namespace Engine.Core;

/// <summary>The Windows diagnostic readies nothing before its run: it reads the assets made for the game it is shipped beside.</summary>
public partial class GameLoop
{
    private partial void BeforeRun(GameDefinition definition, Action then) => then();
}
