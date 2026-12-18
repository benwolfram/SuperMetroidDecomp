// Prints the labeled routines a native instruction trace executed, per source frame.
//
//   dotnet run Tests/Tools/SmvNativeCapture/SymbolizeTrace.cs -- <instructions.bin.gz> <disassembly folder> [--include-local]
//
// Reads instructions.bin.gz from `ridley_capture --trace` (records of little-endian source frame and 24-bit PC) and names
// every PC that starts a label in the pinned disassembly (its bank_*.asm). Consecutive repeats of one label are collapsed
// with a count.
using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

return SymbolizeTrace.Start(args);

internal static class SymbolizeTrace
{
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            bool includeLocal = args.Contains("--include-local");
            string[] given = [.. args.Where(argument => argument != "--include-local")];
            if (given.Length != 2)
                throw new ArgumentException("usage: dotnet run Tests/Tools/SmvNativeCapture/SymbolizeTrace.cs -- <instructions.bin.gz> <disassembly folder> [--include-local]");
            Print(given[0], LoadLabels(given[1]), includeLocal);
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>Each 24-bit address's label, by each label's first <c>;BBAAAA;</c> comment.</summary>
    private static Dictionary<uint, string> LoadLabels(string disassembly)
    {
        var labels = new Dictionary<uint, string>();
        var address = new Regex(";([0-9A-F]{6});");
        var label = new Regex(@"^([A-Za-z_][A-Za-z0-9_]*):");
        var local = new Regex(@"^\s+(\.[A-Za-z0-9_]+):");
        foreach (string path in Directory.EnumerateFiles(disassembly, "bank_*.asm").Order(StringComparer.Ordinal))
        {
            var pending = new List<string>();
            string? current = null;
            string text = File.ReadAllText(path, new UTF8Encoding(false)).Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
            foreach (string line in text.Split('\n'))
            {
                Match match = label.Match(line);
                if (match.Success)
                {
                    current = match.Groups[1].Value;
                    pending.Add(current);
                }
                else
                {
                    match = local.Match(line);
                    if (match.Success && current is not null)
                        pending.Add(current + match.Groups[1].Value);
                }
                // A label line may carry its own address comment (`.data: ;91ECB4;`).
                Match found = address.Match(line);
                if (found.Success && pending.Count > 0)
                {
                    uint value = uint.Parse(found.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    foreach (string name in pending)
                        labels.TryAdd(value, name);
                    pending.Clear();
                }
            }
        }
        return labels;
    }

    private static void Print(string trace, Dictionary<uint, string> labels, bool includeLocal)
    {
        string? previous = null;
        int repeat = 0;
        uint? frameShown = null;
        using FileStream file = File.OpenRead(trace);
        using var source = new GZipStream(file, CompressionMode.Decompress);
        var record = new byte[8];
        while (true)
        {
            int read = source.ReadAtLeast(record, 8, throwOnEndOfStream: false);
            if (read == 0)
                break;
            if (read != 8)
                throw new InvalidDataException("Truncated instruction trace record");
            uint frame = BinaryPrimitives.ReadUInt32LittleEndian(record);
            uint pc = BinaryPrimitives.ReadUInt32LittleEndian(record.AsSpan(4));
            if (!labels.TryGetValue(pc, out string? name) || (name.Contains('.') && !includeLocal))
                continue;
            if (frame != frameShown)
            {
                if (repeat > 1)
                    Console.WriteLine($"    x{repeat}");
                Console.WriteLine($"== source frame {frame}");
                (frameShown, previous, repeat) = (frame, null, 0);
            }
            if (name == previous)
            {
                repeat++;
                continue;
            }
            if (repeat > 1)
                Console.WriteLine($"    x{repeat}");
            Console.WriteLine($"  {pc:X6} {name}");
            (previous, repeat) = (name, 1);
        }
        if (repeat > 1)
            Console.WriteLine($"    x{repeat}");
    }
}
