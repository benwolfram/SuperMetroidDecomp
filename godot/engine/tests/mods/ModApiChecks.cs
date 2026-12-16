using Engine.Mods;
using Godot;

namespace Engine.Tests.Mods;

/// <summary>What the makers of mods read of what the game offers their code is as the game has it (#4979).</summary>
public sealed class ModApiChecks
{
    /// <summary>The documents of it are those the marks on the game's classes give: <c>tools/mod-api.ps1</c> writes them.</summary>
    [Check]
    public void TheDocumentsAreAsTheGameHasThem()
    {
        string folder = Path.GetFullPath(Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", "docs", "mod-api"));
        foreach ((string file, string text) in new[] { ("reference.md", ModApi.Reference), ("rebirth.d.luau", ModApi.LuauTypes), ("api.json", ModApi.Description) })
        {
            string held = File.ReadAllText(Path.Combine(folder, file)).Replace("\r\n", "\n", StringComparison.Ordinal);
            Expect.True(held == text, $"docs/mod-api/{file} is as the game has it: run tools/mod-api.ps1");
        }
    }
}
