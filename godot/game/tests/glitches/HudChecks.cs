using Engine.Tests;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The HUD's counts: VARIA's max ammo display (#3031) widens a two-digit count to three from a hundred. Off the strip
/// its pictures lose the strip's black.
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

    [Check]
    public void OffTheStripAPictureLosesItsBlackAndKeepsItsColours()
    {
        Image image = Image.CreateEmpty(3, 1, false, Image.Format.Rgba8);
        image.SetPixel(0, 0, Colors.Black);
        image.SetPixel(1, 0, new Color(0.03f, 0.01f, 0.01f));
        image.SetPixel(2, 0, new Color(0.3f, 0.2f, 0.4f));
        Image shown = Hud.WithoutBlack(ImageTexture.CreateFromImage(image)).GetImage();
        Expect.Equal(0f, shown.GetPixel(0, 0).A);
        Expect.Equal(0f, shown.GetPixel(1, 0).A);
        Expect.Equal(1f, shown.GetPixel(2, 0).A);
        Expect.True(Mathf.IsEqualApprox(0.4f, shown.GetPixel(2, 0).B, 0.01f));
    }
}
