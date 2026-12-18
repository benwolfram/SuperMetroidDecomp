using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads the beam-charge flare's offsets for the ten aiming directions and the standing turns.</summary>
internal static partial class ChargeFlarePlacementExtractor
{
    /// <summary>The beam-charge flare's offset from Samus's drawing origin for each direction of the standing and running rows and the standing rows' turns.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static BeamFlarePlacements Decode(ISnesAddressSpace bus)
    {
        var offsets = new Dictionary<ChargeFlarePlacement, Offset16<RoomPixels>>();
        foreach (ChargeFlarePlacement placement in ChargeFlarePlacements.Placements(ChargeFlareSource.Beam))
        {
            int x = placement.Running ? SamusSourceDefinitions.ChargeFlareRunningXOffsets.Value : SamusSourceDefinitions.ChargeFlareDefaultXOffsets.Value;
            int y = placement.Running ? SamusSourceDefinitions.ChargeFlareRunningYOffsets.Value : SamusSourceDefinitions.ChargeFlareDefaultYOffsets.Value;
            int row = SamusProjectileDirectionCodec.FlarePlacementRow(placement.Aim);
            offsets.Add(placement, Offset16<RoomPixels>.Of(unchecked((short)RomDataReader.ReadWordFixedBank(bus, x + row * 2)),
                unchecked((short)RomDataReader.ReadWordFixedBank(bus, y + row * 2))));
        }
        return new BeamFlarePlacements(offsets);
    }
}
