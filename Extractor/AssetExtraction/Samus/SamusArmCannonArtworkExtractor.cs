using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Rooms;
using System.Collections.Frozen;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Decodes the native cannon-cover pose/OAM selectors and twelve character tiles: the assets hold each pose's typed
/// placement, which the game binds, and the decoded tables and the cover characters are the extractor's alone (#1636, #1638).
/// </summary>
public static partial class SamusArmCannonArtworkExtractor
{
    /// <summary>Decodes each pose's selector, the bounded bank-$90 drawing descriptors and the ten direction styles and tile lists.</summary>


    /// <summary>Reads each pose's selector, the bounded bank-$90 drawing descriptors and the ten direction styles and tile lists.</summary>
    internal static SamusArmCannonSourceArtwork Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        // The pose table is read by the cartridge's pose numbers and kept by pose (#1595).
        Dictionary<SamusPoseId, int> descriptors = SamusPoseNumbers.RecordedPoses.ToDictionary(pose => pose,
            pose => RomDataReader.ReadWordFixedBank(bus,
                SamusSourceDefinitions.PoseDrawingDataPointers.Value + SamusPoseNumbers.Number(pose) * 2) - SamusSourceDefinitions.ArmCannonDrawingData);
        int[] drawingData = Enumerable.Range(0, SamusArmCannonArtworkFormat.DrawingDataByteCount)
            .Select(index => (int)bus.ReadCartridgeByte(SamusSourceDefinitions.MovementBank.Value |
                (SamusSourceDefinitions.ArmCannonDrawingData + index))).ToArray();
        Dictionary<SamusProjectileDirection, SpritePart> appearances = SamusProjectileDirectionCodec.InAimOrder.ToDictionary(
            direction => direction,
            direction => new SnesObjAttributeWord(RomDataReader.ReadWordFixedBank(
                bus, SamusSourceDefinitions.ArmCannonSpriteAttributes.Value + direction.ToAimIndex() * 2)).ToSinglePart());
        Dictionary<SamusProjectileDirection, SamusArmCannonCoverOrientation> orientations = SamusProjectileDirectionCodec.InAimOrder
            .ToDictionary(direction => direction, direction => CoverOrientation(bus, direction));
        return new SamusArmCannonSourceArtwork(SamusArmCannonDescriptors.Create(descriptors, drawingData), appearances, orientations);
    }

    /// <summary>The cover characters of <paramref name="cannon"/>, read from the cartridge in the order it keeps the cover pictures (#1636).</summary>
    internal static SamusArmCannonCoverCharacters DecodeCoverCharacters(SamusArmCannonSourceArtwork cannon, ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        byte[] planar = [.. ArmCannonTileSources.InSourceOrder.SelectMany(tile => Enumerable.Range(0, SamusArmCannonArtworkFormat.CoverTileByteCount)
            .Select(offset => bus.ReadCartridgeByte(SamusSourceDefinitions.CharacterDataBank.Value | (ArmCannonTileSources.Source(tile) + offset))))];
        return new SamusArmCannonCoverCharacters(cannon, new SuperMetroid.AssetExtraction.Rooms.Artwork.RoomCharacterAtlas(planar));
    }

    /// <summary>
    /// The orientation whose opening <paramref name="direction"/>'s cartridge tile list uploads (#2556): its closed frame
    /// uploads nothing and each opening frame the orientation's picture for that frame.
    /// </summary>
    /// <exception cref="InvalidDataException">The list uploads a closed-cover picture, names a source that is no cover picture, or does not open one orientation's pictures in order.</exception>
    private static SamusArmCannonCoverOrientation CoverOrientation(ISnesAddressSpace bus, SamusProjectileDirection direction)
    {
        int list = RomDataReader.ReadWordFixedBank(bus,
            SamusSourceDefinitions.TileListPointers.Value + direction.ToAimIndex() * 2);
        int Source(int frame) => RomDataReader.ReadWordFixedBank(bus,
            SamusSourceDefinitions.MovementBank.Value | (list + frame * 2));
        if (Source(SamusArmCannonCoverFrameCodec.ClosedFrame) != 0)
            throw new InvalidDataException($"Arm-cannon direction {direction} uploads a closed-cover tile.");
        // The first opening frame names the orientation, and every later frame must open the same one.
        SamusArmCannonCoverOrientation[] opened = [.. SamusArmCannonCoverFrameCodec.InOpeningOrder.Select(frame =>
        {
            int source = Source(SamusArmCannonCoverFrameCodec.CartridgeFrame(frame));
            if (!ArmCannonTileSources.TryDecode(source, out SamusArmCannonCoverTile tile))
                throw new InvalidDataException($"Arm-cannon direction {direction} names cover source ${source:X4}, which is no installed tile.");
            return tile.Frame == frame ? tile.Orientation
                : throw new InvalidDataException($"Arm-cannon direction {direction} does not open one orientation's cover pictures in order.");
        })];
        if (opened.Length == 0)
            throw new InvalidDataException($"Arm-cannon direction {direction} opens no cover picture.");
        if (opened.Any(orientation => orientation != opened[0]))
            throw new InvalidDataException($"Arm-cannon direction {direction} does not open one orientation's cover pictures in order.");
        return opened[0];
    }
}
