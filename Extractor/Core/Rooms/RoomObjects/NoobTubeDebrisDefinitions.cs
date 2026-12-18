using System.Collections.Immutable;
using P = SuperMetroid.Core.Rooms.RoomObjects.NoobTubeProjectileSegment;
using S = SuperMetroid.Core.Rooms.RoomObjects.NoobTubeShard;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>Where the n00b tube's crack, glass shards and released-air bubbles appear and how they move.</summary>
public static partial class NoobTubeDebrisDefinitions
{
    /// <summary>Where the tube cracks: right of and below the top-left corner of the tube's block.</summary>
    private static readonly Offset16<RoomPixels> CrackOffset = new(96, 48);

    /// <summary>
    /// The ten glass shards in the order they burst, each placed from the crack and flying off at its own speed.
    /// </summary>
    public static ImmutableArray<NoobTubePiece> Shards { get; } =
    [
        Shard(new(-56, 8), new PixelVelocity<RoomPixels>(SignedEightEight.FromPixelFraction(-3, 2), SignedEightEight.FromPixelFraction(5, 4)), S.DownOutward),
        Shard(new(-64, -12), new PixelVelocity<RoomPixels>(SignedEightEight.FromPixelFraction(-3, 2), SignedEightEight.FromPixels(-1)), S.UpOutward),
        Shard(new(-20, -26), new PixelVelocity<RoomPixels>(SignedEightEight.FromPixelFraction(-5, 8), SignedEightEight.FromPixelFraction(-13, 8)), S.UpSteep),
        Shard(new(-40, -24), new PixelVelocity<RoomPixels>(SignedEightEight.FromPixelFraction(-9, 8), SignedEightEight.FromPixelFraction(-9, 8)), S.UpDiagonalInner),
        Shard(new(-64, -32), new PixelVelocity<RoomPixels>(SignedEightEight.FromPixelFraction(-9, 8), SignedEightEight.FromPixelFraction(-9, 8)), S.UpDiagonalOuter),
        Shard(new(-48, 28), new PixelVelocity<RoomPixels>(SignedEightEight.FromPixelFraction(-5, 4), SignedEightEight.FromPixelFraction(7, 4)), S.DownDiagonal),
        Shard(new(-24, 16), new PixelVelocity<RoomPixels>(SignedEightEight.FromPixelFraction(-3, 8), SignedEightEight.FromPixelFraction(9, 4)), S.DownOuter),
        Shard(new(-40, -8), new PixelVelocity<RoomPixels>(SignedEightEight.FromPixelFraction(-11, 8), SignedEightEight.FromPixelFraction(-3, 8)), S.Outward),
        Shard(new(0, -24), new PixelVelocity<RoomPixels>(SignedEightEight.Zero, SignedEightEight.FromPixelFraction(-9, 8)), S.Up),
        Shard(new(-8, 16), new PixelVelocity<RoomPixels>(SignedEightEight.FromPixelFraction(-1, 4), SignedEightEight.FromPixelFraction(3, 2)), S.DownInner),
    ];

    /// <summary>The released crack's downward speed: three quarters of a pixel per update.</summary>
    public static SignedEightEight CrackFallVelocity { get; } = SignedEightEight.FromPixelFraction(3, 4);

    /// <summary>Shard <paramref name="shard"/>, <paramref name="fromCrack"/> from the crack, flying off at <paramref name="velocity"/>.</summary>
    private static NoobTubePiece Shard(Offset16<RoomPixels> fromCrack, PixelVelocity<RoomPixels> velocity, NoobTubeShard shard) =>
        new(NoobTubeProjectileDefinition.Shard, CrackOffset + fromCrack, velocity, new NoobTubePieceStart.ShardFlight(shard));
}
