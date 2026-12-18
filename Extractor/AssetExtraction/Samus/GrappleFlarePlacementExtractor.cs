using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads the Grapple flare's offsets for the ten aiming directions, not its physical hand origins.</summary>
internal static partial class GrappleFlarePlacementExtractor
{
    /// <summary>The Grapple flare's offset from Samus's drawing origin for each direction of the standing and running rows.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static ChargeFlarePlacements Decode(ISnesAddressSpace bus)
    {
        var offsets = new Dictionary<ChargeFlarePlacement, Offset16<RoomPixels>>();
        foreach (ChargeFlarePlacement placement in ChargeFlarePlacements.Placements(ChargeFlareSource.Grapple))
        {
            int x = placement.Running ? SamusSourceDefinitions.GrappleRunningFlareX.Value : SamusSourceDefinitions.GrappleDefaultFlareX.Value;
            int y = placement.Running ? SamusSourceDefinitions.GrappleRunningFlareY.Value : SamusSourceDefinitions.GrappleDefaultFlareY.Value;
            int row = SamusProjectileDirectionCodec.FlarePlacementRow(placement.Aim);
            offsets.Add(placement, Offset16<RoomPixels>.Of(unchecked((short)RomDataReader.ReadWordFixedBank(bus, x + row * 2)),
                unchecked((short)RomDataReader.ReadWordFixedBank(bus, y + row * 2))));
        }
        return ChargeFlarePlacements.Grapple(offsets);
    }
}
