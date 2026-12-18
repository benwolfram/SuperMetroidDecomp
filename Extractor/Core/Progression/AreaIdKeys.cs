namespace SuperMetroid.Core.Progression;

/// <summary>
/// The written key of each <see cref="AreaId"/> (#2520), written out so renaming a member never changes a name the
/// extraction, an extracted document or a save spells it by.
/// </summary>
internal static partial class AreaIdKeys
{
    /// <summary>Each AreaId member's written key.</summary>
    internal static WrittenKeys<AreaId> Written { get; } = new(new Dictionary<AreaId, string>
    {
        [AreaId.Crateria] = "Crateria",
        [AreaId.Brinstar] = "Brinstar",
        [AreaId.Norfair] = "Norfair",
        [AreaId.WreckedShip] = "WreckedShip",
        [AreaId.Maridia] = "Maridia",
        [AreaId.Tourian] = "Tourian",
        [AreaId.Ceres] = "Ceres",
    });
}
