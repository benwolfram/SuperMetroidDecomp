namespace SuperMetroid.Core.Progression;

/// <summary>
/// The written key of each <see cref="ReserveTankMode"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class ReserveTankModeKeys
{
    /// <summary>Each ReserveTankMode member's written key.</summary>
    internal static WrittenKeys<ReserveTankMode> Written { get; } = new(new Dictionary<ReserveTankMode, string>
    {
        [ReserveTankMode.None] = "None",
        [ReserveTankMode.Auto] = "Auto",
        [ReserveTankMode.Manual] = "Manual",
    });
}
