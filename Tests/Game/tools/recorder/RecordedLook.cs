using Engine.Configuration;
using Game.Settings;

namespace Game.Tools;

/// <summary>
/// How the game the recorder plays is drawn: with the lights or without them (ENABLE LIGHTS), with the 3D effects or
/// without them (3D EFFECTS), and at a darkness (DARKNESS), so that the same play can be shown in each look the player
/// can choose.
/// </summary>
public sealed record RecordedLook(bool Lights, bool Effects3D, int Darkness = DisplaySettings.DefaultDarkness)
{
    /// <summary>Sets this look in a game's <paramref name="configuration"/>, as the player's choices would.</summary>
    public void Apply(Engine.Configuration.IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        configuration.Update<DisplaySettings>(display => display with { Lights = Lights, Effects3D = Effects3D, Darkness = Darkness });
    }
}
