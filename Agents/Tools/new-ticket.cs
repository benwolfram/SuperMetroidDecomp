// Opens a GitHub ticket, and is the only way one is opened: it refuses a ticket that does not declare what kind of
// change it asks for, and writes the declaration into the ticket's body.
//
// The owner's rule (2026-11-26): every ticket says whether its change is exclusively presentation. One that is says
// whether the change is idiomatic. One that is exclusively presentation and not idiomatic gives the justification for
// its design pattern: why implementing it is more important than an idiomatic design, which for presentation alone is
// unlikely ever to hold. It is justified when the owner says it is, and never without cause to believe there is an
// actual difference a player sees or hears. A ticket that is not exclusively presentation, or that is idiomatic, needs
// nothing further.
//
//   dotnet run Agents/Tools/new-ticket.cs -- --title "..." --body-file body.md --milestone v1.0.0 --label bug
//       --presentation-only true|false [--idiomatic true|false]
//       [--design-justification "..." --why-not-idiomatic "..."]
//
// A change that is exclusively presentation and not idiomatic needs both of the last two: why it matters more than an
// idiomatic design, and why the same effect cannot be produced idiomatically. Where it can be, that is the route taken.
//
// The hook Agents/Tools/require-ticket-declaration.cs refuses `gh issue create` by any other route. Prints the new ticket's
// address.
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

return NewTicket.Start(args);

internal static class NewTicket
{
    /// <summary>The heading the declaration is written under at the end of the ticket's body.</summary>
    private const string Heading = "## Design declaration";

    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            return Run(args);
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    private static int Run(string[] args)
    {
        string? title = null, bodyFile = null, milestone = null, justification = null, whyNotIdiomatic = null;
        bool? presentationOnly = null, idiomatic = null;
        var labels = new List<string>();
        for (int at = 0; at < args.Length; at += 2)
        {
            if (at + 1 >= args.Length)
                throw new ArgumentException($"{args[at]} is given no value.");
            string value = args[at + 1];
            switch (args[at])
            {
                case "--title": title = value; break;
                case "--body-file": bodyFile = value; break;
                case "--milestone": milestone = value; break;
                case "--label": labels.Add(value); break;
                case "--presentation-only": presentationOnly = Boolean(args[at], value); break;
                case "--idiomatic": idiomatic = Boolean(args[at], value); break;
                case "--design-justification": justification = value; break;
                case "--why-not-idiomatic": whyNotIdiomatic = value; break;
                default:
                    throw new ArgumentException($"{args[at]} is no option: --title, --body-file, --milestone, --label, --presentation-only, "
                                                + "--idiomatic, --design-justification and --why-not-idiomatic are.");
            }
        }
        if (title is null || bodyFile is null || milestone is null || presentationOnly is null)
            throw new ArgumentException("--title, --body-file, --milestone and --presentation-only are required.");

        string declared = Declaration(presentationOnly.Value, idiomatic, justification, whyNotIdiomatic);
        string body = File.ReadAllText(bodyFile, Encoding.UTF8).TrimEnd();
        if (body.Contains(Heading, StringComparison.Ordinal))
            throw new InvalidOperationException($"The body already has a \"{Heading}\" section; the declaration is written by this tool alone.");
        var command = new List<string> { "issue", "create", "--milestone", milestone, "--title", title, "--body", $"{body}\n\n{declared}\n" };
        foreach (string label in labels)
            command.AddRange(["--label", label]);
        string created = Gh(command);
        Console.WriteLine(created.Trim().Split('\n')[^1]);
        return 0;
    }

    /// <summary>Reads a declaration's boolean: only the two words are taken.</summary>
    private static bool Boolean(string option, string text) => text switch
    {
        "true" => true,
        "false" => false,
        _ => throw new ArgumentException($"{option} must be true or false, not '{text}'."),
    };

    /// <summary>The declaration as it is written into the body; it throws saying what it lacks.</summary>
    private static string Declaration(bool presentationOnly, bool? idiomatic, string? justification, string? whyNotIdiomatic)
    {
        var lines = new List<string> { Heading, "", $"- Presentation only: {(presentationOnly ? "true" : "false")}" };
        if (!presentationOnly)
            return string.Join("\n", lines);
        if (idiomatic is null)
            throw new ArgumentException("A ticket that is exclusively presentation says whether its change is idiomatic: give --idiomatic true or false.");
        lines.Add($"- Idiomatic: {(idiomatic.Value ? "true" : "false")}");
        if (idiomatic.Value)
            return string.Join("\n", lines);
        if (string.IsNullOrWhiteSpace(justification))
            throw new ArgumentException("A ticket that is exclusively presentation and not idiomatic gives the justification for its design pattern: "
                                        + "give --design-justification with the reason in words.");
        if (string.IsNullOrWhiteSpace(whyNotIdiomatic))
            throw new ArgumentException("A ticket that is exclusively presentation and not idiomatic also says why the same effect cannot be produced "
                                        + "idiomatically: give --why-not-idiomatic. If it can be, that is the route to take: make the ticket idiomatic.");
        lines.Add($"- Design justification: {justification.Trim()}");
        lines.Add($"- Why it cannot be idiomatic: {whyNotIdiomatic.Trim()}");
        return string.Join("\n", lines);
    }

    /// <summary>Runs gh with <paramref name="arguments"/> and gives what it printed; it throws with gh's error when gh fails.</summary>
    private static string Gh(IEnumerable<string> arguments)
    {
        var start = new ProcessStartInfo("gh")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        foreach (string argument in arguments)
            start.ArgumentList.Add(argument);
        using Process gh = Process.Start(start) ?? throw new InvalidOperationException("gh could not be started.");
        Task<string> error = gh.StandardError.ReadToEndAsync();
        string output = gh.StandardOutput.ReadToEnd();
        gh.WaitForExit();
        if (gh.ExitCode != 0)
            throw new InvalidOperationException($"gh {string.Join(' ', arguments)} failed ({gh.ExitCode}):\n{error.Result}");
        return output;
    }
}
