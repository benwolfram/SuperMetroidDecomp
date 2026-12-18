using Engine.Tests;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The HUD's counts: VARIA's max ammo display (#3031) widens a two-digit count to three from a hundred. Off the strip
/// its pictures are copies of their own. On the visor the HUD sits further in from the display's edges, inside its rim.
/// </summary>
public sealed class HudChecks
{
    [Check]
    public void MaxAmmoCountsWidenToThreeDigitsFromAHundred()
    {
        Expect.Equal(2, Hud.DigitsShown(0, 2, 3));
        Expect.Equal(2, Hud.DigitsShown(99, 2, 3));
        Expect.Equal(3, Hud.DigitsShown(100, 2, 3));
        Expect.Equal(3, Hud.DigitsShown(230, 3, 3));
        Expect.Equal(3, Hud.DigitsShown(1000, 2, 3));
    }

    /// <summary>Every picture of the strip's that the HUD draws has its copy for where there is no strip.</summary>
    [Check]
    public void EveryPictureOfTheStripsHasItsCopyOffIt()
    {
        Engine.Content.ContentLibrary content = Engine.Content.ContentLibrary.ForProject();
        HudStylesData styles = Hud.StylesOf(content);
        Expect.True(styles.Pictures.Count > 0, "there are copies");
        foreach ((string strip, string copy) in styles.Pictures)
            Expect.Equal(content.LoadTexture(strip).GetSize() + new Vector2(2, 2), content.LoadTexture(copy).GetSize(), $"{copy} is {strip} with an edge");
    }

    /// <summary>VISOR lays the HUD further in from the display's edges than FLOATING; FLOATING and CLASSIC keep to where they were.</summary>
    [Check]
    public void TheVisorLaysTheHudInsideItsRim()
    {
        HudStylesData styles = Hud.StylesOf(Engine.Content.ContentLibrary.ForProject());
        Expect.True(Hud.EdgeInsetOf(Game.Settings.PlayerSettings.VisorHud, styles) > 0, "VISOR's HUD is inset");
        Expect.Equal(0, Hud.EdgeInsetOf(Game.Settings.PlayerSettings.FloatingHud, styles));
        Expect.Equal(0, Hud.EdgeInsetOf(Game.Settings.PlayerSettings.ClassicHud, styles));
    }
}
