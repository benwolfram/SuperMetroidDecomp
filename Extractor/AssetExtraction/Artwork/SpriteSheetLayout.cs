using System.Text;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// A sprite sheet's frames sorted out before any pixel is composed (#1392): its distinct frame compositions in order, each to
/// be one complete picture that is drawn as it is. Frames whose parts read the same characters at the same places are
/// composed once; each composed frame is cropped to its parts, and frames whose crops ink the same picture, whatever origin
/// each is drawn from, share it, so each picture is held once however many frames show it (#1513). A frame with no parts is
/// an empty frame. Its <see cref="Identity"/> covers everything composing reads, so two layouts with one identity compose the
/// same sheet and the second need not be composed (#1490).
/// </summary>
internal sealed partial class SpriteSheetLayout
{
    /// <summary>Colours in one sprite palette row.</summary>
    private const int RowColours = 16;

    /// <summary>What the sheet composes.</summary>
    private readonly SpriteSheetSources sources;

    /// <summary>The row of parts that do not choose their own.</summary>
    private readonly int palette;

    /// <summary>The depth of parts that do not choose their own, from which each frame's depth is decided.</summary>
    private readonly ActorDepth depth;

    /// <summary>The distinct frame compositions in order; frames painting alike share one.</summary>
    private readonly SheetFrameSource[] laid;

    /// <summary>Each frame of the sources, in order, with the laid frame composition it shows.</summary>
    private readonly NamedFrameImage[] frameImages;

    /// <summary>
    /// Each row shade with the colour each ink its painted pixels hold shows under it, and whether the shade's draw takes
    /// that ink's pixels from another row than their own (#1512).
    /// </summary>
    private readonly ShadedRowInks[] rowShadeInks;

    /// <summary>
    /// The own row each ink's row shading was recorded from, or none: it follows from the ink and the own row of the parts
    /// inking it, which a frame's draw row can fold into the ink (#2658), so it is recorded once and must agree.
    /// </summary>
    private readonly int?[] rowShadedOwnRows = new int?[8 * RowColours];

    /// <summary>Lays out a sheet's distinct frame images in order.</summary>
    /// <param name="sources">Each frame's written name, parts and characters, and the eight sprite palette rows as the
    /// family is drawn with them, sixteen colours each.</param>
    /// <param name="palette">The row of parts that do not choose their own.</param>
    /// <param name="depth">The depth of parts that do not choose their own, from which each frame's depth is decided.</param>
    internal SpriteSheetLayout(SpriteSheetSources sources, int palette, ActorDepth depth)
    {
        this.sources = Ensure.NotNull(sources);
        this.palette = palette;
        this.depth = depth;
        rowShadeInks = [.. (sources.RowShades ?? []).Select(shade => new ShadedRowInks(shade, []))];
        IReadOnlyList<SheetFrameSource> frames = sources.Frames;
        ReadOnlySpan<RgbColor> spriteColours = sources.SpriteColours;
        Ensure.LengthEqual(spriteColours, 8 * RowColours);
        // Each distinct frame image: frames whose parts paint the same pixels at the same places share one image, whichever
        // characters' copy they read them from.
        var frameImageOf = new Dictionary<string, SheetFrameSource>(StringComparer.Ordinal);
        var uniqueFrames = new List<SheetFrameSource>();
        frameImages = new NamedFrameImage[frames.Count];
        for (int index = 0; index < frames.Count; index++)
        {
            SheetFrameSource frame = frames[index];
            // The PPU draws only its screen's two object sizes, so a part of any other size cannot stand for an object.
            foreach (SpriteFramePart part in frame.Frame.Parts)
            {
                if (part.Size != sources.ObjectSizes.Small && part.Size != sources.ObjectSizes.Large)
                    throw new InvalidDataException($"Sheet frame {frame.Name} has a {part.Size.X}x{part.Size.Y} part, not an object size of its screen.");
            }
            string content = FrameContent(frame.Frame, frame.Palette ?? palette, frame.DrawRow, frame.Characters);
            if (!frameImageOf.TryGetValue(content, out SheetFrameSource? laidFrame))
            {
                laidFrame = frame;
                frameImageOf.Add(content, laidFrame);
                uniqueFrames.Add(frame);
            }
            frameImages[index] = new NamedFrameImage(frame.Name, laidFrame);
        }
        laid = [.. uniqueFrames];
        Identity = IdentityOf();
    }

    /// <summary>
    /// A hash of everything composing reads: the colours, the palette bits and row rule, the default row and priority, each
    /// laid image's name, row and parts, each part by its place, size, flip, row, priority and the characters it reads, and
    /// the image each frame shows. Layouts with one identity compose the same sheet.
    /// </summary>
    internal string Identity { get; }

    /// <summary>
    /// Composes the sheet: each laid frame's picture, each distinct picture once, and the manifest that names them. Composing
    /// records which row each inked colour shows under each row shade.
    /// </summary>
    internal ComposedSpriteSheet Compose()
    {
        // Frames whose pictures are the same, pixel for pixel, share one, each drawn from its own origin: they show alike
        // under every colouring and shade.
        var held = new Dictionary<InkedPicture, InkedPicture>();
        var pictures = new List<InkedPicture>();
        var frameDocuments = new Dictionary<SheetFrameSource, SpriteSheetFrameDocument>(ReferenceEqualityComparer.Instance);
        foreach (SheetFrameSource frame in laid)
        {
            FramePicture composed = Compose(frame);
            if (!held.TryGetValue(composed.Picture, out InkedPicture? picture))
            {
                picture = composed.Picture;
                held.Add(picture, picture);
                pictures.Add(picture);
            }
            frameDocuments.Add(frame, new SpriteSheetFrameDocument
            {
                Picture = picture,
                Origin = new(checked((short)-composed.TopLeft.X), checked((short)-composed.TopLeft.Y)),
                ColourGroups = composed.Groups,
                Depth = composed.Depth,
            });
        }
        var manifest = new Dictionary<string, SpriteSheetFrameDocument>(StringComparer.Ordinal);
        foreach (NamedFrameImage frame in frameImages)
            manifest.Add(frame.Name, frameDocuments[frame.Image]);
        RgbColor[] spriteColours = sources.SpriteColours;
        RgbColor[] colours = new RgbColor[spriteColours.Length];
        for (int ink = 0; ink < colours.Length; ink++)
            colours[ink] = spriteColours[DrawnColourOf(ink)];
        return new ComposedSpriteSheet(pictures, new SpriteSheetDocument
        {
            Palette = SpriteImageColours.Sprite, Colours = colours, PaletteBits = sources.PaletteBits,
            Frames = manifest,
            Shades = SheetShade.Documents([.. (sources.Shades ?? []).Select(InkShade), .. RowShades()]),
            Blank = sources.Blank is { Count: > 0 } blank ? [.. blank] : null,
        });
    }

    /// <summary>
    /// The sprite colour ink <paramref name="ink"/> shows as a draw ORing <paramref name="drawRow"/> into its parts shows it:
    /// the colour of the ink's own row with that row ORed in, the family's palette bits as the family draws it. A sheet's ink
    /// is its part's own row and colour (#1512), so parts whose rows the bits fold together keep separate inks, which a draw
    /// selecting another row shows apart.
    /// </summary>
    private static int DrawnColourOf(int ink, int drawRow) => ((ink / RowColours) | drawRow) * RowColours + ink % RowColours;

    /// <summary>The sprite colour ink <paramref name="ink"/> shows as the family draws it, its palette bits ORed in.</summary>
    private int DrawnColourOf(int ink) => DrawnColourOf(ink, sources.PaletteBits);

    /// <summary>
    /// <paramref name="shade"/>, which names the sprite colours it recolours, over the sheet's inks in rising order: each
    /// ink drawn in one of those colours shows that colour's shade, as the family draws it or as the row the shade's draws
    /// select draws it (<see cref="SheetShade.DrawRow"/>).
    /// </summary>
    private SheetShade InkShade(SheetShade shade)
    {
        var shown = new Dictionary<int, RgbColor>();
        int drawRow = shade.DrawRow ?? sources.PaletteBits;
        for (int ink = 0; ink < sources.SpriteColours.Length; ink++)
        {
            if (shade.InkColours.TryGetValue(DrawnColourOf(ink, drawRow), out RgbColor colour))
                shown.Add(ink, colour);
        }
        return SheetShade.Of(shade.Shade, shown) with { TakesColourMath = shade.TakesColourMath };
    }

    /// <summary>
    /// Each row shade as every ink whose pixels its draw takes from another row, with the colour each shows there (#1512).
    /// An ink that shows its standard colour under the shade is listed all the same: the draw reads the other row, so a
    /// shade laid before it over the ink's own row does not show through. An ink whose pixels the draw still takes from
    /// their own row is left out, as the draw shows whatever that row holds, the shades laid before it among them.
    /// </summary>
    private IEnumerable<SheetShade> RowShades() =>
        rowShadeInks.Select(row => SheetShade.Of(row.Shade.Shade,
            row.Inks.Where(ink => ink.Value.Moves).Select(ink => KeyValuePair.Create(ink.Key, ink.Value.Colour))));

    /// <summary>
    /// Records that ink <paramref name="ink"/>, its part's row and colour, shows each row shade's colour, and whether the
    /// shade's draw takes it from another row than the family's draw does. A shade's draw selects its row in place of the
    /// bits the frame's draw ORs in, so it shows the colour in <paramref name="ownRow"/>, the part's own row, combined with
    /// the shade's (#2658); the ink is its own row unless the frame's draw folds a row into it.
    /// </summary>
    /// <exception cref="InvalidDataException">Parts of two own rows ink the ink, so a row shade would show it in two colours.</exception>
    private void ShadeRows(int ink, int ownRow)
    {
        if (rowShadedOwnRows[ink] is { } recorded)
        {
            if (recorded != ownRow && rowShadeInks.Any(row => (recorded | row.Shade.Row) != (ownRow | row.Shade.Row)))
                throw new InvalidDataException(
                    $"Sheet {sources.Frames[0].Name}'s sprite colour {ink} is inked by parts of rows {recorded} and {ownRow}, which a row shade shows in two colours.");
            return;
        }
        rowShadedOwnRows[ink] = ownRow;
        int colour = ink % RowColours;
        foreach (ShadedRowInks row in rowShadeInks)
        {
            SheetRowShade shade = row.Shade;
            int shownRow = ownRow | shade.Row;
            row.Inks[ink] = new RowShadedInk(shade.SpriteColours[shownRow * RowColours + colour],
                shownRow * RowColours + colour != DrawnColourOf(ink));
        }
    }

    /// <summary>
    /// Composes the laid frame <paramref name="source"/>'s picture over its parts' cover: the ink each pixel shows, its own
    /// row and colour, the colour groups it is coloured from, and the depth its gameplay draws sit at (#1514): the frame is
    /// drawn whole at one depth, the one the game draws most of its shown pixels at (the front one of a tie), so a frame
    /// whose parts the game drew at different depths shows wholly at its main part's. A frame showing no pixel has none.
    /// </summary>
    private FramePicture Compose(SheetFrameSource source)
    {
        FrameBounds bound = Bounds(source.Frame);
        int framePalette = source.Palette ?? palette;
        ImageColourGroups groups = ImageColourGroups.None;
        // Each shown pixel's ink, zero where no part shows one, in the frame's own rectangle.
        var inks = new ComposedInk[bound.Size.X * bound.Size.Y];
        // Each shown pixel's depth, none where no part shows one, in the frame's own rectangle.
        var shownDepths = new ActorDepth?[inks.Length];
        // Back to front, so the first part ends in front.
        for (int partIndex = source.Frame.Parts.Length - 1; partIndex >= 0; partIndex--)
        {
            SpriteFramePart part = source.Frame.Parts[partIndex];
            // A part taking its draw's palette is coloured in the frame's, with the family's palette bits ORed in; its
            // pixels are inked in its own row (#1512), with the bits the frame's draw ORs in folded into it (#2658).
            int ownRow = part.Palette ?? framePalette;
            int inkRow = ownRow | source.DrawRow;
            groups = groups.With(ImageColourGroup.Numbered(inkRow | sources.PaletteBits));
            for (int row = 0; row < part.Size.Y; row++)
            {
                for (int column = 0; column < part.Size.X; column++)
                {
                    int character = part.CharacterAt(Position16<ScreenPixels>.Of(column, row), out Position16<CharacterPixels> pixel);
                    int colour = source.Characters.ColorIndex(character, pixel);
                    if (colour == 0)
                        continue;
                    int at = (part.Offset.Y - bound.TopLeft.Y + row) * bound.Size.X + part.Offset.X - bound.TopLeft.X + column;
                    int ink = inkRow * RowColours + colour;
                    inks[at] = new ComposedInk(inkRow, colour);
                    // Parts are laid back to front, so each pixel ends with the depth of the part in front.
                    shownDepths[at] = part.Depth ?? depth;
                    // A part keeping its own row under a drawn row keeps its colours under every row shade.
                    if (part.Palette is null || !sources.PartsKeepOwnRows)
                        ShadeRows(ink, ownRow);
                }
            }
        }
        return new FramePicture(bound.TopLeft, new InkedPicture(bound.Size, inks), groups, DepthOf(shownDepths));
    }

    /// <summary>
    /// A laid frame's composed picture: where its parts' cover begins from its origin, the picture that fills the cover, the
    /// colour groups it is coloured from and the depth its draws sit at.
    /// </summary>
    /// <param name="TopLeft">The top-left corner of its parts' cover, from its origin.</param>
    /// <param name="Picture">The picture its parts paint over their cover.</param>
    /// <param name="Groups">The colour groups it is coloured from.</param>
    /// <param name="Depth">The depth its gameplay draws sit at; none for a frame showing no pixel.</param>
    private sealed partial record FramePicture(Offset16<ImagePixels> TopLeft, InkedPicture Picture, ImageColourGroups Groups, ActorDepth? Depth);

    /// <summary>One row shade with what each recorded ink shows under it.</summary>
    /// <param name="Shade">The row shade.</param>
    /// <param name="Inks">The colour each recorded ink shows under the shade, and whether its draw takes it from another row.</param>
    private sealed partial record ShadedRowInks(SheetRowShade Shade, Dictionary<int, RowShadedInk> Inks);

    /// <summary>
    /// The depth a frame whose shown pixels hold <paramref name="shownDepths"/> (none for a pixel no part shows) is drawn
    /// at (#1514): the place among the room's layers most of its pixels show, the front one of a tie. The two depths behind
    /// the room are one place among the room's tiles, which only a turning floor splits (#2583): a frame lies behind the room
    /// where most of its pixels lie at either, and then at whichever of the two more of them show, the one in front of the
    /// floor on a tie.
    /// </summary>
    private static ActorDepth? DepthOf(ReadOnlySpan<ActorDepth?> shownDepths)
    {
        int behindFloor = 0, inFrontOfFloor = 0, behindFrontParts = 0, inFront = 0;
        foreach (ActorDepth? shown in shownDepths)
        {
            switch (shown)
            {
                case null:
                    break;
                case ActorDepth.BehindRoom:
                    behindFloor++;
                    break;
                case ActorDepth.BehindRoomInFrontOfFloor:
                    inFrontOfFloor++;
                    break;
                case ActorDepth.BehindFrontParts:
                    behindFrontParts++;
                    break;
                case ActorDepth.InFront:
                    inFront++;
                    break;
                default:
                    throw new InvalidOperationException($"Undefined {nameof(ActorDepth)} {shown}.");
            }
        }
        int behindRoom = behindFloor + inFrontOfFloor;
        if (inFront > 0 && inFront >= behindFrontParts && inFront >= behindRoom)
            return ActorDepth.InFront;
        if (behindFrontParts > 0 && behindFrontParts >= behindRoom)
            return ActorDepth.BehindFrontParts;
        if (behindRoom > 0)
            return inFrontOfFloor >= behindFloor ? ActorDepth.BehindRoomInFrontOfFloor : ActorDepth.BehindRoom;
        return null;
    }

    /// <summary>
    /// Hashes everything <see cref="Compose()"/> reads into <see cref="Identity"/>. A part is hashed by the characters it
    /// reads rather than by where they are, so a frame painted from the same characters at another index shares the
    /// identity.
    /// </summary>
    private string IdentityOf()
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(palette);
            writer.Write(ActorDepthKeys.Written.Of(depth));
            writer.Write(sources.PaletteBits);
            writer.Write(sources.PartsKeepOwnRows);
            foreach (RgbColor colour in sources.SpriteColours)
                WriteColour(writer, colour);
            // A sheet's shades are part of what it installs (#1512).
            IReadOnlyList<SheetShade> shades = sources.Shades ?? [];
            writer.Write(shades.Count);
            foreach (SheetShade shade in shades)
            {
                writer.Write(shade.Shade.Key);
                writer.Write(shade.DrawRow ?? -1);
                writer.Write(shade.InkColours.Count);
                foreach (int ink in shade.InkColours.Keys)
                    writer.Write(ink);
                foreach (RgbColor colour in shade.InkColours.Values)
                    WriteColour(writer, colour);
            }
            IReadOnlyList<SheetRowShade> rowShades = sources.RowShades ?? [];
            writer.Write(rowShades.Count);
            foreach (SheetRowShade shade in rowShades)
            {
                writer.Write(shade.Shade.Key);
                writer.Write(shade.Row);
                foreach (RgbColor colour in shade.SpriteColours)
                    WriteColour(writer, colour);
            }
            writer.Write(laid.Length);
            for (int index = 0; index < laid.Length; index++)
            {
                SheetFrameSource source = laid[index];
                writer.Write(source.Name);
                writer.Write(source.Palette ?? palette);
                writer.Write(source.DrawRow);
                writer.Write(source.Frame.Parts.Length);
                foreach (SpriteFramePart part in source.Frame.Parts)
                    WritePart(writer, part, source.Characters);
            }
            writer.Write(frameImages.Length);
            foreach (NamedFrameImage frame in frameImages)
            {
                writer.Write(frame.Name);
                writer.Write(frame.Image.Name);
            }
            // The frames that show nothing are part of what the sheet installs (#1513).
            IReadOnlyList<string> blanks = sources.Blank ?? [];
            writer.Write(blanks.Count);
            foreach (string blank in blanks)
                writer.Write(blank);
        }
        return Convert.ToHexString(Sha256Hash.HashData(stream.GetBuffer().AsSpan(0, checked((int)stream.Length))));
    }

    /// <summary>Writes a colour's three channels.</summary>
    private static void WriteColour(BinaryWriter writer, RgbColor colour)
    {
        writer.Write(colour.Red);
        writer.Write(colour.Green);
        writer.Write(colour.Blue);
    }

    /// <summary>
    /// What a frame paints, spelled for telling frame images apart: its row and each part's place, size, flip, row, priority
    /// and the characters it reads, wherever they lie in <paramref name="characters"/>.
    /// </summary>
    private static string FrameContent(SpriteFrame frame, int framePalette, int drawRow, SpriteArtwork characters)
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(framePalette);
            writer.Write(drawRow);
            writer.Write(frame.Parts.Length);
            foreach (SpriteFramePart part in frame.Parts)
                WritePart(writer, part, characters);
        }
        return Convert.ToBase64String(stream.GetBuffer().AsSpan(0, checked((int)stream.Length)));
    }

    /// <summary>Writes what painting reads of one part: its place, size, flip, row, depth and the characters it reads.</summary>
    private static void WritePart(BinaryWriter writer, SpriteFramePart part, SpriteArtwork characters)
    {
        writer.Write(part.Offset.X);
        writer.Write(part.Offset.Y);
        writer.Write(part.Size.X);
        writer.Write(part.Size.Y);
        writer.Write(part.Flip.ToString());
        writer.Write(part.Palette.HasValue);
        writer.Write(part.Palette.GetValueOrDefault());
        writer.Write(part.Depth is { } partDepth ? ActorDepthKeys.Written.Of(partDepth) : string.Empty);
        // Each row of the part's characters is a run of consecutive characters in the artwork's grid.
        int rowBytes = part.Size.X / SpriteArtwork.CharacterPixels * SpriteArtwork.CharacterByteCount;
        for (int row = 0; row < part.Size.Y / SpriteArtwork.CharacterPixels; row++)
            writer.Write(characters.Characters.Slice((part.Character + row * SpriteArtwork.CharactersPerRow) * SpriteArtwork.CharacterByteCount, rowBytes));
    }

    /// <summary>The rectangle a frame's parts cover, relative to its origin; empty for a frame with no parts.</summary>
    private static FrameBounds Bounds(SpriteFrame frame)
    {
        if (frame.Parts.IsEmpty)
            return default;
        int left = int.MaxValue, top = int.MaxValue, right = int.MinValue, bottom = int.MinValue;
        foreach (SpriteFramePart part in frame.Parts)
        {
            left = Math.Min(left, part.Offset.X);
            top = Math.Min(top, part.Offset.Y);
            right = Math.Max(right, part.Offset.X + part.Size.X);
            bottom = Math.Max(bottom, part.Offset.Y + part.Size.Y);
        }
        return new FrameBounds(new(checked((short)left), checked((short)top)), new(checked((ushort)(right - left)), checked((ushort)(bottom - top))));
    }

    /// <summary>A frame of the sources and the laid frame composition it shows.</summary>
    /// <param name="Name">The frame's written name.</param>
    /// <param name="Image">The laid frame composition it shows, which frames painting alike share.</param>
    private readonly partial record struct NamedFrameImage(string Name, SheetFrameSource Image);

    /// <summary>A frame's cover relative to its origin.</summary>
    /// <param name="TopLeft">The cover's top-left corner, from the origin.</param>
    /// <param name="Size">The cover's size.</param>
    private readonly partial record struct FrameBounds(Offset16<ImagePixels> TopLeft, Extent16<ImagePixels> Size);
}
