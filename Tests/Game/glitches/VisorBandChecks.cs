using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// A message's band on Samus's visor (<see cref="VisorBand"/>, <see cref="VisorBandGlass"/>): how it opens, types its lines
/// and shuts; how its light lives once open; and that each line, as it is typed, reveals the whole of its letters, the
/// accents of every language's over them (#5153).
/// </summary>
public sealed class VisorBandChecks
{
    private static readonly float[] NoLines = [];

    private static readonly Rect2[] Lines = [new(0, 0, 120, 8), new(0, 10, 175, 6), new(0, 18, 175, 1), new(0, 21, 60, 6)];

    /// <summary>In every language, every item's message on the band reveals each of its letters whole as its line is typed: the line above ends where it begins, and nothing of a letter lies outside the line it is typed with.</summary>
    [Check]
    public void EveryLineRevealsItsLettersWithTheirAccents()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("band_floor", 32, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Facing.Right);
        GameSession session = play.Session;
        session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyle.Visor });
        MessageBoxStyle style = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile);
        int checkedLetters = 0;
        foreach (string language in new[] { "english", "spanish", "brazilian_portuguese", "french", "italian" })
        {
            session.Configuration.Update<TextSettings>(text => text with { Language = language });
            foreach (string message in session.Text.Names.Where(name => name.EndsWith("_description", StringComparison.Ordinal)).Select(name => name[..^"_description".Length]).Where(message => session.Text.Has(message + "_title")).ToList())
            {
                if (session.Definition.ShowsMessage(session, message, asks: false, style) is not VisorBand band)
                    continue;
                try
                {
                    List<Rect2> revealed = band.Revealed;
                    foreach (BandWord word in Words(band))
                    {
                        Vector2 at = word.Position + ((Control)word.GetParent()).Position;
                        foreach (Rect2I inked in word.Inked)
                        {
                            var ink = new Rect2(at + inked.Position, inked.Size);
                            checkedLetters++;
                            Expect.True(revealed.Any(line => line.Size.Y >= 3 && line.Position.Y <= ink.Position.Y && ink.End.Y <= line.End.Y && line.Position.X <= ink.End.X && ink.Position.X <= line.End.X),
                                $"{language} \"{message}\": a letter's ink at {ink} lies in the line it is typed with");
                        }
                    }
                }
                finally
                {
                    band.Free();
                }
            }
        }

        Expect.True(checkedLetters > 1000, $"the letters of the messages were looked at: {checkedLetters}");

        static IEnumerable<BandWord> Words(Node on) =>
            on.GetChildren().SelectMany(child => child is BandWord word ? [word] : Words(child));
    }

    [Check]
    public void TheLinesAreTypedTopToBottom()
    {
        for (float t = 0; t < 1.5f; t += 1 / 60f)
        {
            float[] typed = VisorBandGlass.At(t, null, Lines).Typed;
            for (int line = 1; line < Lines.Length; line++)
                Expect.True(typed[line] <= typed[line - 1], $"at {t:0.00}s line {line} is typed no further than the one above it");
        }
    }

    [Check]
    public void NothingIsTypedAtFirstAndEverythingIsTypedOnceSettled()
    {
        Expect.True(VisorBandGlass.At(0, null, Lines).Typed.All(typed => typed == 0), "nothing typed at first");
        Expect.True(VisorBandGlass.At(2, null, Lines).Typed.All(typed => typed == 1), "everything typed after two seconds");
    }

    [Check]
    public void TheGlassIsShutWithinTheClosingTime()
    {
        GlassState open = VisorBandGlass.At(3, 0, Lines);
        Expect.True(open.Shown && open.Open > 0.9f, "the band is still open as closing starts");
        GlassState shut = VisorBandGlass.At(3, VisorBandGlass.ClosingSeconds, Lines);
        Expect.True(!shut.Shown, "shut by the end of the closing time");
        Expect.True(shut.Open <= 0.02f + 1e-4f, $"folded to a line: open {shut.Open}");
        Expect.True(shut.Presence <= 1e-4f, $"the room is no longer dimmed: presence {shut.Presence}");
    }

    [Check]
    public void TheFocusPullIsFocusSized()
    {
        GlassState pulled = VisorBandGlass.At(0.1f, null, Lines);
        Expect.True(pulled.Blur > 0 && pulled.Blur <= 0.02f * VisorBandGlass.Focus, $"blur {pulled.Blur} is within the focus amount");
        Expect.True(pulled.Scale > 1 && pulled.Scale <= 1 + 0.16f * VisorBandGlass.Focus, $"scale {pulled.Scale} is within the focus amount");
        Expect.Equal(0f, VisorBandGlass.At(2, null, Lines).Blur);
    }

    [Check]
    public void ThePickupJoltDiesAway()
    {
        Expect.Equal(Vector2.Zero, VisorBandGlass.At(2, null, Lines).Jolt);
        Expect.True(VisorBandGlass.At(0.05f, null, Lines).Jolt != Vector2.Zero, "jolted just after the pickup");
    }

    [Check]
    public void TheBandHoldsStillOnceOpen()
    {
        GlassState settled = VisorBandGlass.At(VisorBandGlass.SettledSeconds, null, Lines);
        foreach (float t in new[] { 2f, 5f, 60f })
        {
            GlassState later = VisorBandGlass.At(t, null, Lines);
            Expect.Equal(settled with { Typed = NoLines, Breath = 0, Rim = 0, Roll = 0, Grain = 0, Letters = default }, later with { Typed = NoLines, Breath = 0, Rim = 0, Roll = 0, Grain = 0, Letters = default });
            Expect.True(settled.Typed.SequenceEqual(later.Typed), $"the lines are as typed at {t}s");
        }
    }

    [Check]
    public void OnceOpenTheLightAboutTheWordsBreathesAndALightRunsTheEdges()
    {
        var life = Enumerable.Range(0, 60 * 30).Select(frame => VisorBandGlass.At(VisorBandGlass.SettledSeconds + frame / 60f, null, Lines)).ToList();
        Expect.True(life.All(state => state.Gain == life[0].Gain), "the words' own light never changes");
        Expect.True(life.All(state => state.Breath is >= 0 and <= 1), "the breath stays between nought and one");
        Expect.True(life.Max(state => state.Breath) > 0.99f && life.Min(state => state.Breath) < 0.01f, "the breath goes all the way in and out");
        float steepest = life.Zip(life.Skip(1)).Max(pair => Math.Abs(pair.Second.Breath - pair.First.Breath));
        Expect.True(steepest < 0.02f, $"the breath is slow, never a flicker: {steepest} a frame at most");
        int runs = life.Zip(life.Skip(1)).Count(pair => pair.First.Rim == -1 && pair.Second.Rim > -1);
        Expect.True(runs is >= 4 and <= 8, $"a light runs the edges now and then: {runs} in thirty seconds");
        Expect.Equal((0f, -1f), (VisorBandGlass.At(0.5f, null, Lines).Breath, VisorBandGlass.At(0.5f, null, Lines).Rim));
        float rolled = life.Zip(life.Skip(1)).Max(pair => Math.Abs(pair.Second.Roll - pair.First.Roll) is var step && step > 0.5f ? 0 : Math.Abs(pair.Second.Roll - pair.First.Roll));
        Expect.True(rolled is > 0 and < 0.01f, $"the bar behind the words rolls slowly: {rolled} of the band a frame at most");
        Expect.True(life.Select(state => state.Grain).Distinct().Count() > 300, "the grain changes");
    }

    [Check]
    public void NoLetterSparksUntilTheBandIsOpen()
    {
        for (float t = 0; t < VisorBandGlass.SettledSeconds; t += 1 / 60f)
        {
            Sparks sparks = VisorBandGlass.At(t, null, Lines).Letters;
            Expect.True(sparks.Glow == 0 && sparks.FlareGlow == 0 && sparks.Fading == 0, $"nothing sparks at {t:0.00}s");
        }

        Expect.True(VisorBandGlass.At(VisorBandGlass.SettledSeconds + 0.1f, null, Lines).Letters.Glow > 0, "the letters spark once open");
    }

    [Check]
    public void ASparkSwellsAndFadesRatherThanPopping()
    {
        var sparks = Enumerable.Range(0, 60 * 10).Select(frame => VisorBandGlass.SparksAt(VisorBandGlass.SettledSeconds + frame / 60f)).ToList();
        foreach ((Sparks before, Sparks after) in sparks.Zip(sparks.Skip(1)))
        {
            if (after.Turn != before.Turn)
                Expect.True(before.Glow < 0.25f && after.Glow < 0.25f, $"a turn of sparks ends and begins dim: {before.Glow} then {after.Glow}");
            if (after.Flare != before.Flare)
                Expect.True(Math.Abs(after.Fading - before.FlareGlow) < 0.02f, $"a letter flaring goes on fading into the next turn: {before.FlareGlow} then {after.Fading}");
            else
                Expect.True(after.FlareGlow <= before.FlareGlow && after.Fading <= before.Fading, "a flare only fades within its turn");
        }

        Expect.True(sparks.Max(spark => spark.Glow) > 0.8f * VisorBandGlass.SparkGain, "a spark reaches its height");
        Expect.True(sparks.All(spark => spark.Fading < 0.2f * VisorBandGlass.FlareGain), "a flare is mostly gone a turn later");
    }

    [Check]
    public void TheLightHoldsAsItWasWhenTheClosingBegins()
    {
        foreach (float opened in new[] { 2f, 3.25f, 7.875f })
        {
            GlassState open = VisorBandGlass.At(opened, null, Lines), closing = VisorBandGlass.At(opened + 0.125f, 0.125f, Lines);
            Expect.Equal((open.Breath, open.Rim, open.Roll, open.Grain, open.Letters), (closing.Breath, closing.Rim, closing.Roll, closing.Grain, closing.Letters));
        }
    }
}
