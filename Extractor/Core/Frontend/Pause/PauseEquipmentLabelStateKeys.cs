namespace SuperMetroid.Core.Frontend.Pause;

/// <summary>
/// The written key of each <see cref="PauseEquipmentLabelState"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class PauseEquipmentLabelStateKeys
{
    /// <summary>Each PauseEquipmentLabelState member's written key.</summary>
    internal static WrittenKeys<PauseEquipmentLabelState> Written { get; } = new(new Dictionary<PauseEquipmentLabelState, string>
    {
        [PauseEquipmentLabelState.Blank] = "Blank",
        [PauseEquipmentLabelState.Enabled] = "Enabled",
        [PauseEquipmentLabelState.Disabled] = "Disabled",
    });
}
