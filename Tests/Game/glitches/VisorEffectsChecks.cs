using Engine.Actors;
using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The visor's own effects (PlayerSettings.ShowsVisorEffects): when they show and their timings (<see cref="VisorCues"/>).
/// </summary>
public sealed class VisorEffectsChecks
{
    [Check]
    public void TheEffectsShowWithTheHudOnTheVisorAlone()
    {
        Expect.False(new DisplaySettings().OnVisor);
        Expect.False(new DisplaySettings { HudStyle = HudStyle.Floating }.OnVisor);
        Expect.False(new DisplaySettings { HudStyle = HudStyle.Classic }.OnVisor);
        Expect.True(new DisplaySettings { HudStyle = HudStyle.Visor }.OnVisor);
    }

    [Check]
    public void TheAlarmBeatsStrongThenWeakOncePerBeat()
    {
        float strong = VisorCues.Beat(0), weak = VisorCues.Beat((long)(VisorCues.BeatUpdates * 0.2f)), rest = VisorCues.Beat(VisorCues.BeatUpdates / 2);
        Expect.True(strong > 0.99f && weak > 0.5f && weak < 0.65f && rest < 0.01f);
        Expect.Equal(VisorCues.Beat(5), VisorCues.Beat(5 + VisorCues.BeatUpdates));
    }

    [Check]
    public void TheGlassDarkensItsCornersUntilDarkCornersIsTurnedOff()
    {
        Expect.True(new DisplaySettings { DarkCorners = false }.DarkensCorners, "the setting is the visor's alone");
        using var play = new GlitchPlay("rooms/maridia/glass_tunnel.room", PixelPosition.FromWhole(128, 0), Facing.Right);
        var visor = new VisorHud(50);
        play.Room.AddChild(visor);
        foreach (bool on in new[] { true, false })
        {
            play.Session.Configuration.Update<DisplaySettings>(display => display with { HudStyle = HudStyle.Visor, DarkCorners = on });
            visor.Light(play.Session, play.Samus, [], null, null, false, 0);
            var corners = (ShaderMaterial)visor.GetNode<VisorCorners>("Glass/Corners").Material;
            Expect.Equal(on ? 1f : 0f, corners.GetShaderParameter("strength").AsSingle());
        }
    }

    [Check]
    public void AWarningComesOnOverItsUpdatesAndGoesOverItsOwn()
    {
        float level = 0;
        for (int update = 1; update < VisorCues.HeatOnUpdates; update++)
            level = VisorCues.Eased(level, true, VisorCues.HeatOnUpdates, VisorCues.HeatOffUpdates);
        Expect.True(level < 1);
        level = VisorCues.Eased(level, true, VisorCues.HeatOnUpdates, VisorCues.HeatOffUpdates);
        Expect.Equal(1f, VisorCues.Eased(level, true, VisorCues.HeatOnUpdates, VisorCues.HeatOffUpdates));
        for (int update = 1; update < VisorCues.HeatOffUpdates; update++)
            level = VisorCues.Eased(level, false, VisorCues.HeatOnUpdates, VisorCues.HeatOffUpdates);
        Expect.True(level > 0);
        Expect.Equal(0f, VisorCues.Eased(level, false, VisorCues.HeatOnUpdates, VisorCues.HeatOffUpdates));
    }

    [Check]
    public void TheGlasssShadersCompile()
    {
        Expect.True(new Shader { Code = VisorCorners.Code }.GetShaderUniformList().Count > 0, "the corners and warnings on the visor's glass compile");
        Expect.True(new Shader { Code = VisorHud.FogShader }.GetShaderUniformList().Count > 0, "the fog on the visor's glass compiles");
    }

    // The fog on the glass reads a copy of the whole screen: it is taken while a hot room fogs the glass, and not otherwise.
    [Check]
    public void TheScreenIsCopiedForTheFogOnlyWhileTheHeatFogsTheGlass()
    {
        foreach ((string room, bool hot) in new[] { ("rooms/maridia/glass_tunnel.room", false), ("rooms/norfair/double_chamber.room", true) })
        {
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 0), Facing.Right);
            play.Session.Configuration.Update<DisplaySettings>(display => display with { HudStyle = HudStyle.Visor });
            var visor = new VisorHud(50);
            play.Room.AddChild(visor);
            for (int update = 0; update < VisorCues.HeatOnUpdates + 2; update++)
            {
                play.Step();
                visor.Light(play.Session, play.Samus, [], null, null, false, 0);
            }

            bool fogged = visor.GetNode<ColorRect>("RoomSeenThrough/Fog").Visible;
            Expect.Equal(hot, fogged, $"{room} fogs the glass");
            Expect.Equal(fogged, visor.GetNode<BackBufferCopy>("RoomSeenThrough/FogCopy").Visible, $"{room} copies the screen");
        }
    }

    // The fog blurs the room behind the glass, which only the game's picture holds: the HUD's own picture takes the rest of the glass.
    [Check]
    public void TheFogOnTheGlassStaysInTheGamesPictureWhenTheHudHasItsOwn()
    {
        var visor = new VisorHud(50);
        var picture = new SubViewport();
        visor.DrawGlassIn(picture);
        Expect.True(visor.GetNode<CanvasLayer>("Glass").CustomViewport == picture);
        Expect.True(visor.GetNode("RoomSeenThrough/Fog").GetParent<CanvasLayer>().CustomViewport is null);
        visor.Free();
        picture.Free();
    }
}
