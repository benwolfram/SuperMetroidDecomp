namespace SuperMetroid.Core.Rendering;

/// <summary>
/// What one displayed frame shows (#2505): a layered scene (<see cref="LayeredScene"/>), a turning floor with the sprites
/// in front of it (<c>FloorScene</c>), or one colour filling the screen (<c>SolidColourScene</c>), each at
/// the brightness it shows at. These are the only kinds of scene; a backend draws each through <c>DrawWith</c>.
/// </summary>
public abstract partial class DisplayScene
{
    /// <summary>Keeps the scene's brightness; only the three kinds of scene derive from this.</summary>
    /// <param name="brightness">The frame's brightness, from black (zero) to <c>DisplayBrightness.Full</c>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The brightness is below black or above full.</exception>
    private protected DisplayScene(DisplayBrightness brightness) => Brightness = brightness;

    /// <summary>
    /// The frame's one brightness, from black (zero) to <c>DisplayBrightness.Full</c>, applied once after the scene
    /// is composed.
    /// </summary>
    public DisplayBrightness Brightness { get; }
}
