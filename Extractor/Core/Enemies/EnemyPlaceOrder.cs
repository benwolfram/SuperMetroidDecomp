namespace SuperMetroid.Core.Enemies;

/// <summary>
/// How a room orders its enemies (#1471): how many it can hold at once, which empty place a newly spawned enemy takes,
/// and the order enemies update, draw and are reached by a Power Bomb's blast. This is how the game works rather than
/// a hardware leftover: every part of a multipart enemy takes a place of its own, a spawn into a full room fails, a
/// spawn fills the earliest emptied place, and enemies update, queue for drawing and so overlap in place order,
/// while the blast reaches them from the last place back to the first.
/// </summary>
internal static partial class EnemyPlaceOrder
{
    /// <summary>
    /// How many enemies, counting each part of a multipart enemy, a room holds at once: the game's thirty-two, kept
    /// (#1627), since a spawn into a full room fails and the places a room's enemies take feed the rules that read a
    /// neighbouring place (<c>Compatibility.FollowUpAfterStruckPart</c>).
    /// </summary>
    public const int Capacity = 32;
}
