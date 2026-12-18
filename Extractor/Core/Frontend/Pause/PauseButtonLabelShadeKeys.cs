namespace SuperMetroid.Core.Frontend.Pause;

/// <summary>
/// The written key of each <see cref="PauseButtonLabelShade"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class PauseButtonLabelShadeKeys
{
    /// <summary>Each PauseButtonLabelShade member's written key.</summary>
    internal static WrittenKeys<PauseButtonLabelShade> Written { get; } = new(new Dictionary<PauseButtonLabelShade, string>
    {
        [PauseButtonLabelShade.Lit] = "Lit",
        [PauseButtonLabelShade.Dim] = "Dim",
    });
}
