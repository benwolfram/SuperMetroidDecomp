// Draws Rebirth's icon and renders every picture the exports take from it (#4777).
//
// The icon is an original drawing: a bold yellow R with a blue edge and a black outline, laid over a riveted shutter disc
// of red, orange and gold slices that meet in the centre, the R's corners overhanging the disc's rim a little.
//
// Writes, into Game/game/icon/:
//   icon.svg                        the icon, the project's icon (application/config/icon)
//   icon.ico                        Windows: the executable's icon, every size rendered from the vector
//   launcher_192.png                Android: the launcher's main icon
//   adaptive_foreground_432.png     Android: the adaptive icon's layers
//   adaptive_background_432.png
//   adaptive_monochrome_432.png
//
// Every raster is rendered from the vector at its own size by Godot's SVG renderer (Tools/Icon/rasterize.gd), the one that
// draws icon.svg in the game; none is shrunk from a larger raster.
//
//   dotnet run Tools/Icon/MakeIcon.cs
//
// The Godot binary is read from the GODOT4_BIN environment variable.
using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Nodes;

return MakeIcon.Start();

internal static class MakeIcon
{
    private const int Size = 512;
    private const double Cx = Size / 2.0, Cy = Size / 2.0;
    private const int Radius = 192;          // disc radius, inside the black rim; the R's corners overhang it
    private const int Slices = 8;
    private static readonly double Swirl = 18 * Math.PI / 180;   // how far each slice edge bends, for a spinning shutter
    private static readonly string[] Colours = ["#D8261C", "#F28A1A", "#F6B41C"];
    private const int RivetRadius = 7;
    private const int RivetDistance = 177;

    private const string Yellow = "#FFE422";
    private const string Blue = "#2F8FE0";
    private const string Black = "#111111";

    // The R, drawn on its own grid: a straight stem, a chamfered bowl with a counter, a diagonal leg.
    private static readonly (int X, int Y)[] ROuter =
        [(150, 106), (320, 106), (370, 156), (370, 224), (336, 258), (380, 406), (302, 406), (264, 276), (222, 276), (222, 406), (150, 406)];
    private static readonly (int X, int Y)[] RCounter = [(222, 156), (288, 156), (302, 170), (302, 212), (288, 226), (222, 226)];
    private const int RShiftX = -9;
    private const int ROutline = 34;        // the black outline's stroke; half of it lies outside the R
    private const int REdge = 16;           // the blue edge's stroke

    // Android's adaptive icon: 108 dp drawn at 432 px. Launchers mask it to as little as the middle 66 dp (264 px), so the
    // whole badge, overhanging corners and all, is fitted inside that circle.
    private const int Adaptive = 432;
    private const int AdaptiveSafeRadius = 132;
    private const string AdaptiveBackground = "#161B29";
    private const int MonochromeGap = 14;   // the clear gap between the R and the rim in the monochrome layer

    private static readonly int[] IcoSizes = [16, 20, 24, 32, 40, 48, 64, 96, 128, 256];
    private const int LauncherSize = 192;

    private static readonly string Repository = Path.GetFullPath(Path.Combine(Folder(), "..", ".."));
    private static readonly string Out = Path.Combine(Repository, "Game", "game", "icon");
    private static readonly string Rasterizer = Path.Combine(Folder(), "rasterize.gd");

    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    public static int Start()
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            Make();
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"MakeIcon: {exception}");
            return 1;
        }
    }

    private static string Folder([CallerFilePath] string file = "") =>
        Path.GetDirectoryName(file) ?? throw new InvalidOperationException("The tool's own folder is unknown.");

    /// <summary>A number as the icon's text has always written it: a whole one with ".0", any other as briefly as it is exact.</summary>
    private static string Number(double value) =>
        value == Math.Floor(value) && Math.Abs(value) < 1e16 ? value.ToString("0.0", CultureInfo.InvariantCulture) : value.ToString("R", CultureInfo.InvariantCulture);

    private static string Fixed(double value, int places) => value.ToString("F" + places.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    private static (double X, double Y) Point(double angle, double distance) => (Cx + distance * Math.Cos(angle), Cy + distance * Math.Sin(angle));

    private static string Format((double X, double Y) p) => $"{Fixed(p.X, 2)},{Fixed(p.Y, 2)}";

    private static string SlicePath(int i)
    {
        double a0 = 2 * Math.PI * i / Slices - Math.PI / 2;
        double a1 = 2 * Math.PI * (i + 1) / Slices - Math.PI / 2;
        (double, double) rim0 = Point(a0, Radius), rim1 = Point(a1, Radius);
        (double, double) control0 = Point(a0 - Swirl, Radius / 2.0), control1 = Point(a1 - Swirl, Radius / 2.0);
        return $"M{Number(Cx)},{Number(Cy)} Q{Format(control0)} {Format(rim0)} "
               + $"A{Radius},{Radius} 0 0,1 {Format(rim1)} "
               + $"Q{Format(control1)} {Number(Cx)},{Number(Cy)} Z";
    }

    private static (int X, int Y)[] Shifted((int X, int Y)[] points) => [.. points.Select(point => (point.X + RShiftX, point.Y))];

    private static string Polygon((int X, int Y)[] points) => "M" + string.Join(" L", Shifted(points).Select(point => $"{point.X},{point.Y}")) + " Z";

    private static string RPath() => Polygon(ROuter) + " " + Polygon(RCounter);

    private static bool Inside((double X, double Y) p, (int X, int Y)[] polygon)
    {
        bool hit = false;
        for (int at = 0; at < polygon.Length; at++)
        {
            (int x0, int y0) = polygon[at];
            (int x1, int y1) = polygon[(at + 1) % polygon.Length];
            if ((y0 > p.Y) != (y1 > p.Y) && p.X < x0 + (p.Y - y0) * (x1 - x0) / (double)(y1 - y0))
                hit = !hit;
        }
        return hit;
    }

    private static double DistanceToOutline((double X, double Y) p, (int X, int Y)[] polygon)
    {
        double best = double.PositiveInfinity;
        for (int at = 0; at < polygon.Length; at++)
        {
            (int x0, int y0) = polygon[at];
            (int x1, int y1) = polygon[(at + 1) % polygon.Length];
            double dx = x1 - x0, dy = y1 - y0;
            double t = Math.Max(0.0, Math.Min(1.0, ((p.X - x0) * dx + (p.Y - y0) * dy) / (dx * dx + dy * dy)));
            best = Math.Min(best, Math.Sqrt(Math.Pow(p.X - x0 - t * dx, 2) + Math.Pow(p.Y - y0 - t * dy, 2)));
        }
        return best;
    }

    /// <summary>The rivet nearest the slice's middle that sits clear of the R; none where the R covers the slice's rivet.</summary>
    private static (double X, double Y)? Rivet(int i)
    {
        (int X, int Y)[] polygon = Shifted(ROuter);
        double clearance = ROutline / 2.0 + RivetRadius + 4;
        double step = 2 * Math.PI / Slices;
        double middle = step * (i + 0.5) - Math.PI / 2;
        for (int k = 0; k < 9; k++)
        {
            foreach (int sign in new[] { 1, -1 })
            {
                (double X, double Y) p = Point(middle + sign * k * step * 0.04, RivetDistance);
                if (!Inside(p, polygon) && DistanceToOutline(p, polygon) >= clearance)
                    return p;
            }
        }
        return null;
    }

    /// <summary>The disc and the R, on the 512 grid.</summary>
    private static List<string> Badge()
    {
        var parts = new List<string> { $"<circle cx=\"{Number(Cx)}\" cy=\"{Number(Cy)}\" r=\"{Radius + 8}\" fill=\"{Black}\"/>" };
        for (int i = 0; i < Slices; i++)
        {
            parts.Add($"<path d=\"{SlicePath(i)}\" fill=\"{Colours[i % Colours.Length]}\" stroke=\"{Black}\" stroke-width=\"8\" stroke-linejoin=\"round\"/>");
            if (Rivet(i) is { } p)
                parts.Add($"<circle cx=\"{Fixed(p.X, 2)}\" cy=\"{Fixed(p.Y, 2)}\" r=\"{RivetRadius}\" fill=\"{Black}\"/>");
        }
        parts.Add($"<circle cx=\"{Number(Cx)}\" cy=\"{Number(Cy)}\" r=\"{Radius + 4}\" fill=\"none\" stroke=\"{Black}\" stroke-width=\"16\"/>");
        string r = RPath();
        parts.Add($"<path d=\"{r}\" fill=\"none\" stroke=\"{Black}\" stroke-width=\"{ROutline}\" stroke-linejoin=\"miter\"/>");
        parts.Add($"<path d=\"{r}\" fill=\"none\" stroke=\"{Blue}\" stroke-width=\"{REdge}\" stroke-linejoin=\"miter\"/>");
        parts.Add($"<path d=\"{r}\" fill=\"{Yellow}\" fill-rule=\"evenodd\"/>");
        return parts;
    }

    /// <summary>How far from the centre the badge reaches: the R's mitred outline at its farthest corner, or the rim.</summary>
    private static double BadgeReach()
    {
        double corners = Shifted(ROuter).Max(point => Math.Sqrt(Math.Pow(point.X - Cx, 2) + Math.Pow(point.Y - Cy, 2)));
        return Math.Max(corners + ROutline / 2.0 * Math.Sqrt(2), Radius + 8);
    }

    private static string Svg(int size, IEnumerable<string> parts) =>
        string.Join("\n", [$"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{size}\" height=\"{size}\" viewBox=\"0 0 {size} {size}\">", .. parts, "</svg>"]) + "\n";

    /// <summary>Parts drawn on the 512 grid, fitted into the adaptive icon's safe circle.</summary>
    private static List<string> Fitted(IEnumerable<string> parts)
    {
        double scale = AdaptiveSafeRadius / BadgeReach();
        double offset = Adaptive / 2.0 - Cx * scale;
        return [$"<g transform=\"translate({Fixed(offset, 3)},{Fixed(offset, 3)}) scale({Fixed(scale, 5)})\">", .. parts, "</g>"];
    }

    private static string IconSvg() => Svg(Size, Badge());

    private static string ForegroundSvg() => Svg(Adaptive, Fitted(Badge()));

    private static string BackgroundSvg() => Svg(Adaptive, [$"<rect width=\"{Adaptive}\" height=\"{Adaptive}\" fill=\"{AdaptiveBackground}\"/>"]);

    /// <summary>The rim and the R in one colour, a clear gap cut around the R where it crosses the rim.</summary>
    private static string MonochromeSvg()
    {
        int gap = ROutline + 2 * MonochromeGap;
        string r = RPath();
        string[] mask =
        [
            "<mask id=\"clear-of-r\" maskUnits=\"userSpaceOnUse\" x=\"0\" y=\"0\" width=\"512\" height=\"512\">",
            "<rect width=\"512\" height=\"512\" fill=\"#FFFFFF\"/>",
            $"<path d=\"{Polygon(ROuter)}\" fill=\"#000000\" stroke=\"#000000\" stroke-width=\"{gap}\" stroke-linejoin=\"miter\"/>",
            "</mask>",
        ];
        string[] parts =
        [
            "<defs>", .. mask, "</defs>",
            $"<circle cx=\"{Number(Cx)}\" cy=\"{Number(Cy)}\" r=\"{Radius + 4}\" fill=\"none\" stroke=\"#FFFFFF\" stroke-width=\"16\" mask=\"url(#clear-of-r)\"/>",
            // The R as far out as its outline reaches, its counter open as narrow as the outline leaves it.
            $"<path d=\"{r}\" fill=\"#FFFFFF\" fill-rule=\"evenodd\" stroke=\"#FFFFFF\" stroke-width=\"{ROutline}\" stroke-linejoin=\"miter\"/>",
        ];
        return Svg(Adaptive, Fitted(parts));
    }

    /// <summary>An .ico of PNG images, one per size, as Windows Vista and later read them.</summary>
    private static void WriteIco(string path, IReadOnlyList<(int Size, byte[] Png)> pngs)
    {
        using var file = new MemoryStream();
        var header = new byte[6];
        BinaryPrimitives.WriteUInt16LittleEndian(header.AsSpan(2), 1);
        BinaryPrimitives.WriteUInt16LittleEndian(header.AsSpan(4), (ushort)pngs.Count);
        file.Write(header);
        int offset = 6 + 16 * pngs.Count;
        foreach ((int size, byte[] png) in pngs)
        {
            var entry = new byte[16];
            byte dimension = (byte)(size >= 256 ? 0 : size);
            entry[0] = dimension;
            entry[1] = dimension;
            BinaryPrimitives.WriteUInt16LittleEndian(entry.AsSpan(4), 1);
            BinaryPrimitives.WriteUInt16LittleEndian(entry.AsSpan(6), 32);
            BinaryPrimitives.WriteUInt32LittleEndian(entry.AsSpan(8), (uint)png.Length);
            BinaryPrimitives.WriteUInt32LittleEndian(entry.AsSpan(12), (uint)offset);
            file.Write(entry);
            offset += png.Length;
        }
        foreach ((_, byte[] png) in pngs)
            file.Write(png);
        File.WriteAllBytes(path, file.ToArray());
    }

    private static (uint Width, uint Height) PngSize(byte[] png)
    {
        ReadOnlySpan<byte> signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        if (png.Length < 24 || !png.AsSpan(0, 8).SequenceEqual(signature))
            throw new InvalidDataException("not a PNG");
        return (BinaryPrimitives.ReadUInt32BigEndian(png.AsSpan(16)), BinaryPrimitives.ReadUInt32BigEndian(png.AsSpan(20)));
    }

    private static void Rasterize(string godot, JsonArray jobs)
    {
        string work = Directory.CreateTempSubdirectory("rasterize-").FullName;
        try
        {
            string jobsFile = Path.Combine(work, "jobs.json");
            File.WriteAllText(jobsFile, jobs.ToJsonString(), new UTF8Encoding(false));
            var start = new ProcessStartInfo(godot) { WorkingDirectory = work, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
            foreach (string argument in new[] { "--headless", "--script", Rasterizer, "--", jobsFile })
                start.ArgumentList.Add(argument);
            using Process run = Process.Start(start) ?? throw new InvalidOperationException($"{godot} could not be started.");
            Task<string> error = run.StandardError.ReadToEndAsync();
            string output = run.StandardOutput.ReadToEnd();
            run.WaitForExit();
            if (run.ExitCode != 0)
                throw new InvalidOperationException($"Godot's rasterizer failed ({run.ExitCode}):\n{output}\n{error.Result}");
        }
        finally
        {
            Directory.Delete(work, recursive: true);
        }
        foreach (JsonNode? job in jobs)
        {
            uint size = job!["size"]!.GetValue<uint>();
            (uint width, uint height) = PngSize(File.ReadAllBytes(job["png"]!.ToString()));
            if (width != size || height != size)
                throw new InvalidDataException($"{job["png"]} is ({width}, {height}), not {size} square");
        }
    }

    private static void Make()
    {
        string godot = Environment.GetEnvironmentVariable("GODOT4_BIN") is { Length: > 0 } given ? given : throw new InvalidOperationException("GODOT4_BIN is not set");
        Directory.CreateDirectory(Out);
        var utf8 = new UTF8Encoding(false);
        string icon = Path.Combine(Out, "icon.svg");
        File.WriteAllText(icon, IconSvg(), utf8);
        string work = Directory.CreateTempSubdirectory("make-icon-").FullName;
        try
        {
            (string Name, string Text)[] layers = [("foreground", ForegroundSvg()), ("background", BackgroundSvg()), ("monochrome", MonochromeSvg())];
            foreach ((string name, string text) in layers)
                File.WriteAllText(Path.Combine(work, $"{name}.svg"), text, utf8);
            Dictionary<int, string> icoPngs = IcoSizes.ToDictionary(size => size, size => Path.Combine(work, $"ico_{size}.png"));
            var jobs = new JsonArray();
            foreach ((int size, string png) in icoPngs)
                jobs.Add(new JsonObject { ["svg"] = icon, ["png"] = png, ["size"] = size, ["scale"] = size / (double)Size });
            jobs.Add(new JsonObject { ["svg"] = icon, ["png"] = Path.Combine(Out, $"launcher_{LauncherSize}.png"), ["size"] = LauncherSize, ["scale"] = LauncherSize / (double)Size });
            foreach ((string name, _) in layers)
                jobs.Add(new JsonObject { ["svg"] = Path.Combine(work, $"{name}.svg"), ["png"] = Path.Combine(Out, $"adaptive_{name}_{Adaptive}.png"), ["size"] = Adaptive, ["scale"] = 1.0 });
            Rasterize(godot, jobs);
            WriteIco(Path.Combine(Out, "icon.ico"), [.. IcoSizes.Select(size => (size, File.ReadAllBytes(icoPngs[size])))]);
        }
        finally
        {
            Directory.Delete(work, recursive: true);
        }
    }
}
