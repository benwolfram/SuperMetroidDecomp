namespace SuperMetroid.Core.Samus.Grapple;

/// <summary>
/// Constants of the camera's slow scroll, which it follows while the grapple
/// swings fast.
/// </summary>
internal static partial class GrappleSlowScrollDefinitions
{
    /// <summary>
    /// The swing's turning speed, a quarter of a step an update either way, from which the camera scrolls slowly;
    /// slower swings scroll it normally.
    /// </summary>
    public static readonly AngularSpeed FastSwingAngularSpeed = AngularSpeed.FromStepFraction(1, 4);
}
