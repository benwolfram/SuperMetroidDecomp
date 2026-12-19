using Engine.Tests;
using Game.Tests.Randomizer;

namespace Game.Tests;

/// <summary>
/// Runs the Randomizer mod's own checks (#5242), which are Luau as the mod is, kept beside it outside what is downloaded
/// (<c>Mods/randomizer/Tests</c>). Each file of them is run by the harness there (<c>tests/run.luau</c>), its every check
/// given what a job of the mod's is given (<see cref="Menus.ModeWorker"/>): the game's content with the mod laid over it,
/// and the world as authored. A check that fails fails here, every failure of the file told with its line.
/// </summary>
public sealed class RandomizerModChecks
{
    /// <summary>The logic carries what a player has spent along a way, there and back, as Map Rando's does (#5008).</summary>
    [Check]
    public void Traversal() => Run("traversal.luau");

    /// <summary>The difficulties, the world as authored, the doors between areas, the pool of maps and the escape, as the logic judges them.</summary>
    [Check]
    public void Logic() => Run("logic.luau");

    /// <summary>The worlds the randomizer makes: of items placed anew, of areas, of MAP, each finishable and laid as the game reads a layout.</summary>
    [Check]
    public void Worlds() => Run("worlds.luau");

    /// <summary>The objectives: what each choice gives, how the logic finishes a world by them, and how the layout holds them (#5068).</summary>
    [Check]
    public void Objectives() => Run("objectives.luau");

    /// <summary>The doors of a world of MAP: the colours dealt, the caps kept, and what stands at them, the grey ones their scenes hold among them (#4956, #5007).</summary>
    [Check]
    public void Doors() => Run("doors.luau");

    /// <summary>The page of features: the rooms are laid out anew only with the items placed anew (#5270).</summary>
    [Check]
    public void Page() => Run("page.luau");

    private static void Run(string file) => Expect.Equal("", string.Join("\n", RandomizerMod.RunChecks(file)), $"{file}: its checks");
}
