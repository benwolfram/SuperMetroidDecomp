using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Cinematics;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>
/// Decodes the ending's Mode-7 floors, reward icon, object pages, tilemaps and sprite families from the cartridge. They only
/// compose the ending's sheets, so they are decoded in memory and nothing of them is filed.
/// </summary>
internal static partial class EndingArtworkDecoder
{
    /// <summary>The three floor scenes' Mode-7 maps and characters and the reward icon's.</summary>
    internal static EndingFloorCharacters Floors(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new EndingFloorCharacters(Scene(EndingFloorSceneId.SideCloudEscape), Scene(EndingFloorSceneId.TopAndBottomCloudEscape),
            Scene(EndingFloorSceneId.PlanetExplosion), RewardIcon());

        EndingFloorSceneCharacters Scene(EndingFloorSceneId id)
        {
            (int characterSource, int packedMapSource) = EndingArtworkSources.Floor(id);
            byte[] characters = RomDataReader.Decompress(bus, characterSource, EndingSourceDefinitions.Artwork.DecompressionLimit);
            byte[] packedMap = RomDataReader.Decompress(bus, packedMapSource, EndingSourceDefinitions.Artwork.DecompressionLimit);
            if (characters.Length < EndingFloorArtworkFormat.CharacterByteCount ||
                packedMap.Length < EndingFloorArtworkFormat.CharacterByteCount)
                throw new InvalidDataException($"Ending {id} Mode-7 source is shorter than its native DMA.");
            // The original two $4000-byte packed DMAs place the same $2000 low-byte sequence in both map halves. Its odd bytes
            // are subsequently replaced by the character source via the high-byte-only Mode-7 port.
            var map = new byte[EndingFloorArtworkFormat.MapByteCount];
            for (int cell = 0; cell < map.Length; cell++)
                map[cell] = packedMap[cell * 2];
            return EndingFloorSceneCharacters.Of(map, characters.AsSpan(0, EndingFloorArtworkFormat.CharacterByteCount).ToArray());
        }

        EndingRewardIconCharacters RewardIcon()
        {
            byte[] reward = RomDataReader.Decompress(bus, EndingSourceDefinitions.Artwork.PostCreditsFloorCharacters,
                EndingSourceDefinitions.Artwork.DecompressionLimit);
            if (reward.Length < EndingRewardIconArtworkFormat.ByteCount)
                throw new InvalidDataException("Reward icon source is shorter than its sixteen native DMAs.");
            var map = new byte[EndingRewardIconArtworkFormat.MapBytes];
            for (int index = 0; index < map.Length; index++)
                map[index] = reward[index * 2];
            return EndingRewardIconCharacters.Of(map, reward.AsSpan(0, EndingRewardIconArtworkFormat.ByteCount).ToArray());
        }
    }

    /// <summary>The ending's object pages, tilemaps and sprite families.</summary>
    internal static DecodedEndingObjectArtwork Objects(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var parts = new EndingObjectArtworkParts
        {
            Fragments = EndingObjectArtworkFormat.ExplosionPictures.ToDictionary(picture => picture,
                picture => Map(EndingArtworkSources.ObjectFragment(picture), EndingObjectArtworkFormat.FragmentByteCount)),
            WaitingTilemap = Map(EndingSourceDefinitions.Artwork.WaitingForCreditsTilemap, EndingObjectArtworkFormat.WaitingTilemapByteCount),
            TransformationMap = Map(EndingSourceDefinitions.Artwork.TransformationTilemap, EndingObjectArtworkFormat.TransformationMapByteCount),
            PostShotLogoMap = Map(EndingSourceDefinitions.Artwork.PostShotLogoMap, EndingObjectArtworkFormat.PostShotLogoMapByteCount),
            CloudSprites = CinematicSpriteFamilyFrames.Read(bus, CinematicSpriteFamily.EndingCloud, EndingCloudSpriteDefinitions.Frames),
            ExplosionSprites = CinematicSpriteFamilyFrames.Read(bus, CinematicSpriteFamily.EndingExplosion, EndingExplosionSpriteDefinitions.Frames),
            CompletionTextSprites = EndingCompletionTextSpritePresentation.Read(bus),
            RewardSprites = CinematicSpriteFamilyFrames.Read(bus, CinematicSpriteFamily.EndingReward, EndingRewardSpriteDefinitions.Frames),
            LogoSprites = CinematicSpriteFamilyFrames.Read(bus, CinematicSpriteFamily.EndingLogo, EndingLogoSpriteDefinitions.Frames),
        };
        return new DecodedEndingObjectArtwork(parts, new EndingObjectCharacters(
            Sheet(EndingSourceDefinitions.Artwork.EscapeCloudCharacters, EndingObjectArtworkFormat.CloudByteCount),
            Sheet(EndingSourceDefinitions.Artwork.ExplosionObjectCharacters, EndingObjectArtworkFormat.ExplosionByteCount),
            Sheet(EndingSourceDefinitions.Artwork.WaitingForCreditsCharacters, EndingObjectArtworkFormat.RewardByteCount),
            Sheet(EndingSourceDefinitions.Artwork.ShootingScreenCharacters, EndingObjectArtworkFormat.RewardByteCount),
            Sheet(EndingSourceDefinitions.Artwork.SuitlessSamusCharacters, EndingObjectArtworkFormat.RewardByteCount),
            Sheet(EndingSourceDefinitions.Artwork.TransformationCharacters, EndingObjectArtworkFormat.TransformationCharactersByteCount),
            Sheet(EndingSourceDefinitions.Artwork.PostShotLogoTiles, EndingObjectArtworkFormat.PostShotLogoTileByteCount)));

        RoomCharacterAtlas Sheet(int source, int count)
        {
            _ = RoomCharacterAtlasFormat.ValidateTileCount(count);
            return new RoomCharacterAtlas(Native(source, count, "OBJ"));
        }

        RoomBackgroundTilemapAtlas Map(int source, int count) => RoomBackgroundTilemapExtractor.Decode(Native(source, count, "map"));

        byte[] Native(int source, int count, string what)
        {
            byte[] decompressed = RomDataReader.Decompress(bus, source, EndingSourceDefinitions.Artwork.DecompressionLimit);
            if (decompressed.Length < count)
                throw new InvalidDataException($"Ending {what} source ${source:X6} is shorter than its native DMA.");
            return decompressed.AsSpan(0, count).ToArray();
        }
    }

}
