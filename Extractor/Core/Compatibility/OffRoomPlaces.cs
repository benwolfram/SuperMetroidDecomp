namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// Where an actor stands when the game places or moves it above or left of the room (#2568): its place is counted back
/// from the far end of the room's coordinates, 80 pixels left of the room standing at 65456, and the tests that turn,
/// park or delete an actor read such a place as lying before the room (a signed reading below zero) while every
/// comparison with a place inside the room measures it the short way (<c>DistanceAcrossRoomEdge</c>). Draygon
/// parks 80 pixels left of and above his arena between passes, Phantoon's swoop holds him as far as 64 pixels left of his
/// room, the gunship climbs out past the top of Crateria's landing site, Mother Brain's Baby Metroid leaves 128 pixels left
/// of her room, the Tourian statue's particles and the room's projectiles move past the top or left before they are
/// deleted there, and Samus's beam combos circle her past the room's edges; each keeps its place this way, and its
/// next test reads it as before the room.
/// </summary>
/// <remarks>
/// Consulted wherever an actor's place is set or moved by an amount that can carry it past the room's top or left edge,
/// in the update of the actor that owns the place, and wherever its off-room test reads that place back in the same or a
/// later update. Evidence: the original keeps every actor's place as an unclamped sixteen-bit word and tests leaving the
/// room by the word's sign; Draygon's leftward goop pass (<c>$A5:8DB2</c>) ends once his X reads negative and below
/// <c>$FFB0</c>, and then stores <c>$FFB0</c> as both his X and his Y; the Draygon, Phantoon and Mother Brain recorded
/// movies replay those passes and exits on every update.
/// </remarks>
public static partial class OffRoomPlaces
{
    /// <summary>
    /// The place an actor stands at when the room places it at <paramref name="signedPlace"/>, a place that may lie above
    /// or left of the room, each axis as <c>Place</c> keeps it.
    /// </summary>
    /// <typeparam name="TSpace">The place's coordinate space.</typeparam>
    /// <param name="signedPlace">The place, negative above or left of the room's origin.</param>
    public static Position16<TSpace> Placed<TSpace>(Offset16<TSpace> signedPlace)
        where TSpace : ISpatialSpace => Position16<TSpace>.Wrapped(signedPlace.X, signedPlace.Y);
}
