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
    public void TheLensLeftAtHerDeathCompiles() =>
        Expect.True(new Shader { Code = VisorHud.LensCode }.GetShaderUniformList().Count > 0, "the visor's lens at her death compiles");
}
