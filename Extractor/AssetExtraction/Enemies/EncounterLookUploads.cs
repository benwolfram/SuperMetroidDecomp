using SuperMetroid.Core.Areas.Tourian;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Areas.Ceres.Artwork;
using SuperMetroid.AssetExtraction.Areas.Escape;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Crocomire;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Torizo;
using SuperMetroid.AssetExtraction.Escape.Artwork;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.Crocomire.Artwork;
using SuperMetroid.Core.Bosses.Torizo;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Gunship;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// The authored looks each encounter shows as it plays out, and what each copies over the cartridge's sprite characters
/// (#1392, #1406, #1463, #1538), which only the extractor knows. A look shows every copy of the looks before it and its own,
/// in order, over the characters its room's load leaves: the extractor composes each frame's finished picture of a look from
/// them, and gameplay names only the look.
/// </summary>
internal static partial class EncounterLookUploads
{
    /// <summary>The composed encounters in the order a graphics set's looks are listed (#2567).</summary>
    private static readonly IReadOnlyList<ComposedEncounter> EncounterOrder = Ensure.EveryMemberOnce<ComposedEncounter>(
    [
        ComposedEncounter.DraygonEvirs,
        ComposedEncounter.Gunship,
        ComposedEncounter.Crocomire,
        ComposedEncounter.BombTorizo,
        ComposedEncounter.GoldenTorizo,
        ComposedEncounter.CeresEscape,
        ComposedEncounter.CeresElevatorDoor,
        ComposedEncounter.MotherBrain,
        ComposedEncounter.RidleyStatue,
        ComposedEncounter.PhantoonStatue,
    ]);

    /// <summary>The escape timer's tile pages in the order their copies are uploaded (#2567): the first, then the second.</summary>
    private static readonly IReadOnlyList<EscapeTimerTilePage> TimerPages = Ensure.EveryMemberOnce<EscapeTimerTilePage>(
    [
        EscapeTimerTilePage.First,
        EscapeTimerTilePage.Second,
    ]);

    /// <summary>
    /// The encounters each enemy whose graphics set loads it plays, and which a room placing it shows: the Tourian statue
    /// scene plays both sprite statues' eyes.
    /// </summary>
    private static readonly Dictionary<EnemyDefinitionId, ComposedEncounter[]> ByEncounter = new()
    {
        [EnemyDefinitionId.DraygonBody] = [ComposedEncounter.DraygonEvirs],
        [EnemyDefinitionId.ShipTop] = [ComposedEncounter.Gunship],
        [EnemyDefinitionId.Crocomire] = [ComposedEncounter.Crocomire],
        [EnemyDefinitionId.BombTorizo] = [ComposedEncounter.BombTorizo],
        [EnemyDefinitionId.GoldenTorizo] = [ComposedEncounter.GoldenTorizo],
        [EnemyDefinitionId.RidleyCeres] = [ComposedEncounter.CeresEscape],
        [EnemyDefinitionId.MotherBrainHead] = [ComposedEncounter.MotherBrain],
        [EnemyDefinitionId.TourianStatue] = [ComposedEncounter.RidleyStatue, ComposedEncounter.PhantoonStatue],
    };

    /// <summary>The sprite statue each statue-eye encounter is, which the statue's eye pictures are of.</summary>
    private static readonly Dictionary<ComposedEncounter, TourianSpriteStatue> StatueEyes = new()
    {
        [ComposedEncounter.RidleyStatue] = TourianSpriteStatue.Ridley,
        [ComposedEncounter.PhantoonStatue] = TourianSpriteStatue.Phantoon,
    };

    /// <summary>The boss statue each sprite statue is, whose window of the statue strip holds its eye pictures.</summary>
    private static readonly Dictionary<TourianSpriteStatue, TourianStatue> StatueOf = new()
    {
        [TourianSpriteStatue.Ridley] = TourianStatue.Ridley,
        [TourianSpriteStatue.Phantoon] = TourianStatue.Phantoon,
    };

    /// <summary>The sprite character each sprite statue's eye pictures land on.</summary>
    private static readonly Dictionary<TourianSpriteStatue, int> StatueEyesFirstCharacter = new()
    {
        [TourianSpriteStatue.Ridley] = EncounterCharacterPlacementDefinitions.RidleyStatueEyesFirstCharacter,
        [TourianSpriteStatue.Phantoon] = EncounterCharacterPlacementDefinitions.PhantoonStatueEyesFirstCharacter,
    };

    /// <summary>Draygon's look once her opening has readied the Evirs she releases.</summary>
    internal static ComposedLook DraygonEvirsLook { get; } = new(ComposedEncounter.DraygonEvirs, "Evirs");

    /// <summary>Mother Brain's look once her rise has copied her legs.</summary>
    internal static ComposedLook MotherBrainLegsLook { get; } = new(ComposedEncounter.MotherBrain, "Legs");

    /// <summary>Mother Brain's look once her rise has copied her attacks back over her legs.</summary>
    internal static ComposedLook MotherBrainAttackLook { get; } = new(ComposedEncounter.MotherBrain, "Attack");

    /// <summary>Mother Brain's look once the finish-off has copied the Baby Metroid.</summary>
    internal static ComposedLook MotherBrainBabyLook { get; } = new(ComposedEncounter.MotherBrain, "Baby");

    /// <summary>Mother Brain's look once the Baby's cutscene has copied her attacks again.</summary>
    internal static ComposedLook MotherBrainAttackAgainLook { get; } = new(ComposedEncounter.MotherBrain, "AttackAgain");

    /// <summary>Mother Brain's look once her death has copied her corpse.</summary>
    internal static ComposedLook MotherBrainCorpseLook { get; } = new(ComposedEncounter.MotherBrain, "Corpse");

    /// <summary>Mother Brain's look once her death has copied the escape timer.</summary>
    internal static ComposedLook MotherBrainEscapeTimerLook { get; } = new(ComposedEncounter.MotherBrain, "EscapeTimer");

    /// <summary>Mother Brain's look once her death has copied the escape message.</summary>
    internal static ComposedLook MotherBrainEscapeTextLook { get; } = new(ComposedEncounter.MotherBrain, "EscapeText");

    /// <summary>Mother Brain's look once her death has copied the exploded escape door.</summary>
    internal static ComposedLook MotherBrainExplodedDoorLook { get; } = new(ComposedEncounter.MotherBrain, "ExplodedDoor");

    /// <summary>
    /// Mother Brain's looks after her room's load, in the order she shows them, each with the sheet whose pages it copies:
    /// her legs and the attack pages they covered as she rises, the Baby, her attack pages again as the Baby's cutscene
    /// ends, her corpse, the escape timer and message, and the exploded escape door.
    /// </summary>
    private static readonly MotherBrainLook[] MotherBrainLooks =
    [
        new(MotherBrainLegsLook, MotherBrainSpriteSheet.Legs),
        new(MotherBrainAttackLook, MotherBrainSpriteSheet.Attack),
        new(MotherBrainBabyLook, MotherBrainSpriteSheet.BabyMetroid),
        new(MotherBrainAttackAgainLook, MotherBrainSpriteSheet.Attack),
        new(MotherBrainCorpseLook, MotherBrainSpriteSheet.Corpse),
        new(MotherBrainEscapeTimerLook, MotherBrainSpriteSheet.EscapeTimer),
        new(MotherBrainEscapeTextLook, MotherBrainSpriteSheet.EscapeText),
        new(MotherBrainExplodedDoorLook, MotherBrainSpriteSheet.ExplodedDoor),
    ];

    /// <summary>
    /// The encounter each artwork a graphics set loads for no one enemy readies (#1989): the Ceres door header's characters,
    /// whose own look the elevator room's blocked door shows.
    /// </summary>
    private static readonly Dictionary<UnplacedEnemyArtwork, ComposedEncounter> ByArtwork = new()
    {
        [UnplacedEnemyArtwork.CeresDoors] = ComposedEncounter.CeresElevatorDoor,
    };

    /// <summary>
    /// The enemies that show the looks of an encounter their set's artwork readies, which a room placing them shows (#1989):
    /// of the Ceres doors and walls, only the elevator room's blocked door, whose initialization alone copies its own look
    /// ($A6:F739).
    /// </summary>
    private static readonly Dictionary<EnemyDefinitionId, ComposedEncounter> ShownByArtworkLook = new()
    {
        [EnemyDefinitionId.CeresElevatorDoor] = ComposedEncounter.CeresElevatorDoor,
    };

    /// <summary>
    /// The encounters the records of graphics set <paramref name="set"/> play, in encounter order: its members' and its
    /// artwork's for no one enemy.
    /// </summary>
    internal static IReadOnlyList<ComposedEncounter> Of(RoomEnemyGraphicsSetMembers set)
    {
        RoomEnemyGraphicsSetMember[] records = Ensure.NotNull(set).Records.ToArray();
        IEnumerable<ComposedEncounter> members = records.Select(record => record.DefinitionId).OfType<EnemyDefinitionId>()
            .Where(ByEncounter.ContainsKey).SelectMany(enemy => ByEncounter[enemy]);
        IEnumerable<ComposedEncounter> artwork = records.Select(record => record.Unplaced).OfType<UnplacedEnemyArtwork>()
            .Where(ByArtwork.ContainsKey).Select(unplaced => ByArtwork[unplaced]);
        HashSet<ComposedEncounter> played = [.. members.Concat(artwork)];
        return [.. EncounterOrder.Where(played.Contains)];
    }

    /// <summary>
    /// Whether a room of <paramref name="state"/> shows <paramref name="encounter"/>'s looks after its load (#1648): the state
    /// places an enemy that plays the encounter, or one that shows the look its set's artwork readies (#1989); a room whose
    /// state shows no look of an encounter keeps its load there.
    /// </summary>
    internal static bool ShownIn(ComposedEncounter encounter, RoomStateSettings state)
    {
        foreach (RoomEnemyPlacement record in Ensure.NotNull(state).EnemyPopulation.Placements.Span)
        {
            if (ByEncounter.TryGetValue(record.DefinitionId, out ComposedEncounter[]? played) && played.Contains(encounter))
                return true;
            if (ShownByArtworkLook.TryGetValue(record.DefinitionId, out ComposedEncounter shown) && shown == encounter)
                return true;
        }
        return false;
    }

    /// <summary>
    /// The encounter gameplay shows <paramref name="encounter"/>'s looks as, or none for an encounter whose looks gameplay
    /// never shows: each of its frames is drawn in one look only, which is its one finished picture.
    /// </summary>
    /// <exception cref="InvalidDataException">The encounter is not one the extractor composes.</exception>
    internal static EncounterArtwork? ShownAs(ComposedEncounter encounter) => encounter switch
    {
        ComposedEncounter.DraygonEvirs or ComposedEncounter.MotherBrain => null,
        ComposedEncounter.Gunship => EncounterArtwork.Gunship,
        ComposedEncounter.Crocomire => EncounterArtwork.Crocomire,
        ComposedEncounter.BombTorizo => EncounterArtwork.BombTorizo,
        ComposedEncounter.GoldenTorizo => EncounterArtwork.GoldenTorizo,
        ComposedEncounter.CeresEscape => EncounterArtwork.CeresEscape,
        ComposedEncounter.CeresElevatorDoor => EncounterArtwork.CeresElevatorDoor,
        ComposedEncounter.RidleyStatue or ComposedEncounter.PhantoonStatue => TourianSpriteStatueEyeLookDefinitions.Encounters[StatueEyes[encounter]],
        _ => throw new InvalidDataException($"Undefined {nameof(ComposedEncounter)} {encounter}."),
    };

    /// <summary><paramref name="encounter"/>'s looks in the order it shows them, its room's load first.</summary>
    /// <exception cref="InvalidDataException">The encounter is not one the extractor composes.</exception>
    internal static IReadOnlyList<ComposedLook> Looks(ComposedEncounter encounter) =>
        [ComposedLook.Loaded(encounter), .. Authored(encounter).Select(look => look.Look)];

    /// <summary>
    /// <paramref name="encounter"/>'s looks after its room's load, in the order it shows them, each with what it copies: a
    /// Torizo's look is the authored artwork look it shows, and Mother Brain's the sheet whose pages it copies.
    /// </summary>
    /// <exception cref="InvalidDataException">The encounter is not one the extractor composes.</exception>
    private static IReadOnlyList<AuthoredLook> Authored(ComposedEncounter encounter) => encounter switch
    {
        ComposedEncounter.DraygonEvirs => [new(DraygonEvirsLook, installed => [new(EncounterCharacterPlacementDefinitions.EvirFirstCharacter,
            Whole(installed.EnemyTiles.TilesOf(EnemyDefinitionId.Evir), EncounterCharacterPlacementDefinitions.EvirByteCount, "the Evir tiles"))])],
        ComposedEncounter.Gunship => [new(ComposedLook.Of(encounter, GunshipTakeoffDefinitions.TakeoffLook), installed =>
            [.. Enumerable.Range(0, GunshipLiftoffTransferDefinitions.Frames.Length).Select(page =>
                new EncounterArtworkUpload(EncounterCharacterPlacementDefinitions.GunshipFirstCharacter
                        + page * (GunshipLiftoffCharacterDefinitions.ByteCount / SpriteCharacterTableLayout.CharacterByteCount),
                    Whole(installed.Resolve(GunshipLiftoffTransferDefinitions.Frames[page].Asset), GunshipLiftoffCharacterDefinitions.ByteCount,
                        $"{GunshipLiftoffTransferDefinitions.Frames[page].Asset}")))])],
        ComposedEncounter.Crocomire => [new(ComposedLook.Of(encounter, CrocomireSkeletonLookDefinitions.SkeletonLook), installed =>
            [.. Enumerable.Range(0, CrocomireSkeletonCharacterDefinitions.ChunkCount).Select(chunk =>
                new EncounterArtworkUpload(SkeletonFirstCharacter(chunk),
                    Whole((installed.BossTiles.CrocomireSkeleton ?? throw new InvalidDataException(
                        "Decoded Crocomire artwork is missing its skeleton characters.")).Chunk(chunk), CrocomireSkeletonCharacterDefinitions.ChunkByteCount,
                        $"Crocomire skeleton chunk {chunk}")))])],
        ComposedEncounter.BombTorizo => [.. TorizoLookUploadDefinitions.BombEncounterLooks.Select(look => new AuthoredLook(
            ComposedLook.Of(encounter, look.Of(EncounterArtwork.BombTorizo)), installed => Torizo(look, installed)))],
        ComposedEncounter.GoldenTorizo => [.. TorizoLookUploadDefinitions.GoldenSequence.Select(look => new AuthoredLook(
            ComposedLook.Of(encounter, look.Of(EncounterArtwork.GoldenTorizo)), installed => Torizo(look, installed)))],
        ComposedEncounter.CeresEscape => [new(ComposedLook.Of(encounter, CeresEscapeWarningLookDefinitions.WarningLook), installed =>
            [.. TimerPages.Select(page => Timer(page, installed)),
                .. Enumerable.Range(0, CeresWarningTextPageDefinitions.PageCount).Select(page => Warning(page, installed))])],
        ComposedEncounter.CeresElevatorDoor => [new(ComposedLook.Of(encounter, CeresElevatorDoorLookDefinitions.OverlayLook), installed =>
            [new(EncounterCharacterPlacementDefinitions.CeresDoorFirstCharacter,
                Whole((installed.AreaTiles.CeresDoor ?? throw new InvalidDataException("Decoded area artwork has no Ceres door visuals.")).Characters,
                    CeresDoorVisualFormat.CharacterBytes, "the Ceres door characters"))])],
        ComposedEncounter.MotherBrain => [.. MotherBrainLooks.Select(look => new AuthoredLook(look.Look, installed => MotherBrainPages(look.Sheet, installed)))],
        ComposedEncounter.RidleyStatue or ComposedEncounter.PhantoonStatue => [.. StatueEyeLooks(StatueEyes[encounter])],
        _ => throw new InvalidDataException($"Undefined {nameof(ComposedEncounter)} {encounter}."),
    };

    /// <summary>
    /// <paramref name="statue"/>'s eye looks (#2625): each of its eye pictures, which its animation copies whole over the
    /// statue's sprite characters, so each look shows its own picture whichever showed before it.
    /// </summary>
    private static IEnumerable<AuthoredLook> StatueEyeLooks(TourianSpriteStatue statue) =>
        RoomFxBlockAnimationPictures.TourianStatuePictures.Select(picture => new AuthoredLook(
            new ComposedLook(StatueEyeEncounter(statue), TourianSpriteStatueEyeLookDefinitions.LookNames[picture]),
            installed => [new EncounterArtworkUpload(StatueEyesFirstCharacter[statue], installed.AnimatedTiles.TourianStatuePicture(StatueOf[statue], picture))]));

    /// <summary>The statue-eye encounter of <paramref name="statue"/>.</summary>
    private static ComposedEncounter StatueEyeEncounter(TourianSpriteStatue statue) => StatueEyes.Single(entry => entry.Value == statue).Key;

    /// <summary>The turn of <paramref name="look"/> in <paramref name="encounter"/>'s authored sequence of looks, zero for the room's load.</summary>
    /// <exception cref="InvalidDataException">The look is none of the encounter's.</exception>
    internal static int IndexOf(ComposedEncounter encounter, ComposedLook look)
    {
        int index = look.Encounter == encounter ? Looks(encounter).ToList().IndexOf(look)
            : throw new InvalidDataException($"{encounter} has no look {look}.");
        return index >= 0 ? index : throw new InvalidDataException($"{encounter} has no look {look}.");
    }

    /// <summary>What each of <paramref name="encounter"/>'s looks copies, resolved against <paramref name="extracted"/>: nothing for the room's load.</summary>
    /// <exception cref="InvalidDataException">The extracted artwork lacks a look's characters.</exception>
    internal static EncounterLookSteps Steps(ComposedEncounter encounter, IEncounterArtwork installed)
    {
        Ensure.NotNull(installed);
        return new(encounter, [new EncounterLookStep(ComposedLook.Loaded(encounter), []),
            .. Authored(encounter).Select(look => new EncounterLookStep(look.Look, look.Copies(installed)))]);
    }

    /// <summary>What Torizo artwork look <paramref name="look"/> copies, in the order its copies land, each where the cartridge copies it.</summary>
    private static EncounterArtworkUpload[] Torizo(TorizoArtworkLook look, IBossSpriteCharacterArtwork installed)
    {
        TorizoSwapArtwork artwork = installed.BossTiles.TorizoSwaps;
        return [.. TorizoLookUploadDefinitions.Uploads[look].Select(upload => new EncounterArtworkUpload(upload.FirstCharacter,
            Whole(artwork.Characters(upload.Page, upload.PageByte, upload.ByteCount), upload.ByteCount, $"Torizo artwork look {look}")))];
    }

    /// <summary>Escape timer page <paramref name="page"/>, where the cartridge copies it.</summary>
    private static EncounterArtworkUpload Timer(EscapeTimerTilePage page, IArtworkContent installed) =>
        new(EscapeTimerTilePageTransfers.FirstCharacterOf(page),
            Whole(installed.Resolve(EscapeTimerTilePages.AssetOf(page)), EscapeTimerTilePageTransfers.ByteCountOf(page), $"escape timer page {page}"));

    /// <summary>Ceres warning page <paramref name="page"/>, where the cartridge copies it.</summary>
    private static EncounterArtworkUpload Warning(int page, IAreaSpriteCharacterArtwork installed) =>
        new(CeresWarningGlyphDefinitions.WarningFirstCharacter + CeresWarningTextPages.ByteOffset(page) / SpriteCharacterTableLayout.CharacterByteCount,
            installed.AreaTiles.CeresEscapeTiles
                .TryResolve(CeresEscapeTileArtworkDefinitions.WarningText, CeresWarningTextPages.ByteOffset(page), CeresWarningTextPages.ByteCount(page),
                    out ReadOnlyMemory<byte> characters)
                ? characters
                : throw new InvalidDataException($"Decoded Ceres escape warning text has no characters for warning page {page}."));

    /// <summary>Every page of Mother Brain's <paramref name="sheet"/>, in order, each where the cartridge copies it.</summary>
    /// <exception cref="InvalidDataException">The extracted artwork lacks the sheet.</exception>
    private static IReadOnlyList<EncounterArtworkUpload> MotherBrainPages(MotherBrainSpriteSheet sheet, IEncounterArtwork installed)
    {
        switch (sheet)
        {
            case MotherBrainSpriteSheet.Corpse:
                RoomCharacterAtlas corpse = installed.BossTiles.MotherBrainCorpse;
                return [.. Enumerable.Range(0, MotherBrainCorpseSheet.RowCount).Select(page => new EncounterArtworkUpload(
                    MotherBrainCorpseSheet.PageFirstCharacter(page), corpse.Characters.Slice(MotherBrainCorpseSheet.PageOffset(page), MotherBrainCorpseSheet.PageByteCount)))];
            case MotherBrainSpriteSheet.EscapeTimer:
                return [.. TimerPages.Select(page => Timer(page, installed))];
            case MotherBrainSpriteSheet.EscapeText:
                RoomCharacterAtlas text = installed.BossTiles.MotherBrainEscapeText;
                return [.. Enumerable.Range(0, EscapeTextSheetFormat.PageCount).Select(page => new EncounterArtworkUpload(
                    EscapeTextPages.PageFirstCharacter(page), text.Characters.Slice(EscapeTextPages.PageOffset(page), EscapeTextPages.PageByteCount(page))))];
            case MotherBrainSpriteSheet.Legs:
            case MotherBrainSpriteSheet.BabyMetroid:
            case MotherBrainSpriteSheet.Attack:
            case MotherBrainSpriteSheet.ExplodedDoor:
                MotherBrainSpecialSpriteSheetDefinition definition = MotherBrainSpecialSpriteSheetDefinitions.All.Single(special => special.Sheet == sheet);
                MotherBrainSpecialSpriteArtworkCatalog artwork = installed.BossTiles.MotherBrainSpecialSprites;
                return [.. Enumerable.Range(0, definition.PageCount).Select(page => new EncounterArtworkUpload(
                    MotherBrainSpecialSprites.PageFirstCharacter(definition, page), artwork.Get(definition.Sheet).Characters.Slice(
                        page * MotherBrainSpecialSpriteSheetDefinition.PageByteCount, MotherBrainSpecialSpriteSheetDefinition.PageByteCount)))];
            default:
                throw new InvalidDataException($"Undefined {nameof(MotherBrainSpriteSheet)} {sheet}.");
        }
    }

    /// <summary>The first <paramref name="byteCount"/> bytes of <paramref name="characters"/>, which the cartridge copies.</summary>
    /// <exception cref="InvalidDataException">The extracted characters are fewer.</exception>
    private static ReadOnlyMemory<byte> Whole(ReadOnlyMemory<byte> characters, int byteCount, string what) =>
        characters.Length >= byteCount ? characters[..byteCount]
            : throw new InvalidDataException($"Decoded {what} hold {characters.Length} bytes; the cartridge copies {byteCount}.");

    /// <summary>The character skeleton chunk <paramref name="chunk"/> begins at: rows of the first region, then of the second.</summary>
    private static int SkeletonFirstCharacter(int chunk) => chunk < EncounterCharacterPlacementDefinitions.SkeletonFirstRegionRows
        ? EncounterCharacterPlacementDefinitions.SkeletonFirstRegionCharacter + chunk * EncounterCharacterPlacementDefinitions.SkeletonCharactersPerRow
        : EncounterCharacterPlacementDefinitions.SkeletonSecondRegionCharacter + (chunk - EncounterCharacterPlacementDefinitions.SkeletonFirstRegionRows) * EncounterCharacterPlacementDefinitions.SkeletonCharactersPerRow;

    /// <summary>One of an encounter's looks after its room's load, with what it copies.</summary>
    /// <param name="Look">The look.</param>
    /// <param name="Copies">What the look copies, in the order its copies land, resolved against the extracted artwork.</param>
    private readonly partial record struct AuthoredLook(ComposedLook Look, Func<IEncounterArtwork, IReadOnlyList<EncounterArtworkUpload>> Copies);

    /// <summary>One of Mother Brain's looks after her room's load.</summary>
    /// <param name="Look">The look.</param>
    /// <param name="Sheet">The sheet whose pages the look copies.</param>
    private readonly partial record struct MotherBrainLook(ComposedLook Look, MotherBrainSpriteSheet Sheet);
}
