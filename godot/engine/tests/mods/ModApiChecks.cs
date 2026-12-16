using Engine.Mods;
using Godot;

namespace Engine.Tests.Mods;

/// <summary>What the makers of mods read of what the game offers their code is as the game has it (#4979).</summary>
public sealed class ModApiChecks
{
    /// <summary>The documents of it are those the marks on the game's classes give: the build writes them (#5074).</summary>
    [Check]
    public void TheDocumentsAreAsTheGameHasThem()
    {
        string folder = Path.GetFullPath(Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", "docs", "mod-api"));
        Expect.Equal(string.Join(" ", ModApi.Documents().Keys.Order(StringComparer.Ordinal)), string.Join(" ", Directory.GetFiles(folder).Select(Path.GetFileName).Order(StringComparer.Ordinal)));
        foreach ((string file, string text) in ModApi.Documents())
        {
            string held = File.ReadAllText(Path.Combine(folder, file)).Replace("\r\n", "\n", StringComparison.Ordinal);
            Expect.Equal("", string.Join(" ", LinksToNowhere(file, text)));
            Expect.True(held == text, $"docs/mod-api/{file} is as the game has it, which the build writes");
        }
    }

    /// <summary>The links of the page <paramref name="file"/> to other pages of the reference, or places in them, that there are not.</summary>
    private static IEnumerable<string> LinksToNowhere(string file, string text)
    {
        Dictionary<string, string> pages = ModApi.Documents();
        foreach (System.Text.RegularExpressions.Match link in System.Text.RegularExpressions.Regex.Matches(text, @"\]\((?!\.\.|http)([\w.]*)(?:#([\w-]+))?\)"))
        {
            string page = link.Groups[1].Length == 0 ? file : link.Groups[1].Value, place = link.Groups[2].Value;
            if (!pages.TryGetValue(page, out string? led) || (place.Length > 0 && !led.Split('\n').Any(line => line.StartsWith('#') && line.TrimStart('#', ' ').ToLowerInvariant().Replace(' ', '-') == place)))
                yield return link.Value;
        }
    }
}
