using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>The menus' planet, moved clear of their rows on a wide display.</summary>
public sealed class LeaningBackgroundChecks
{
    [Check]
    public void ThePlanetStandsWhereTheCartridgeHasItOnTheStandardScreen()
    {
        Expect.Equal(0, LeaningBackground.LeanOf(0));
        Expect.Equal(0, LeaningBackground.LeanOf(-4));
    }

    [Check]
    public void ThePlanetMovesRightAsTheDisplayWidensAndStaysOnIt()
    {
        // 16:10, then 16:9 (the AYN Thor's and most monitors'), then ultrawide, at the standard screen's height.
        Expect.Equal(102, LeaningBackground.LeanOf(51));
        Expect.Equal(142, LeaningBackground.LeanOf(71));
        int ultrawide = LeaningBackground.LeanOf(170);
        Expect.True(ultrawide < 2 * 170);
        Expect.True(170 + ultrawide <= 256 + 170 - 8);
    }
}
