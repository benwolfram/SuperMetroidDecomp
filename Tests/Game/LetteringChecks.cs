using Engine.Tests;
using Godot;

namespace Game.Tests;

/// <summary>Checks of the menus' lettering.</summary>
public sealed class LetteringChecks
{
    /// <summary>
    /// The menus' lettering falls back on the flags' font for the flags beside the languages' names (#4870). A label
    /// stands each line of words in the middle of the tallest line any of its fonts has, so a flags' font of taller lines
    /// put the large lettering's words half a pixel down, off the game's pixels, and a filter then lost a line of them
    /// (#5221): its lines stand no taller than the lettering's own.
    /// </summary>
    [Check]
    public void TheFlagsTheLetteringFallsBackOnStandNoTallerThanItsOwnLetters()
    {
        foreach (string lettering in new[] { "large", "small" })
        {
            var settings = GD.Load<LabelSettings>($"res://game/menus/lettering_{lettering}.tres");
            var font = (FontVariation)settings.Font;
            foreach (int size in Enumerable.Range(1, 4).Select(times => settings.FontSize * times))
                Expect.Equal($"{lettering} {size}: {font.BaseFont.GetHeight(size)}", $"{lettering} {size}: {font.GetHeight(size)}");
        }
    }
}
