using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Frontend.GameOver;
using SuperMetroid.Core.Frontend.GameOver.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.GameOver;
using SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Frontend;

/// <summary>Reads the game-over screen from the cartridge.</summary>
public static partial class GameOverPresentationExtractor
{
    /// <summary>
    /// The game-over page with its text written in, the Baby's, egg's and cursor's compositions, the Baby's four colourings,
    /// and the places and cursor timing the game is given, checking the Baby's animation against the cartridge's records.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">The Baby's animation is not the cartridge's, text escapes the page, or a colour has its top bit set.</exception>
    internal static GameOverSourcePresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        VerifyCompiledAnimation(bus);

        ushort[] tilemap = new ushort[GameOverPageDefinitions.TilemapCellCount];
        Array.Fill<ushort>(tilemap, GameOverPageDefinitions.BlankTile);
        foreach (GameOverTextStream stream in GameOverTexts.All)
            LoadText(stream);

        var babySprites = Enum.GetValues<GameOverBabyFrame>().ToDictionary(frame => frame, frame => MenuSpriteCompiler.Compile(
            MenuSpriteExtractor.Read(bus, GameOverBabyAnimationDefinitions.Spritemaps.Word(frame)), $"game-over {GameOverPresentationNames.BabyFrameName(frame)}"));
        SpriteComposition eggSprite = MenuSpriteCompiler.Compile(MenuSpriteExtractor.Read(bus, GameOverSourceDefinitions.EggSpritemap),
            $"game-over {GameOverPresentationDefinitions.EggFrame}");
        Dictionary<MenuMissileFrame, SpriteComposition> cursorSprites = MenuMissileAnimationDefinitions.Roll.ToDictionary(frame => frame,
            frame => MenuSpriteCompiler.Compile(MenuSpriteExtractor.Read(bus, MenuMissileSpritemaps.SpritemapId(frame)), $"game-over {MenuMissileFrames.Name(frame)}"));
        var palettes = Enum.GetValues<GameOverBabyColouring>().ToDictionary(palette => palette, palette => CartridgeColours.Row(bus,
            GameOverSourceDefinitions.SpriteBank | GameOverBabyAnimationDefinitions.PalettePointers.Word(palette), GameOverPresentationFormat.BabyPaletteColorCount,
            $"Game-over Baby palette {palette}"));
        var presentation = new GameOverPresentation(new GameOverPlacements
        {
            BabyAnchor = new(GameOverSourceDefinitions.BabyX, GameOverSourceDefinitions.BabyY),
            CursorX = GameOverSourceDefinitions.MissileX,
            YesCursorY = GameOverSourceDefinitions.YesMissileY,
            NoCursorY = GameOverSourceDefinitions.NoMissileY,
            CursorFrameDuration = MenuAnimationTimings.MissileFrameDuration(bus),
        });
        return new GameOverSourcePresentation(presentation, [.. tilemap.Select(word => BackgroundTileWords.ToTile(word))], new GameOverBabyPaint(palettes),
            babySprites, eggSprite, cursorSprites, GameOverSourceDefinitions.BabyPalette, GameOverSourceDefinitions.EggPalette, MenuRenderDefinitions.ObjectPalette);

        void LoadText(GameOverTextStream stream)
        {
            // The cartridge's load immediates name each element's first cell as a byte offset into the page's rows.
            int destinationByteOffset = (stream.Origin.Y * GameOverPageDefinitions.TilemapWidth + stream.Origin.X) * sizeof(ushort);
            int initialColumn = destinationByteOffset;
            int sourceAddress = GameOverSourceDefinitions.TextBank | GameOverTextSources.Pointer(stream.Element);
            while (true)
            {
                int word = RomDataReader.ReadWordFixedBank(bus, sourceAddress);
                sourceAddress = GameOverSourceDefinitions.TextBank | (SnesAddressMath.OffsetInBank(sourceAddress + 2));
                if (GameOverSourceDefinitions.TextControls.TryGetValue(word, out GameOverTextControl control))
                {
                    // The two controls end the text or start its next line.
                    if (control == GameOverTextControl.End)
                        return;
                    initialColumn += GameOverSourceDefinitions.TextRowBytes;
                    destinationByteOffset = initialColumn;
                    continue;
                }

                int wordIndex = destinationByteOffset / sizeof(ushort);
                if ((uint)wordIndex >= tilemap.Length)
                    throw new InvalidDataException(
                        $"Game-over text {stream.Description} escaped its 32x32 tilemap.");
                tilemap[wordIndex] = checked((ushort)word);
                destinationByteOffset += sizeof(ushort);
            }
        }

    }

    /// <summary>Compares each look of the Baby's animation, its duration, sprite and colours, its cries and its loop with the cartridge.</summary>
    /// <remarks>
    /// Walks the cartridge's record stream from its first record alongside the animation's beats: each six-byte frame
    /// record is followed by the next record, or by a two-byte cry callback and then the next record, and the last by the
    /// restart marker.
    /// </remarks>
    private static void VerifyCompiledAnimation(ISnesAddressSpace bus)
    {
        const int FrameRecordBytes = 6;
        const int CryCallbackBytes = 2;
        int pointer = GameOverBabyAnimationDefinitions.FirstPointer;
        IReadOnlyList<AnimationBeat<GameOverBabyLook, GameOverBabySound>> beats = GameOverBabyAnimation.Segments.Beats(GameOverBabySegment.Crying);
        if (GameOverBabyAnimation.Playing.End is not AnimationEnd.Loop { Phase: 0 })
            throw new InvalidDataException("The game-over Baby's animation does not start again after its last look.");
        for (int beat = 0; beat < beats.Count; beat++)
        {
            if (beats[beat] is not AnimationBeat<GameOverBabyLook, GameOverBabySound>.Frame look)
                throw new InvalidDataException($"Game-over Baby beat {beat} is a cry that follows no look.");
            int address = GameOverSourceDefinitions.SpriteBank | pointer;
            int duration = RomDataReader.ReadWordFixedBank(bus, address);
            int sprite = RomDataReader.ReadWordFixedBank(bus, address + 2);
            int palette = RomDataReader.ReadWordFixedBank(bus, address + 4);
            if (duration != look.Duration ||
                sprite != GameOverBabyAnimationDefinitions.Spritemaps.Word(look.Shown.Frame) ||
                palette != GameOverBabyAnimationDefinitions.PalettePointers.Word(look.Shown.Colours))
                throw new InvalidDataException(
                    $"Game-over Baby look $82:{pointer:X4} does not match the cartridge.");

            int nextWord = RomDataReader.ReadWordFixedBank(bus, address + 6);
            pointer += FrameRecordBytes;
            if (beat + 1 == beats.Count)
            {
                if (nextWord != GameOverSourceDefinitions.BabyAnimationEnd)
                    throw new InvalidDataException(
                        $"Game-over Baby look $82:{pointer - FrameRecordBytes:X4} lacks its native end marker.");
            }
            else if (beats[beat + 1] is AnimationBeat<GameOverBabyLook, GameOverBabySound>.Event cry)
            {
                if (nextWord != GameOverBabyAnimationDefinitions.CryCallbacks.Word(cry.Raised))
                    throw new InvalidDataException(
                        $"Game-over Baby cry at $82:{pointer:X4} does not match the cartridge.");
                pointer += CryCallbackBytes;
                beat++;
            }
        }
    }
}
