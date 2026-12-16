using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Turns a sheet the extractor composed against the cartridge's colours into what the assets hold (#1633): pixels that
/// are only their colours, shades that recolour by colour key, and the purpose-named maps the sheet needs. What a composed
/// palette index makes of a pixel (clear, opaque or blending) is decided here, once, and extracted as the pixel's alpha, the
/// frame's or sheet's blending and the keys its shades name; nothing written names a palette index.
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
/// numbered in the order their first opaque pixel lies in reading order, a region no pixel shows (the backdrop's) last. A
/// clear pixel is never keyed and lies in region zero of the map. A sheet whose every colour has one region has no
/// recolour-region map.
/// </para>
/// <para>
/// Blending: a sheet composed in the sprite colours is drawn as sprites (gameplay's actors and every screen's sprite
/// entries, <see cref="ImageSpriteDraw"/>), and only a sprite draw blends by its pictures; every other sheet is drawn on a
/// layer, which decides its blending. Of a sprite-drawn sheet, a frame every opaque pixel of which blends is extracted as a
/// blending frame, and a sheet with a frame that blends in some opaque pixels and not others gets a blend map.
/// </para>
/// </remarks>
internal static partial class SheetConversion
{
    /// <summary>Colours in one of the four-colour groups a HUD or room effect sheet is composed in.</summary>
    private const int TwoBppGroupColours = 4;

    /// <summary>What the assets hold of a sheet composed as <paramref name="composed"/>.</summary>
    /// <param name="composed">The composed manifest: the colours the indices name, the shades by index, the backdrop and the frames.</param>
    /// <param name="size">The sheet's width and height.</param>
    /// <param name="pixels">The composed pixels, row by row from the top.</param>
    /// <param name="inks">Each pixel's composed ink.</param>
    /// <exception cref="ArgumentException">The planes are not one entry per pixel of <paramref name="size"/>.</exception>
    /// <exception cref="InvalidDataException">
    /// The composed manifest names the wrong number of colours, a pixel, the backdrop or a shade names an index past them, a
    /// shade names an index twice, a pixel's colour or alpha disagrees with its index, or a frame leaves the sheet.
    /// </exception>
    internal static ConvertedSheet Convert(SpriteSheetDocument composed, Extent16<ImagePixels> size, ReadOnlySpan<RgbaPixel> pixels,
        ReadOnlySpan<ComposedInk> inks)
    {
        Ensure.NotNull(composed);
        int area = size.X * size.Y;
        Ensure.LengthEqual(pixels, area);
        Ensure.LengthEqual(inks, area);
        int tableColours = ImageColourGroup.ColourCountOf(composed.Palette);
        if (composed.Colours is null || composed.Colours.Length != tableColours)
            throw new InvalidDataException($"A {composed.Palette} sheet names {composed.Colours?.Length ?? 0} colours, not {tableColours}.");
        RgbColor[] table = [.. composed.Colours];
        // Each colour as the opaque pixel showing it, which every composed pixel of its index is checked against.
        RgbaPixel[] tablePixels = [.. table.Select(colour => colour.ToRgbaPixel())];
        // Each pixel's group, its colour's place in the table. A clear pixel takes part in no colour key: it lies in no group.
        const short noGroup = -1;
        var groupOf = new short[area];
        var shown = new RgbaPixel[area];
        var blending = new bool[area];
        var used = new bool[tableColours];
        var firstPixel = new int?[tableColours];
        for (int pixel = 0; pixel < area; pixel++)
        {
            int index = inks[pixel].PlaceIn(composed.Palette);
            if (index >= tableColours)
                throw new InvalidDataException($"A {composed.Palette} sheet's pixel {pixel} names palette index {index}, past its {tableColours} colours.");
            RgbaPixel composedPixel = pixels[pixel];
            ComposedPixelKind kind = KindOf(composed.Palette, index);
            if (kind is ComposedPixelKind.Transparent or ComposedPixelKind.Clear)
            {
                if (composedPixel.A != 0)
                    throw new InvalidDataException($"A {composed.Palette} sheet's pixel {pixel} of palette index {index} is clear but composed with alpha {composedPixel.A}.");
                if (kind == ComposedPixelKind.Clear)
                    shown[pixel] = table[index].ToRgbaPixel() with { A = 0 };
                groupOf[pixel] = noGroup;
                continue;
            }
            RgbaPixel tablePixel = tablePixels[index];
            if (composedPixel.A == 0 || composedPixel.R != tablePixel.R || composedPixel.G != tablePixel.G || composedPixel.B != tablePixel.B)
                throw new InvalidDataException($"A {composed.Palette} sheet's pixel {pixel} of palette index {index} is composed as {composedPixel}, not opaque {table[index]}.");
            shown[pixel] = composedPixel;
            blending[pixel] = kind == ComposedPixelKind.Blending;
            groupOf[pixel] = checked((short)index);
            if (!used[index])
            {
                used[index] = true;
                firstPixel[index] = pixel;
            }
        }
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
            .OrderBy(group => firstPixel[group] is null).ThenBy(group => firstPixel[group]).ThenBy(group => group)];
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
        int[]? recolourRegions = mapped ? Array.ConvertAll(groupOf, group => group == noGroup ? 0 : regionOf[group]) : null;
        Dictionary<string, ConvertedSheetShadeDocument>? installedShades = shades.Length == 0 ? null
            : Enumerable.Range(0, shades.Length).ToDictionary(place => shades[place].Key,
                place => ConvertedShade(shades[place].Value, written[place], keys, keyGroups), StringComparer.Ordinal);
        bool drawnAsSprites = composed.Palette == SpriteImageColours.Sprite;
        bool mixed = false;
        var frames = new Dictionary<string, ConvertedSheetFrameDocument>(StringComparer.Ordinal);
        foreach ((string name, SpriteSheetFrameDocument frame) in composed.Frames)
        {
            bool blends = false;
            if (drawnAsSprites)
            {
                FrameBlending frameBlending = BlendingOf(frame, name, size, shown, blending);
                blends = frameBlending.Wholly;
                mixed |= frameBlending.InPart;
            }
            frames.Add(name, new ConvertedSheetFrameDocument
            {
                Corner = frame.Corner, Size = frame.Size, Origin = frame.Origin, Depth = frame.Depth, Blends = blends,
            });
        }
        FrameSharing.Share(frames, size, shown, recolourRegions, blending);
        var manifest = new ConvertedSheetDocument
        {
            Version = SpriteSheetManifest.Version,
            Size = size,
            Backdrop = composed.Backdrop is { } scene ? ColourKeyDocument.Of(new ColourKey(table[scene], regionOf[scene])) : null,
            Shades = installedShades,
            Frames = frames,
            Blank = composed.Blank,
        };
        return new ConvertedSheet(manifest, new SpriteImagePixels(shown, recolourRegions, mixed ? blending : null));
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

    /// <summary>How many of <paramref name="frame"/>'s pixels are opaque and how many of those blend.</summary>
    /// <exception cref="InvalidDataException">The frame leaves the sheet.</exception>
    private static FrameBlending BlendingOf(SpriteSheetFrameDocument frame, string name, Extent16<ImagePixels> size,
        RgbaPixel[] shown, bool[] blending)
    {
        if (frame.Corner.X + frame.Size.X > size.X || frame.Corner.Y + frame.Size.Y > size.Y)
            throw new InvalidDataException($"Frame {name} at ({frame.Corner.X}, {frame.Corner.Y}) leaves its {size.X}x{size.Y} sheet.");
        int opaque = 0, blends = 0;
        for (int y = 0; y < frame.Size.Y; y++)
        {
            int row = (frame.Corner.Y + y) * size.X + frame.Corner.X;
            for (int x = 0; x < frame.Size.X; x++)
            {
                if (shown[row + x].A == 0)
                    continue;
                opaque++;
                if (blending[row + x])
                    blends++;
            }
        }
        return new FrameBlending(opaque, blends);
    }

    /// <summary>How many of a frame's pixels are opaque and how many of those blend when it is drawn as a sprite.</summary>
    /// <param name="Opaque">The frame's opaque pixels.</param>
    /// <param name="Blending">Its opaque pixels that blend.</param>
    private sealed partial record FrameBlending(int Opaque, int Blending)
    {
        /// <summary>Whether the frame has opaque pixels and every one blends.</summary>
        public bool Wholly => Opaque > 0 && Blending == Opaque;

        /// <summary>Whether some of the frame's opaque pixels blend and others do not.</summary>
        public bool InPart => Blending > 0 && Blending < Opaque;
    }
}
