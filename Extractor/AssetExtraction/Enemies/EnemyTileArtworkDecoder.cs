using SuperMetroid.AssetExtraction.Areas.Ceres.Artwork;
using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Areas.Tourian.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Assets;
using SuperMetroid.AssetExtraction.Bosses.Botwoon.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Crocomire.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Crocomire;
using SuperMetroid.AssetExtraction.Bosses.Draygon.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Kraid.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Kraid;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Bosses.Phantoon.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley;
using SuperMetroid.AssetExtraction.Bosses.SporeSpawn.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Torizo;
using SuperMetroid.AssetExtraction.Bosses;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Enemies.Artwork;
using SuperMetroid.AssetExtraction.Escape.Artwork;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.World.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.Crocomire.Artwork;
using SuperMetroid.Core.Bosses.Crocomire;
using SuperMetroid.Core.Bosses.Kraid;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core;
using System.Buffers.Binary;
using System.Text;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// Decodes the artwork the enemies, bosses and areas compose their sheets from (#1636, #1637, #1638): their character
/// pages, compositions, BG2 frames and colours, straight from the cartridge.
/// </summary>
internal static partial class EnemyTileArtworkDecoder
{
    /// <summary>The SHA-256 of the retail graphics definitions' header pointers, joined in order.</summary>
    private const string RetailDefinitionIdsSha256 =
        "26EB49B1B4E24925A9A53D816B9FE5BBFB995EC4AD73B240A766E774E32A3D8B";

    /// <summary>The enemies', bosses' and areas' artwork in <paramref name="bus"/>.</summary>
    /// <exception cref="InvalidDataException">The cartridge's artwork is not the retail artwork's shape.</exception>
    internal static DecodedEnemyArtwork Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new DecodedEnemyArtwork(
            EnemyTileSourceArtwork.FromParts(EnemySheets(bus)),
            new BossSourceArtwork
            {
                CrocomireMelting = CrocomireMeltingArtwork.Compile(
                    new RoomCharacterAtlas(CrocomireMelt(bus, CrocomireMeltingIllustration.Flesh, CrocomireMeltingArtworkFormat.FleshByteCount)),
                    new RoomCharacterAtlas(CrocomireMelt(bus, CrocomireMeltingIllustration.BareSkull, CrocomireMeltingArtworkFormat.BareSkullByteCount)),
                    CrocomireMeltTilemap(bus, CrocomireMeltingSources.Tilemap(CrocomireMeltingIllustration.Flesh)),
                    CrocomireMeltTilemap(bus, CrocomireMeltingSources.Tilemap(CrocomireMeltingIllustration.BareSkull))),
                CrocomireSkeleton = CrocomireSkeletonArtwork.Load(Page(bus, CrocomireSourceDefinitions.SkeletonChunk(0),
                    CrocomireSkeletonCharacterDefinitions.TotalByteCount)),
                CrocomireBg2Frames = EnemyBg2FrameExtractor.Decode(bus, CrocomireBg2FrameDefinitions.Frames, EnemyBg2FrameLayout.MaximumComponents, "Crocomire", allowMixedOam: true),
                CrocomireColors = CrocomireColorExtractor.Decode(bus),
                TorizoSwaps = new TorizoSwapArtwork(TorizoSwapArtworkDefinitions.All.ToDictionary(page => page.Page,
                    page => Page(bus, TorizoSourceDefinitions.PageSources[page.Page], page.ByteCount))),
                PhantoonBg2Frames = EnemyBg2FrameExtractor.Decode(bus, PhantoonBg2FrameDefinitions.Frames, PhantoonBg2FrameDefinitions.MaximumComponents, "Phantoon"),
                PhantoonColors = PhantoonColorExtractor.Decode(bus),
                DraygonBg2Frames = EnemyBg2FrameExtractor.Decode(bus, DraygonBg2FrameDefinitions.Frames, DraygonBg2FrameDefinitions.MaximumComponents, "Draygon"),
                DraygonColors = DraygonColorExtractor.Decode(bus),
                KraidBackground = KraidBackground(bus),
                KraidColors = KraidColors(bus),
                MotherBrainBodyBg2Frames = EnemyBg2FrameExtractor.Decode(bus, MotherBrainBodyBg2FrameDefinitions.Frames, MotherBrainBodyBg2FrameDefinitions.MaximumComponents, "Mother Brain body", allowMixedOam: true),
                MotherBrainCorpse = Page(bus, MotherBrainSourceDefinitions.Corpse.Characters, MotherBrainCorpseSheet.ByteCount),
                MotherBrainEscapeText = Page(bus, EscapeSourceDefinitions.TextCharacters, EscapeTextSheetFormat.ByteCount),
                MotherBrainSpecialSprites = new MotherBrainSpecialSpriteArtworkCatalog(MotherBrainSpecialSpriteSheetDefinitions.All
                    .ToDictionary(sheet => sheet.Sheet,
                        sheet => Page(bus, MotherBrainSourceDefinitions.SpecialSprites.Sources[sheet.Sheet], sheet.ByteCount))),
                MotherBrainDeathColors = MotherBrainDeathColorExtractor.Decode(bus),
                BabyMetroidCutsceneColors = BabyMetroidCutsceneColorExtractor.Decode(bus),
                BabyMetroidColors = BabyMetroidColorExtractor.Decode(bus),
                ZebetiteColors = ZebetiteColorExtractor.Decode(bus),
                SporeSpawnColors = SporeSpawnColorExtractor.Decode(bus),
                BotwoonColors = BotwoonColorExtractor.Decode(bus),
                NorfairRidleyColors = NorfairRidleyColorExtractor.Decode(bus),
            },
            new AreaSourceArtwork
            {
                CeresDoor = CeresDoorExtractor.Decode(bus),
                CeresEscapeTiles = new CeresEscapeTileArtwork(CeresEscapeTileArtworkDefinitions.All.ToDictionary(page => page,
                    page => Page(bus, (int)EscapeSourceDefinitions.CeresEscapePageSources[page], page.ByteCount))),
                CeresEscapeOverlayTilemaps = CeresEscapeOverlayExtractor.Decode(bus),
                TourianStatueColors = TourianStatueColorExtractor.Decode(bus),
            });
    }

    /// <summary>The 4bpp character page of <paramref name="byteCount"/> bytes at <paramref name="source"/>.</summary>
    private static RoomCharacterAtlas Page(ISnesAddressSpace bus, SnesAddress source, int byteCount) => Page(bus, (int)source, byteCount);

    /// <summary>The 4bpp character page of <paramref name="byteCount"/> bytes at <paramref name="source"/>.</summary>
    private static RoomCharacterAtlas Page(ISnesAddressSpace bus, int source, int byteCount)
    {
        _ = RoomCharacterAtlasFormat.ValidateTileCount(byteCount);
        return new RoomCharacterAtlas(RomDataReader.ReadFixedBank(bus, source, byteCount));
    }

    /// <summary>
    /// The artwork the compiled graphics sets load, each once: every member enemy's, and the artwork three sets load for no
    /// enemy (#1686), with each one's colours and the compositions, frames and colours the enemy sheets draw.
    /// </summary>
    private static EnemyTileArtworkParts EnemySheets(ISnesAddressSpace bus)
    {
        var sheets = new Dictionary<EnemyDefinitionId, RoomCharacterAtlas>();
        var palettes = new Dictionary<EnemyDefinitionId, EnemyPaletteSheet>();
        var unplacedSheets = new Dictionary<UnplacedEnemyArtwork, RoomCharacterAtlas>();
        var unplacedPalettes = new Dictionary<UnplacedEnemyArtwork, EnemyPaletteSheet>();
        var headers = new List<int>();
        HashSet<EnemyDefinitionId> tiled = [.. EnemyTileSourceDefinitions.All.Select(source => source.DefinitionId)];
        foreach (EnemyDefinitionId enemy in Ensure.EveryMemberOnce(EnemyDefinitionIdKeys.ListedOrder).Where(tiled.Contains))
        {
            int headerWord = EnemyDefinitionIds.HeaderPointer(enemy);
            headers.Add(headerWord);
            (sheets[enemy], palettes[enemy]) = Sheet(bus, headerWord, EnemyTileSetDefinitions.ByteCounts[enemy], EnemyDefinitionIdKeys.Written.Of(enemy));
        }
        foreach (UnplacedEnemyArtwork artwork in EnemyTileSourceDefinitions.Unplaced)
        {
            int headerWord = EnemyHeaderWords.UnplacedArtworkHeaders.WordsByIdentity[artwork].Single();
            headers.Add(headerWord);
            (unplacedSheets[artwork], unplacedPalettes[artwork]) = Sheet(bus, headerWord, EnemyTileSetDefinitions.UnplacedByteCounts[artwork],
                UnplacedEnemyArtworkKeys.Written.Of(artwork));
        }
        if (sheets.Count + unplacedSheets.Count != EnemyTileArtworkFormat.RetailEntryCount)
            throw new InvalidDataException($"Expected {EnemyTileArtworkFormat.RetailEntryCount} retail enemy sheets; found {sheets.Count + unplacedSheets.Count}.");
        ValidateDefinitionIds(headers);
        return new EnemyTileArtworkParts
        {
            Sheets = sheets, Palettes = palettes, UnplacedSheets = unplacedSheets, UnplacedPalettes = unplacedPalettes,
            Spritemaps = EnemySpritemapExtractor.Decode(bus), ExtendedFrames = EnemyExtendedFrameExtractor.Decode(bus),
            GunshipLiftoff = GunshipLiftoff(bus), ProjectileSpritemaps = EnemyProjectileSpritemapExtractor.Decode(bus),
            MagdollitePaletteCycle = MagdollitePaletteCycleExtractor.Decode(bus), WorkRobotPaletteCycle = WorkRobotPaletteCycleExtractor.Decode(bus),
            ChozoAndTubeColors = ChozoAndTubeColorExtractor.Decode(bus), DachoraColors = DachoraColorExtractor.Decode(bus),
            AuxiliaryColors = EnemyAuxiliaryColorExtractor.Decode(bus),
        };
    }

    /// <summary>The character page and the colours of the graphics definition whose header is at <paramref name="headerWord"/>.</summary>
    /// <exception cref="InvalidDataException">The page is not the retail size, or a colour has its top bit set.</exception>
    private static (RoomCharacterAtlas Page, EnemyPaletteSheet Colours) Sheet(ISnesAddressSpace bus, int headerWord, int retailByteCount, string key)
    {
        int byteCount = RoomEnemyDefinitionReader.TileSetAt(bus, headerWord).ByteCount;
        if (byteCount != retailByteCount)
            throw new InvalidDataException($"Enemy tile sheet '{key}' tile size differs from retail.");
        RoomCharacterAtlas page = Page(bus, RoomEnemyDefinitionReader.TileDataSourceAt(bus, headerWord), byteCount);
        byte[] nativeColors = RomDataReader.ReadFixedBank(bus, RoomEnemyDefinitionReader.PaletteAddressAt(bus, headerWord),
            EnemyPaletteSheet.ColorCount * sizeof(ushort));
        var colors = new RgbColor[EnemyPaletteSheet.ColorCount];
        for (int color = 0; color < colors.Length; color++)
        {
            int word = BinaryPrimitives.ReadUInt16LittleEndian(nativeColors.AsSpan(color * 2));
            if (!ColourWordCodec.IsColorWord(checked((ushort)word)))
                throw new InvalidDataException($"Enemy ${headerWord:X4} palette has an unrepresentable high bit.");
            colors[color] = RgbColor.FromWordIgnoringTopBit(word);
        }
        return (page, new EnemyPaletteSheet(colors));
    }

    /// <summary>Checks the graphics definitions are the retail ones, by their header pointers.</summary>
    /// <exception cref="InvalidDataException">A retail definition is missing or substituted.</exception>
    internal static void ValidateDefinitionIds(IEnumerable<int> pointers)
    {
        string joined = string.Join(",", pointers.Order().Select(pointer => $"{pointer:X4}"));
        string hash = Convert.ToHexString(Sha256Hash.HashData(Encoding.ASCII.GetBytes(joined)));
        if (!string.Equals(hash, RetailDefinitionIdsSha256, StringComparison.Ordinal))
            throw new InvalidDataException("The cartridge omits or substitutes a retail enemy graphics definition.");
    }

    /// <summary>The gunship's takeoff pages, named by their place in the takeoff, which each transfer holds.</summary>
    private static GunshipLiftoffArtworkCatalog GunshipLiftoff(ISnesAddressSpace bus)
    {
        var frames = new Dictionary<ArtworkId, RoomCharacterAtlas>();
        for (int index = 0; index < GunshipLiftoffTransferDefinitions.Frames.Length; index++)
        {
            int pageSource = EnemySourceDefinitions.GunshipLiftoffPageSource(index);
            var planar = new byte[GunshipLiftoffCharacterDefinitions.ByteCount];
            for (int offset = 0; offset < planar.Length; offset++)
                planar[offset] = bus.ReadCartridgeByte(pageSource + offset);
            frames[GunshipLiftoffTransferDefinitions.Frames[index].Asset] = new RoomCharacterAtlas(planar);
        }
        return new GunshipLiftoffArtworkCatalog(frames);
    }

    /// <summary>One of Crocomire's melt pictures, gathered from the bands its copies read.</summary>
    private static byte[] CrocomireMelt(ICartridgeSource bus, CrocomireMeltingIllustration illustration, int byteCount)
    {
        var planar = new byte[byteCount];
        int bank = CrocomireMeltingSources.Graphics(illustration).Bank;
        for (int band = 0; band < CrocomireMeltingDefinitions.MeltImageBandCount; band++)
        {
            int imageByte = CrocomireMeltingSources.ImageByte(band);
            int source = CrocomireMeltingSources.SourceWord(illustration, band);
            for (int index = 0; index < CrocomireMeltingSourceDefinitions.CopyByteCount; index++)
                planar[imageByte + index] = bus.ReadCartridgeByte((int)new SnesAddress(checked((byte)bank), checked((ushort)(source + index))));
        }
        _ = RoomCharacterAtlasFormat.ValidateTileCount(byteCount);
        return planar;
    }

    /// <summary>The tilemap of one of Crocomire's melt pictures.</summary>
    /// <exception cref="InvalidDataException">The tilemap lacks its terminator.</exception>
    private static CrocomireMeltingTilemapDocument CrocomireMeltTilemap(ISnesAddressSpace bus, int sourceAddress)
    {
        var cells = new CrocomireMeltingTilemapCell[CrocomireMeltingArtworkFormat.TilemapCellCount];
        for (int index = 0; index < cells.Length; index++)
        {
            var word = new SnesBgTilemapWord(bus.ReadCartridgeWord(sourceAddress + index * 2));
            cells[index] = new CrocomireMeltingTilemapCell
            {
                TileIndex = word.CharacterIndex,
                Palette = word.PaletteIndex,
                Priority = word.HasPriority,
                FlipX = word.FlipHorizontally,
                FlipY = word.FlipVertically,
            };
        }
        if (bus.ReadCartridgeWord(sourceAddress + cells.Length * 2) != CartridgeFormatDefinitions.ListTerminator)
            throw new InvalidDataException($"Crocomire melt tilemap ${sourceAddress:X6} lacks its native terminator.");
        return new CrocomireMeltingTilemapDocument
        {
            Version = CrocomireMeltingArtworkFormat.TilemapVersion,
            Width = CrocomireMeltingArtworkFormat.TilemapWidth,
            Height = CrocomireMeltingArtworkFormat.TilemapHeight,
            Cells = cells,
        };
    }

    /// <summary>Kraid's BG2 body tilemaps, his heads' tilemaps and his room's background characters.</summary>
    private static KraidBackgroundArtwork KraidBackground(ISnesAddressSpace bus)
    {
        RoomBackgroundTilemapAtlas Body(int source)
        {
            byte[] native = RomDataReader.Decompress(bus, source, KraidWorkingMapDefinitions.SourceTilemapBytes);
            if (native.Length != KraidWorkingMapDefinitions.SourceTilemapBytes)
                throw new InvalidDataException($"Kraid's body tilemap at ${source:X6} is not {KraidWorkingMapDefinitions.SourceTilemapBytes} bytes.");
            return RoomBackgroundTilemapExtractor.Decode(native);
        }
        var heads = new Dictionary<KraidHeadFrame, KraidHeadTilemapAtlas>();
        foreach (KraidHeadFrame head in KraidHeadTilemapFormat.HeadsByMouthStage)
            heads.Add(head, KraidHeadTilemapAtlas.Decode(RomDataReader.ReadFixedBank(bus,
                KraidSourceDefinitions.CodeBank | KraidHeadArtworkDefinitions.Address(head),
                KraidWorkingMapDefinitions.HeadImageCells * sizeof(ushort))));
        return new KraidBackgroundArtwork(Body(KraidSourceDefinitions.UpperBodyTilemap), Body(KraidSourceDefinitions.LowerBodyTilemap), heads,
            Page(bus, KraidSourceDefinitions.RoomBackgroundTiles, KraidSourceDefinitions.RoomBackgroundTileBytes));
    }

    /// <summary>Kraid's five colour sources.</summary>
    internal static KraidColorCatalog KraidColors(ISnesAddressSpace bus) => new(new Dictionary<KraidPaletteSource, RgbColor[]>
    {
        [KraidPaletteSource.RoomBackdrop] = KraidColorRows(bus, KraidPaletteSource.RoomBackdrop),
        [KraidPaletteSource.InitialTarget] = KraidColorRows(bus, KraidPaletteSource.InitialTarget),
        [KraidPaletteSource.Health] = KraidColorRows(bus, KraidPaletteSource.Health),
        [KraidPaletteSource.Secondary] = KraidColorRows(bus, KraidPaletteSource.Secondary),
        [KraidPaletteSource.DeathArm] = KraidColorRows(bus, KraidPaletteSource.DeathArm),
    });

    /// <summary>The colours of one of Kraid's sources.</summary>
    /// <exception cref="InvalidDataException">A colour has its top bit set.</exception>
    private static RgbColor[] KraidColorRows(ISnesAddressSpace bus, KraidPaletteSource source)
    {
        int count = KraidPalettes.ColorCount(source);
        byte[] native = RomDataReader.ReadFixedBank(bus, KraidPaletteSources.SourceAddress(source), count * sizeof(ushort));
        var colors = new RgbColor[count];
        for (int index = 0; index < count; index++)
        {
            int word = BinaryPrimitives.ReadUInt16LittleEndian(native.AsSpan(index * 2));
            if (!ColourWordCodec.IsColorWord(checked((ushort)word)))
                throw new InvalidDataException($"Kraid {source} color {index} has an unrepresentable high bit.");
            colors[index] = RgbColor.FromWordIgnoringTopBit(word);
        }
        return colors;
    }
}
