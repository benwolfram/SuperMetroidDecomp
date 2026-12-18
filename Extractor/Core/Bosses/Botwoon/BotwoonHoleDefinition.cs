namespace SuperMetroid.Core.Bosses.Botwoon;

/// <summary>One rectangular Botwoon hole and its four-pixel inset movement target.</summary>
/// <param name="Hole">Which hole this is.</param>
/// <param name="TopLeft">The left and top boundaries of the hole hitbox.</param>
internal readonly partial record struct BotwoonHoleDefinition(BotwoonHole Hole, Position16<RoomPixels> TopLeft)
{
    /// <summary>The hole's centre, four pixels inside its top-left corner.</summary>
    internal Position16<RoomPixels> Target => TopLeft + new Offset16<RoomPixels>(4, 4);
}
