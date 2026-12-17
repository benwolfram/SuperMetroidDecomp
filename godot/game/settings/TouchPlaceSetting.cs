using System.Globalization;
using Engine.Core;
using Godot;

namespace Game.Settings;

/// <summary>
/// Where the player moved one control of a touch scheme to, and how wide they made it (#5084), written as three whole
/// numbers: how far its middle is across and down or up from the corner the scheme places it from, and its width, in the
/// display's pixels. Each scheme's controls have their own, by the scheme's name and the control's; one the player has not
/// changed has none, and stands as its scheme lays it.
/// </summary>
/// <remarks>The names are kept apart by a colon, which no scheme's name holds, as a mod's is a file's.</remarks>
public sealed class TouchPlaceSetting(string scheme, string control) : Setting($"touch_place:{scheme}:{control}")
{
    /// <summary>Where its middle stands from its corner, and its width; none while the player has not changed it.</summary>
    /// <exception cref="InvalidDataException">The value held is not three whole numbers.</exception>
    public (Vector2I At, int Width)? In(SettingValues settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (settings.Find(Name) is not { } text)
            return null;
        string[] parts = text.Split(' ');
        if (parts.Length == 3 && Whole(parts[0]) is { } across && Whole(parts[1]) is { } down && Whole(parts[2]) is { } width)
            return (new Vector2I(across, down), width);
        throw new InvalidDataException($"The setting \"{Name}\" is \"{text}\", which is not three whole numbers.");
    }

    /// <summary>Sets it in <paramref name="layer"/>: the control's middle <paramref name="at"/> from its corner, and its <paramref name="width"/>.</summary>
    public void Set(Dictionary<string, string> layer, Vector2I at, int width)
    {
        ArgumentNullException.ThrowIfNull(layer);
        layer[Name] = $"{SettingValues.Written(at.X)} {SettingValues.Written(at.Y)} {SettingValues.Written(width)}";
    }

    /// <summary>Takes the player's change of it out of <paramref name="layer"/>, so that it stands as its scheme lays it.</summary>
    public void Clear(Dictionary<string, string> layer)
    {
        ArgumentNullException.ThrowIfNull(layer);
        layer.Remove(Name);
    }

    private static int? Whole(string text) => int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value) ? value : null;
}
