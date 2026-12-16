using Engine.Ui;
using Godot;

namespace Engine.Tests.Ui;

/// <summary>Checks of how the visor's glass powers on, types its lines and shuts.</summary>
public sealed class VisorGlassChecks
{
    private static readonly float[] NoLines = [];

    private static readonly Rect2[] Lines = [new(0, 0, 120, 8), new(0, 10, 175, 6), new(0, 18, 175, 1), new(0, 21, 60, 6)];

    [Check]
    public void TheLinesAreTypedTopToBottom()
    {
        for (float t = 0; t < 1.5f; t += 1 / 60f)
        {
            float[] typed = VisorGlass.At(t, null, Lines).Typed;
            for (int line = 1; line < Lines.Length; line++)
                Expect.True(typed[line] <= typed[line - 1], $"at {t:0.00}s line {line} is typed no further than the one above it");
        }
    }

    [Check]
    public void NothingIsTypedAtFirstAndEverythingIsTypedOnceSettled()
    {
        Expect.True(VisorGlass.At(0, null, Lines).Typed.All(typed => typed == 0), "nothing typed at first");
        Expect.True(VisorGlass.At(2, null, Lines).Typed.All(typed => typed == 1), "everything typed after two seconds");
    }

    [Check]
    public void TheGlassIsShutWithinTheClosingTime()
    {
        GlassState open = VisorGlass.At(3, 0, Lines);
        Expect.True(open.Shown && open.Open > 0.9f, "the band is still open as closing starts");
        GlassState shut = VisorGlass.At(3, VisorGlass.ClosingSeconds, Lines);
        Expect.True(!shut.Shown, "shut by the end of the closing time");
        Expect.True(shut.Open <= 0.02f + 1e-4f, $"folded to a line: open {shut.Open}");
        Expect.True(shut.Presence <= 1e-4f, $"the room is no longer dimmed: presence {shut.Presence}");
    }

    [Check]
    public void TheFocusPullIsFocusSized()
    {
        GlassState pulled = VisorGlass.At(0.1f, null, Lines);
        Expect.True(pulled.Blur > 0 && pulled.Blur <= 0.02f * VisorGlass.Focus, $"blur {pulled.Blur} is within the focus amount");
        Expect.True(pulled.Scale > 1 && pulled.Scale <= 1 + 0.16f * VisorGlass.Focus, $"scale {pulled.Scale} is within the focus amount");
        GlassState settled = VisorGlass.At(2, null, Lines);
        Expect.Equal(0f, settled.Blur);
    }

    [Check]
    public void ThePickupJoltDiesAway()
    {
        Expect.Equal(Vector2.Zero, VisorGlass.At(2, null, Lines).Jolt);
        Expect.True(VisorGlass.At(0.05f, null, Lines).Jolt != Vector2.Zero, "jolted just after the pickup");
    }

    [Check]
    public void TheBandHoldsStillOnceOpen()
    {
        GlassState settled = VisorGlass.At(VisorGlass.SettledSeconds, null, Lines);
        foreach (float t in new[] { 2f, 5f, 60f })
        {
            GlassState later = VisorGlass.At(t, null, Lines);
            Expect.Equal(settled with { Typed = NoLines, Breath = 0, Rim = 0, Roll = 0, Grain = 0, Letters = default }, later with { Typed = NoLines, Breath = 0, Rim = 0, Roll = 0, Grain = 0, Letters = default });
            Expect.True(settled.Typed.SequenceEqual(later.Typed), $"the lines are as typed at {t}s");
        }
    }

    [Check]
    public void OnceOpenTheLightAboutTheWordsBreathesAndALightRunsTheEdges()
    {
        var life = Enumerable.Range(0, 60 * 30).Select(frame => VisorGlass.At(VisorGlass.SettledSeconds + frame / 60f, null, Lines)).ToList();
        Expect.True(life.All(state => state.Gain == life[0].Gain), "the words' own light never changes");
        Expect.True(life.All(state => state.Breath is >= 0 and <= 1), "the breath stays between nought and one");
        Expect.True(life.Max(state => state.Breath) > 0.99f && life.Min(state => state.Breath) < 0.01f, "the breath goes all the way in and out");
        float steepest = life.Zip(life.Skip(1)).Max(pair => Math.Abs(pair.Second.Breath - pair.First.Breath));
        Expect.True(steepest < 0.02f, $"the breath is slow, never a flicker: {steepest} a frame at most");
        int runs = life.Zip(life.Skip(1)).Count(pair => pair.First.Rim == -1 && pair.Second.Rim > -1);
        Expect.True(runs is >= 4 and <= 8, $"a light runs the edges now and then: {runs} in thirty seconds");
        Expect.Equal((0f, -1f), (VisorGlass.At(0.5f, null, Lines).Breath, VisorGlass.At(0.5f, null, Lines).Rim));
        float rolled = life.Zip(life.Skip(1)).Max(pair => Math.Abs(pair.Second.Roll - pair.First.Roll) is var step && step > 0.5f ? 0 : Math.Abs(pair.Second.Roll - pair.First.Roll));
        Expect.True(rolled is > 0 and < 0.01f, $"the bar behind the words rolls slowly: {rolled} of the band a frame at most");
        Expect.True(life.Select(state => state.Grain).Distinct().Count() > 300, "the grain changes");
    }

    [Check]
    public void NoLetterSparksUntilTheBandIsOpen()
    {
        for (float t = 0; t < VisorGlass.SettledSeconds; t += 1 / 60f)
        {
            Sparks sparks = VisorGlass.At(t, null, Lines).Letters;
            Expect.True(sparks.Glow == 0 && sparks.FlareGlow == 0 && sparks.Fading == 0, $"nothing sparks at {t:0.00}s");
        }

        Expect.True(VisorGlass.At(VisorGlass.SettledSeconds + 0.1f, null, Lines).Letters.Glow > 0, "the letters spark once open");
    }

    [Check]
    public void ASparkSwellsAndFadesRatherThanPopping()
    {
        var sparks = Enumerable.Range(0, 60 * 10).Select(frame => VisorGlass.SparksAt(VisorGlass.SettledSeconds + frame / 60f)).ToList();
        foreach ((Sparks before, Sparks after) in sparks.Zip(sparks.Skip(1)))
        {
            if (after.Turn != before.Turn)
                Expect.True(before.Glow < 0.25f && after.Glow < 0.25f, $"a turn of sparks ends and begins dim: {before.Glow} then {after.Glow}");
            if (after.Flare != before.Flare)
                Expect.True(Math.Abs(after.Fading - before.FlareGlow) < 0.02f, $"a letter flaring goes on fading into the next turn: {before.FlareGlow} then {after.Fading}");
            else
                Expect.True(after.FlareGlow <= before.FlareGlow && after.Fading <= before.Fading, "a flare only fades within its turn");
        }

        Expect.True(sparks.Max(spark => spark.Glow) > 0.8f * VisorGlass.SparkGain, "a spark reaches its height");
        Expect.True(sparks.All(spark => spark.Fading < 0.2f * VisorGlass.FlareGain), "a flare is mostly gone a turn later");
    }

    [Check]
    public void TheLightHoldsAsItWasWhenTheClosingBegins()
    {
        foreach (float opened in new[] { 2f, 3.25f, 7.875f })
        {
            GlassState open = VisorGlass.At(opened, null, Lines), closing = VisorGlass.At(opened + 0.125f, 0.125f, Lines);
            Expect.Equal((open.Breath, open.Rim, open.Roll, open.Grain, open.Letters), (closing.Breath, closing.Rim, closing.Roll, closing.Grain, closing.Letters));
        }
    }

    [Check]
    public void TheGlassShaderCompiles() => Expect.True(new Shader { Code = VisorGlass.Code }.GetShaderUniformList().Count > 0, "the visor's glass shader compiles");

    [Check]
    public void OverlappingPiecesShareALine()
    {
        List<Rect2> rows = VisorBand.Rows([new(0, 10, 20, 6), new(0, 0, 30, 8), new(40, 2, 10, 8), new(0, 20, 5, 1), new(0, 30, 0, 6)], VisorGlass.MostRows);
        Expect.Equal(3, rows.Count);
        Expect.Equal(new Rect2(0, 0, 50, 10), rows[0]);
        Expect.Equal(new Rect2(0, 10, 20, 6), rows[1]);
        Expect.Equal(new Rect2(0, 20, 5, 1), rows[2]);
    }

    [Check]
    public void LinesPastTheMostTheGlassTakesAreTakenAsOne()
    {
        Rect2[] inked = [.. Enumerable.Range(0, VisorGlass.MostRows + 3).Select(line => new Rect2(0, line * 10, 100 + line, 6))];
        List<Rect2> rows = VisorBand.Rows(inked, VisorGlass.MostRows);
        Expect.Equal(VisorGlass.MostRows, rows.Count);
        Expect.Equal(inked[VisorGlass.MostRows - 2], rows[^2]);
        Expect.Equal(new Rect2(0, (VisorGlass.MostRows - 1) * 10, 100 + VisorGlass.MostRows + 2, 36), rows[^1]);
    }
}
