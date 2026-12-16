using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Turns a sheet the extractor composed against the cartridge's colours into what the Godot game's pictures are written from
/// (#1633): pictures that are only their colours, and shades that recolour by colour key. What a composed palette index makes
/// of a pixel (clear, opaque or blending) is decided here, once, for all the sheet's pictures (<see cref="ConvertedColours"/>);
/// nothing written names a palette index.
/// </summary>
/// <remarks>
/// <para>
/// Pixels: an opaque pixel keeps its composed colour. A clear pixel that keeps a colour of its own, which a HUD or room
/// effect sheet's pixels of their group's first colour do, keeps that colour's RGB under alpha zero. Every other clear pixel
/// is clear black. A clear pixel's colour is shown only by a layer drawn opaque, as it is stored: no shade recolours it.
/// </para>
/// <para>
/// Colour keys cover the visible pixels and the backdrop only: the composed indices the sheet's opaque pixels and its
/// backdrop use are grouped by the colour each shows. Within one colour, indices every shade writes alike (each shade
/// leaving them all unwritten or writing them all with one colour) share a recolour region. A colour's regions are
/// numbered in the order their first opaque pixel is read in, the sheet's pictures read as they would be set side by side in
/// rows (<see cref="RowWidth"/>); a region no pixel shows (the backdrop's) comes last. The numbers are written: pictures' maps
/// of regions and the changes of colours that name them say them, a mod's as well as the cartridge's, so they stay as they
/// are. A clear pixel is never keyed and lies in region zero. A sheet whose every colour has one region tells none apart.
/// </para>
/// <para>
/// Blending: only a sheet composed in the sprite colours is drawn as sprites, and only a sprite blends by its picture; every
/// other sheet is drawn on a layer, which decides its blending.
/// </para>
/// </remarks>
internal static partial class SheetConversion
{
    /// <summary>Colours in one of the four-colour groups a HUD or room effect sheet is composed in.</summary>
    private const int TwoBppGroupColours = 4;

    /// <summary>
    /// How many pixels wide the rows are that a sheet's pictures are read in to number its colours' regions: 1024 for sprites
    /// and 512, thirty-two blocks of a room, for every other sheet.
    /// </summary>
    private static int RowWidth(SpriteImageColours palette) => palette == SpriteImageColours.Sprite ? 1024 : 512;

    /// <summary><paramref name="sheet"/>, converted.</summary>
    /// <exception cref="InvalidDataException">
    /// The composed manifest names the wrong number of colours, or a pixel, the backdrop or a shade names an index past them.
    /// </exception>
    internal static ConvertedSheetDocument Convert(ComposedSpriteSheet sheet)
    {
        SpriteSheetDocument composed = Ensure.NotNull(sheet).Manifest;
        int tableColours = ImageColourGroup.ColourCountOf(composed.Palette);
        if (composed.Colours is null || composed.Colours.Length != tableColours)
            throw new InvalidDataException($"A {composed.Palette} sheet names {composed.Colours?.Length ?? 0} colours, not {tableColours}.");
        RgbColor[] table = [.. composed.Colours];
        // Where an opaque pixel of each index is first read, row by row, and which indices each picture is painted in.
        var firstRead = new long?[tableColours];
        var placesOf = new Dictionary<InkedPicture, int[]>();
        int left = 0, top = 0, rowHeight = 0, rowWidth = RowWidth(composed.Palette);
        foreach (InkedPicture picture in sheet.Pictures)
        {
            Extent16<ImagePixels> size = picture.Size;
            if (size.X == 0 || size.Y == 0)
            {
                placesOf.TryAdd(picture, []);
                continue;
            }
            if (left > 0 && left + size.X > rowWidth)
            {
                top += rowHeight;
                left = 0;
                rowHeight = 0;
            }
            placesOf[picture] = Read(picture, composed.Palette, firstRead, left, top);
            left += size.X;
            rowHeight = Math.Max(rowHeight, size.Y);
        }
        bool[] used = [.. firstRead.Select(first => first is not null)];
        if (composed.Backdrop is { } backdrop)
        {
            if (backdrop < 0 || backdrop >= tableColours)
                throw new InvalidDataException($"A {composed.Palette} sheet names backdrop palette index {backdrop}, past its {tableColours} colours.");
            used[backdrop] = true;
        }
        KeyValuePair<string, SpriteSheetShadeDocument>[] shades = [.. composed.Shades ?? []];
        RgbColor?[][] written = [.. shades.Select(shade => WrittenBy(shade.Key, shade.Value, tableColours))];
        // Each group in the order its first opaque pixel shows it, the backdrop's last where no pixel does, joins the region
        // of its colour that every shade writes alike, or starts the colour's next region.
        int[] order = [.. Enumerable.Range(0, tableColours).Where(group => used[group])
            .OrderBy(group => firstRead[group] is null).ThenBy(group => firstRead[group]).ThenBy(group => group)];
        var regionsOf = new Dictionary<RgbColor, List<int>>();
        var regionOf = new int[tableColours];
        var keys = new List<ColourKey>();
        var keyGroups = new List<int>();
        foreach (int group in order)
        {
            RgbColor colour = table[group];
            if (!regionsOf.TryGetValue(colour, out List<int>? regions))
                regionsOf.Add(colour, regions = []);
            int region = regions.FindIndex(other => WrittenAlike(written, other, group));
            if (region < 0)
            {
                region = regions.Count;
                regions.Add(group);
                keys.Add(new ColourKey(colour, region));
                keyGroups.Add(group);
            }
            regionOf[group] = region;
        }
        bool mapped = regionsOf.Values.Any(regions => regions.Count > 1);
        var colours = new ConvertedColours(composed.Palette, [.. table.Select((colour, place) => KindOf(composed.Palette, place) switch
        {
            ComposedPixelKind.Transparent => default,
            ComposedPixelKind.Clear => colour.ToRgbaPixel() with { A = 0 },
            _ => colour.ToRgbaPixel(),
        })], mapped ? [.. regionOf.Select((region, place) => IsOpaque(composed.Palette, place) ? region : 0)] : null, [.. Enumerable.Range(0, tableColours).Select(place => KindOf(composed.Palette, place) == ComposedPixelKind.Blending)]);
        Dictionary<string, ConvertedSheetShadeDocument>? installedShades = shades.Length == 0 ? null
            : Enumerable.Range(0, shades.Length).ToDictionary(place => shades[place].Key,
                place => ConvertedShade(shades[place].Value, written[place], keys, keyGroups), StringComparer.Ordinal);
        Dictionary<InkedPicture, ConvertedPicture> converted = placesOf.ToDictionary(picture => picture.Key,
            picture => new ConvertedPicture(picture.Key.Shared(), colours, picture.Value));
        return new ConvertedSheetDocument
        {
            Backdrop = composed.Backdrop is { } scene ? ColourKeyDocument.Of(new ColourKey(table[scene], regionOf[scene])) : null,
            Shades = installedShades,
            Frames = composed.Frames.ToDictionary(frame => frame.Key, frame => new ConvertedSheetFrameDocument
            {
                Picture = converted[frame.Value.Picture],
                Origin = frame.Value.Origin,
                Depth = frame.Value.Depth,
            }, StringComparer.Ordinal),
            Blank = composed.Blank,
        };
    }

    /// <summary>
    /// Reads <paramref name="picture"/>, set with its top-left pixel at (<paramref name="left"/>, <paramref name="top"/>):
    /// notes in <paramref name="firstRead"/> where each index its opaque pixels are painted in is read before anywhere noted
    /// yet, and gives the indices all its pixels are painted in, each once.
    /// </summary>
    /// <exception cref="InvalidDataException">A pixel names an index past the sheet's colours.</exception>
    private static int[] Read(InkedPicture picture, SpriteImageColours palette, long?[] firstRead, int left, int top)
    {
        var here = new long?[firstRead.Length];
        ReadOnlySpan<ComposedInk> inks = picture.Inks;
        int width = picture.Size.X;
        for (int pixel = 0; pixel < inks.Length; pixel++)
        {
            int place = inks[pixel].PlaceIn(palette);
            if (place >= here.Length)
                throw new InvalidDataException($"A {palette} sheet's pixel {pixel} names palette index {place}, past its {here.Length} colours.");
            // A picture's own pixels are met in the order they are read in, so the first met is the first read.
            here[place] ??= ((long)(top + pixel / width) << 32) + left + pixel % width;
        }
        int[] places = [.. Enumerable.Range(0, here.Length).Where(place => here[place] is not null)];
        foreach (int place in places)
        {
            if (IsOpaque(palette, place) && (firstRead[place] is not { } first || here[place] < first))
                firstRead[place] = here[place];
        }
        return places;
    }

    /// <summary>
    /// How a pixel of a <paramref name="palette"/> sheet composed as <paramref name="index"/> shows once extracted. On a sheet
    /// of four-bit or full-palette colours index zero is clear with no colour of its own; on a HUD or room effect sheet every
    /// group's first colour is clear, keeping that colour of its own (#1408). A sprite sheet's pixel of a sprite set that
    /// takes part in colour math blends.
    /// </summary>
    internal static ComposedPixelKind KindOf(SpriteImageColours palette, int index) =>
        palette == SpriteImageColours.TwoBppBackground
            ? index % TwoBppGroupColours == 0 ? ComposedPixelKind.Clear : ComposedPixelKind.Opaque
            : index == 0 ? ComposedPixelKind.Transparent
            : palette == SpriteImageColours.Sprite && index / ImageColourGroup.Colours >= SpriteColourMathDefinitions.FirstSetTakingColourMath
                ? ComposedPixelKind.Blending
                : ComposedPixelKind.Opaque;

    /// <summary>Whether a pixel of a <paramref name="palette"/> sheet composed as <paramref name="index"/> is opaque (<see cref="KindOf"/>).</summary>
    private static bool IsOpaque(SpriteImageColours palette, int index) =>
        KindOf(palette, index) is ComposedPixelKind.Opaque or ComposedPixelKind.Blending;

    /// <summary>
    /// The colour word shade <paramref name="key"/> writes over each of the sheet's <paramref name="groups"/> composed
    /// indices, or null where it writes none.
    /// </summary>
    /// <exception cref="InvalidDataException">The shade names no colours, or an index past the sheet's colours.</exception>
    private static RgbColor?[] WrittenBy(string key, SpriteSheetShadeDocument shade, int groups)
    {
        if (shade.InkColours is null)
            throw new InvalidDataException($"Shade {key} names no colours.");
        var written = new RgbColor?[groups];
        foreach (KeyValuePair<int, RgbColor> entry in shade.InkColours)
        {
            int index = entry.Key;
            if (index < 0 || index >= groups)
                throw new InvalidDataException($"Shade {key} recolours palette index {index}, past its sheet's {groups} colours.");
            written[index] = entry.Value;
        }
        return written;
    }

    /// <summary>Whether every shade writes groups <paramref name="left"/> and <paramref name="right"/> alike.</summary>
    private static bool WrittenAlike(RgbColor?[][] written, int left, int right) =>
        written.All(shade => shade[left] == shade[right]);

    /// <summary>
    /// A composed shade as the extracted manifest keeps it: one substitution for each colour key whose groups it writes,
    /// in the keys' order, including writes of a key's own colour, which restore it over an earlier shade. An index only
    /// clear pixels use has no key, so a shade's write of it installs nothing.
    /// </summary>
    private static ConvertedSheetShadeDocument ConvertedShade(SpriteSheetShadeDocument shade, RgbColor?[] written, List<ColourKey> keys, List<int> keyGroups)
    {
        var substitutions = new List<ColourSubstitutionDocument>();
        for (int key = 0; key < keys.Count; key++)
        {
            if (written[keyGroups[key]] is RgbColor colour)
                substitutions.Add(ColourSubstitutionDocument.Of(new KeyedSubstitution(keys[key], colour)));
        }
        return new ConvertedSheetShadeDocument { Substitutions = [.. substitutions], Blends = shade.ColourMath };
    }
}
