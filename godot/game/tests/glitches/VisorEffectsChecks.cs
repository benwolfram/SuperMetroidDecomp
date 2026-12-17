using Engine.Core;
using Engine.Tests;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The visor's own effects (PlayerSettings.ShowsVisorEffects): when they show, their timings (<see cref="VisorCues"/>) and
/// the rain on the glass (<see cref="GlassDrops"/>), as it comes with rain and washes off under water.
/// </summary>
public sealed class VisorEffectsChecks
{
    private static SettingValues Settings(params (string Name, string Value)[] set)
    {
        var home = new Dictionary<string, string>();
        foreach ((string name, string value) in set)
            home[name] = value;
        return new SettingValues(home);
    }

    [Check]
    public void TheEffectsShowWithTheHudOnTheVisorAlone()
    {
        Expect.False(PlayerSettings.ShowsVisorEffects(Settings()));
        Expect.False(PlayerSettings.ShowsVisorEffects(Settings(("hud_style", PlayerSettings.FloatingHud))));
        Expect.False(PlayerSettings.ShowsVisorEffects(Settings(("hud_style", PlayerSettings.ClassicHud))));
        Expect.True(PlayerSettings.ShowsVisorEffects(Settings(("hud_style", PlayerSettings.VisorHud))));
    }

    [Check]
    public void TheAlarmBeatsStrongThenWeakOncePerBeat()
    {
        float strong = VisorCues.Beat(0), weak = VisorCues.Beat((long)(VisorCues.BeatUpdates * 0.2f)), rest = VisorCues.Beat(VisorCues.BeatUpdates / 2);
        Expect.True(strong > 0.99f && weak > 0.5f && weak < 0.65f && rest < 0.01f);
        Expect.Equal(VisorCues.Beat(5), VisorCues.Beat(5 + VisorCues.BeatUpdates));
    }

    [Check]
    public void TheLensLeftAtHerDeathCompiles() =>
        Expect.True(new Shader { Code = VisorHud.LensCode }.GetShaderUniformList().Count > 0, "the visor's lens at her death compiles");

    [Check]
    public void TheRainOnTheGlassCompiles()
    {
        Expect.True(new Shader { Code = GlassDropsView.BeadShader }.GetShaderUniformList().Count > 0, "the beads on the glass compile");
        Expect.True(new Shader { Code = GlassDropsView.TrailShader }.GetShaderUniformList().Count > 0, "the trails on the glass compile");
    }

    [Check]
    public void RainGathersBeadsOnTheGlassAndTheyDryAwayOnceItStops()
    {
        var drops = new GlassDrops(1);
        for (int update = 0; update < 1200; update++)
            drops.Step(raining: true, under: false);
        Expect.True(drops.Rain > 0.99f && drops.Beads.Count > 10);
        for (int update = 0; update < 1800; update++)
            drops.Step(raining: false, under: false);
        Expect.Equal(0f, drops.Rain);
        Expect.Equal(0, drops.Beads.Count);
    }

    [Check]
    public void RainComesOnGently()
    {
        var drops = new GlassDrops(2);
        drops.Step(raining: true, under: false);
        Expect.True(drops.Rain < 0.05f);
    }

    [Check]
    public void GoingUnderWaterWashesTheGlassClearQuickly()
    {
        var drops = new GlassDrops(3);
        for (int update = 0; update < 600; update++)
            drops.Step(raining: true, under: false);
        Expect.True(drops.Beads.Count > 0);
        drops.Step(raining: true, under: true);
        Expect.True(drops.Shown < 1);
        for (int update = 0; update < 8; update++)
            drops.Step(raining: true, under: true);
        Expect.Equal(0, drops.Beads.Count);
        Expect.Equal(0, drops.Trails.Count);
        Expect.Equal(1f, drops.Shown);
    }

    // Water on the glass is rain alone: a swim leaves none.
    [Check]
    public void ComingOutOfWaterLeavesTheGlassClear()
    {
        var drops = new GlassDrops(4);
        for (int update = 0; update < 60; update++)
            drops.Step(raining: false, under: true);
        for (int update = 0; update < 120; update++)
        {
            drops.Step(raining: false, under: false);
            Expect.Equal(0, drops.Beads.Count);
        }
    }

    [Check]
    public void DyingUnderWaterLeavesTheGlassClear()
    {
        var drops = new GlassDrops(6);
        for (int update = 0; update < 60; update++)
            drops.Step(raining: false, under: true);
        drops.Dry();
        Expect.Equal(0, drops.Beads.Count);
    }

    // As the visor powers down at her death in the rain, no more rain lands on the glass: what is there only dries.
    [Check]
    public void DyingInTheRainLandsNoMoreOnTheGlass()
    {
        var drops = new GlassDrops(9);
        for (int update = 0; update < 20; update++)
            drops.Step(raining: true, under: false);
        float water = drops.Beads.Sum(bead => bead.Radius * bead.Radius * bead.Radius);
        for (int update = 0; update < 120; update++)
        {
            drops.Dry();
            float now = drops.Beads.Sum(bead => bead.Radius * bead.Radius * bead.Radius);
            Expect.True(now <= water);
            water = now;
        }
    }

    // A step of colours whose new colour has an opacity (eight digits) loads, as a change of colours takes it: the
    // light of each step, which the visor reads, is measured from the colours shown.
    [Check]
    public void AColourStepWithAnOpacityLoads()
    {
        var data = new Rebirth.Values.ColourStepsData
        {
            Steps = [new Rebirth.Values.ColourStepData { Updates = 1, Colours = new() { ["room"] = new() { ["f8a800"] = "ffffff80" } } }],
        };
        _ = new Engine.Ui.ColourSteps(data, "check");
    }

    [Check]
    public void RainBeadsGrowByGatheringSettleAsTheyJoinAndTheHeavyOnesRun()
    {
        var drops = new GlassDrops(7);
        float largest = 0;
        bool settled = false;
        for (int update = 0; update < 3600; update++)
        {
            drops.Step(raining: true, under: false);
            largest = Math.Max(largest, drops.Beads.Count == 0 ? 0 : drops.Beads.Max(bead => bead.Radius));
            settled |= drops.Beads.Any(bead => bead.Pinch > 0);
        }
        Expect.True(settled);
        Expect.True(largest > 10.4f);
        Expect.True(drops.Trails.Count > 0);
        Expect.True(drops.Beads.Any(bead => bead.Radius < 3) && drops.Beads.Any(bead => bead.Radius > 8));
    }

    [Check]
    public void HeavyRainSetsBeadsRunningWithinSeconds()
    {
        var drops = new GlassDrops(8);
        for (int update = 0; update < 900; update++)
            drops.Step(raining: true, under: false);
        Expect.True(drops.Trails.Count >= 4);
    }

    // Runs in heavy rain shed small beads as they go, but never past the most the glass holds, so its cost stays bounded.
    [Check]
    public void HeavyRainNeverHoldsMoreThanTheMostBeads()
    {
        var drops = new GlassDrops(3);
        int most = 0;
        for (int update = 0; update < 2400; update++)
        {
            drops.Step(raining: true, under: false, new GlassDrops.Push(update % 600 < 300 ? -3 : 0, update % 200 == 0, false, false));
            most = Math.Max(most, drops.Beads.Count);
        }
        Expect.True(most <= GlassDrops.MostBeads);
    }

    // A glass with beads on it from a long spell of heavy rain, once the last of it has stopped falling.
    private static GlassDrops Wet(int seed)
    {
        var drops = new GlassDrops(seed);
        for (int update = 0; update < 2400; update++)
            drops.Step(raining: true, under: false);
        while (drops.Rain > 0)
            drops.Step(raining: false, under: false);
        return drops;
    }

    [Check]
    public void RunningDrivesTheHeavyBeadsAcrossAndTheSmallestCling()
    {
        GlassDrops drops = Wet(9);
        var before = drops.Beads.Where(bead => bead.Speed <= 0).ToDictionary(bead => bead, bead => bead.At.X);
        drops.Step(raining: false, under: false, new GlassDrops.Push(-2, false, false, false));
        for (int update = 0; update < 20; update++)
            drops.Step(raining: false, under: false, new GlassDrops.Push(-2, false, false, false));
        Expect.True(before.Keys.Any(bead => bead.Radius > 6 && bead.At.X < before[bead] - 5));
        Expect.True(before.Keys.Where(bead => bead.Radius < 2 && bead.Radius > 0).All(bead => Math.Abs(bead.At.X - before[bead]) < 1));
    }

    [Check]
    public void ABoostBlowsTheGlassAllButClear()
    {
        GlassDrops drops = Wet(10);
        int before = drops.Beads.Count;
        for (int update = 0; update < 150; update++)
            drops.Step(raining: false, under: false, new GlassDrops.Push(-4, false, false, true));
        Expect.True(drops.Beads.Count < before / 2);
        Expect.True(drops.Beads.All(bead => bead.Radius < 3));
    }

    [Check]
    public void ASpinFlingsTheBeadsOutwardAndALandingSetsHeavyOnesRunning()
    {
        GlassDrops spun = Wet(11), still = Wet(11);
        for (int update = 0; update < 120; update++)
        {
            spun.Step(raining: false, under: false, new GlassDrops.Push(0, false, true, false));
            still.Step(raining: false, under: false);
        }
        Expect.True(Outward(spun) > Outward(still) + 20);
        GlassDrops landed = Wet(12);
        int running = landed.Beads.Count(bead => bead.Speed > 0);
        landed.Step(raining: false, under: false, new GlassDrops.Push(0, true, false, false));
        Expect.True(landed.Beads.Count(bead => bead.Speed > 0) > running);
    }

    // How far out from the glass's middle its heavier beads lie, on average.
    private static float Outward(GlassDrops drops)
    {
        var middle = new Vector2(drops.Width / 2, GlassDrops.Height / 2);
        return drops.Beads.Where(bead => bead.Radius > 3).Average(bead => bead.At.DistanceTo(middle));
    }
}
