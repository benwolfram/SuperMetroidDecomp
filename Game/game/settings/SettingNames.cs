namespace Game.Settings;

/// <summary>
/// The names the player's settings were kept under before the configuration was (#5253), each read once as the setting
/// of a group it is now (<see cref="Engine.Configuration.ConfigurationRoot"/>), so that a player keeps what they set.
/// </summary>
public static class SettingNames
{
    private static readonly Dictionary<string, (string Group, string Setting)> Former = new(StringComparer.Ordinal)
    {
        ["lights"] = (nameof(DisplaySettings), nameof(DisplaySettings.Lights)),
        ["darkness"] = (nameof(DisplaySettings), nameof(DisplaySettings.Darkness)),
        ["visor_light"] = (nameof(DisplaySettings), nameof(DisplaySettings.VisorLight)),
        ["effects_3d"] = (nameof(DisplaySettings), nameof(DisplaySettings.Effects3D)),
        ["resolution"] = (nameof(DisplaySettings), nameof(DisplaySettings.Resolution)),
        ["resolution_8x7"] = (nameof(DisplaySettings), nameof(DisplaySettings.CartridgeResolution)),
        ["aspect_ratio"] = (nameof(DisplaySettings), nameof(DisplaySettings.AspectRatio)),
        ["full_screen"] = (nameof(DisplaySettings), nameof(DisplaySettings.FullScreen)),
        ["renderer"] = (nameof(DisplaySettings), nameof(DisplaySettings.Renderer)),
        ["hud_style"] = (nameof(DisplaySettings), nameof(DisplaySettings.HudStyle)),
        ["weapon_readout"] = (nameof(DisplaySettings), nameof(DisplaySettings.WeaponReadout)),
        ["filter"] = (nameof(DisplaySettings), nameof(DisplaySettings.Filter)),
        ["reduced_motion"] = (nameof(DisplaySettings), nameof(DisplaySettings.ReducedMotion)),
        ["flashing"] = (nameof(DisplaySettings), nameof(DisplaySettings.Flashing)),
        ["control_style"] = (nameof(ControlSettings), nameof(ControlSettings.ControlStyle)),
        ["touch_controls"] = (nameof(ControlSettings), nameof(ControlSettings.TouchControls)),
        ["touch_scheme"] = (nameof(ControlSettings), nameof(ControlSettings.TouchScheme)),
        ["touch_opacity"] = (nameof(ControlSettings), nameof(ControlSettings.TouchOpacity)),
        ["deadzone"] = (nameof(ControlSettings), nameof(ControlSettings.Deadzone)),
        ["diagonal"] = (nameof(ControlSettings), nameof(ControlSettings.Diagonal)),
        ["auto_run"] = (nameof(ControlSettings), nameof(ControlSettings.AutoRun)),
        ["moonwalk"] = (nameof(ControlSettings), nameof(ControlSettings.Moonwalk)),
        ["haptics"] = (nameof(ControlSettings), nameof(ControlSettings.Haptics)),
        ["background_input"] = (nameof(ControlSettings), nameof(ControlSettings.BackgroundInput)),
        ["music_volume"] = (nameof(AudioSettings), nameof(AudioSettings.MusicVolume)),
        ["sound_volume"] = (nameof(AudioSettings), nameof(AudioSettings.SoundVolume)),
        ["stereo"] = (nameof(AudioSettings), nameof(AudioSettings.Stereo)),
        ["tas_sync"] = (nameof(PlaySettings), nameof(PlaySettings.TasSync)),
        ["icon_cancel"] = (nameof(PlaySettings), nameof(PlaySettings.IconCancel)),
        ["accurate_time"] = (nameof(PlaySettings), nameof(PlaySettings.AccurateTime)),
        ["fast_doors"] = (nameof(PlaySettings), nameof(PlaySettings.FastDoors)),
        ["fast_elevators"] = (nameof(PlaySettings), nameof(PlaySettings.FastElevators)),
        ["fast_saves"] = (nameof(PlaySettings), nameof(PlaySettings.FastSaves)),
        ["no_save_prompt"] = (nameof(PlaySettings), nameof(PlaySettings.NoSavePrompt)),
        ["no_save_pause"] = (nameof(PlaySettings), nameof(PlaySettings.NoSavePause)),
        ["no_item_fanfare"] = (nameof(PlaySettings), nameof(PlaySettings.NoItemFanfare)),
        ["respin"] = (nameof(PlaySettings), nameof(PlaySettings.Respin)),
        ["speedkeep"] = (nameof(PlaySettings), nameof(PlaySettings.Speedkeep)),
        ["infinite_space_jump"] = (nameof(PlaySettings), nameof(PlaySettings.InfiniteSpaceJump)),
        ["charge_saw"] = (nameof(PlaySettings), nameof(PlaySettings.ChargeSaw)),
        ["ending_time"] = (nameof(PlaySettings), nameof(PlaySettings.EndingTime)),
        ["language"] = (nameof(TextSettings), nameof(TextSettings.Language)),
        ["item_descriptions"] = (nameof(TextSettings), nameof(TextSettings.ItemDescriptions)),
    };

    /// <summary>What was written "off" for none, which the configuration holds as no value.</summary>
    private const string Off = "off";

    /// <summary>
    /// Where the weapon readout's size is kept: its OFF, no readout, is WEAPON SELECT CLASSIC now, the readout keeping its
    /// default size (#5363).
    /// </summary>
    private const string WeaponReadoutKey = nameof(DisplaySettings) + ":" + nameof(DisplaySettings.WeaponReadout);

    /// <summary>The name and value a touch control's place was kept under, by its scheme and control: <c>touch_place:SCHEME:control</c>.</summary>
    private const string FormerTouchPlace = "touch_place:";

    /// <summary>The name a touch button's mapping was kept under, by its control: <c>touch_control</c>.</summary>
    private const string FormerTouchMapping = "touch_";

    /// <summary>
    /// The setting kept as <paramref name="key"/>, <paramref name="value"/>, as it is kept now: as it is where it is kept
    /// now already; at its group's path where it was kept by its former name; none for one that was "off".
    /// </summary>
    public static (string Key, string Value)? Now(string key, string value)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(value);
        if ((key == WeaponReadoutKey || key == "weapon_readout") && value.Equals(Off, StringComparison.OrdinalIgnoreCase))
            return ($"{nameof(DisplaySettings)}:{nameof(DisplaySettings.WeaponSelect)}", nameof(WeaponSelectStyle.Classic).ToUpperInvariant());
        if (Former.TryGetValue(key, out (string Group, string Setting) now))
        {
            if (value == Off && now.Setting is nameof(PlaySettings.EndingTime) or nameof(DisplaySettings.Filter))
                return null;
            string moved = now.Setting == nameof(DisplaySettings.AspectRatio) && value == "4X3" ? DisplaySettings.CartridgeShape : value;
            return ($"{now.Group}:{now.Setting}", moved);
        }

        if (key.StartsWith(FormerTouchPlace, StringComparison.Ordinal))
            return ($"{nameof(ControlSettings)}:{nameof(ControlSettings.TouchPlaces)}:{key[FormerTouchPlace.Length..]}", value);
        if (key.StartsWith(FormerTouchMapping, StringComparison.Ordinal))
            return ($"{nameof(ControlSettings)}:{nameof(ControlSettings.TouchMappings)}:{key[FormerTouchMapping.Length..]}", value);
        return (key, value);
    }
}
