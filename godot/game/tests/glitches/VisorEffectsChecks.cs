using Engine.Core;
using Engine.Tests;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The visor's own effects (PlayerSettings.ShowsVisorEffects): when they show and their timings (<see cref="VisorCues"/>).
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
    public void AHitAtLowEnergyHoldsTheAlarmAtItsPeakThenEasesBack()
    {
        Expect.Equal(1f, VisorCues.Held(0, 0.2f));
        Expect.Equal(1f, VisorCues.Held(VisorCues.HoldUpdates - 1, 0.2f));
        float easing = VisorCues.Held(VisorCues.HoldUpdates + VisorCues.HoldEase / 2, 0.2f);
        Expect.True(easing > 0.2f && easing < 1f);
        Expect.Equal(0.2f, VisorCues.Held(VisorCues.HoldUpdates + VisorCues.HoldEase, 0.2f));
        Expect.Equal(0.2f, VisorCues.Held(-1, 0.2f));
    }

    [Check]
    public void ATearFadesOverItsFewUpdatesAndTheMapDropsOutAfterIt()
    {
        Expect.True(VisorCues.Tear(0, 1) > VisorCues.Tear(1, 1) && VisorCues.Tear(2, 1) > 0);
        Expect.Equal(0f, VisorCues.Tear(VisorCues.TearUpdates, 1));
        Expect.Equal(0f, VisorCues.Tear(-1, 1));
        Expect.Equal(null, VisorCues.Dropout(0));
        Expect.Equal(-1f, VisorCues.Dropout(VisorCues.TearUpdates));
        // It powers on again from nothing and ends with its overshoot settled, so it comes back to rest with no jump.
        Expect.Equal(0f, VisorCues.Dropout(VisorCues.TearUpdates + 2));
        Expect.True(VisorCues.Dropout(VisorCues.DropoutUpdates - 1) is > 0.55f);
        Expect.Equal(null, VisorCues.Dropout(VisorCues.DropoutUpdates));
    }

    [Check]
    public void TheMapDimsAMomentNowAndThenAtLowEnergy()
    {
        Expect.True(VisorCues.Ration(0) < 1);
        Expect.Equal(1f, VisorCues.Ration(VisorCues.RationDim));
        Expect.True(VisorCues.Ration(VisorCues.RationUpdates) < 1);
    }
}
