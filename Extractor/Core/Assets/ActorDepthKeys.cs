namespace SuperMetroid.Core.Assets;

/// <summary>
/// The written key of each <see cref="ActorDepth"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class ActorDepthKeys
{
    /// <summary>Each ActorDepth member's written key.</summary>
    internal static WrittenKeys<ActorDepth> Written { get; } = new(new Dictionary<ActorDepth, string>
    {
        [ActorDepth.BehindRoom] = "BehindRoom",
        [ActorDepth.BehindRoomInFrontOfFloor] = "BehindRoomInFrontOfFloor",
        [ActorDepth.BehindFrontParts] = "BehindFrontParts",
        [ActorDepth.InFront] = "InFront",
    });
}
