using Godot;

namespace Engine.Audio;

/// <summary>
/// How a frame of sound is panned, the arithmetic of Godot's <see cref="AudioEffectPanner"/> (4.7.2,
/// <c>AudioEffectPannerInstance::process</c>), so a mix made by hand pans as the players' buses do.
/// </summary>
public static class StereoPan
{
    /// <summary>
    /// <paramref name="frame"/>, left then right, panned by <paramref name="pan"/>, from -1 to 1: toward the right the
    /// left is turned down by the pan and what is taken from it is added to the right, and toward the left the same the
    /// other way; at 0 it is as it was.
    /// </summary>
    public static Vector2 Apply(Vector2 frame, float pan)
    {
        float left = Math.Clamp(1 - pan, 0, 1), right = Math.Clamp(1 + pan, 0, 1);
        return new Vector2(frame.X * left + frame.Y * (1 - right), frame.Y * right + frame.X * (1 - left));
    }
}
