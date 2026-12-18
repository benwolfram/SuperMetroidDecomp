namespace SuperMetroid.Core.Frontend.CeresCinematics;

/// <summary>
/// The written key of each <see cref="CeresFloorShot"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class CeresFloorShotKeys
{
    /// <summary>Each CeresFloorShot member's written key.</summary>
    internal static WrittenKeys<CeresFloorShot> Written { get; } = new(new Dictionary<CeresFloorShot, string>
    {
        [CeresFloorShot.FlightFront] = "FlightFront",
        [CeresFloorShot.FlightRear] = "FlightRear",
        [CeresFloorShot.Station] = "Station",
        [CeresFloorShot.Explosion] = "Explosion",
        [CeresFloorShot.ZebesApproach] = "ZebesApproach",
    });
}
