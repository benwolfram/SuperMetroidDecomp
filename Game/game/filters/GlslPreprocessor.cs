using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace Game.Filters;

/// <summary>
/// The C-like preprocessor every GLSL shader is run through before it is read: its macros defined and expanded, its
/// conditional lines kept or dropped, the files it includes read in their place. What it gives is the shader's words,
/// every macro expanded; the version, extension, line and pragma lines are dropped, as nothing of them is drawn.
/// </summary>
public sealed class GlslPreprocessor
{
    /// <summary>A macro: its parameters, if it takes any, and the words it stands for.</summary>
    private sealed record Macro(IReadOnlyList<string>? Parameters, IReadOnlyList<GlslToken> Body);

    /// <summary>One conditional block open: whether the lines now read are kept, and whether any of its branches has been taken.</summary>
    private sealed record Branch(bool Outer, bool Taken, bool Keeps, bool SeenElse);

    private readonly Dictionary<string, Macro> _macros = [];
    private readonly Func<string, string, (string Text, string File)> _include;

    /// <summary>
    /// A preprocessor with each of <paramref name="defined"/> defined to its words, reading an included file by
    /// <paramref name="include"/>: given the file that includes it and the path written, its text and its own path.
    /// </summary>
    public GlslPreprocessor(IReadOnlyDictionary<string, string> defined, Func<string, string, (string Text, string File)> include)
    {
        ArgumentNullException.ThrowIfNull(defined);
        ArgumentNullException.ThrowIfNull(include);
        _include = include;
        foreach ((string name, string words) in defined)
            _macros[name] = new Macro(null, GlslLexer.Words(words, "(defined)", 0));
    }

    /// <summary>The words of <paramref name="text"/>, written in <paramref name="file"/>, preprocessed.</summary>
    /// <exception cref="GlslException">A directive is malformed, a conditional is not closed, or the text calls for an error.</exception>
    public List<GlslToken> Run(string text, string file)
    {
        ArgumentNullException.ThrowIfNull(text);
        var output = new List<GlslToken>();
        Read(text, file, output, depth: 0);
        return output;
    }

    /// <summary>Reads <paramref name="text"/> into <paramref name="output"/>, the files it includes in their places.</summary>
    private void Read(string text, string file, List<GlslToken> output, int depth)
    {
        if (depth > 32)
            throw new GlslException($"{file}: files include each other more than 32 deep.");
        var branches = new Stack<Branch>();
        var pending = new List<GlslToken>();
        bool Keeping() => branches.Count == 0 || branches.Peek().Keeps;

        foreach ((string line, int number) in Lines(text))
        {
            string trimmed = line.TrimStart();
            if (!trimmed.StartsWith('#'))
            {
                if (Keeping())
                    pending.AddRange(GlslLexer.Words(line, file, number));
                continue;
            }

            // A directive: the words gathered so far are expanded by the macros as they stand before it.
            output.AddRange(Expand(pending));
            pending.Clear();
            string rest = trimmed[1..].TrimStart();
            int nameEnd = 0;
            while (nameEnd < rest.Length && (char.IsLetter(rest[nameEnd]) || rest[nameEnd] == '_'))
                nameEnd++;
            string directive = rest[..nameEnd];
            string argument = rest[nameEnd..];
            switch (directive)
            {
                case "if":
                    branches.Push(Open(Keeping(), Keeping() && Evaluate(argument, file, number)));
                    break;
                case "ifdef":
                    branches.Push(Open(Keeping(), Keeping() && _macros.ContainsKey(NameIn(argument, file, number))));
                    break;
                case "ifndef":
                    branches.Push(Open(Keeping(), Keeping() && !_macros.ContainsKey(NameIn(argument, file, number))));
                    break;
                case "elif":
                {
                    Branch open = Current(branches, file, number, directive);
                    if (open.SeenElse)
                        throw new GlslException($"{file}:{number}: #elif after #else.");
                    bool takes = open.Outer && !open.Taken && Evaluate(argument, file, number);
                    branches.Pop();
                    branches.Push(open with { Taken = open.Taken || takes, Keeps = takes });
                    break;
                }
                case "else":
                {
                    Branch open = Current(branches, file, number, directive);
                    if (open.SeenElse)
                        throw new GlslException($"{file}:{number}: a second #else.");
                    branches.Pop();
                    branches.Push(open with { Taken = true, Keeps = open.Outer && !open.Taken, SeenElse = true });
                    break;
                }
                case "endif":
                    Current(branches, file, number, directive);
                    branches.Pop();
                    break;
                case "" when argument.Trim().Length == 0:
                    break;
                default:
                    if (Keeping())
                        Directive(directive, argument, file, number, output, depth);
                    break;
            }
        }

        if (branches.Count > 0)
            throw new GlslException($"{file}: a conditional is not closed by #endif.");
        output.AddRange(Expand(pending));
    }

    /// <summary>A conditional opened inside one that keeps its lines or not, taking its first branch or not.</summary>
    private static Branch Open(bool outer, bool takes) => new(outer, takes, takes, SeenElse: false);

    private static Branch Current(Stack<Branch> branches, string file, int line, string directive) =>
        branches.Count > 0 ? branches.Peek() : throw new GlslException($"{file}:{line}: #{directive} with no conditional open.");

    /// <summary>A directive other than a conditional, met where lines are kept.</summary>
    private void Directive(string directive, string argument, string file, int line, List<GlslToken> output, int depth)
    {
        switch (directive)
        {
            case "define":
                Define(argument, file, line);
                break;
            case "undef":
                _macros.Remove(NameIn(argument, file, line));
                break;
            case "include":
            {
                List<GlslToken> words = GlslLexer.Words(argument, file, line);
                if (words is not [{ Kind: GlslTokenKind.Text } path])
                    throw new GlslException($"{file}:{line}: #include names no file in quotes.");
                (string text, string included) = _include(file, path.Text);
                Read(text, included, output, depth + 1);
                break;
            }
            case "error":
                throw new GlslException($"{file}:{line}: the shader stops with #error{argument}.");
            case "version":
            case "extension":
            case "line":
            case "pragma":
                break;
            default:
                throw new GlslException($"{file}:{line}: the preprocessor has no directive #{directive}.");
        }
    }

    /// <summary>Defines the macro <paramref name="argument"/> sets out: a name, its parameters if a parenthesis follows it at once, and its words.</summary>
    private void Define(string argument, string file, int line)
    {
        string text = argument.TrimStart();
        int end = 0;
        while (end < text.Length && (char.IsLetterOrDigit(text[end]) || text[end] == '_'))
            end++;
        if (end == 0)
            throw new GlslException($"{file}:{line}: #define names no macro.");
        string name = text[..end];
        List<string>? parameters = null;
        string body = text[end..];
        if (body.StartsWith('('))
        {
            int close = body.IndexOf(')', StringComparison.Ordinal);
            if (close < 0)
                throw new GlslException($"{file}:{line}: the parameters of the macro \"{name}\" are not closed.");
            parameters = [.. body[1..close].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)];
            body = body[(close + 1)..];
        }

        _macros[name] = new Macro(parameters, GlslLexer.Words(body, file, line));
    }

    private static string NameIn(string argument, string file, int line)
    {
        List<GlslToken> words = GlslLexer.Words(argument, file, line);
        return words is [{ Kind: GlslTokenKind.Name } name]
            ? name.Text
            : throw new GlslException($"{file}:{line}: a macro's name was expected, not \"{argument.Trim()}\".");
    }

    /// <summary>A word as it is expanded: the macros it came out of, which are not expanded again where it stands.</summary>
    private readonly record struct Marked(GlslToken Word, ImmutableHashSet<string> Hidden);

    /// <summary><paramref name="words"/> with every macro expanded, each expansion read again with what follows it.</summary>
    private List<GlslToken> Expand(IReadOnlyList<GlslToken> words) =>
        [.. ExpandMarked([.. words.Select(word => new Marked(word, ImmutableHashSet<string>.Empty))]).Select(marked => marked.Word)];

    private List<Marked> ExpandMarked(List<Marked> work)
    {
        var output = new List<Marked>(work.Count);
        int at = 0;
        while (at < work.Count)
        {
            (GlslToken word, ImmutableHashSet<string> hidden) = work[at];
            if (word.Kind != GlslTokenKind.Name || hidden.Contains(word.Text) || !_macros.TryGetValue(word.Text, out Macro? macro))
            {
                output.Add(work[at]);
                at++;
                continue;
            }

            if (macro.Parameters is null)
            {
                ImmutableHashSet<string> inside = hidden.Add(word.Text);
                work.RemoveAt(at);
                work.InsertRange(at, Paste([.. macro.Body.Select(each => new Marked(Retagged(each, word), inside))]));
                continue;
            }

            if (at + 1 >= work.Count || !work[at + 1].Word.Is("("))
            {
                output.Add(work[at]);
                at++;
                continue;
            }

            (List<List<Marked>> arguments, int after) = Arguments(work, at + 1);

            // What the expansion hides is what both the macro's name and the parenthesis closing its arguments hide,
            // and the macro itself (Prosser's rule, as C's preprocessors and GLSL's follow it).
            ImmutableHashSet<string> hides = hidden.Intersect(work[after - 1].Hidden).Add(word.Text);
            if (macro.Parameters.Count == 0 && arguments is [[]])
                arguments.Clear();
            if (arguments.Count != macro.Parameters.Count)
                throw GlslException.At(word, $"the macro takes {macro.Parameters.Count} arguments and is given {arguments.Count}");
            var substituted = new List<Marked>();
            for (int index = 0; index < macro.Body.Count; index++)
            {
                GlslToken part = macro.Body[index];
                int parameter = part.Kind == GlslTokenKind.Name ? IndexOf(macro.Parameters, part.Text) : -1;
                if (parameter < 0)
                {
                    substituted.Add(new Marked(Retagged(part, word), hides));
                    continue;
                }

                // An argument beside ## is pasted as written; any other is expanded first. Its words keep what they hide.
                bool pasted = (index > 0 && macro.Body[index - 1].Is("##")) || (index + 1 < macro.Body.Count && macro.Body[index + 1].Is("##"));
                substituted.AddRange((pasted ? arguments[parameter] : ExpandMarked([.. arguments[parameter]]))
                    .Select(marked => new Marked(Retagged(marked.Word, word), marked.Hidden.Union(hides))));
            }

            work.RemoveRange(at, after - at);
            work.InsertRange(at, Paste(substituted));
        }

        return output;
    }

    /// <summary>The arguments of the call whose parenthesis opens at <paramref name="open"/>, and where the call ends.</summary>
    private static (List<List<Marked>> Arguments, int After) Arguments(List<Marked> words, int open)
    {
        var arguments = new List<List<Marked>> { new() };
        int depth = 0;
        for (int at = open + 1; at < words.Count; at++)
        {
            GlslToken word = words[at].Word;
            if (word.Is("(") || word.Is("[") || word.Is("{"))
                depth++;
            else if (word.Is(")") && depth == 0)
                return (arguments, at + 1);
            else if (word.Is(")") || word.Is("]") || word.Is("}"))
                depth--;
            else if (word.Is(",") && depth == 0)
            {
                arguments.Add([]);
                continue;
            }

            arguments[^1].Add(words[at]);
        }

        throw GlslException.At(words[open].Word, "a macro's arguments are not closed");
    }

    /// <summary>Joins each pair of words either side of ## into one word, which hides what the word on the left did.</summary>
    private static List<Marked> Paste(IReadOnlyList<Marked> words)
    {
        var output = new List<Marked>(words.Count);
        for (int at = 0; at < words.Count; at++)
        {
            if (words[at].Word.Is("##") && output.Count > 0 && at + 1 < words.Count)
            {
                GlslToken left = output[^1].Word;
                List<GlslToken> joined = GlslLexer.Words(left.Text + words[at + 1].Word.Text, left.File, left.Line);
                if (joined.Count != 1)
                    throw GlslException.At(left, "## joins two words into more than one");
                output[^1] = output[^1] with { Word = joined[0] };
                at++;
                continue;
            }

            output.Add(words[at]);
        }

        return output;
    }

    /// <summary>A word of an expansion, marked as written where the macro was used.</summary>
    private static GlslToken Retagged(GlslToken word, GlslToken use) => word with { File = use.File, Line = use.Line };

    private static int IndexOf(IReadOnlyList<string> names, string name)
    {
        for (int index = 0; index < names.Count; index++)
        {
            if (names[index] == name)
                return index;
        }

        return -1;
    }

    /// <summary>Whether the condition of an #if or #elif holds.</summary>
    private bool Evaluate(string condition, string file, int line)
    {
        List<GlslToken> words = GlslLexer.Words(condition, file, line);

        // defined NAME and defined(NAME) are answered before anything is expanded.
        var answered = new List<GlslToken>();
        for (int at = 0; at < words.Count; at++)
        {
            if (!words[at].IsName("defined"))
            {
                answered.Add(words[at]);
                continue;
            }

            bool parenthesised = at + 1 < words.Count && words[at + 1].Is("(");
            int nameAt = parenthesised ? at + 2 : at + 1;
            if (nameAt >= words.Count || words[nameAt].Kind != GlslTokenKind.Name)
                throw new GlslException($"{file}:{line}: \"defined\" names no macro.");
            answered.Add(new GlslToken(GlslTokenKind.Number, _macros.ContainsKey(words[nameAt].Text) ? "1" : "0", file, line));
            at = parenthesised ? nameAt + 1 : nameAt;
        }

        List<GlslToken> expanded = Expand(answered);
        var reader = new ConditionReader(expanded, file, line);
        long value = reader.Read();
        return value != 0;
    }

    /// <summary>The lines of <paramref name="text"/>, numbered from one, comments taken out and continued lines joined.</summary>
    private static IEnumerable<(string Line, int Number)> Lines(string text)
    {
        string uncommented = WithoutComments(text);
        string[] lines = uncommented.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
        var joined = new StringBuilder();
        int startedOn = 0;
        for (int index = 0; index < lines.Length; index++)
        {
            string line = lines[index];
            if (joined.Length == 0)
                startedOn = index + 1;
            if (line.EndsWith('\\'))
            {
                joined.Append(line, 0, line.Length - 1).Append(' ');
                continue;
            }

            joined.Append(line);
            yield return (joined.ToString(), startedOn);
            joined.Clear();
        }

        if (joined.Length > 0)
            yield return (joined.ToString(), startedOn);
    }

    /// <summary><paramref name="text"/> with its comments made spaces, each line kept where it was.</summary>
    private static string WithoutComments(string text)
    {
        var output = new StringBuilder(text.Length);
        int at = 0;
        while (at < text.Length)
        {
            if (text[at] == '/' && at + 1 < text.Length && text[at + 1] == '/')
            {
                while (at < text.Length && text[at] != '\n' && text[at] != '\r')
                    at++;
                output.Append(' ');
                continue;
            }

            if (text[at] == '/' && at + 1 < text.Length && text[at + 1] == '*')
            {
                int close = text.IndexOf("*/", at + 2, StringComparison.Ordinal);
                int end = close < 0 ? text.Length : close + 2;
                output.Append(' ');
                foreach (char each in text.AsSpan(at, end - at))
                {
                    if (each == '\n')
                        output.Append('\n');
                }

                at = end;
                continue;
            }

            output.Append(text[at]);
            at++;
        }

        return output.ToString();
    }

    /// <summary>Reads the whole-number expression of an #if: C's operators, any name left a zero.</summary>
    private sealed class ConditionReader(IReadOnlyList<GlslToken> words, string file, int line)
    {
        private int _at;

        public long Read()
        {
            long value = Conditional();
            if (_at != words.Count)
                throw new GlslException($"{file}:{line}: the condition does not end at \"{words[_at].Text}\".");
            return value;
        }

        private GlslToken? Peek => _at < words.Count ? words[_at] : null;

        private bool Take(string mark)
        {
            if (Peek is { } next && next.Is(mark))
            {
                _at++;
                return true;
            }

            return false;
        }

        private long Conditional()
        {
            long condition = Binary(0);
            if (!Take("?"))
                return condition;
            long then = Conditional();
            if (!Take(":"))
                throw new GlslException($"{file}:{line}: a ? in the condition has no :.");
            long otherwise = Conditional();
            return condition != 0 ? then : otherwise;
        }

        private static readonly string[][] Levels =
        [
            ["||"], ["&&"], ["|"], ["^"], ["&"], ["==", "!="], ["<", ">", "<=", ">="], ["<<", ">>"], ["+", "-"], ["*", "/", "%"],
        ];

        private long Binary(int level)
        {
            if (level == Levels.Length)
                return Unary();
            long left = Binary(level + 1);
            while (Peek is { Kind: GlslTokenKind.Mark } next && Levels[level].Contains(next.Text))
            {
                _at++;
                long right = Binary(level + 1);
                left = next.Text switch
                {
                    "||" => left != 0 || right != 0 ? 1 : 0,
                    "&&" => left != 0 && right != 0 ? 1 : 0,
                    "|" => left | right,
                    "^" => left ^ right,
                    "&" => left & right,
                    "==" => left == right ? 1 : 0,
                    "!=" => left != right ? 1 : 0,
                    "<" => left < right ? 1 : 0,
                    ">" => left > right ? 1 : 0,
                    "<=" => left <= right ? 1 : 0,
                    ">=" => left >= right ? 1 : 0,
                    "<<" => left << (int)right,
                    ">>" => left >> (int)right,
                    "+" => left + right,
                    "-" => left - right,
                    "*" => left * right,
                    "/" => right == 0 ? throw new GlslException($"{file}:{line}: the condition divides by zero.") : left / right,
                    _ => right == 0 ? throw new GlslException($"{file}:{line}: the condition divides by zero.") : left % right,
                };
            }

            return left;
        }

        private long Unary()
        {
            if (Take("!"))
                return Unary() == 0 ? 1 : 0;
            if (Take("-"))
                return -Unary();
            if (Take("+"))
                return Unary();
            if (Take("~"))
                return ~Unary();
            if (Take("("))
            {
                long inner = Conditional();
                if (!Take(")"))
                    throw new GlslException($"{file}:{line}: a parenthesis in the condition is not closed.");
                return inner;
            }

            GlslToken word = Peek ?? throw new GlslException($"{file}:{line}: the condition ends early.");
            _at++;
            return word.Kind switch
            {
                GlslTokenKind.Name => 0,
                GlslTokenKind.Number => ParseNumber(word),
                _ => throw new GlslException($"{file}:{line}: \"{word.Text}\" has no place in a condition."),
            };
        }

        private long ParseNumber(GlslToken word)
        {
            string digits = word.Text.TrimEnd('u', 'U', 'l', 'L');
            if (digits.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                return long.Parse(digits[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            if (long.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out long whole))
                return whole;
            return (long)double.Parse(digits.TrimEnd('f', 'F'), CultureInfo.InvariantCulture);
        }
    }
}
