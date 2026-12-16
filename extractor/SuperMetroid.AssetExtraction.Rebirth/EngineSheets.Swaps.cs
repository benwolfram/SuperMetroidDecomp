using System.Collections.Concurrent;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// One colour a shade changes: the colour as the sheet's pictures have it, the region of the pictures it is changed
/// in, and what the shade shows it as, each colour as red, green and blue in one number.
/// </summary>
/// <param name="From">The colour as the pictures have it.</param>
/// <param name="Region">The region the change holds in; <see cref="Everywhere"/> where it holds wherever the colour is drawn.</param>
/// <param name="To">The colour the shade shows.</param>
internal readonly partial record struct ShadeSwap(int From, int Region, int To)
{
    /// <summary>The region of a change that holds wherever its colour is drawn.</summary>
    internal const int Everywhere = -1;
}

/// <summary>
/// What a shade of a sheet does as swaps of one colour for another, for a thing that shows a shade by changing colours
/// where it is drawn, and the regions of a sheet's pictures such a thing has to tell apart.
/// </summary>
internal sealed partial class EngineSheets
{
    private readonly ConcurrentDictionary<(string Family, string Sheet), Lazy<Dictionary<int, SortedSet<int>>>> _regionsDrawn = new();

    /// <summary>
    /// The colours one shade of a sheet leaves as they are, of those the sheet's pictures draw: each with the region
    /// it is left in, or <see cref="ShadeSwap.Everywhere"/> where the shade leaves it in every region that draws it.
    /// Black is left out: a shade that darkens leaves it as it is, and it shows as nothing either way.
    /// </summary>
    /// <exception cref="InvalidDataException">The assets have no such sheet or shade.</exception>
    internal IReadOnlyList<(int Colour, int Region)> ShadeKeeps(string family, string sheet, string shade)
    {
        ConvertedSheetDocument document = Document(family, sheet);
        Dictionary<int, SortedSet<int>> drawn = RegionsDrawn(family, sheet, document);
        var changed = new HashSet<(int Colour, int Region)>();
        foreach (((int colour, int region), RgbaPixel shown) in ShadeOf(sheet, document, shade))
        {
            if (((shown.R << 16) | (shown.G << 8) | shown.B) != colour)
                changed.Add((colour, region));
        }

        var kept = new List<(int Colour, int Region)>();
        foreach ((int colour, SortedSet<int> regions) in drawn.OrderBy(entry => entry.Key))
        {
            if (colour == 0)
                continue;
            int[] left = [.. regions.Where(region => !changed.Contains((colour, region)))];
            if (left.Length == regions.Count)
                kept.Add((colour, ShadeSwap.Everywhere));
            else
                kept.AddRange(left.Select(region => (colour, region)));
        }

        return kept;
    }

    /// <summary>
    /// What turns one sheet's pictures into another's that holds the same frames drawn in other colours: each colour
    /// of <paramref name="sheet"/> with the colour <paramref name="shownAs"/> has wherever that one is drawn, over
    /// every frame of <paramref name="shownAs"/>. A colour the two have alike is left out.
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// The assets have no such sheet; a frame of <paramref name="shownAs"/> is not in <paramref name="sheet"/>
    /// or is of another shape there; or one colour of <paramref name="sheet"/> is two colours of the other.
    /// </exception>
    internal IReadOnlyList<ShadeSwap> SwapsBetween(string family, string sheet, string shownAs)
    {
        var shown = new SortedDictionary<int, int>();
        foreach ((string frame, ConvertedSheetFrameDocument placed) in Document(family, shownAs).Frames)
        {
            if (!placed.Picture.ShowsAnything)
                continue;
            RgbaPixel[] theirs = FramePixels(family, shownAs, frame, placed.Size.X, placed.Size.Y)
                ?? throw new InvalidDataException($"The frame {frame} of the sheet {shownAs} shows nothing.");
            RgbaPixel[] ours = FramePixels(family, sheet, frame, placed.Size.X, placed.Size.Y)
                ?? throw new InvalidDataException($"The sheet {sheet} has no frame {frame}, which {shownAs} has.");
            for (int i = 0; i < ours.Length; i++)
            {
                if ((ours[i].A == 0) != (theirs[i].A == 0))
                    throw new InvalidDataException($"The frame {frame} is of one shape in the sheet {sheet} and of another in {shownAs}.");
                if (ours[i].A == 0)
                    continue;
                int from = (ours[i].R << 16) | (ours[i].G << 8) | ours[i].B;
                int to = (theirs[i].R << 16) | (theirs[i].G << 8) | theirs[i].B;
                if (shown.TryGetValue(from, out int already) && already != to)
                    throw new InvalidDataException($"The colour {from:x6} of the sheet {sheet} is {already:x6} in one place of {shownAs} and {to:x6} in another, in the frame {frame}.");
                shown[from] = to;
            }
        }

        return [.. shown.Where(swap => swap.Key != swap.Value).Select(swap => new ShadeSwap(swap.Key, ShadeSwap.Everywhere, swap.Value))];
    }

    /// <summary>
    /// The colours one shade of a sheet changes. A colour the shade shows alike in every region of the sheet's
    /// pictures that draws it is one swap that holds everywhere; a colour it changes in one region and leaves, or
    /// shows otherwise, in another is a swap for each region it changes. A colour that no picture of the sheet draws is
    /// left out, and so is one the shade leaves as it is, unless <paramref name="keepsUnchanged"/>: a shade laid over
    /// others says every colour it sets, those it sets as they are pictured too, or what lies under it shows through.
    /// </summary>
    /// <exception cref="InvalidDataException">The assets have no such sheet or shade.</exception>
    internal IReadOnlyList<ShadeSwap> ShadeSwaps(string family, string sheet, string shade, bool keepsUnchanged = false)
    {
        ConvertedSheetDocument document = Document(family, sheet);
        Dictionary<int, SortedSet<int>> drawn = RegionsDrawn(family, sheet, document);
        var changed = new SortedDictionary<int, SortedDictionary<int, int>>();
        foreach (((int colour, int region), RgbaPixel shown) in ShadeOf(sheet, document, shade))
        {
            int to = (shown.R << 16) | (shown.G << 8) | shown.B;
            if ((to == colour && !keepsUnchanged) || !drawn.TryGetValue(colour, out SortedSet<int>? regions) || !regions.Contains(region))
                continue;
            if (!changed.TryGetValue(colour, out SortedDictionary<int, int>? byRegion))
                changed[colour] = byRegion = [];
            byRegion[region] = to;
        }

        return Swaps(changed, drawn);
    }

    /// <summary>
    /// The first region of a boss's body in a picture laid together from the body and the sprites drawn with it
    /// (<see cref="CutWithBossBody"/>): a pixel of the body lies in this region on from its own region of the body's
    /// sheet, and a sprite's pixel in its own region of its sheet, below this. A shade the old game shows in the
    /// sprites' colours alone, or the body's alone, so changes the pictures' colours only where it shows.
    /// </summary>
    internal const int BossBodyRegions = EngineAssetTree.MostRegions / 2;

    /// <summary>
    /// The region of a picture laid together from a boss's body and its sprites that a pixel drawn in
    /// <paramref name="region"/> of a sheet of <paramref name="family"/> lies in (<see cref="BossBodyRegions"/>).
    /// </summary>
    /// <exception cref="InvalidDataException">The sheet's region lies past those such a picture tells apart.</exception>
    private static int LaidTogetherRegion(string family, string sheet, int region)
    {
        bool body = family == AssetFamilyNames.BossBodySheetDirectoryName;
        int laid = body ? BossBodyRegions + region : region;
        if (region < 0 || laid >= (body ? EngineAssetTree.MostRegions : BossBodyRegions))
            throw new InvalidDataException($"The sheet {sheet} draws in the region {region}, past those a picture laid together from a boss's body and its sprites tells apart.");
        return laid;
    }

    /// <summary>
    /// The colours one shade changes in pictures laid together from several sheets, a boss's body and the sprites drawn
    /// with it, each sheet's regions numbered as <see cref="LaidTogetherRegion"/> numbers them: as
    /// <see cref="ShadeSwaps"/> gives them for one sheet, over every sheet the pictures were laid from. The shade is
    /// one of <paramref name="shaded"/>, the sheets whose colours it changes; the others' colours it leaves as they are.
    /// </summary>
    /// <param name="laid">Every sheet the pictures were laid together from, each with its family.</param>
    /// <param name="shaded">Those of <paramref name="laid"/> the shade is of.</param>
    /// <param name="shade">The shade.</param>
    /// <param name="keepsUnchanged">As <see cref="ShadeSwaps"/> takes it.</param>
    /// <exception cref="InvalidDataException">
    /// The assets have no such sheet, a sheet of <paramref name="shaded"/> lacks the shade or is not one of
    /// <paramref name="laid"/>, or two sheets show one colour of one region differently.
    /// </exception>
    internal IReadOnlyList<ShadeSwap> LaidTogetherShadeSwaps(
        IReadOnlyList<(string Family, string Sheet)> laid, IReadOnlyList<(string Family, string Sheet)> shaded, string shade, bool keepsUnchanged)
    {
        var drawn = new Dictionary<int, SortedSet<int>>();
        foreach ((string family, string sheet) in laid)
        {
            foreach ((int colour, SortedSet<int> regions) in RegionsDrawn(family, sheet, Document(family, sheet)))
            {
                if (!drawn.TryGetValue(colour, out SortedSet<int>? all))
                    drawn[colour] = all = [];
                foreach (int region in regions)
                    all.Add(LaidTogetherRegion(family, sheet, region));
            }
        }

        var changed = new SortedDictionary<int, SortedDictionary<int, int>>();
        foreach ((string family, string sheet) in shaded)
        {
            if (!laid.Contains((family, sheet)))
                throw new InvalidDataException($"The shade {shade} is of the sheet {sheet}, which the pictures were not laid together from.");
            ConvertedSheetDocument document = Document(family, sheet);
            Dictionary<int, SortedSet<int>> own = RegionsDrawn(family, sheet, document);
            foreach (((int colour, int region), RgbaPixel shown) in ShadeOf(sheet, document, shade))
            {
                int to = (shown.R << 16) | (shown.G << 8) | shown.B;
                if ((to == colour && !keepsUnchanged) || !own.TryGetValue(colour, out SortedSet<int>? regions) || !regions.Contains(region))
                    continue;
                if (!changed.TryGetValue(colour, out SortedDictionary<int, int>? byRegion))
                    changed[colour] = byRegion = [];
                int at = LaidTogetherRegion(family, sheet, region);
                if (byRegion.TryGetValue(at, out int already) && already != to)
                    throw new InvalidDataException($"The shade {shade} shows the colour {colour:x6} of the region {at} as {already:x6} on one sheet and as {to:x6} on {sheet}.");
                byRegion[at] = to;
            }
        }

        return Swaps(changed, drawn);
    }

    /// <summary>
    /// The swaps of the colours changed, each with what it is shown as in each region that changes it: one swap that
    /// holds everywhere for a colour shown alike in every region drawing it, a swap for each region for any other.
    /// </summary>
    private static List<ShadeSwap> Swaps(SortedDictionary<int, SortedDictionary<int, int>> changed, Dictionary<int, SortedSet<int>> drawn)
    {
        var swaps = new List<ShadeSwap>();
        foreach ((int colour, SortedDictionary<int, int> byRegion) in changed)
        {
            int first = byRegion.Values.First();
            if (byRegion.Count == drawn[colour].Count && byRegion.Values.All(to => to == first))
            {
                swaps.Add(new ShadeSwap(colour, ShadeSwap.Everywhere, first));
                continue;
            }

            foreach ((int region, int to) in byRegion)
                swaps.Add(new ShadeSwap(colour, region, to));
        }

        return swaps;
    }

    /// <summary>
    /// The colour a sheet's scene shows where nothing is drawn, as six hexadecimal digits; null for a sheet whose scene
    /// has no such colour of its own. A room's block sheet has one.
    /// </summary>
    /// <exception cref="InvalidDataException">The assets have no such sheet, or names the colour otherwise than as #rrggbb.</exception>
    internal string? BackdropOf(string family, string sheet)
    {
        if (Document(family, sheet).Backdrop is not { } backdrop)
            return null;
        string colour = backdrop.Colour;
        return colour.Length == 7 && colour[0] == '#' && colour[1..].All(Uri.IsHexDigit)
            ? colour[1..].ToLowerInvariant()
            : throw new InvalidDataException($"The sheet {sheet} names its backdrop colour {colour}, which is not written as #rrggbb.");
    }

    /// <summary>Whether a sheet tells any of its pixels apart by region: some pixel lies in a region other than the first.</summary>
    /// <exception cref="InvalidDataException">The assets have no such sheet.</exception>
    internal bool HasRegions(string family, string sheet) =>
        RegionsDrawn(family, sheet, Document(family, sheet)).Values.Any(regions => regions.Max > 0);

    /// <summary>
    /// The region of each pixel of one frame of a sheet, row by row, where the frame is of the size given; null where
    /// the sheet has no such frame or the frame shows nothing.
    /// </summary>
    /// <exception cref="InvalidDataException">The family has no such sheet, or the frame is of another size.</exception>
    internal int[]? FrameRegions(string family, string sheet, string frame, int width, int height)
    {
        ConvertedSheetDocument document = Document(family, sheet);
        if (!document.Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed) || !placed.Picture.ShowsAnything)
            return null;
        if (placed.Size.X != width || placed.Size.Y != height)
            throw new InvalidDataException($"The frame {frame} of the sheet {sheet} is {placed.Size.X} by {placed.Size.Y}, not {width} by {height}.");
        return placed.Picture.Regions() ?? new int[width * height];
    }

    /// <summary>The region of each pixel of one frame of a sheet, row by row, whatever its size.</summary>
    /// <exception cref="InvalidDataException">The sheet has no such frame, or the frame shows nothing.</exception>
    internal int[] FrameRegions(string family, string sheet, string frame)
    {
        ConvertedSheetDocument document = Document(family, sheet);
        if (!document.Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed) || !placed.Picture.ShowsAnything)
            throw new InvalidDataException($"The sheet {sheet} has no picture for the frame {frame}.");
        return FrameRegions(family, sheet, frame, placed.Size.X, placed.Size.Y)!;
    }

    /// <summary>The regions each colour of a sheet is drawn in, over all of the sheet's pictures.</summary>
    private Dictionary<int, SortedSet<int>> RegionsDrawn(string family, string sheet, ConvertedSheetDocument document) =>
        _regionsDrawn.GetOrAdd((family, sheet), _ => new Lazy<Dictionary<int, SortedSet<int>>>(() => FindRegionsDrawn(document))).Value;

    /// <summary>The regions each colour of a sheet is drawn in (<see cref="RegionsDrawn"/>), found.</summary>
    private static Dictionary<int, SortedSet<int>> FindRegionsDrawn(ConvertedSheetDocument document)
    {
        var drawn = new Dictionary<int, SortedSet<int>>();
        foreach ((int colour, int region) in document.Frames.Values.Select(frame => frame.Picture).Distinct().SelectMany(picture => picture.ColoursShown()))
        {
            if (!drawn.TryGetValue(colour, out SortedSet<int>? regions))
                drawn[colour] = regions = [];
            regions.Add(region);
        }

        return drawn;
    }
}
