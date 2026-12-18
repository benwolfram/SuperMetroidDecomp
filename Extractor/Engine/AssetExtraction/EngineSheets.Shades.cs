using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.SheetFamilies;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The pictures of a big boss's body.</summary>
internal sealed partial class EngineSheets
{
    /// <summary>
    /// Cuts the frames of a big boss's body, each a picture of its own size, under <paramref name="folder"/>, in the
    /// body sheet's own colours. The assets say where each frame lies from the boss's place, and each picture
    /// comes back with that.
    /// </summary>
    /// <param name="tree">The tree the pictures are written to.</param>
    /// <param name="folder">The folder the pictures are written under.</param>
    /// <param name="owner">The boss, as the assets name its body.</param>
    /// <exception cref="InvalidDataException">The assets have no such body.</exception>
    internal IReadOnlyDictionary<string, EngineBodyFrame> CutBossBody(EngineAssetTree tree, string folder, string owner)
    {
        const string family = AssetFamilyNames.BossBodySheetDirectoryName;
        IReadOnlyList<(string Frame, string Picture, int X, int Y)> frames = BossBodyFrames(owner);
        string sheet = SheetNamed(family, "BossBody." + owner);
        var cut = new Dictionary<string, EngineBodyFrame>(StringComparer.Ordinal);
        foreach ((string name, string picture, int x, int y) in frames)
        {
            EngineSheetPictures one = CutFrames(tree, family, folder, [(picture, sheet)]);
            cut[name] = new EngineBodyFrame(one.Of(picture), x + one.OffsetX, y + one.OffsetY);
        }

        return cut;
    }

    /// <summary>
    /// Each frame of a big boss's body, as the list of the bosses' bodies has it: the picture of the body's sheet it is
    /// and where that picture's corner lies from the boss's place.
    /// </summary>
    /// <exception cref="InvalidDataException">The list has no body of <paramref name="owner"/>, or a frame of it no picture or corner.</exception>
    internal IReadOnlyList<(string Frame, string Picture, int X, int Y)> BossBodyFrames(string owner)
    {
        if (!_families.BossBodies.Manifest.Sheets.TryGetValue(owner, out BossBodySheetFamily.SheetDocument? body))
            throw new InvalidDataException($"The list of the bosses' bodies has no body of {owner}.");
        var frames = new List<(string Frame, string Picture, int X, int Y)>();
        foreach ((string frame, BossBodySheetFamily.FrameDocument placed) in body.Frames)
        {
            if (placed.Picture is not { } picture)
                throw new InvalidDataException($"The frame {frame} of the body of {owner} names no picture.");
            if (placed.Anchor is not { } anchor)
                throw new InvalidDataException($"The frame {frame} of the body of {owner} has no corner.");
            frames.Add((frame, picture, anchor.X, anchor.Y));
        }

        return frames;
    }

    /// <summary>
    /// Cuts the frames of an enemy's sheets with the frame of a big boss's body of the same name: a boss the old game
    /// drew as sprites with a body, each frame of the two named alike, cut as the one picture a frame of it is. The body
    /// lies over a frame's sprites, but under those the old game draws in front of every tile, which lie in front of
    /// it as they lie in front of the room (#3748). The sprites are shown as <paramref name="spriteShade"/> of their
    /// sheets shows them: what the old game draws in a row whose colours it loads for that boss alone, as Crocomire's
    /// skeleton's arm (#3752); a shade changes only the colours of the regions it names, so parts drawn in another row
    /// keep their own. They are cut on one canvas, with the boss's place at the same point of each, as <see cref="Cut"/> does,
    /// each picture with a map of regions that tells the body from the sprites (<see cref="BossBodyRegions"/>).
    /// </summary>
    /// <param name="tree">The tree the pictures are written to.</param>
    /// <param name="folder">The folder the pictures are written under.</param>
    /// <param name="owner">The boss, as the assets name its body.</param>
    /// <param name="spriteShade">The shade of the enemy's sheets its sprites are shown in.</param>
    /// <param name="sheets">The enemy's sheets.</param>
    /// <exception cref="InvalidDataException">The assets have no such body or sheet, or a sheet lacks the shade.</exception>
    internal EngineSheetPictures CutWithBossBody(
        EngineAssetTree tree, string folder, string owner, string spriteShade, params ReadOnlySpan<string> sheets) =>
        CutBossBodyLayers(tree, folder, owner, null, spriteShade, sheets.ToArray());

    /// <summary>
    /// As <see cref="CutWithBossBody"/>, for an enemy whose sheets keep a part of each frame apart, to be drawn behind
    /// the rest: the frame named as the frame is with <paramref name="behind"/> before it. That part is laid down
    /// first, the frame's own sprites over it and the body over both, and it is no picture of its own.
    /// </summary>
    internal EngineSheetPictures CutWithBossBodyAndBehind(
        EngineAssetTree tree, string folder, string owner, string behind, params ReadOnlySpan<string> sheets) =>
        CutBossBodyLayers(tree, folder, owner, behind, null, sheets.ToArray());

    /// <summary>Cuts the frames of an enemy's sheets with what lies behind and over each, the sprites in <paramref name="spriteShade"/> where one is given.</summary>
    private EngineSheetPictures CutBossBodyLayers(
        EngineAssetTree tree, string folder, string owner, string? behind, string? spriteShade, string[] sheets)
    {
        const string bodyFamily = AssetFamilyNames.BossBodySheetDirectoryName;
        Dictionary<string, (string Frame, string Picture, int X, int Y)> bodyFrames = BossBodyFrames(owner).ToDictionary(frame => frame.Frame, StringComparer.Ordinal);
        string bodySheet = SheetNamed(bodyFamily, "BossBody." + owner);
        ConvertedSheetDocument bodyDocument = _composed[(bodyFamily, bodySheet)];
        var documents = new List<(string Sheet, ConvertedSheetDocument Document)>();
        foreach (string sheet in sheets)
        {
            documents.Add((sheet, _composed.TryGetValue((EnemyFamily, sheet), out ConvertedSheetDocument? found)
                ? found
                : throw new InvalidDataException($"The installation has no sheet {sheet} in {EnemyFamily}.")));
        }

        // Where the body's frame of a name lies from the boss's place, and its frame on the body's sheet.
        (int X, int Y, ConvertedSheetFrameDocument Frame)? BodyOf(string name)
        {
            if (!bodyFrames.TryGetValue(name, out (string Frame, string Picture, int X, int Y) listed))
                return null;
            string picture = listed.Picture;
            ConvertedSheetFrameDocument frame = bodyDocument.Frames.TryGetValue(picture, out ConvertedSheetFrameDocument? found)
                ? found
                : throw new InvalidDataException($"The sheet {bodySheet} has no frame {picture}.");
            return (listed.X - frame.Origin.X, listed.Y - frame.Origin.Y, frame);
        }

        int left = 0, top = 0, right = 1, bottom = 1;
        foreach ((string name, ConvertedSheetFrameDocument frame) in documents.SelectMany(sheet => sheet.Document.Frames))
        {
            left = Math.Min(left, -frame.Origin.X);
            top = Math.Min(top, -frame.Origin.Y);
            right = Math.Max(right, frame.Size.X - frame.Origin.X);
            bottom = Math.Max(bottom, frame.Size.Y - frame.Origin.Y);
            if (BodyOf(name) is { } body)
            {
                left = Math.Min(left, body.X);
                top = Math.Min(top, body.Y);
                right = Math.Max(right, body.X + body.Frame.Size.X);
                bottom = Math.Max(bottom, body.Y + body.Frame.Size.Y);
            }
        }

        int width = right - left, height = bottom - top;
        var paths = new Dictionary<string, string>(StringComparer.Ordinal);
        var canvas = new RgbaPixel[width * height];
        var regions = new int[width * height];
        foreach ((string sheet, ConvertedSheetDocument document) in documents)
        {
            Dictionary<(int Colour, int Region), RgbaPixel>? shaded = spriteShade is null ? null : ShadeOf(sheet, document, spriteShade);
            foreach ((string name, ConvertedSheetFrameDocument frame) in document.Frames)
            {
                if (paths.ContainsKey(name))
                    continue;
                // A part kept apart to lie behind a frame is no frame of its own.
                if (behind is not null && name.StartsWith(behind, StringComparison.Ordinal))
                    continue;
                (int X, int Y, ConvertedSheetFrameDocument Frame)? over = BodyOf(name);
                ConvertedSheetFrameDocument? under = behind is not null && document.Frames.TryGetValue(behind + name, out ConvertedSheetFrameDocument? kept)
                    ? kept
                    : null;
                if (!frame.Picture.ShowsAnything && under is not { Picture.ShowsAnything: true } && over is not { Frame.Picture.ShowsAnything: true })
                {
                    paths[name] = "";
                    continue;
                }

                Array.Clear(canvas);
                Array.Clear(regions);
                // Lays pixels, with the region of each, on the canvas with their corner at a place of it: only where they show
                // something do they cover what is there.
                void LayOver(string family, string from, Extent16<ImagePixels> size, RgbaPixel[] pixels, int[]? drawnIn, int across, int down)
                {
                    for (int pixel = 0; pixel < pixels.Length; pixel++)
                    {
                        if (pixels[pixel].A == 0)
                            continue;
                        int to = (down + pixel / size.X) * width + across + pixel % size.X;
                        canvas[to] = pixels[pixel];
                        regions[to] = LaidTogetherRegion(family, from, drawnIn is null ? 0 : drawnIn[pixel]);
                    }
                }

                // Lays one of the sheet's frames. A shade shows some of the sprites' colours as others, some of them only in one
                // region of them.
                void Lay(ConvertedSheetFrameDocument laid) => LayOver(EnemyFamily, sheet, laid.Size,
                    shaded is null ? laid.Picture.Pixels() : laid.Picture.Pixels(shaded), laid.Picture.Regions(), -laid.Origin.X - left, -laid.Origin.Y - top);

                // Lays the body.
                void LayBody()
                {
                    if (over is { } body)
                        LayOver(bodyFamily, bodySheet, body.Frame.Size, body.Frame.Picture.Pixels(), body.Frame.Picture.Regions(), body.X - left, body.Y - top);
                }

                if (under is not null)
                    Lay(under);

                // Sprites the old game draws in front of every tile lie in front of the body too; any others lie under it.
                if (frame.Depth == ActorDepth.InFront)
                {
                    LayBody();
                    Lay(frame);
                }
                else
                {
                    Lay(frame);
                    LayBody();
                }

                string path = $"{folder}/{FileName(name)}.png";
                tree.WritePicture(path, width, height, canvas, PictureSource.Made($"the frame {name} of the sheet {sheet}, laid with its body from {bodySheet}"));
                // The body is told apart from the sprites, as a shade the old game shows in only one of them changes
                // only its colours.
                if (regions.Any(region => region != 0))
                    tree.WriteRegionMap(path, width, height, regions, PictureSource.Made($"the frame {name} of the sheet {sheet}, laid with its body from {bodySheet}"));
                paths[name] = path;
            }

            foreach (string blank in document.Blank ?? [])
                paths.TryAdd(blank, "");
        }

        return new EngineSheetPictures(left, top, width, height, paths);
    }
}

/// <summary>One frame of a big boss's body as it was cut.</summary>
/// <param name="Picture">Its picture.</param>
/// <param name="OffsetX">Where the picture's left edge lies from the boss's place.</param>
/// <param name="OffsetY">Where the picture's top edge lies from the boss's place.</param>
internal sealed partial record EngineBodyFrame(string Picture, int OffsetX, int OffsetY);
