using System.Collections.Immutable;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Drawing;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Composes Samus's body sheet (#1392, #1513, #1585): one whole picture for every pose and picture frame the game can
/// draw, named by that pose and frame, and nothing else. The bodies are the ones the extracted
/// <see cref="SamusShownFrames"/> give, as the extractor decided them from the frames her animation shows:
/// each picture frame of each pose, the frames its own animation shows a picture on, which every frame the body shows
/// draws. Each picture is composed of the cartridge's halves its own frame selects: the frame's top half, the chest cover
/// the forward-facing Power Suit body shows, and its bottom half unless the pose's own movement type makes the top half
/// the complete body, in that drawing order (<see cref="SamusBodyCompositions"/>), so every frame is a whole Samus and
/// nothing an earlier frame showed carries into it. A picture that inks nothing is extracted as an empty frame, which
/// draws nothing. Bodies that show the same picture share it on the sheet. Frames are coloured in the Power Suit with the
/// power beam, and a frame a pose always drawn in another colouring shows in that colouring's first shades over the rows
/// it inks (<see cref="SamusBodyColouringDefinitions"/>); the other suits, like palette effects, draw through the sheet's
/// shades.
/// </summary>
internal static partial class SamusBodySheetComposer
{
    /// <summary>
    /// <c>$90:868D</c>: the chest cover is standard sprite character $21 in Samus's palette row, in front of every
    /// background.
    /// </summary>
    private static readonly SpritePart ChestCoverAppearance = SpritePart.Single(character: 33, palette: 4, depth: ActorDepth.InFront);

    /// <summary>
    /// What the body sheet composes: the picture of every body the game can show that shows anything, and as frames that
    /// show nothing the bodies whose compositions ink no pixel (#1513, #1585).
    /// </summary>
    internal static SpriteSheetSources Sources(SamusSheetInputs inputs)
    {
        Ensure.NotNull(inputs);
        (List<SheetFrameSource> frames, List<string> blank, Dictionary<string, PictureShade[]> colourings) = Frames(inputs);
        return new SpriteSheetSources(frames, WithPoseColourings(inputs.SuitedColours(), frames, colourings, inputs.Shades),
            ObjectSelectionCodec.GameplaySizes, Shades: inputs.Shades, Blank: blank);
    }

    /// <summary>
    /// The body frames the sheet pictures already coloured, each with the shades whose colours it shows over the rows it
    /// inks (<see cref="SamusBodyColouringDefinitions"/>, #4757); every other frame is pictured in the power suit's.
    /// </summary>
    internal static IReadOnlyDictionary<string, PictureShade[]> Colourings(SamusSheetInputs inputs) => Frames(Ensure.NotNull(inputs)).Colourings;

    /// <summary>
    /// Every body frame of the sheet, with the cartridge's number of the pose and the animation frame whose entries of its
    /// tables draw it (#4757): a sprite sheet made for the cartridge names its images by those.
    /// </summary>
    internal static IReadOnlyDictionary<string, (int Pose, int Frame)> CartridgeFrames(SamusSheetInputs inputs)
    {
        SamusBodyCharacterArtwork characters = Ensure.NotNull(inputs).SamusBody;
        return Bodies(characters.Body, characters.Body.BodyBinding(inputs.ShownFrames))
            .ToDictionary(body => body.Name, body => ((int)SamusPoseNumbers.Number(body.Read.Pose), body.Read.AnimationFrame), StringComparer.Ordinal);
    }

    /// <summary>
    /// The frame of every body the sheet pictures that shows anything, the bodies that show nothing, and the colouring of
    /// each frame drawn in one.
    /// </summary>
    private static (List<SheetFrameSource> Frames, List<string> Blank, Dictionary<string, PictureShade[]> Colourings) Frames(SamusSheetInputs inputs)
    {
        SamusBodyCharacterArtwork characters = inputs.SamusBody;
        var frames = new List<SheetFrameSource>();
        var blank = new List<string>();
        var overlaid = new Dictionary<SpriteArtwork, SpriteArtwork>(ReferenceEqualityComparer.Instance);
        var colourings = new Dictionary<string, PictureShade[]>(StringComparer.Ordinal);
        foreach (SheetBody body in Bodies(characters.Body, characters.Body.BodyBinding(inputs.ShownFrames)))
        {
            if (body.Picture is not { } picture)
            {
                blank.Add(body.Name);
                continue;
            }
            SpriteFrame frame = picture.Frame;
            SpriteArtwork read = characters.BodyArtwork(picture.Key.TopPicture, picture.Key.BottomPicture);
            // A part naming characters past the body's, the chest cover among them, reads the standard OBJ sheet there.
            if (frame.LastCharacter is int last && last >= read.CharacterCount)
            {
                if (!overlaid.TryGetValue(read, out SpriteArtwork? onStandardObjects))
                {
                    onStandardObjects = SpriteArtwork.Overlay(read.Id.InKind(SpriteArtworkKind.SamusBodyOnStandardObjects),
                        inputs.StandardObjects, read, 0);
                    overlaid.Add(read, onStandardObjects);
                }
                read = onStandardObjects;
            }
            var source = new SheetFrameSource(body.Name, new SpriteFrame(body.Name, frame.Parts), read);
            if (source.ShowsAnything())
            {
                frames.Add(source);
                if (picture.Colouring is { } colouring)
                    colourings.Add(body.Name, colouring);
            }
            else
            {
                blank.Add(body.Name);
            }
        }
        return (frames, blank, colourings);
    }

    /// <summary>
    /// <paramref name="sheetColours"/> with each of <paramref name="frames"/> that <paramref name="colourings"/> names a
    /// colouring for coloured in it (#1513): the colouring's shades among <paramref name="shades"/> laid over the colour
    /// rows the frame's parts ink, so the frame's picture shows the colours the game always draws it in. Her draws lay
    /// those shades over the sheet at runtime as before, so what she shows is unchanged.
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// A colouring names a shade the sheet lacks, two frames need one colour in two colourings, or a frame drawn in no
    /// colouring inks a row a colouring recolours: the sheet's colours are one set for all its frames.
    /// </exception>
    private static RgbColor[] WithPoseColourings(RgbColor[] sheetColours, IReadOnlyList<SheetFrameSource> frames,
        Dictionary<string, PictureShade[]> colourings, IReadOnlyList<SheetShade> shades)
    {
        RgbColor[] shown = [.. sheetColours];
        var recoloured = new Dictionary<int, RgbColor>();
        foreach (SheetFrameSource frame in frames)
        {
            if (!colourings.TryGetValue(frame.Name, out PictureShade[]? colouring))
                continue;
            HashSet<int> rows = RowsOf(frame);
            var left = new Dictionary<int, RgbColor>();
            foreach (PictureShade name in colouring)
            {
                SheetShade shade = shades.FirstOrDefault(candidate => candidate.Shade == name)
                    ?? throw new InvalidDataException($"Samus's sheets have no shade {name.Effect} {name.Step} to colour body frame {frame.Name} in.");
                foreach ((int ink, RgbColor colour) in shade.InkColours)
                {
                    if (rows.Contains(ink / SamusSheetInks.GroupColours))
                        left[ink] = colour;
                }
            }
            foreach (KeyValuePair<int, RgbColor> ink in left)
            {
                if (recoloured.TryGetValue(ink.Key, out RgbColor other) && other != ink.Value)
                    throw new InvalidDataException($"Samus's body frames are drawn with sprite colour {ink.Key} in two colourings, frame {frame.Name}'s among them.");
                recoloured[ink.Key] = ink.Value;
                shown[ink.Key] = ink.Value;
            }
        }
        HashSet<int> recolouredRows = [.. recoloured.Keys.Select(ink => ink / SamusSheetInks.GroupColours)];
        foreach (SheetFrameSource frame in frames)
        {
            if (!colourings.ContainsKey(frame.Name) && RowsOf(frame).Overlaps(recolouredRows))
                throw new InvalidDataException($"Samus's body frame {frame.Name} is drawn in no colouring but inks a colour row frames always drawn in one are pre-coloured in.");
        }
        return shown;
    }

    /// <summary>The colour rows <paramref name="frame"/>'s parts ink, each its own or the frame's.</summary>
    private static HashSet<int> RowsOf(SheetFrameSource frame) =>
        [.. frame.Frame.Parts.Select(part => part.Palette ?? frame.Palette ?? 0)];

    /// <summary>
    /// Every body frame the body sheet pictures, in pose and frame order, with the picture it shows, which bodies composed
    /// alike share with the colouring <see cref="SamusBodyColouringDefinitions"/> names for any pose that shows it.
    /// </summary>
    /// <exception cref="InvalidDataException">Poses with two different colourings show one picture.</exception>
    private static List<SheetBody> Bodies(SamusBodySources body, SamusBodyBinding installed)
    {
        SamusSpritemapSources spritemaps = body.Spritemaps;
        var bodies = new List<SheetBody>();
        var pictures = new Dictionary<SamusBodyPictureKey, SheetPicture>();
        foreach (SamusShownBody shown in body.SheetBodies(installed))
        {
            SamusBodyComposition drawn = shown.Composition;
            string name = shown.Frame.Name;
            // A body with no composition and no chest cover shows nothing (owner decision on #1318).
            if (spritemaps.PictureKey(drawn, shown.Pictures) is not { } key)
            {
                bodies.Add(new SheetBody(name, null, drawn.Top));
                continue;
            }
            PictureShade[]? colouring = SamusBodyColouringDefinitions.Poses.GetValueOrDefault(shown.Frame.Pose);
            if (!pictures.TryGetValue(key, out SheetPicture? picture))
            {
                picture = new SheetPicture(key, Compose(name, spritemaps, drawn));
                pictures.Add(key, picture);
            }
            if (colouring is not null)
            {
                if (picture.Colouring is { } other && !other.SequenceEqual(colouring))
                    throw new InvalidDataException($"Samus's body picture {name} is shown by poses drawn in two colourings.");
                picture.Colouring = colouring;
            }
            bodies.Add(new SheetBody(name, picture, drawn.Top));
        }
        return bodies;
    }

    /// <summary>
    /// <paramref name="drawn"/> as one whole frame: the top half's parts, the chest cover at its place, then the bottom
    /// half's parts, frontmost first as the draw emits them.
    /// </summary>
    private static SpriteFrame Compose(string name, SamusSpritemapSources spritemaps, SamusBodyComposition drawn)
    {
        ImmutableArray<SpriteFramePart>.Builder parts = ImmutableArray.CreateBuilder<SpriteFramePart>();
        if (spritemaps.TryGetFrame(drawn.Top, out SpriteFrame? top))
            parts.AddRange(top.Parts);
        if (drawn.ChestCover is { } chest)
            parts.Add(SpritePartFrames.Part(ChestCoverAppearance with { Offset = chest, Large = false }, 0));
        if (drawn.Bottom is { } lower && spritemaps.TryGetFrame(lower, out SpriteFrame? bottom))
            parts.AddRange(bottom.Parts);
        return new SpriteFrame(name, parts.ToImmutable());
    }

    /// <summary>One pose and picture frame the sheet names, and the picture it shows, or none for one that shows nothing.</summary>
    /// <param name="Name">The body's name on the sheet.</param>
    /// <param name="Picture">The picture the body shows, or null when it has no composition and no chest cover.</param>
    /// <param name="Read">The pose and animation frame whose entries of the cartridge's tables the body is drawn from.</param>
    private sealed partial record SheetBody(string Name, SheetPicture? Picture, SamusBodyHalfFrame Read);

    /// <summary>One distinct whole picture the sheet holds, and the colouring the poses showing it are always drawn in.</summary>
    /// <param name="key">What the picture is composed of.</param>
    /// <param name="frame">The picture as one whole frame.</param>
    private sealed partial class SheetPicture(SamusBodyPictureKey key, SpriteFrame frame)
    {
        /// <summary>What the picture is composed of.</summary>
        internal SamusBodyPictureKey Key { get; } = key;

        /// <summary>The picture as one whole frame.</summary>
        internal SpriteFrame Frame { get; } = frame;

        /// <summary>The shades a pose showing the picture is always drawn in, or null when none of them is.</summary>
        internal PictureShade[]? Colouring { get; set; }
    }
}
