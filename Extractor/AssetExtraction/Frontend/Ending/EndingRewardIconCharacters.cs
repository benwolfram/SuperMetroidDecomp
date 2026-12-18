using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>
/// The extracted post-credits reward icon as the extractor reads it (#1409): the native $8000-byte reward-jump
/// stream, one tilemap byte followed by one Mode 7 character byte per word, which the reward icon sheet composes from.
/// </summary>
public sealed partial class EndingRewardIconCharacters : EndingRewardIconArtwork
{
    /// <summary>Retains the interleaved full-map and character transfer for reward landing.</summary>
    /// <param name="map">The row-ordered tile indices of the full 128x128 map.</param>
    /// <param name="transfer">The interleaved map and character stream.</param>
    private EndingRewardIconCharacters(byte[] map, byte[] transfer)
        : base(map, (transfer.Length - map.Length) / EndingFloorArtworkFormat.CharacterBytes) => Bytes = transfer;

    /// <summary>The $8000-byte low-map/high-character word stream consumed by the sixteen $0800-byte uploads at native $8B:F682.</summary>
    public ReadOnlyMemory<byte> Bytes { get; }

    /// <summary>The reward icon's 128x128 map and its interleaved native transfer.</summary>
    internal static EndingRewardIconCharacters Of(byte[] map, byte[] transfer)
    {
        if (Ensure.NotNull(map).Length != EndingRewardIconArtworkFormat.MapBytes ||
            Ensure.NotNull(transfer).Length != EndingRewardIconArtworkFormat.ByteCount)
            throw new InvalidDataException("The reward icon requires a 128x128 map and its sixteen native DMAs.");
        return new EndingRewardIconCharacters(map, transfer);
    }
}
