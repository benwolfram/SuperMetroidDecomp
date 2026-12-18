using Game.Settings;

namespace Game.Tools;

/// <summary>
/// How the game the recorder plays is drawn: with the lights or without them (ENABLE LIGHTS), with the 3D effects or
/// without them (3D EFFECTS), and at a darkness (DARKNESS), so that the same play can be shown in each look the player
/// can choose.
/// </summary>
public sealed record RecordedLook(bool Lights, bool Effects3D, int Darkness = PlayerSettings.DefaultDarkness)
{
    /// <summary>Sets this look in a game's options, <paramref name="settings"/>, as the player's choices would.</summary>
    public void Apply(Dictionary<string, string> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        PlayerSettings.Lights.Set(settings, Lights);
        PlayerSettings.Effects3D.Set(settings, Effects3D);
        PlayerSettings.Darkness.Set(settings, Darkness);
    }
}
