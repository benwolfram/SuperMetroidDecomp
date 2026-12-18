using SuperMetroid.AssetExtraction.World.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using System.Collections.Immutable;
using SuperMetroid.AssetExtraction.Enemies;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// Reads the extended enemy frames' sprite components, without their hitbox pointers or any instruction or callback
/// words.
/// </summary>
internal static partial class EnemyExtendedFrameExtractor
{
    /// <summary>Each named extended frame's sprite components, each frame displayed as itself.</summary>
    /// <exception cref="InvalidDataException">A frame's header or components are not as its run requires.</exception>
    internal static EnemyExtendedFrameCatalog Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var frames = new Dictionary<EnemyFrameId, EnemyExtendedDrawComponent[]>();
        foreach (EnemyFrameName definition in EnemyExtendedFrameDefinitions.Frames)
        {
            if (!frames.TryAdd(definition.Frame, ExtractComponents(bus, definition)))
                throw new InvalidDataException($"Extended enemy frame {definition.Name} repeats a visual identity.");
        }
        return new EnemyExtendedFrameCatalog(frames, EnemyExtendedFrameDefinitions.Frames.ToDictionary(frame => frame.Frame, frame => frame.Frame));
    }

    /// <summary>The sprite components of one extended frame, without its gameplay-owned hitboxes.</summary>
    private static EnemyExtendedDrawComponent[] ExtractComponents(
        ISnesAddressSpace bus, EnemyFrameName definition)
    {
        Ensure.NotNull(bus);
        SnesAddress location = EnemyFrameCartridgeLookup.Of(definition.Frame);
        int bank = location.Bank;
        int pointer = location.Offset;
        int baseAddress = ((int)SnesAddress.InBank(bank, pointer));
        int count = bus.ReadCartridgeByte(baseAddress);
        int padding = bus.ReadCartridgeByte(((int)SnesAddress.InBank(bank, unchecked((ushort)(pointer + 1)))));
        // A header's byte after the component count is drawing metadata its run states (Ceres steam's header is $1001):
        // the generic drawing/collision walkers consume its low byte as one component and retain the high byte.
        EnemyExtendedFrameRun run = EnemyExtendedFrameFamilies.RunOf(definition.Frame);
        bool bg2Only = run.Layers == EnemyExtendedFrameLayers.Bg2Only;
        bool besideBg2 = run.Layers == EnemyExtendedFrameLayers.SpritesBesideBg2;
        if (count < 1 || count > run.MaximumComponents ||
            padding != run.HeaderHighByte)
            throw new InvalidDataException(
                $"Extended frame ${bank:X2}:{pointer:X4} has invalid component header.");
        var components = new List<EnemyExtendedDrawComponent>(count);
        int totalParts = 0;
        for (int index = 0; index < count; index++)
        {
            int record = unchecked((ushort)(pointer + 2 + index * 8));
            int x = unchecked((short)bus.ReadCartridgeWordFixedBank(((int)SnesAddress.InBank(bank, record))));
            int y = unchecked((short)bus.ReadCartridgeWordFixedBank(((int)SnesAddress.InBank(bank, unchecked((ushort)(record + 2))))));
            int spritePointer = bus.ReadCartridgeWordFixedBank(((int)SnesAddress.InBank(bank, unchecked((ushort)(record + 4)))));
            if (bus.ReadCartridgeWordFixedBank(((int)SnesAddress.InBank(bank, spritePointer))) ==
                EnemySourceDefinitions.Bg2StreamMarker)
            {
                // Multipart bodies combine ordinary OAM with BG2 streams
                // in one native extended root. Its BG2 half is extracted
                // separately, never misrepresented as sprite artwork.
                if (bg2Only || besideBg2)
                    continue;
                throw new InvalidDataException(
                    $"Extended frame ${bank:X2}:{pointer:X4} contains a BG2 command, not OAM.");
            }
            if (bg2Only)
                throw new InvalidDataException(
                    $"BG2-only frame ${bank:X2}:{pointer:X4} unexpectedly contains ordinary OAM.");
            SpritePart[] parts = EnemySpritemapExtractor.ExtractParts(bus, bank, spritePointer);
            totalParts += parts.Length;
            if (totalParts > EnemySpritemapExtractor.MaximumParts)
                throw new InvalidDataException($"Extended enemy frame {definition.Name} exceeds OAM capacity.");
            components.Add(new EnemyExtendedDrawComponent(new(x, y), EnemySpritemapParts.FromOwnedArray(parts)));
        }
        if (components.Count == 0 && !bg2Only)
            throw new InvalidDataException($"Extended enemy frame {definition.Name} has no OAM.");
        if (components.Count > EnemyExtendedFrameBounds.MaximumSpriteComponents(definition))
            throw new InvalidDataException($"Extended enemy frame {definition.Name} exceeds component capacity.");
        return components.ToArray();
    }
}
