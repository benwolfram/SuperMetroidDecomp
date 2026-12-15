using System;
using System.Collections.Generic;
using Engine.Tests;
using Game.Menus;
using Godot;

namespace Game.Tests;

/// <summary>The title's lit entrance: what shows on each of its updates, its sounds, and what of the lab it lights and shuts out.</summary>
public sealed class TitleEntranceChecks
{
    /// <summary>The update a second of the entrance falls on.</summary>
    private static int At(double seconds) => (int)Math.Round(seconds * TitleEntrance.UpdatesPerSecond);

    [Check]
    public void ItBeginsInTheDarkWithNothingShown()
    {
        TitleEntranceLook first = TitleEntrance.At(0);
        Expect.Equal(0f, first.Larva);
        Expect.Equal(0f, first.Glow);
        Expect.Equal(0f, first.Ambient);
        Expect.Equal(0f, first.Lamp);
        Expect.Equal(0f, first.Screen0 + first.Screen1);
        Expect.Equal(0f, first.LogoShown);
        Expect.Equal(0f, first.RebirthShown);
        Expect.Equal(0f, first.Prompt + first.Copyright + first.Corners + first.Update);
    }

    [Check]
    public void TheLarvaComesUpFirstThenTheLampsThenTheScreens()
    {
        Expect.Equal(0f, TitleEntrance.At(At(TitleEntrance.LarvaRises)).Larva);
        Expect.True(TitleEntrance.At(At(1)).Tank > 0.5f);
        Expect.True(TitleEntrance.At(At(TitleEntrance.LarvaRises + 1.2)).Larva > 0.5f);
        Expect.True(TitleEntrance.At(At(TitleEntrance.LarvaRises + 1.2)).Glow > 0);
        Expect.Equal(0f, TitleEntrance.At(At(3.1)).Lamp);
        Expect.True(TitleEntrance.At(At(3.6)).Lamp > 0);
        Expect.Equal(0f, TitleEntrance.At(At(3.9)).Screen0);
        Expect.True(TitleEntrance.At(At(4.6)).Screen0 > 0);
        Expect.True(TitleEntrance.At(At(4.6)).Screen1 > 0);
    }

    [Check]
    public void TheLogoOpensAtFiveAndAHalfSecondsAndRebirthStrikesAtSevenAndAHalf()
    {
        Expect.Equal(0f, TitleEntrance.At(At(5.55)).LogoShown);
        Expect.True(TitleEntrance.At(At(5.7)).LogoShown > 0);
        Expect.True(TitleEntrance.At(At(5.8)).LogoOpen is > 0 and < 1);
        Expect.True(TitleEntrance.At(At(5.9)).LogoBright > 1);
        Expect.Equal(0f, TitleEntrance.At(At(7.35)).RebirthShown);
        Expect.True(TitleEntrance.At(At(7.5)).RebirthShown > 0);
    }

    [Check]
    public void UnderTheThemeRebirthAndWhatFollowsItComeInOnTheThemesBeat()
    {
        const double Beat = TitleEntrance.RebirthOnTheBeat;
        Expect.Equal(0f, TitleEntrance.At(At(Beat - 0.05), onTheme: true).RebirthShown);
        Expect.True(TitleEntrance.At(At(Beat + 0.1), onTheme: true).RebirthShown > 0);
        Expect.Equal(0f, TitleEntrance.At(At(Beat + 0.85), onTheme: true).Prompt);
        Expect.True(TitleEntrance.At(At(Beat + 1.0), onTheme: true).Prompt > 0);

        // The logo comes in when it does without the theme, on the theme's first bar.
        Expect.Equal(TitleEntrance.At(At(5.7)).LogoShown, TitleEntrance.At(At(5.7), onTheme: true).LogoShown);
    }

    [Check]
    public void UnderTheThemeTheLogoOpensInABeatAndHasCooledBeforeRebirth()
    {
        // Open in a beat, where without the theme it is still opening.
        Expect.True(TitleEntrance.At(At(5.6 + TitleEntrance.LogoOpensOnTheBeat), onTheme: true).LogoOpen >= 0.999f);
        Expect.True(TitleEntrance.At(At(5.6 + TitleEntrance.LogoOpensOnTheBeat)).LogoOpen < 0.9f);
        // Half open a third of the way into the beat: it bursts rather than eases.
        Expect.True(TitleEntrance.At(At(5.6 + TitleEntrance.LogoOpensOnTheBeat / 3), onTheme: true).LogoOpen > 0.6f);
        // Cooled to its own colours as REBIRTH strikes.
        Expect.True(TitleEntrance.At(At(TitleEntrance.RebirthOnTheBeat), onTheme: true).LogoBright < 1.01f);
    }

    [Check]
    public void ThePromptThenTheCopyrightThenTheCornerThenUpdateComeInAfterRebirth()
    {
        Expect.Equal(0f, TitleEntrance.At(At(TitleEntrance.RebirthAt + 0.85)).Prompt);
        TitleEntranceLook prompt = TitleEntrance.At(At(TitleEntrance.RebirthAt + 1.0));
        Expect.True(prompt.Prompt > 0);
        Expect.True(prompt.PromptDown > 0);
        Expect.Equal(0f, prompt.Copyright);
        Expect.True(TitleEntrance.At(At(TitleEntrance.RebirthAt + 1.2)).Copyright > 0);
        Expect.Equal(0f, TitleEntrance.At(At(TitleEntrance.RebirthAt + 1.2)).Corners);
        Expect.True(TitleEntrance.At(At(TitleEntrance.RebirthAt + 1.3)).Corners > 0);
        Expect.Equal(0f, TitleEntrance.At(At(TitleEntrance.RebirthAt + 1.28)).Update);
        Expect.True(TitleEntrance.At(At(TitleEntrance.RebirthAt + 1.4)).Update > 0);
    }

    [Check]
    public void AtItsEndEverythingShowsWholeAtItsOwnColoursAndItsLightsGoOnMoving()
    {
        TitleEntranceLook end = TitleEntrance.At(TitleEntrance.Updates);
        Expect.Equal(1f, end.LogoShown);
        Expect.Equal(1f, end.LogoOpen);
        Expect.Equal(1f, end.LogoBright);
        Expect.Equal(1f, end.RebirthShown);
        Expect.Equal(1f, end.RebirthBright);
        Expect.Equal(1f, end.Prompt);
        Expect.Equal(0f, end.PromptDown);
        Expect.Equal(1f, end.Copyright);
        Expect.Equal(1f, end.Corners);
        Expect.Equal(1f, end.Update);
        Expect.True(end.Ambient is > 0 and <= 0.1f);
        TitleEntranceLook later = TitleEntrance.At(TitleEntrance.Updates + 20);
        Expect.True(later.Time > end.Time);
        Expect.True(later.Glow != end.Glow);
        Expect.Equal(end.Prompt, later.Prompt);
    }

    [Check]
    public void ItGoesByTheUpdateAloneTheSameLookEachTime()
    {
        Expect.Equal(TitleEntrance.At(321), TitleEntrance.At(321));
        Expect.Throws<ArgumentOutOfRangeException>(() => TitleEntrance.At(-1));
    }

    /// <summary>A dark picture of the lab 320 by 224, its corner at the lab's own, with what <paramref name="paint"/> puts in it.</summary>
    private static byte[] Lab(Action<Action<int, int, int, int, int, int, int>> paint)
    {
        const int Width = 320, Height = 224;
        byte[] rgba = new byte[Width * Height * 4];
        for (int at = 3; at < rgba.Length; at += 4)
            rgba[at] = 255;
        paint((x0, y0, x1, y1, r, g, b) =>
        {
            for (int y = y0; y < y1; y++)
            {
                for (int x = x0; x < x1; x++)
                    (rgba[(y * Width + x) * 4], rgba[(y * Width + x) * 4 + 1], rgba[(y * Width + x) * 4 + 2]) = ((byte)r, (byte)g, (byte)b);
            }
        });
        return rgba;
    }

    [Check]
    public void TheScreensGlassAndLampsAreFoundByTheirColoursWhereTheyStand()
    {
        byte[] rgba = Lab(paint =>
        {
            paint(95, 148, 110, 160, 120, 230, 40);
            paint(150, 120, 156, 124, 220, 90, 30);
            paint(20, 20, 30, 30, 120, 230, 40);
        });
        (byte[] parts, _) = LitLab.Of(rgba, 320, 224, LitLab.Left, 0);
        byte Part(int x, int y, int channel) => parts[(y * 320 + x) * 4 + channel];
        Expect.Equal((byte)255, Part(100, 150, 0));
        Expect.Equal((byte)0, Part(100, 150, 1));
        Expect.Equal((byte)255, Part(152, 121, 1));
        Expect.Equal((byte)0, Part(152, 121, 0));
        // The same green away from where the screens stand is no glass.
        Expect.Equal((byte)0, Part(25, 25, 0));
    }

    [Check]
    public void TheWritingOnAScreensGlassIsAPartOfItsOwnSoItGoesDarkWithTheGlass()
    {
        byte[] rgba = Lab(paint =>
        {
            paint(95, 148, 110, 160, 120, 230, 40);
            paint(100, 152, 104, 154, 220, 235, 200);
            paint(112, 152, 116, 154, 220, 235, 200);
        });
        (byte[] parts, _) = LitLab.Of(rgba, 320, 224, LitLab.Left, 0);
        byte Part(int x, int y, int channel) => parts[(y * 320 + x) * 4 + channel];
        Expect.Equal(LitLab.Writing, Part(101, 153, 0));
        Expect.Equal((byte)255, Part(101, 153, 2));
        // The same pale beside the glass, not inside it, is no writing.
        Expect.Equal((byte)0, Part(113, 153, 0));
    }

    [Check]
    public void AScreensCaseShutsOutTheLarvasLightBehindIt()
    {
        byte[] rgba = Lab(paint => paint(108, 135, 118, 160, 100, 100, 100));
        (byte[] parts, byte[] light) = LitLab.Of(rgba, 320, 224, LitLab.Left, 0);
        byte Larva(int x, int y) => light[(y * 320 + x) * 4];
        Expect.Equal((byte)255, parts[(145 * 320 + 112) * 4 + 2]);
        Expect.True(Larva(140, 145) > 200);
        Expect.True(Larva(95, 145) < 50);
        // Nothing stands between the larva and a point the other way.
        Expect.True(Larva(200, 145) > 200);
    }

    [Check]
    public void TheShaftFallsFromHighOnTheLeftOntoTheCapsulePastTheColumn()
    {
        // From above the lab and well left of the column, so it crosses the open room as it falls.
        Expect.True(LitLab.Shaft.Y < 0);
        Expect.True(LitLab.Shaft.X < LitLab.Larva.X - 80);
        byte[] rgba = Lab(paint => paint(130, 0, 190, 200, 90, 90, 110));
        (_, byte[] light) = LitLab.Of(rgba, 320, 224, LitLab.Left, 0);
        byte Reaches(int x, int y, int source) => light[(y * 320 + x) * 4 + source];
        // The column stands in its way nowhere: not on the capsule, nor beside the column below.
        Expect.True(Reaches(160, 100, 3) > 200);
        Expect.True(Reaches(200, 150, 3) > 200);
        // The larva's light passes it.
        Expect.True(Reaches(200, 145, 0) > 200);
    }

    [Check]
    public void TheWallsStripsAreLitOutPastTheWidestDisplaysEdges()
    {
        // They fade in all at once, not swept out from the column: dark before, whole and lit before the logo opens.
        Expect.True(TitleEntrance.At(At(4.9)).Neon == 0);
        Expect.True(TitleEntrance.At(At(5.1)).NeonReach >= 427);
        Expect.True(TitleEntrance.At(At(5.1)).Neon < TitleEntrance.At(At(5.4)).Neon);
        Expect.True(TitleEntrance.At(At(5.4)).Neon >= 0.55f * 0.99f);
        // A display 32 by 9 at its smallest whole scale shows 853 pixels across, 427 either side of the column.
        Expect.True(TitleEntrance.At(TitleEntrance.Updates).NeonReach >= 427);
    }

    [Check]
    public void TheTitleComeBackToAtItsRestShowsTheLabLitAtOnceWithoutTheEntrance()
    {
        Expect.Equal(TitleLighting.LitAtOnce, TitleEntrance.LightingOf(TitleMode.Beginning.AtRest, lightingOn: true, heldToCartridge: false));
        Expect.Equal(TitleLighting.ByEntrance, TitleEntrance.LightingOf(TitleMode.Beginning.Afresh, lightingOn: true, heldToCartridge: false));
        Expect.Equal(TitleLighting.ByEntrance, TitleEntrance.LightingOf(TitleMode.Beginning.AfterDemos, lightingOn: true, heldToCartridge: false));
    }

    [Check]
    public void WithTheLightingOffOrPlayHeldToTheCartridgesTheTitleShowsUnlitHoweverItBegins()
    {
        foreach (TitleMode.Beginning beginning in Enum.GetValues<TitleMode.Beginning>())
        {
            Expect.Equal(TitleLighting.Unlit, TitleEntrance.LightingOf(beginning, lightingOn: false, heldToCartridge: false));
            Expect.Equal(TitleLighting.Unlit, TitleEntrance.LightingOf(beginning, lightingOn: true, heldToCartridge: true));
        }
    }

    [Check]
    public void TheOpeningsScenesLastUntilTheEntranceBeginsWhereTheThemesCutOfItDoes()
    {
        const int Cards = 400;
        int scenes = Enumerable.Range(0, TitleCloseUps.Count).Sum(scene => TitleCloseUps.LastingOf(scene, Cards));
        Expect.Equal(TitleCloseUps.EntranceOnTheTheme, Cards + scenes);
        Expect.True(Math.Abs(TitleCloseUps.EntranceOnTheTheme / (double)TitleEntrance.UpdatesPerSecond - 19.59) < 0.02);
        // Cards long enough to leave the last scene too little still give it its shortest.
        Expect.Equal(TitleCloseUps.ShortestLast, TitleCloseUps.LastingOf(TitleCloseUps.Count - 1, 1100));
    }

    [Check]
    public void TheTankComesFirstAShapeInItThatStirsOnceNearItsEnd()
    {
        int first = TitleCloseUps.LastingOf(0, 400);
        TitleEntranceLook tank = TitleCloseUps.At(0, first / 2, first, 0).Look;
        Expect.True(tank.Tank > 0.5f && tank.Shape > 0.5f);
        Expect.True(tank.Glow < 0.05f);
        Expect.True(Enumerable.Range(first - 100, 60).Any(update => TitleCloseUps.At(0, update, first, 0).Look.Glow > 0.3f));
        // The tank's own light is not taken away as the larva comes up, only once the lamps are lit.
        Expect.True(TitleEntrance.At(At(TitleEntrance.LarvaRises + 1.0)).Tank >= TitleEntrance.At(At(1)).Tank);
    }

    [Check]
    public void TheCapsuleVentsThenPoursSlowlyItsColdCreepingOutAndRisingOffTheDead()
    {
        // Nothing before the vent; a short burst as it vents, then a thin trickle, thickening slowly, stopping.
        Expect.Equal(0, Puffs(-0.1).Count);
        Expect.True(TitleFog.Strength(0.3, 8) > 2 * TitleFog.Strength(1.0, 8));
        Expect.True(TitleFog.Strength(1.0, 8) < 0.3);
        Expect.True(TitleFog.Strength(5, 8) > 0.85);
        Expect.Equal(0.0, TitleFog.Strength(8, 8));
        // It is slow: a second after the vent it has not left the capsule's base, and by the end of the monitors' scene
        // it lies over the dead.
        Expect.True(Gas(1, 244, 204) < 0.02 && Gas(1, 76, 204) < 0.02);
        Expect.True(Gas(9, 244, 200) > 0.5);
        // The dead's scene opens with them under it; warming, it drifts apart around them, gone from them by the scene's
        // middle so they lie uncovered for the rest of it, and lies on either side of them to its end.
        double opens = 10.4, middle = 12.5, ends = 15;
        Expect.True(Gas(opens, 244, 200) > 0.3);
        Expect.True(Gas(middle, 244, 200) < 0.6 * Gas(opens, 244, 200));
        Expect.True(Gas(ends, 244, 200) < 0.2 * Gas(9, 244, 200));
        Expect.True(Gas(ends, 300, 182) > 0.25 && Gas(ends, 185, 182) > 0.1);
        // It lies a little thicker in the monitors' scene.
        int monitors = TitleCloseUps.LastingOf(1, 400);
        Expect.True(TitleCloseUps.At(1, monitors / 2, monitors, 300).Look.FogThick > 1.1f);
        Expect.Equal(1f, TitleCloseUps.At(0, 10, 300, 10).Look.FogThick);
        // The larva cries as it comes up, while it is still coming into sight.
        Expect.True(TitleEntrance.At(TitleEntrance.CryUpdate).Larva is > 0 and < 1);
        Expect.True(TitleEntrance.At(100).FogThick < 0.6f);
        // The capsule lights only the cold about its foot, in the entrance and the opening alike.
        Expect.True(TitleEntrance.At(0).FogNear is > 0 and < 80);
        Expect.Equal(TitleEntrance.EntranceFogNear, TitleCloseUps.At(0, 10, 300, 10).Look.FogNear);
        // The capsule's inside is held to the same faint light in every scene and in the entrance until the larva
        // comes up, gone dark as each scene fades out with its shape.
        for (int scene = 0; scene < TitleCloseUps.Count; scene++)
        {
            int lasting = TitleCloseUps.LastingOf(scene, 400);
            Expect.Equal(1f, TitleCloseUps.At(scene, lasting / 2, lasting, 300).Look.JarDark);
            Expect.True(TitleCloseUps.At(scene, lasting - 1, lasting, 300).Look.Shape < 0.05f);
        }
        Expect.Equal(1f, TitleEntrance.At(60).JarDark);
        // The tank is lit alike in every scene and the entrance before the lab lights.
        for (int scene = 0; scene < TitleCloseUps.Count; scene++)
        {
            int lasting = TitleCloseUps.LastingOf(scene, 400);
            Expect.True(Math.Abs(TitleEntrance.At(60).Tank - TitleCloseUps.At(scene, lasting / 2, lasting, 300).Look.Tank) < 1e-4);
        }
        Expect.Equal(0f, TitleEntrance.At((int)((TitleEntrance.LarvaRises + 1.3) * TitleEntrance.UpdatesPerSecond)).JarDark);
        // The scenes and the entrance keep its clock: the opening's from its first scene, the cards between too.
        int dead = TitleCloseUps.LastingOf(2, 400);
        Expect.True(Math.Abs(700.0 / TitleEntrance.UpdatesPerSecond - TitleCloseUps.VentsAt - TitleCloseUps.At(2, 0, dead, 700).Look.FogSince) < 1e-4);
        // The entrance's lies there already as it begins, settled, seen as the lights come up.
        Expect.True(TitleEntrance.At(0).FogSince > TitleFog.Lasts);
        Expect.True(Math.Abs(TitleEntrance.At(At(1)).FogSince - TitleEntrance.At(0).FogSince - 1) < 1e-3);
        Expect.True(Puffs(1000, double.PositiveInfinity).Count is > 0 and <= TitleFog.Most);
        // Under the logo it lies still: it churns less, and rises less off the floor.
        Expect.True(TitleEntrance.At(TitleEntrance.Updates).FogStir < 0.5f);
        Expect.Equal(1f, TitleCloseUps.At(2, 0, dead, 700).Look.FogStir);
        var still = new Vector4[TitleFog.Most];
        var stirred = new Vector4[TitleFog.Most];
        var thick = new float[TitleFog.Most];
        int stillCount = TitleFog.Puffs(30, double.PositiveInfinity, still, thick, TitleEntrance.EntranceFogStir);
        int stirredCount = TitleFog.Puffs(30, double.PositiveInfinity, stirred, thick);
        Expect.True(still.Take(stillCount).Average(puff => puff.Y) > stirred.Take(stirredCount).Average(puff => puff.Y) + 5);

        // The dead's scene finds it low, as the monitors' left it and as the entrance finds it, and it lifts only as they
        // are shown.
        TitleEntranceLook deadBegins = TitleCloseUps.At(2, 0, dead, 700).Look, deadEnds = TitleCloseUps.At(2, dead, dead, 700).Look;
        Expect.True(TitleCloseUps.At(1, 0, 190, 400).Look.FogLift < 0.4f);
        Expect.True(deadBegins.FogLift < 0.4f);
        Expect.True(deadEnds.FogLift > deadBegins.FogLift + 0.2f && deadEnds.FogLift < 1);
        // Not as one: halfway through its lift, some puffs have lifted far more of their share than others.
        var half = new Vector4[TitleFog.Most];
        var none = new Vector4[TitleFog.Most];
        int halfCount = TitleFog.Puffs(12, TitleCloseUps.PourStops, half, thick, 1, 0.4);
        TitleFog.Puffs(12, TitleCloseUps.PourStops, none, thick, 1, 0);
        var lifted = Enumerable.Range(0, halfCount).Select(i => none[i].Y - half[i].Y).Where(dy => dy > 0.5).ToList();
        Expect.True(lifted.Max() > 3 * lifted.Min());
        double MeanY(double since, double lift)
        {
            var at = new Vector4[TitleFog.Most];
            int count = TitleFog.Puffs(since, TitleCloseUps.PourStops, at, thick, 1, lift);
            return at.Take(count).Average(puff => puff.Y);
        }

        Expect.True(MeanY(10.4, deadBegins.FogLift) > MeanY(10.4, 1) + 3);
    }

    private static List<(Vector4 At, float Thick)> Puffs(double since, double stops = TitleCloseUps.PourStops)
    {
        var at = new Vector4[TitleFog.Most];
        var thick = new float[TitleFog.Most];
        int count = TitleFog.Puffs(since, stops, at, thick);
        return Enumerable.Range(0, count).Select(i => (at[i], thick[i])).ToList();
    }

    /// <summary>How much of the capsule's cold lies at (<paramref name="x"/>, <paramref name="y"/>) <paramref name="since"/> seconds after the vent, as its look sums it.</summary>
    private static double Gas(double since, double x, double y) => Puffs(since).Sum(puff =>
        puff.Thick * Math.Exp(-(Math.Pow((x - puff.At.X) / puff.At.Z, 2) + Math.Pow((y - puff.At.Y) / puff.At.W, 2))));

    [Check]
    public void EachSceneComesOutOfTheDarkAndGoesBackIntoIt()
    {
        for (int scene = 0; scene < TitleCloseUps.Count; scene++)
        {
            int lasting = TitleCloseUps.LastingOf(scene, 400);
            TitleEntranceLook first = TitleCloseUps.At(scene, 0, lasting, 0).Look, last = TitleCloseUps.At(scene, lasting - 1, lasting, 0).Look;
            // A scene may open under fog already lying (the dead do), but nothing lights it yet.
            Expect.True(first.Glow + first.Beam + first.FogLight + first.Tank + first.Ambient < 0.05f);
            Expect.True(last.Glow + last.Beam + last.FogLight + last.Tank + last.Ambient < 0.05f);
            TitleEntranceLook middle = TitleCloseUps.At(scene, lasting / 2, lasting, 0).Look;
            Expect.True(middle.Glow + middle.Beam + middle.Screen1 + middle.Tank + middle.Ambient > 0.1f);
            Expect.True(last.Screen0 + last.Screen1 < 0.05f);
            // No lamp nor strip is lit before the entrance, and the larva is kept for it: at most its dark shape is seen.
            Expect.Equal(0f, middle.Lamp + middle.Neon);
            Expect.True(Enumerable.Range(0, lasting).All(update => TitleCloseUps.At(scene, update, lasting, 0).Look.Larva == 0));
        }
    }

    [Check]
    public void TheLarvaShowingBoomsOnTheBeatAsItsGlowShowsWithTheThemeDippedUnderItAndItsCryAfter()
    {
        // The boom lands on the theme's beat, 2.53 s in, the larva just showing; the swell and dark tones lead into it.
        Expect.Equal(153, TitleEntrance.RevealHitUpdate);
        Expect.True(TitleEntrance.At(TitleEntrance.RevealHitUpdate).Larva is > 0 and < 0.75f);
        Expect.True(TitleEntrance.RevealDarkUpdate < TitleEntrance.RevealSwellUpdate && TitleEntrance.RevealSwellUpdate < TitleEntrance.RevealHitUpdate);
        Expect.True(TitleEntrance.CryUpdate > TitleEntrance.RevealHitUpdate + 20);
        // The theme plays at its gain, dips to half from the swell through the cry, and comes back after.
        Expect.Equal(TitleEntrance.ThemeGain, TitleEntrance.ThemeGainAt(1));
        Expect.Equal(TitleEntrance.ThemeGain, TitleEntrance.ThemeGainAt(TitleEntrance.RevealSwellUpdate));
        Expect.Equal(TitleEntrance.ThemeGain / 2, TitleEntrance.ThemeGainAt(TitleEntrance.RevealHitUpdate));
        Expect.Equal(TitleEntrance.ThemeGain / 2, TitleEntrance.ThemeGainAt(TitleEntrance.CryUpdate + 40));
        Expect.Equal(TitleEntrance.ThemeGain, TitleEntrance.ThemeGainAt(TitleEntrance.LogoSoundUpdate));
        for (int update = 1; update < TitleEntrance.Updates; update++)
            Expect.True(Math.Abs(TitleEntrance.ThemeGainAt(update) - TitleEntrance.ThemeGainAt(update - 1)) <= 0.05f);
    }

    [Check]
    public void EachMonitorIsHeardAsItFirstStuttersOnAndAsItDies()
    {
        int lasting = TitleCloseUps.LastingOf(1, 400);
        Expect.Equal(0f, TitleCloseUps.At(1, TitleCloseUps.MonitorsBuzzUpdate - 1, lasting, 0).Look.Screen1);
        Expect.True(TitleCloseUps.At(1, TitleCloseUps.MonitorsBuzzUpdate, lasting, 0).Look.Screen1 > 0);
        Expect.Equal(0f, TitleCloseUps.At(1, TitleCloseUps.LeftMonitorBuzzUpdate - 1, lasting, 0).Look.Screen0);
        Expect.True(TitleCloseUps.At(1, TitleCloseUps.LeftMonitorBuzzUpdate, lasting, 0).Look.Screen0 > 0);
        // And each is heard dying as it first goes dark at the scene's end.
        Expect.True(TitleCloseUps.At(1, TitleCloseUps.LeftMonitorDiesUpdate - 1, lasting, 0).Look.Screen0 > 0);
        Expect.Equal(0f, TitleCloseUps.At(1, TitleCloseUps.LeftMonitorDiesUpdate, lasting, 0).Look.Screen0);
        Expect.True(TitleCloseUps.At(1, TitleCloseUps.RightMonitorDiesUpdate - 1, lasting, 0).Look.Screen1 > 0);
        Expect.Equal(0f, TitleCloseUps.At(1, TitleCloseUps.RightMonitorDiesUpdate, lasting, 0).Look.Screen1);
    }

    [Check]
    public void AtRestUnderTheThemeTheLarvaHeavesOnEachBarAndNotBetween()
    {
        // Ten seconds in, past the heave's fade in, on a bar's first beat and half way to the next.
        double onBar = TitleEntrance.ThemeFirstBar + 4 * TitleEntrance.ThemeBar, between = onBar + TitleEntrance.ThemeBar / 2;
        float GlowAt(double music) => TitleEntrance.At(600, onTheme: true, music: music).Glow;
        Expect.True(GlowAt(onBar) > GlowAt(between) + 0.05f);
    }

    [Check]
    public void TheThemesClockGoesRoundItsLoop()
    {
        Expect.True(Math.Abs(TitleEntrance.ThemeAfterUpdate(1) - (1 + 1.0 / 60)) < 1e-9);
        double wrapped = TitleEntrance.ThemeAfterUpdate(TitleEntrance.ThemeLoopEnd - 0.001);
        Expect.True(wrapped >= TitleEntrance.ThemeLoopBegin && wrapped < TitleEntrance.ThemeLoopBegin + 0.02);
        Expect.True(Math.Abs(TitleEntrance.BarsAt(TitleEntrance.ThemeFirstBar + 3 * TitleEntrance.ThemeBar) - 3) < 1e-9);
    }

    [Check]
    public void AtRestSomethingHappensBeforeTheDemosThenEveryTwentyToFortySecondsAndEachIsHeardAsItStarts()
    {
        var starts = new List<int>();
        var kinds = new HashSet<RestEventKind>();
        for (int update = 0; update < 60 * 60 * 10; update++)
        {
            if (TitleEntrance.RestEventStartingOn(update) is { } kind)
            {
                starts.Add(update);
                kinds.Add(kind);
            }
        }

        Expect.True(starts.Count >= 15);
        // The first comes before the demos take over, 15 seconds into the rest.
        Expect.True(starts[0] >= 60 * (TitleEntrance.RestEventsFrom + 5) - 1 && starts[0] <= 60 * (TitleEntrance.RestEventsFrom + 11) + 1);
        for (int i = 1; i < starts.Count; i++)
        {
            int gap = starts[i] - starts[i - 1];
            Expect.True(gap >= 20 * 60 - 1 && gap <= 40 * 60 + 1);
        }

        Expect.Equal(3, kinds.Count);
    }

    [Check]
    public void LeavingTheTitlePowersTheLabDownToDark()
    {
        TitleEntranceLook lit = TitleEntrance.At(900, onTheme: true, music: 40);
        TitleEntranceLook start = TitleEntrance.PoweredDown(lit, 0), end = TitleEntrance.PoweredDown(lit, TitleEntrance.PowerDownUpdates);
        Expect.True(start.Screen0 + start.Lamp > 0.5f);
        Expect.Equal(0f, end.Screen0 + end.Screen1 + end.Lamp + end.Glow + end.Beam + end.Neon);
        // The larva is last to go out.
        TitleEntranceLook midway = TitleEntrance.PoweredDown(lit, 25);
        Expect.Equal(0f, midway.Screen0 + midway.Lamp);
        Expect.True(midway.Glow > 0.05f);
    }

    [Check]
    public void UnderTheThemePressStartBlinksOnEachHalfBar()
    {
        Expect.Equal(1f, TitleRestLook.PromptOnTheBeat(4.1));
        Expect.Equal(0f, TitleRestLook.PromptOnTheBeat(4.45));
        Expect.Equal(1f, TitleRestLook.PromptOnTheBeat(4.55));
    }

    [Check]
    public void TheCardsWordsFlickerNowAndThenButMostlyShowWhole()
    {
        int whole = 0;
        for (int update = 0; update < 600; update++)
            whole += TitleMode.CardFlicker(update) == 1 ? 1 : 0;
        Expect.True(whole > 450 && whole < 600);
    }

    [Check]
    public void RebirthIsStampedOntoTheLogoAndKnocksItAsItLands()
    {
        foreach (bool onTheme in new[] { false, true })
        {
            double at = onTheme ? TitleEntrance.RebirthOnTheBeat : TitleEntrance.RebirthAt;
            // It starts bigger than itself and drops to its own size, nothing knocked yet.
            Expect.True(TitleEntrance.RebirthStrikeAt(at, onTheme).Scale > 1.15f);
            Expect.Equal(default(Godot.Vector2I), TitleEntrance.RebirthStrikeAt(at + 0.06, onTheme).Knock);
            // Landing knocks it down, then it shakes out and is still within half a second.
            Expect.Equal(1f, TitleEntrance.RebirthStrikeAt(at + 0.13, onTheme).Scale);
            Expect.True(TitleEntrance.RebirthStrikeAt(at + 0.13, onTheme).Knock.Y > 0);
            Expect.Equal(default(Godot.Vector2I), TitleEntrance.RebirthStrikeAt(at + 0.5, onTheme).Knock);
            Expect.Equal(1f, TitleEntrance.RebirthStrikeAt(at + 0.5, onTheme).Scale);
        }
    }

    [Check]
    public void WithMotionReducedRebirthLandsStillAndNoScreenGlitches()
    {
        for (double t = TitleEntrance.RebirthAt - 0.1; t < TitleEntrance.RebirthOnTheBeat + 0.6; t += 1.0 / 60)
            Expect.Equal((1f, default(Godot.Vector2I)), TitleEntrance.RebirthStrikeAt(t, onTheme: false, still: true));

        // Across the first rest events, a screen lit before stays lit, steady, where without it one glitches.
        bool glitched = false;
        for (int update = TitleEntrance.Updates; update < TitleEntrance.Updates + 60 * 1200; update++)
        {
            TitleEntranceLook moving = TitleEntrance.At(update), still = TitleEntrance.At(update, still: true);
            glitched |= moving.Screen0 == 0 || moving.Screen1 == 0;
            Expect.True(still.Screen0 > 0 && still.Screen1 > 0);
        }

        Expect.True(glitched);
    }
}
