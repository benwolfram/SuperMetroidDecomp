namespace SuperMetroid.Core.Rooms.Scrolling;

/// <summary>
/// How one axis of a room state's background follows the camera (#2046): it copies the foreground, keeps its place, or
/// trails the foreground at a parallax rate.
/// </summary>
public abstract partial record BackgroundAxisScroll
{
    /// <summary>Closes the hierarchy to the choices declared here.</summary>
    private BackgroundAxisScroll()
    {
    }

    /// <summary>The axis copies the foreground's position.</summary>
    public sealed partial record Follow : BackgroundAxisScroll
    {
    }

    /// <summary>The axis keeps the background's position and view wherever they were: the camera never moves it.</summary>
    public sealed partial record Hold : BackgroundAxisScroll
    {
    }

    /// <summary>The axis trails the foreground at <paramref name="Rate"/> of its movement.</summary>
    /// <param name="Rate">The share of the foreground's movement the background moves by.</param>
    public sealed partial record Parallax(ParallaxRate Rate) : BackgroundAxisScroll
    {
    }

    /// <summary>An axis that copies the foreground's position.</summary>
    public static BackgroundAxisScroll FollowsForeground { get; } = new Follow();

    /// <summary>An axis the camera never moves.</summary>
    public static BackgroundAxisScroll Fixed { get; } = new Hold();

    /// <summary>An axis that trails the foreground at <paramref name="rate"/> of its movement.</summary>
    /// <param name="rate">The share of the foreground's movement the background moves by.</param>
    public static BackgroundAxisScroll ParallaxAt(ParallaxRate rate) => new Parallax(rate);
}
