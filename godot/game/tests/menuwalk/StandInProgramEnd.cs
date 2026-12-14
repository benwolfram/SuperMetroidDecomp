using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>The program's end as a check's game has it: each ask is counted, and the program, the check's, goes on.</summary>
public sealed class StandInProgramEnd : Menus.ProgramEnd
{
    /// <summary>How many times the program has been asked to end.</summary>
    public int Asked { get; private set; }

    /// <inheritdoc/>
    public override void Ask(SceneTree tree) => Asked++;
}
