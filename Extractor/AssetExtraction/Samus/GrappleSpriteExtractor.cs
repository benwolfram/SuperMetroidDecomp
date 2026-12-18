using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Extracts attribute words, not the adjacent instruction timers or control flow.</summary>
public static partial class GrappleSpriteExtractor
{
    /// <summary>Decodes the endpoint OBJ attributes and four rope-animation attribute words into editable tile, palette, priority, and flip selections.</summary>
    /// <param name="bus">Import-capable cartridge source for endpoint operand $94:B13D and rope operands $94:B18D/B191/B195/B199.</param>
    /// <returns>A new UTF-8 JSON buffer with one endpoint style and four segment styles; tile coordinates use the shared sixteen-column OBJ character grid.</returns>
    /// <remarks>Adjacent duration words, rope layout, connection state, and animation control flow remain compiled and are not serialized.</remarks>
    /// <exception cref="ArgumentException"><paramref name="bus"/> does not provide cartridge import access, including null.</exception>
    internal static GrappleSprites Decode(ISnesAddressSpace bus)
    {
        SpritePart Read(int address)
        {
            var attributes = new SnesObjAttributeWord(RomDataReader.ReadWordFixedBank(bus, address));
            return SpritePart.Single(attributes.TileNumber, attributes.PaletteIndex, attributes.Depth,
                (attributes.FlipHorizontally ? PictureFlip.Horizontal : 0) | (attributes.FlipVertically ? PictureFlip.Vertical : 0));
        }
        // The rope's timed records hold its pictures' appearances in the order its animation shows them.
        return new(Read(SamusSourceDefinitions.GrappleEndpointAttributes.Value),
            GrappleSheetDefinitions.RopePattern.Select((picture, frame) => (picture, frame)).ToDictionary(entry => entry.picture,
                entry => Read(SegmentAttributeAddress(entry.frame))));
    }

    /// <summary>
    /// The cartridge address of rope frame <paramref name="frame"/>'s attribute word, past the duration word of its timed
    /// record.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The rope has no such frame.</exception>
    internal static int SegmentAttributeAddress(int frame) =>
        SamusSourceDefinitions.GrappleSegmentAttributes.Value
        + Ensure.BetweenInclusive(0, GrappleSpriteDefinitions.SegmentFrameCount - 1, frame) * SamusSourceDefinitions.GrappleSegmentRecordBytes;
}
