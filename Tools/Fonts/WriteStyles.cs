using System.Text;

namespace Fonts;

/// <summary>
/// Writes the styles of lettering the asset extractor completes the cartridge's letterings from (#4834).
/// </summary>
/// <remarks>
/// <para>Each font of Patrick H. Lauke's FontStruct collection of Super Metroid's letterings is built of square bricks, one
/// a pixel of the cartridge's: this reads each font's outlines and writes each character as the pixels its bricks cover,
/// one text file a style, into the extractor's Styles folder, which it carries in itself. The fonts are the two the Godot
/// game draws its own menus in (Game/game/fonts) and those of the collection the cartridge's other letterings are drawn in
/// (Tools/Fonts/collection), each with its licence beside it.</para>
/// <code>dotnet run --project Tools/Fonts -- write-styles</code>
/// <para>A style's file gives "rows", how many pixels high its characters are from the top of its tallest to the bottom of
/// its lowest, and then each character: a line of the character alone, and a line of its pixels for each row, "#" for a
/// pixel drawn and "." for one clear. The extractor lays a character as its own lettering lays its letters: where its
/// letters begin, a gap after each as wide as its own.</para>
/// </remarks>
internal static class WriteStyles
{
    /// <summary>Each style: its name in the extractor, its font and the page it was published on.</summary>
    private static readonly (string Name, string Path, string Title, string Page)[] Fonts =
    [
        ("snes", "Game/game/fonts/super-metroid-snes/super-metroid-snes.ttf", "Super Metroid (SNES)", "https://fontstruct.com/fontstructions/show/2384941"),
        ("large", "Game/game/fonts/super-metroid-large-snes/super-metroid-large-snes.ttf", "Super Metroid (Large) (SNES)", "https://fontstruct.com/fontstructions/show/2384938"),
        ("intro", "Tools/Fonts/collection/super-metroid-intro-snes/super-metroid-intro-snes.ttf", "Super Metroid (Intro) (SNES)", "https://fontstruct.com/fontstructions/show/2381702"),
        ("large_alt", "Tools/Fonts/collection/super-metroid-large-alt-snes/super-metroid-large-alt-snes.ttf", "Super Metroid (Large Alt) (SNES)", "https://fontstruct.com/fontstructions/show/2383815"),
        ("small", "Tools/Fonts/collection/super-metroid-small-snes/super-metroid-small-snes.ttf", "Super Metroid (Small) (SNES)", "https://fontstruct.com/fontstructions/show/2387216"),
        ("small_alt", "Tools/Fonts/collection/super-metroid-small-alt-snes/super-metroid-small-alt-snes.ttf", "Super Metroid (Small Alt) (SNES)", "https://fontstruct.com/fontstructions/show/2388658"),
    ];

    /// <summary>The characters a style is written with: those a lettering of the game can be completed with.</summary>
    private static readonly HashSet<char> Wanted = [.. "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.,!?'-:()"];

    public static void Run(string root)
    {
        string styles = Path.Combine(root, "Extractor", "Engine", "AssetExtraction", "Styles");
        Directory.CreateDirectory(styles);
        foreach ((string name, string path, string title, string page) in Fonts)
            Write(root, styles, name, path, title, page);
        Console.WriteLine($"{Fonts.Length} styles written to {styles}");
    }

    private static void Write(string root, string styles, string name, string path, string title, string page)
    {
        TrueTypeFont font = TrueTypeFont.Read(Path.Combine(root, path));
        var outlines = new SortedDictionary<char, (List<List<(double X, double Y)>> Contours, int Advance)>();
        var numbers = new HashSet<int>();
        foreach ((int code, int glyph) in font.Characters)
        {
            if (code > char.MaxValue || !Wanted.Contains((char)code))
                continue;
            List<List<(double X, double Y)>> contours = Outline.Of(font, glyph, 8).Contours;
            int advance = font.Metrics[glyph].Advance;
            outlines[(char)code] = (contours, advance);
            foreach ((double x, double y) in contours.SelectMany(contour => contour))
            {
                numbers.Add((int)Math.Abs(Math.Round(x, MidpointRounding.ToEven)));
                numbers.Add((int)Math.Abs(Math.Round(y, MidpointRounding.ToEven)));
            }
            numbers.Add(advance);
        }
        int brick = numbers.Where(number => number != 0).Aggregate(0, Outline.Gcd);
        List<List<List<(double X, double Y)>>> drawn = [.. outlines.Values.Select(outline => outline.Contours).Where(contours => contours.Count > 0)];
        double top = drawn.Max(contours => contours.SelectMany(contour => contour).Max(point => point.Y));
        double bottom = drawn.Min(contours => contours.SelectMany(contour => contour).Min(point => point.Y));
        int rows = (int)Math.Round((top - bottom) / brick, MidpointRounding.ToEven);
        var lines = new List<string>
        {
            $"# {title} by Patrick H. Lauke{(page.Length > 0 ? ", " + page : "")}, licensed under a Creative Commons Attribution licence",
            "# (http://creativecommons.org/licenses/by/3.0/), made with FontStruct; written from it by Tools/Fonts (write-styles).",
            $"rows {rows}",
        };
        foreach ((char character, (List<List<(double X, double Y)>> contours, int advance)) in outlines)
        {
            int across = advance / brick;
            lines.Add(character.ToString());
            for (int row = 0; row < rows; row++)
            {
                double y = top - (row + 0.5) * brick;
                lines.Add(string.Concat(Enumerable.Range(0, across).Select(column => Outline.Inside(contours, (column + 0.5) * brick, y) ? '#' : '.')));
            }
        }
        File.WriteAllText(Path.Combine(styles, name + ".txt"), string.Join("\n", lines) + "\n", new UTF8Encoding(false));
    }
}
