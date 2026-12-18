namespace SuperMetroid.Core.Input;

/// <summary>
/// The written key of each <see cref="ControllerButton"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class ControllerButtonKeys
{
    /// <summary>Each ControllerButton member's written key.</summary>
    internal static WrittenKeys<ControllerButton> Written { get; } = new(new Dictionary<ControllerButton, string>
    {
        [ControllerButton.None] = "None",
        [ControllerButton.Up] = "Up",
        [ControllerButton.Down] = "Down",
        [ControllerButton.Left] = "Left",
        [ControllerButton.Right] = "Right",
        [ControllerButton.Start] = "Start",
        [ControllerButton.Select] = "Select",
        [ControllerButton.A] = "A",
        [ControllerButton.B] = "B",
        [ControllerButton.X] = "X",
        [ControllerButton.Y] = "Y",
        [ControllerButton.L] = "L",
        [ControllerButton.R] = "R",
    });
}
