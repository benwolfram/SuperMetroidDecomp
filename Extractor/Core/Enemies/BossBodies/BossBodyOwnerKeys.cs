namespace SuperMetroid.Core.Enemies.BossBodies;

/// <summary>
/// The written key of each <see cref="BossBodyOwner"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class BossBodyOwnerKeys
{
    /// <summary>Each BossBodyOwner member's written key.</summary>
    internal static WrittenKeys<BossBodyOwner> Written { get; } = new(new Dictionary<BossBodyOwner, string>
    {
        [BossBodyOwner.Kraid] = "Kraid",
        [BossBodyOwner.Phantoon] = "Phantoon",
        [BossBodyOwner.Draygon] = "Draygon",
        [BossBodyOwner.Crocomire] = "Crocomire",
        [BossBodyOwner.MotherBrain] = "MotherBrain",
    });
}
