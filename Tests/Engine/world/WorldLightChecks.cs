using Engine.World;
using Godot;

namespace Engine.Tests.World;

/// <summary>
/// The world's light: the darkness setting takes every light and glow with it (#4673), and a room's own dark, a
/// Fireflea room's, is the cartridge's and is taken whatever the setting is (#4513, #4678).
/// </summary>
public sealed class WorldLightChecks
{
    [Check]
    public void AFireflyRoomWithEveryFireflyDeadIsAtItsDarkestAtNoDarkness()
    {
        Node host = new();
        try
        {
            var light = new WorldLight(host) { Darkness = 0, RoomDark = 1 };
            Expect.Equal(0f, light.Left);
            Expect.Equal(0f, light.Given);
        }
        finally
        {
            host.Free();
        }
    }

    [Check]
    public void AFireflyRoomWithEveryFireflyDeadIsAtItsDarkestWithTheLightsOff()
    {
        Node host = new();
        try
        {
            var light = new WorldLight(host) { RoomDark = 1 };
            light.Switch(Look.Lighting, false);
            Expect.Equal(0f, light.Left);
        }
        finally
        {
            host.Free();
        }
    }

    [Check]
    public void NoDarknessGivesNoLightAndNoGlowAndTheUsualAndPastItGiveAll()
    {
        Node host = new();
        try
        {
            var light = new WorldLight(host) { Darkness = 0 };
            Expect.Equal(1f, light.Left);
            Expect.Equal(0f, light.Given);
            Expect.Equal(new Color(0, 0, 0), light.Glowing);
            light.Darkness = 0.5f;
            Expect.Equal(0.5f, light.Given);
            light.Darkness = 1;
            Expect.Equal(1f, light.Given);
            light.Darkness = 2;
            Expect.Equal(1f, light.Given);
        }
        finally
        {
            host.Free();
        }
    }
}
