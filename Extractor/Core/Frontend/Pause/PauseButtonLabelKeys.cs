namespace SuperMetroid.Core.Frontend.Pause;

/// <summary>
/// The written key of each <see cref="PauseButtonLabel"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class PauseButtonLabelKeys
{
    /// <summary>Each PauseButtonLabel member's written key.</summary>
    internal static WrittenKeys<PauseButtonLabel> Written { get; } = new(new Dictionary<PauseButtonLabel, string>
    {
        [PauseButtonLabel.Map] = "Map",
        [PauseButtonLabel.Exit] = "Exit",
        [PauseButtonLabel.Samus] = "Samus",
    });
}
