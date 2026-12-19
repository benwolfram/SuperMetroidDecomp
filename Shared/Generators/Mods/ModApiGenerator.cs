using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Rebirth.Mods.Generator;

/// <summary>
/// Joins mods' code to the game by what the game's classes are marked with, so that what code is offered, what it is asked
/// for and what its makers are told of both are written once. A class with members marked <c>[ForMods]</c> is given
/// <c>OfferToMods</c>, which offers each to code by its name; a class marked <c>[ModStandIn]</c> is given an override of
/// every member of its bases marked <c>[AsksMods]</c>, which asks code for it and does as the base does where the code has
/// none; and <c>ModApi</c> is written over them all, with the description of the whole, the types of it for Luau's own
/// checker, and the reference. Only numbers, true and false, text and handles cross: a place is two numbers, a rectangle
/// four.
/// </summary>
[Generator]
public sealed class ModApiGenerator : IIncrementalGenerator
{
    private const string Space = "Engine.Mods.";
    private const string KindAttribute = Space + "ModKindAttribute", ForModsAttribute = Space + "ForModsAttribute",
        AsksModsAttribute = Space + "AsksModsAttribute", StandInAttribute = Space + "ModStandInAttribute",
        CodeTypesAttribute = Space + "ModCodeTypesAttribute", RecordAttribute = Space + "ModRecordAttribute";

    private static readonly DiagnosticDescriptor Unsupported = new(
        "RM0001", "A member marked for mods has a type that does not cross", "{0}.{1} has {2}, which does not cross to a mod's code",
        "Mods", DiagnosticSeverity.Error, true);

    private static readonly DiagnosticDescriptor Undocumented = new(
        "RM0002", "A member marked for mods has no summary", "{0}.{1} is marked for mods and has no summary, which is what their makers read",
        "Mods", DiagnosticSeverity.Error, true);

    private static readonly DiagnosticDescriptor UndocumentedParameter = new(
        "RM0003", "A member marked for mods has a parameter with no comment", "{0}.{1} is marked for mods and says nothing of what it is given as {2}: give it a <param name=\"{2}\">",
        "Mods", DiagnosticSeverity.Error, true);

    private static readonly DiagnosticDescriptor UndocumentedResult = new(
        "RM0004", "A member marked for mods has a result with no comment", "{0}.{1} is marked for mods and says nothing of what it gives back: give it a <returns>",
        "Mods", DiagnosticSeverity.Error, true);

    private static readonly SymbolDisplayFormat TypeFormat = SymbolDisplayFormat.FullyQualifiedFormat
        .AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    /// <inheritdoc/>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // The reference is written for the editor's builds alone of the project that asks for it (WritesModReference: the
        // game), which are given what it is made of beside the source.
        IncrementalValueProvider<ImmutableArray<(string, string)>> files = context.AdditionalTextsProvider
            .Select(static (file, cancel) => (file.Path, file.GetText(cancel)?.ToString() ?? "")).Collect();
        IncrementalValueProvider<bool> documented = context.ParseOptionsProvider.Select(static (options, _) => options.PreprocessorSymbolNames.Contains("TOOLS"))
            .Combine(context.AnalyzerConfigOptionsProvider.Select(static (options, _) =>
                options.GlobalOptions.TryGetValue("build_property.WritesModReference", out string? writes) && writes == "true"))
            .Select(static (given, _) => given.Left && given.Right);
        // The folders res:// names in the Godot project the code is compiled for: the project's own, and its resource
        // folders (its setting filesystem/resource_folders), which the Godot SDK hands to every generator.
        IncrementalValueProvider<IReadOnlyList<(string Resource, string Folder)>> project = context.AnalyzerConfigOptionsProvider.Select(static (options, _) =>
            ResourceRoots(
                options.GlobalOptions.TryGetValue("build_property.GodotProjectDir", out string? folder) ? folder : "",
                options.GlobalOptions.TryGetValue("build_property.GodotResourceFoldersBase64", out string? folders) ? folders : ""));
        IncrementalValueProvider<Output> output = context.CompilationProvider.Combine(files).Combine(documented).Combine(project)
            .Select(static (given, _) => Generate(given.Left.Left.Left, given.Left.Left.Right, given.Left.Right, given.Right));
        context.RegisterSourceOutput(output, static (context, output) =>
        {
            foreach (Diagnostic diagnostic in output.Diagnostics)
                context.ReportDiagnostic(diagnostic);
            foreach ((string hint, string source) in output.Sources)
                context.AddSource(hint, source);
        });
    }

    /// <summary>
    /// Each folder res:// names, with the res:// path it is: the project's resource folders, each by its name, given as
    /// project.godot holds the setting (<paramref name="foldersBase64"/>, Base64), then the project's own folder.
    /// </summary>
    private static IReadOnlyList<(string Resource, string Folder)> ResourceRoots(string project, string foldersBase64)
    {
        var roots = new List<(string Resource, string Folder)>();
        if (foldersBase64.Length > 0)
        {
            string section = Encoding.UTF8.GetString(Convert.FromBase64String(foldersBase64));
            string setting = section.Substring(section.IndexOf("resource_folders=", StringComparison.Ordinal));
            foreach (Match folder in Regex.Matches(setting, "\"((?:[^\"\\\\]|\\\\.)*)\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\""))
                roots.Add(($"res://{folder.Groups[1].Value}/", Path.GetFullPath(Path.Combine(project, Regex.Unescape(folder.Groups[2].Value)))));
        }

        roots.Add(("res://", project));
        return roots;
    }

    private sealed class Output(List<(string, string)> sources, List<Diagnostic> diagnostics)
    {
        public List<(string Hint, string Source)> Sources { get; } = sources;

        public List<Diagnostic> Diagnostics { get; } = diagnostics;
    }

    /// <summary>A kind of thing code knows.</summary>
    private sealed class Kind(string name, INamedTypeSymbol type)
    {
        public string Name { get; } = name;
        public INamedTypeSymbol Type { get; } = type;
        public string Summary { get; set; } = "";
        public Kind? Base { get; set; }
        public List<Function> Offered { get; } = [];
        public List<Function> Asked { get; } = [];

        /// <summary>What its code gives where it is written out as Luau's own types; null where it is not.</summary>
        public string? Written { get; set; }
    }

    /// <summary>A function one side has for the other, as it is told of.</summary>
    private sealed class Function(string name, string summary, List<(string Name, Crossing Type, bool Optional, string Says)> parameters, Crossing? result, string resultSays = "")
    {
        /// <summary>What is said of its result; nothing for a property, whose summary says it.</summary>
        public string ResultSays { get; } = resultSays;

        public string Name { get; } = name;
        public string Summary { get; } = summary;
        public List<(string Name, Crossing Type, bool Optional, string Says)> Parameters { get; } = parameters;
        public Crossing? Result { get; } = result;
    }

    /// <summary>How a value of a type crosses: as how many values, each called and typed so, and the code that takes it across each way.</summary>
    private sealed class Crossing(IReadOnlyList<(string Suffix, string Luau, string Neutral)> parts, Func<string, IReadOnlyList<string>>? to, Func<IReadOnlyList<string>, string>? from, bool nullable = false, bool rest = false)
    {
        /// <summary>Every value given from here on, as a last parameter <c>params ModValue[]</c> takes them (#5242).</summary>
        public static Crossing Rest { get; } = new([("", "...any", "any values, as many as are given")], null, null, rest: true);

        public bool IsRest { get; } = rest;

        public IReadOnlyList<(string Suffix, string Luau, string Neutral)> Parts { get; } = parts;

        /// <summary>The values an expression of it is given to code as; null where it is never given.</summary>
        public Func<string, IReadOnlyList<string>>? To { get; } = to;

        /// <summary>The expression of it taken from the values at places, each an expression of one; null where it is never taken.</summary>
        public Func<IReadOnlyList<string>, string>? From { get; } = from;

        public bool Nullable { get; } = nullable;
    }

    private static Output Generate(Compilation compilation, ImmutableArray<(string, string)> files, bool documented, IReadOnlyList<(string Resource, string Folder)> roots)
    {
        var sources = new List<(string, string)>();
        var diagnostics = new List<Diagnostic>();
        if (compilation.GetTypeByMetadataName(KindAttribute) is null)
            return new Output(sources, diagnostics);

        // The files that hold a mark, so that the rest of the project is not looked through.
        var types = new List<INamedTypeSymbol>();
        var seen = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
        foreach (SyntaxTree tree in compilation.SyntaxTrees)
        {
            SyntaxNode root = tree.GetRoot();
            if (!root.DescendantNodes().OfType<AttributeSyntax>().Any(IsMark))
                continue;
            SemanticModel model = compilation.GetSemanticModel(tree);
            foreach (TypeDeclarationSyntax declared in root.DescendantNodes().OfType<TypeDeclarationSyntax>().Where(declared => declared is ClassDeclarationSyntax or RecordDeclarationSyntax))
            {
                if (model.GetDeclaredSymbol(declared) is { } type && seen.Add(type))
                    types.Add(type);
            }
        }

        types.Sort(static (one, other) => string.CompareOrdinal(one.ToDisplayString(), other.ToDisplayString()));
        var kinds = new List<Kind>();
        foreach (INamedTypeSymbol type in types)
        {
            if (Mark(type, KindAttribute) is { } mark)
                kinds.Add(new Kind((string)mark.ConstructorArguments[0].Value!, type)
                {
                    Summary = Summary(type),
                    Written = Mark(type, CodeTypesAttribute) is { } written ? ((string)written.ConstructorArguments[0].Value!).Replace("\r\n", "\n") : null,
                });
        }

        foreach (Kind kind in kinds)
            kind.Base = KindOf(kind.Type.BaseType, kinds);

        // What each class offers of its own, and what its kinds therefore have.
        var offering = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
        foreach (INamedTypeSymbol type in types)
        {
            if (type.GetMembers().Any(member => Mark(member, ForModsAttribute) is not null))
                offering.Add(type);
        }

        foreach (INamedTypeSymbol type in types.Where(offering.Contains))
        {
            List<Function> offered = [];
            sources.Add((HintOf(type, "Offers"), Offers(type, offering, kinds, offered, diagnostics)));
            // Said of the kind that is this class, or else of every nearest kind that derives from it.
            foreach (Kind kind in kinds.Where(kind => Derives(kind.Type, type) && (kind.Base is null || !Derives(kind.Base.Type, type))))
                kind.Offered.AddRange(offered);
        }

        foreach (INamedTypeSymbol type in types.Where(type => Mark(type, StandInAttribute) is not null))
        {
            List<Function> asked = [];
            sources.Add((HintOf(type, "Asks"), Asks(type, kinds, asked, diagnostics)));
            KindOf(type, kinds)?.Asked.AddRange(asked);
        }

        // The records that cross as tables, each with what reads and writes it (#5242).
        List<INamedTypeSymbol> records = [.. types.Where(type => Mark(type, RecordAttribute) is not null)];
        sources.Add(("ModRecords.g.cs", Records(records, kinds, diagnostics)));

        List<(string, string)> pages = documented ? new ModReference(compilation, files, roots, diagnostics).Write() : [];
        sources.Add(("ModApi.g.cs", Api(kinds, records, offering, pages)));
        return new Output(sources, diagnostics);
    }

    private static bool IsMark(AttributeSyntax attribute)
    {
        string name = attribute.Name.ToString();
        name = name.Substring(name.LastIndexOf('.') + 1);
        return name is "ModKind" or "ForMods" or "AsksMods" or "ModStandIn" or "ModRecord";
    }

    internal static AttributeData? Mark(ISymbol symbol, string attribute) =>
        symbol.GetAttributes().FirstOrDefault(each => each.AttributeClass?.ToDisplayString() == attribute);

    private static bool Derives(ITypeSymbol? type, INamedTypeSymbol from)
    {
        for (; type is not null; type = type.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(type, from))
                return true;
        }

        return false;
    }

    /// <summary>The kind things of <paramref name="type"/> are: its own, or that of the nearest class it derives from.</summary>
    private static Kind? KindOf(ITypeSymbol? type, List<Kind> kinds)
    {
        for (; type is not null; type = type.BaseType)
        {
            if (kinds.FirstOrDefault(kind => SymbolEqualityComparer.Default.Equals(kind.Type, type)) is { } found)
                return found;
        }

        return null;
    }

    private static string HintOf(INamedTypeSymbol type, string what) => $"{type.ToDisplayString()}.{what}.g.cs";

    /// <summary>The name a member is known to code by: the one its mark gives, or its own in lower-case words joined by underscores.</summary>
    private static string NameOf(ISymbol member, AttributeData mark) =>
        mark.ConstructorArguments.Length > 0 && mark.ConstructorArguments[0].Value is string given ? given : Snake(member.Name);

    /// <summary>Writes <c>OfferToMods</c> for <paramref name="type"/>: its marked members, then its bases'.</summary>
    private static string Offers(INamedTypeSymbol type, HashSet<INamedTypeSymbol> offering, List<Kind> kinds, List<Function> offered, List<Diagnostic> diagnostics)
    {
        var code = Begin(type);
        code.AppendLine("    /// <summary>Offers mods' code what things of this class do for it, as methods of things of <paramref name=\"kind\"/>.</summary>");
        bool derived = false;
        for (INamedTypeSymbol? baseType = type.BaseType; baseType is not null; baseType = baseType.BaseType)
            derived |= offering.Contains(baseType);
        code.AppendLine($"    internal static {(derived ? "new " : "")}void OfferToMods(global::Engine.Mods.ModThings mod, string kind)");
        code.AppendLine("    {");
        foreach (ISymbol member in InOrder(type))
        {
            if (Mark(member, ForModsAttribute) is not { } mark)
                continue;
            string summary = Checked(member, diagnostics);
            string name = NameOf(member, mark);
            bool settable = mark.NamedArguments.Any(named => named.Key == "Settable" && named.Value.Value is true);
            if (member is IPropertySymbol property)
            {
                if (Cross(property.Type, kinds) is not { To: not null } read)
                {
                    diagnostics.Add(Refused(member, property.Type));
                    continue;
                }

                Offer(code, type, name, [], read, _ => $"self.{property.Name}");
                offered.Add(new Function(name, summary, [], read));
                if (!settable)
                    continue;
                if (read.From is null)
                {
                    diagnostics.Add(Refused(member, property.Type));
                    continue;
                }

                var value = new List<(string, Crossing, string?)> { (Snake(property.Name), read, null) };
                Offer(code, type, "set_" + name, value, null, given => $"self.{property.Name} = {given[0]}");
                offered.Add(new Function("set_" + name, $"Sets it: {char.ToLowerInvariant(summary[0])}{summary.Substring(1)}", [(read.Parts.Count == 1 ? name : "", read, false, summary)], null));
            }
            else if (member is IMethodSymbol method)
            {
                var parameters = new List<(string Name, Crossing Type, string? Default)>();
                bool crosses = true;
                foreach (IParameterSymbol parameter in method.Parameters)
                {
                    if (parameter.IsParams && parameter.Type is IArrayTypeSymbol { ElementType: var each } && each.ToDisplayString() == "Rebirth.Scripting.ModValue")
                    {
                        parameters.Add((Snake(parameter.Name), Crossing.Rest, null));
                        continue;
                    }

                    if (Cross(parameter.Type, kinds) is not { From: not null } taken)
                    {
                        diagnostics.Add(Refused(member, parameter.Type));
                        crosses = false;
                        break;
                    }

                    parameters.Add((Snake(parameter.Name), taken, parameter.HasExplicitDefaultValue ? Default(parameter) : null));
                }

                Crossing? result = method.ReturnsVoid ? null : Cross(method.ReturnType, kinds);
                if (!method.ReturnsVoid && result?.To is null)
                {
                    diagnostics.Add(Refused(member, method.ReturnType));
                    crosses = false;
                }

                if (!crosses)
                    continue;
                Comment told = Told(method, diagnostics);
                Offer(code, type, name, parameters, result, given => $"self.{method.Name}({string.Join(", ", given)})");
                offered.Add(new Function(name, summary, [.. parameters.Select((parameter, at) => (parameter.Name, parameter.Type, parameter.Default is not null, told.Of(method.Parameters[at].Name)))], result, told.Returns));
            }
        }

        for (INamedTypeSymbol? baseType = type.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            if (!offering.Contains(baseType))
                continue;
            code.AppendLine($"        {Name(baseType)}.OfferToMods(mod, kind);");
            break;
        }

        code.AppendLine("    }");
        code.AppendLine("}");
        return code.ToString();
    }

    /// <summary>Writes the offering of one function: its arguments taken from what code gave, what it does, and its result given back.</summary>
    private static void Offer(StringBuilder code, INamedTypeSymbol type, string name, List<(string Name, Crossing Type, string? Default)> parameters, Crossing? result, Func<List<string>, string> act)
    {
        code.AppendLine($"        mod.Offer(kind, \"{name}\", static (mod, given, results) =>");
        code.AppendLine("        {");
        code.AppendLine($"            var self = mod.The<{Name(type)}>(given, 0);");
        int at = 1;
        var taken = new List<string>();
        foreach ((string _, Crossing cross, string? fallback) in parameters)
        {
            int first = at;
            if (cross.IsRest)
            {
                taken.Add($"global::Engine.Mods.ModValues.Rest(given, {first})");
                continue;
            }

            string expression = cross.From!([.. cross.Parts.Select((_, part) => $"global::Engine.Mods.ModValues.At(given, {first + part})")]);
            string absent = $"global::Engine.Mods.ModValues.IsAbsent(given, {first})";
            taken.Add(fallback is not null ? $"{absent} ? {fallback} : {expression}" : cross.Nullable ? $"{absent} ? null : {expression}" : expression);
            at += cross.Parts.Count;
        }

        string does = act(taken);
        if (result is null)
        {
            code.AppendLine($"            {does};");
            code.AppendLine("            return 0;");
        }
        else
        {
            code.AppendLine($"            var value = {does};");
            IReadOnlyList<string> values = result.To!("value");
            for (int part = 0; part < values.Count; part++)
                code.AppendLine($"            results[{part}] = {values[part]};");
            code.AppendLine($"            return {values.Count};");
        }

        code.AppendLine("        });");
    }

    /// <summary>Writes the stand-in <paramref name="type"/>'s part: an override of every marked member of its bases, and the body of every marked member of its own.</summary>
    private static string Asks(INamedTypeSymbol type, List<Kind> kinds, List<Function> asked, List<Diagnostic> diagnostics)
    {
        var code = Begin(type);
        var bases = new List<INamedTypeSymbol>();
        for (INamedTypeSymbol? each = type; each is not null; each = each.BaseType)
            bases.Insert(0, each);
        foreach (INamedTypeSymbol from in bases)
        {
            bool own = SymbolEqualityComparer.Default.Equals(from, type);
            foreach (ISymbol member in InOrder(from))
            {
                if (Mark(member, AsksModsAttribute) is not { } mark)
                    continue;
                string summary = Checked(member, diagnostics);
                string name = NameOf(member, mark);
                ITypeSymbol returned = member is IMethodSymbol asking ? asking.ReturnType : ((IPropertySymbol)member).Type;
                ImmutableArray<IParameterSymbol> parameters = member is IMethodSymbol called ? called.Parameters : [];
                bool returnsVoid = returned.SpecialType == SpecialType.System_Void;
                Crossing? result = returnsVoid ? null : Cross(returned, kinds);
                if (!returnsVoid && result?.From is null)
                {
                    diagnostics.Add(Refused(member, returned));
                    continue;
                }

                var given = new List<string>();
                Comment comment = member is IMethodSymbol asks ? Told(asks, diagnostics) : CommentOf(member);
                var told = new List<(string, Crossing, bool, string)>();
                bool crosses = true;
                foreach (IParameterSymbol parameter in parameters)
                {
                    if (Cross(parameter.Type, kinds, "Code.Things") is not { To: not null } gives)
                    {
                        diagnostics.Add(Refused(member, parameter.Type));
                        crosses = false;
                        break;
                    }

                    given.AddRange(gives.To!(Escaped(parameter.Name)));
                    told.Add((Snake(parameter.Name), gives, false, comment.Of(parameter.Name)));
                }

                if (!crosses)
                    continue;
                asked.Add(new Function(name, summary, told, result, comment.Returns));
                string arguments = string.Join(", ", parameters.Select(parameter => $"{Name(parameter.Type)} {Escaped(parameter.Name)}"));
                string passed = string.Join(", ", parameters.Select(parameter => Escaped(parameter.Name)));
                string otherwise = own ? result is null ? "" : "default"
                    : member.IsAbstract ? result is null ? "" : $"throw Code.Lacks(\"{name}\")"
                    : member is IMethodSymbol ? $"base.{member.Name}({passed})" : $"base.{member.Name}";
                code.AppendLine(own ? $"    {Access(member)} partial {Name(returned)} {member.Name}({arguments})"
                    : member is IMethodSymbol ? $"    /// <inheritdoc/>\n    {Access(member)} override {Name(returned)} {member.Name}({arguments})"
                    : $"    /// <inheritdoc/>\n    {Access(member)} override {Name(returned)} {member.Name}");
                code.AppendLine("    {");
                string indent = "        ";
                if (member is IPropertySymbol)
                {
                    code.AppendLine("        get");
                    code.AppendLine("        {");
                    indent += "    ";
                }

                code.AppendLine($"{indent}if (Code.Find(\"{name}\") is not {{ }} asked)");
                code.AppendLine($"{indent}{{");
                if (otherwise.StartsWith("throw", StringComparison.Ordinal))
                    code.AppendLine($"{indent}    {otherwise};");
                else if (result is null)
                    code.AppendLine(otherwise.Length == 0 ? $"{indent}    return;" : $"{indent}    {otherwise};\n{indent}    return;");
                else
                    code.AppendLine($"{indent}    return {otherwise};");
                code.AppendLine($"{indent}}}");
                code.AppendLine();
                string list = given.Count == 0 ? "[]" : $"[{string.Join(", ", given)}]";
                if (result is null)
                {
                    code.AppendLine($"{indent}Code.Call(asked, {list});");
                }
                else
                {
                    code.AppendLine($"{indent}global::System.Span<global::Rebirth.Scripting.ModValue> results = new global::Rebirth.Scripting.ModValue[{result.Parts.Count}];");
                    code.AppendLine($"{indent}global::System.ReadOnlySpan<global::Rebirth.Scripting.ModValue> answered = results[..Code.Call(asked, {list}, results)];");
                    string answer = result.From!([.. result.Parts.Select((_, part) => $"global::Engine.Mods.ModValues.At(answered, {part})")]);
                    code.AppendLine($"{indent}var mod = Code.Things;");
                    code.AppendLine(result.Nullable ? $"{indent}return global::Engine.Mods.ModValues.IsAbsent(answered, 0) ? null : {answer};" : $"{indent}return {answer};");
                }

                if (member is IPropertySymbol)
                    code.AppendLine("        }");
                code.AppendLine("    }");
                code.AppendLine();
            }
        }

        code.AppendLine("}");
        return code.ToString();
    }

    private static string Access(ISymbol member) => member.DeclaredAccessibility switch
    {
        Accessibility.Public => "public",
        Accessibility.Protected => "protected",
        Accessibility.ProtectedOrInternal => "protected internal",
        Accessibility.Internal => "internal",
        _ => "private",
    };

    private static string Escaped(string name) => SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None ? "@" + name : name;

    /// <summary>Writes <c>ModApi</c>: every kind offered, which kind a thing is, and, for the editor, what is told of it all.</summary>
    private static string Api(List<Kind> kinds, List<INamedTypeSymbol> records, HashSet<INamedTypeSymbol> offering, List<(string File, string Text)> pages)
    {
        var code = new StringBuilder();
        code.AppendLine("// <auto-generated/> by Rebirth.Mods.Generator from what the game's classes mark for mods.");
        code.AppendLine("#nullable enable");
        code.AppendLine("namespace Engine.Mods;");
        code.AppendLine();
        code.AppendLine("/// <summary>All the game offers mods' code and asks of it, by the kinds of thing code knows.</summary>");
        code.AppendLine("public static class ModApi");
        code.AppendLine("{");
        code.AppendLine("    /// <summary>Offers <paramref name=\"mod\"/> what every kind of thing does for code.</summary>");
        code.AppendLine("    internal static void OfferTo(ModThings mod)");
        code.AppendLine("    {");
        foreach (Kind kind in kinds)
        {
            INamedTypeSymbol? from = kind.Type;
            while (from is not null && !offering.Contains(from))
                from = from.BaseType;
            code.AppendLine(from is null ? $"        mod.Know(\"{kind.Name}\");" : $"        {Name(from)}.OfferToMods(mod, \"{kind.Name}\");");
        }

        code.AppendLine("    }");
        code.AppendLine();
        code.AppendLine("    /// <summary>The kind <paramref name=\"thing\"/> is to code; null for what code knows nothing of.</summary>");
        code.AppendLine("    internal static string? KindOf(object? thing) => thing switch");
        code.AppendLine("    {");
        // A class before those it derives from.
        foreach (Kind kind in kinds.OrderByDescending(kind => Depth(kind.Type)).ThenBy(kind => kind.Name, StringComparer.Ordinal))
            code.AppendLine($"        {Name(kind.Type)} => \"{kind.Name}\",");
        code.AppendLine("        _ => null,");
        code.AppendLine("    };");
        code.AppendLine("#if TOOLS");
        code.AppendLine();
        code.AppendLine("    /// <summary>The whole, in no language's terms: each kind, what it has and what it is asked, as one JSON document.</summary>");
        code.AppendLine($"    public const string Description = {SymbolDisplay.FormatLiteral(Description(kinds), quote: true)};");
        code.AppendLine();
        code.AppendLine("    /// <summary>The types of it, as Luau's own checker and editors read them.</summary>");
        code.AppendLine($"    public const string LuauTypes = {SymbolDisplay.FormatLiteral(LuauTypes(kinds, records), quote: true)};");
        code.AppendLine();
        code.AppendLine("    /// <summary>The reference of it, for people.</summary>");
        code.AppendLine($"    public const string Reference = {SymbolDisplay.FormatLiteral(Reference(kinds), quote: true)};");
        code.AppendLine();
        code.AppendLine("    /// <summary>Every document of what mods reach (docs/mod-api), by its file's name.</summary>");
        code.AppendLine("    public static global::System.Collections.Generic.Dictionary<string, string> Documents() => new()");
        code.AppendLine("    {");
        code.AppendLine("        [\"reference.md\"] = Reference, [\"rebirth.d.luau\"] = LuauTypes, [\"api.json\"] = Description,");
        foreach ((string file, string text) in pages)
            code.AppendLine($"        [{SymbolDisplay.FormatLiteral(file, quote: true)}] = {SymbolDisplay.FormatLiteral(text, quote: true)},");
        code.AppendLine("    };");
        code.AppendLine("#endif");
        code.AppendLine("}");
        return code.ToString();
    }

    private static int Depth(ITypeSymbol type)
    {
        int depth = 0;
        for (ITypeSymbol? each = type; each is not null; each = each.BaseType)
            depth++;
        return depth;
    }

    private static IEnumerable<(string Name, string Luau, string Neutral)> Parts(string name, Crossing type) =>
        type.Parts.Select(part => (type.Parts.Count == 1 ? name : name.Length == 0 ? part.Suffix : $"{name}_{part.Suffix}", part.Luau, part.Neutral));

    /// <summary>What is said of one of the values something crosses as: of a hit, which is four, what each is; of a place or a speed, which way it is.</summary>
    private static string OfPart(Crossing type, int at, string says) => type.Parts[at].Suffix switch
    {
        "damage" => "How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it.",
        "kinds" => "Every kind the hit carries, with a space between each, as \"beam charged ice\".",
        "from_x" => "How far across the room the hit came from; nil for one that came from nowhere.",
        "from_y" => "How far down the room the hit came from; nil for one that came from nowhere.",
        "x" => $"{says} Across.",
        "y" => $"{says} Down.",
        _ => says,
    };

    private static string Description(List<Kind> kinds)
    {
        var json = new StringBuilder("{\n");
        for (int at = 0; at < kinds.Count; at++)
        {
            Kind kind = kinds[at];
            json.Append($"  {Quoted(kind.Name)}: {{\n    \"summary\": {Quoted(kind.Summary)}");
            if (kind.Base is { } from)
                json.Append($",\n    \"is_also\": {Quoted(from.Name)}");
            Functions("has", kind.Offered);
            Functions("is_asked", kind.Asked);
            json.Append($"\n  }}{(at + 1 < kinds.Count ? "," : "")}\n");
        }

        return json.Append("}\n").ToString();

        void Functions(string name, List<Function> functions)
        {
            if (functions.Count == 0)
                return;
            json.Append($",\n    \"{name}\": {{\n");
            for (int at = 0; at < functions.Count; at++)
            {
                Function function = functions[at];
                json.Append($"      {Quoted(function.Name)}: {{ \"summary\": {Quoted(function.Summary)}, \"given\": [");
                json.Append(string.Join(", ", function.Parameters.SelectMany(parameter => Parts(parameter.Name, parameter.Type)
                    .Select((part, at) => $"{{ \"name\": {Quoted(part.Name)}, \"type\": {Quoted(part.Neutral)}{(parameter.Optional || parameter.Type.Nullable ? ", \"optional\": true" : "")}, \"says\": {Quoted(OfPart(parameter.Type, at, parameter.Says))} }}"))));
                json.Append("], \"gives\": [");
                json.Append(string.Join(", ", (function.Result is { } result ? Parts("", result) : []).Select(part => Quoted(part.Neutral + (function.Result!.Nullable ? "?" : "")))));
                json.Append($"]{(function.ResultSays.Length > 0 ? $", \"gives_says\": {Quoted(function.ResultSays)}" : "")} }}{(at + 1 < functions.Count ? "," : "")}\n");
            }

            json.Append("    }");
        }
    }

    private static string Quoted(string text) => "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n") + "\"";

    private static string LuauTypes(List<Kind> kinds, List<INamedTypeSymbol> records)
    {
        var types = new StringBuilder("--!strict\n-- The things of the game a mod's code knows, and the functions it may give for each. Written by tools/mod-api.ps1\n-- from what the game's classes mark for mods; not to be changed by hand.\n");
        foreach (INamedTypeSymbol record in records)
        {
            types.Append($"\n-- {Summary(record)}\nexport type {RecordName(record)} = {{\n");
            foreach ((IPropertySymbol property, Crossing cross) in Fields(record, kinds))
                types.Append($"    -- {Summary(property)}\n    {Snake(property.Name)}: {cross.Parts[0].Luau}{(cross.Nullable ? "?" : "")},\n");
            types.Append("}\n");
        }

        foreach (Kind kind in kinds)
        {
            types.Append($"\n-- {kind.Summary}\nexport type {Pascal(kind.Name)} = ");
            if (kind.Base is { } from)
                types.Append($"{Pascal(from.Name)} & ");
            types.Append("{\n");
            foreach (Function function in kind.Offered)
                types.Append($"{Commented(function)}    {function.Name}: {Signature(kind, function)},\n");
            types.Append("    [string]: any,\n}\n");
            if (kind.Written is { } written)
                types.Append($"\n{written}\n");
            if (kind.Asked.Count == 0)
                continue;
            types.Append($"\n-- What code may give for a thing of the kind \"{kind.Name}\"; each left out does as the game does.\nexport type {Pascal(kind.Name)}Code = {{\n");
            foreach (Function function in kind.Asked)
                types.Append($"{Commented(function)}    {function.Name}: ({Signature(kind, function)})?,\n");
            types.Append("    [string]: any,\n}\n");
        }

        return types.Append("\nreturn nil\n").ToString();

        static string Commented(Function function) => string.Concat(
            function.Parameters.SelectMany(parameter => Parts(parameter.Name, parameter.Type).Select((part, at) => $"    --   {part.Name}: {OfPart(parameter.Type, at, parameter.Says)}\n"))
                .Prepend($"    -- {function.Summary}\n").Append(function.ResultSays.Length > 0 ? $"    --   Gives: {function.ResultSays}\n" : ""));

        static string Signature(Kind kind, Function function)
        {
            IEnumerable<string> given = function.Parameters.SelectMany(parameter => Parts(parameter.Name, parameter.Type)
                .Select(part => parameter.Type.IsRest ? part.Luau : $"{part.Name}: {part.Luau}{(parameter.Optional || parameter.Type.Nullable ? "?" : "")}"));
            string[] gives = [.. (function.Result is { } result ? Parts("", result) : []).Select(part => part.Luau + (function.Result!.Nullable ? "?" : ""))];
            return $"(self: {Pascal(kind.Name)}{string.Concat(given.Select(each => ", " + each))}) -> {(gives.Length == 1 ? gives[0] : $"({string.Join(", ", gives)})")}";
        }
    }

    private static string Reference(List<Kind> kinds)
    {
        var text = new StringBuilder("# What the game offers mods' code\n\nWritten by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.\n[All of the reference](README.md) · [How mods are made](../making-mods.md)\n\nA place, a speed and a distance are numbers of the game's pixels, held to a 65536th; right and down are more. Times are in updates, sixty to a second.\n\n| Thing | What it is |\n| --- | --- |\n");
        foreach (Kind kind in kinds)
            text.Append($"| [{kind.Name}](#{kind.Name}) | {Cell(kind.Summary)} |\n");
        foreach (Kind kind in kinds)
        {
            text.Append($"\n## {kind.Name}\n\n{kind.Summary}\n");
            if (kind.Base is { } from)
                text.Append($"\nIt has all a [{from.Name}](#{from.Name}) has.\n");
            Functions("What you can call", kind, kind.Offered, asked: false);
            Functions("What your code may give", kind, kind.Asked, asked: true);
            if (kind.Written is { } written)
                text.Append($"\n### {kind.Name}: what your code gives\n\n```lua\n{written}\n```\n");
        }

        return text.ToString();

        void Functions(string heading, Kind kind, List<Function> functions, bool asked)
        {
            if (functions.Count == 0)
                return;
            text.Append($"\n### {kind.Name}: {char.ToLowerInvariant(heading[0])}{heading.Substring(1)}\n");
            foreach (Function function in functions)
            {
                List<(string Name, string Type, bool Optional, string Says)> given = [.. function.Parameters.SelectMany(parameter => Parts(parameter.Name, parameter.Type)
                    .Select((part, at) => (part.Name, part.Neutral, parameter.Optional || parameter.Type.Nullable, OfPart(parameter.Type, at, parameter.Says))))];
                string names = string.Join(", ", given.Select(each => each.Name + (each.Optional ? "?" : "")));
                text.Append(asked ? $"\n#### `{function.Name}(self{(names.Length > 0 ? ", " + names : "")})`\n" : $"\n#### `self:{function.Name}({names})`\n");
                text.Append($"\n{function.Summary}\n");
                if (given.Count > 0)
                {
                    text.Append("\n| Given | Written as | What it is |\n| --- | --- | --- |\n");
                    foreach ((string name, string type, bool optional, string says) in given)
                        text.Append($"| `{name}` | {Cell(type)}{(optional ? "; may be left out" : "")} | {Cell(says)} |\n");
                }

                if (function.Result is not { } result)
                    continue;
                string gives = string.Join(", ", Parts("", result).Select(part => (part.Name.Length > 0 ? part.Name + ": " : "") + part.Neutral + (result.Nullable ? " or nil" : "")));
                text.Append($"\n**Gives** {gives}{(function.ResultSays.Length > 0 ? ": " + char.ToLowerInvariant(function.ResultSays[0]) + function.ResultSays.Substring(1) : ".")}\n");
            }
        }

        static string Cell(string text) => text.Replace("|", "\\|");
    }

    private static string Pascal(string words) => string.Concat(words.Split('_').Select(word => char.ToUpperInvariant(word[0]) + word.Substring(1)));

    private static Diagnostic Refused(ISymbol member, ITypeSymbol type) =>
        Diagnostic.Create(Unsupported, member.Locations.FirstOrDefault() ?? Location.None, member.ContainingType.Name, member.Name, type.ToDisplayString());

    private static string Checked(ISymbol member, List<Diagnostic> diagnostics)
    {
        string summary = Summary(member);
        if (summary.Length > 0)
            return summary;
        diagnostics.Add(Diagnostic.Create(Undocumented, member.Locations.FirstOrDefault() ?? Location.None, member.ContainingType.Name, member.Name));
        return "-";
    }

    /// <summary>What a member's comment says: its summary, of each thing it is given by its name, and of what it gives back.</summary>
    private sealed class Comment(string summary, Dictionary<string, string> parameters, string returns)
    {
        public static Comment None { get; } = new("", [], "");
        public string Summary { get; } = summary;
        public string Returns { get; } = returns;
        public string Of(string parameter) => parameters.TryGetValue(parameter, out string? says) ? says : "";
    }

    /// <summary>The comment of <paramref name="method"/>, which leaves out none of what it is given and gives back.</summary>
    private static Comment Told(IMethodSymbol method, List<Diagnostic> diagnostics)
    {
        Comment comment = CommentOf(method);
        Location at = method.Locations.FirstOrDefault() ?? Location.None;
        foreach (IParameterSymbol parameter in method.Parameters.Where(parameter => comment.Of(parameter.Name).Length == 0))
            diagnostics.Add(Diagnostic.Create(UndocumentedParameter, at, method.ContainingType.Name, method.Name, parameter.Name));
        if (!method.ReturnsVoid && comment.Returns.Length == 0)
            diagnostics.Add(Diagnostic.Create(UndocumentedResult, at, method.ContainingType.Name, method.Name));
        return comment;
    }

    private static string Summary(ISymbol symbol) => CommentOf(symbol).Summary;

    /// <summary>The comment of <paramref name="symbol"/>, read from its source, each part as plain text on one line.</summary>
    private static Comment CommentOf(ISymbol symbol)
    {
        if (SourceOf(symbol) is not { } read)
            return Comment.None;
        var parameters = new Dictionary<string, string>();
        foreach (XElement parameter in read.Elements("param"))
            parameters[parameter.Attribute("name")!.Value] = Plain(parameter);
        return new Comment(Plain(read.Element("summary")), parameters, Plain(read.Element("returns")));
    }

    /// <summary>The comment of <paramref name="symbol"/> as its source has it; null where no part of it has one with a summary.</summary>
    internal static XElement? SourceOf(ISymbol symbol)
    {
        foreach (SyntaxReference reference in symbol.DeclaringSyntaxReferences)
        {
            // A constant is declared within the statement its comment stands before.
            SyntaxNode declared = reference.GetSyntax() is VariableDeclaratorSyntax { Parent.Parent: { } field } ? field : reference.GetSyntax();
            string comment = string.Join("\n", declared.GetLeadingTrivia().ToFullString().Split('\n').Select(line => line.Trim())
                .Where(line => line.StartsWith("///", StringComparison.Ordinal)).Select(line => line.Substring(3)));
            if (comment.IndexOf("<summary>", StringComparison.Ordinal) < 0)
                continue;
            return XElement.Parse($"<comment>{comment}</comment>", LoadOptions.PreserveWhitespace);
        }

        return null;
    }

    /// <summary>The text of a part of a comment, on one line: code in backticks, and what it names in the source by its last name, as words or as mods call it.</summary>
    internal static string Plain(XElement? part)
    {
        if (part is null)
            return "";
        var plain = new StringBuilder();
        Write(part);
        // A ticket's number says nothing to who reads this.
        string text = System.Text.RegularExpressions.Regex.Replace(plain.ToString(), @"\s*\((the owner's, [\d-]+, )?#\d+[^)]*\)", "");
        return string.Join(" ", text.Split([' ', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries));

        void Write(XElement element)
        {
            foreach (XNode node in element.Nodes())
            {
                if (node is XText text)
                    plain.Append(text.Value);
                else if (node is not XElement inner)
                    continue;
                else if (inner.Attribute("name") is { } named)
                    plain.Append($"`{Snake(named.Value)}`");
                else if ((inner.Attribute("cref") ?? inner.Attribute("langword")) is { } names && inner.IsEmpty)
                    plain.Append(Snake(names.Value.Split('(')[0].Split('.', ':').Last()).Replace('_', ' '));
                else if (inner.Name == "c" || inner.Name == "code")
                    plain.Append($"`{string.Join(" ", inner.Value.Split([' ', '\n'], StringSplitOptions.RemoveEmptyEntries))}`");
                else
                    Write(inner);
            }
        }
    }

    private static IEnumerable<ISymbol> InOrder(INamedTypeSymbol type) => type.GetMembers()
        .Where(member => member is IPropertySymbol or IMethodSymbol { MethodKind: MethodKind.Ordinary, PartialDefinitionPart: null })
        .OrderBy(member => member.Locations.FirstOrDefault()?.SourceTree?.FilePath ?? "", StringComparer.Ordinal)
        .ThenBy(member => member.Locations.FirstOrDefault()?.SourceSpan.Start ?? 0);

    private static string Default(IParameterSymbol parameter) => parameter.ExplicitDefaultValue switch
    {
        // Of its own type: a bare default takes the type of the value it stands beside, so an int? left out was 0, not
        // null, and every way to play's chance drawn with no seed (mode:random()) was drawn from the seed 0 (#5269).
        null => $"default({Name(parameter.Type)})",
        _ when parameter.Type.TypeKind == TypeKind.Enum => $"({Name(parameter.Type)}){parameter.ExplicitDefaultValue}",
        bool flag => flag ? "true" : "false",
        string text => SymbolDisplay.FormatLiteral(text, quote: true),
        _ => Convert.ToString(parameter.ExplicitDefaultValue, System.Globalization.CultureInfo.InvariantCulture)!,
    };

    /// <summary>How a value of <paramref name="type"/> crosses, or null where it does not.</summary>
    private static Crossing? Cross(ITypeSymbol type, List<Kind> kinds, string things = "mod")
    {
        if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } wrapped)
        {
            if (Cross(wrapped.TypeArguments[0], kinds, things) is not { } inner)
                return null;
            return new Crossing(inner.Parts,
                inner.To is null ? null : value => [.. inner.To($"{value}.Value").Select(each => $"{value}.HasValue ? {each} : global::Rebirth.Scripting.ModValue.Nil")],
                inner.From, nullable: true);
        }

        const string of = "global::Rebirth.Scripting.ModValue.Of";
        switch (type.SpecialType)
        {
            case SpecialType.System_Boolean:
                return One("boolean", "boolean", value => $"{of}({value})", from => $"{from}.Boolean");
            case SpecialType.System_Int32:
            case SpecialType.System_Int64:
                string whole = type.SpecialType == SpecialType.System_Int32 ? "WholeNumber" : "LongNumber";
                return One("number", "whole number", value => $"{of}((double){value})", from => $"global::Engine.Mods.ModValues.{whole}({from})");
            case SpecialType.System_Double:
                return One("number", "number", value => $"{of}({value})", from => $"{from}.Number");
            case SpecialType.System_Single:
                return One("number", "number", value => $"{of}((double){value})", from => $"(float){from}.Number");
            case SpecialType.System_String:
                bool absent = type.NullableAnnotation == NullableAnnotation.Annotated;
                return new Crossing([("", "string", "text")], value => [absent ? $"{value} is null ? global::Rebirth.Scripting.ModValue.Nil : {of}({value})" : $"{of}({value})"],
                    from => $"{from[0]}.Text", absent);
        }

        if (type.TypeKind == TypeKind.Enum)
        {
            string[] words = [.. type.GetMembers().OfType<IFieldSymbol>().Where(field => field.HasConstantValue).Select(field => "\"" + Snake(field.Name) + "\"")];
            return One(string.Join(" | ", words), $"one of {string.Join(", ", words)}", value => $"global::Engine.Mods.ModValues.Word({value})", from => $"global::Engine.Mods.ModValues.Choice<{Name(type)}>({from})");
        }

        // A record crosses as a table of its fields (#5242).
        if (Mark(type, RecordAttribute) is not null && type is INamedTypeSymbol record)
        {
            string method = RecordMethod(record);
            bool none = type.NullableAnnotation == NullableAnnotation.Annotated;
            return new Crossing([("", RecordName(record), $"table, a {RecordName(record)}")],
                value => [none ? $"{value} is null ? global::Rebirth.Scripting.ModValue.Nil : global::Engine.Mods.ModRecords.To{method}({value})" : $"global::Engine.Mods.ModRecords.To{method}({value})"],
                from => $"global::Engine.Mods.ModRecords.From{method}({from[0]})", none);
        }

        // A list crosses as a table of its values by 1 to their count; one keyed by text as a table of them by text.
        if (ItemsOf(type) is { } items && Cross(items, kinds, things) is { Parts.Count: 1, To: not null, From: not null } item)
        {
            bool none = type.NullableAnnotation == NullableAnnotation.Annotated;
            string Listed(string value) => $"global::Engine.Mods.ModValues.Listed({value}, item => {item.To("item")[0]})";
            return new Crossing([("", $"{{{item.Parts[0].Luau}}}", $"table, a list of {item.Parts[0].Neutral}")],
                value => [none ? $"{value} is null ? global::Rebirth.Scripting.ModValue.Nil : {Listed(value)}" : Listed(value)],
                from => $"global::Engine.Mods.ModValues.ListOf({from[0]}, entry => {item.From(["entry"])})", none);
        }

        if (TextKeyedOf(type) is { } keyed && Cross(keyed, kinds, things) is { Parts.Count: 1, To: not null, From: not null } value)
        {
            bool none = type.NullableAnnotation == NullableAnnotation.Annotated;
            string Keyed(string each) => $"global::Engine.Mods.ModValues.Keyed({each}, item => {value.To("item")[0]})";
            return new Crossing([("", $"{{[string]: {value.Parts[0].Luau}}}", $"table of {value.Parts[0].Neutral} by text")],
                each => [none ? $"{each} is null ? global::Rebirth.Scripting.ModValue.Nil : {Keyed(each)}" : Keyed(each)],
                from => $"global::Engine.Mods.ModValues.KeyedOf({from[0]}, entry => {value.From(["entry"])})", none);
        }

        static string X(string value) => $"{of}({value}.X.ToNumber())";
        static string Y(string value) => $"{of}({value}.Y.ToNumber())";
        static string Pixels(string from) => $"global::Rebirth.Shared.Pixels.FromNumber({from}.Number)";
        switch (type.ToDisplayString())
        {
            case "Rebirth.Scripting.ModValue":
                return One("any", "any value", value => value, from => from);
            case "Rebirth.Shared.Pixels":
                return One("number", "number", value => $"{of}({value}.ToNumber())", Pixels);
            case "Engine.Shared.PixelPosition":
            case "Engine.Shared.PixelVelocity":
            case "Engine.Shared.PixelOffset":
                return new Crossing([("x", "number", "number"), ("y", "number", "number")], value => [X(value), Y(value)], from => $"new {Name(type)}({Pixels(from[0])}, {Pixels(from[1])})");
            case "Engine.Shared.Hit":
                return new Crossing([("damage", "number", "whole number"), ("kinds", "string", "text, the hit's kinds with a space between each"),
                    ("from_x", "number?", "number or nil, where it came from"), ("from_y", "number?", "number or nil, where it came from")],
                    value => [$"{of}((double){value}.Damage)", $"{of}(string.Join(' ', {value}.Kinds.Select(static kind => kind.Name)))",
                        $"{value}.From is {{ }} from{value} ? {X("from" + value)} : global::Rebirth.Scripting.ModValue.Nil", $"{value}.From is {{ }} down{value} ? {Y("down" + value)} : global::Rebirth.Scripting.ModValue.Nil"], null);
            case "Engine.Collision.Collider":
                return One("string", "text, the name of the part", value => $"{of}({value}.Name.ToString())", null);
            case "Engine.Collision.MoveResult":
                return One("boolean", "boolean, whether it was stopped", value => $"{of}({value}.Blocked)", null);
        }

        if (type.TypeKind is TypeKind.Class or TypeKind.Interface)
        {
            Kind? kind = KindOf(type, kinds);
            bool absent = type.NullableAnnotation == NullableAnnotation.Annotated || kind is null;
            if (kind is null && type.TypeKind == TypeKind.Class)
                return null;
            string named = kind is null ? "any" : Pascal(kind.Name);
            return new Crossing([("", named, kind?.Name ?? "a thing of any kind")], value => [$"{things}.HandleOf({value})"],
                kind is null ? null : from => $"mod.The<{Name(kind.Type)}>({from[0]})", absent);
        }

        return null;

        static Crossing One(string luau, string neutral, Func<string, string>? to, Func<string, string>? from) =>
            new([("", luau, neutral)], to is null ? null : value => [to(value)], from is null ? null : places => from(places[0]));
    }

    private static string Name(ITypeSymbol type) => type.SpecialType == SpecialType.System_Void ? "void" : type.ToDisplayString(TypeFormat);

    /// <summary>What code calls a record (<c>[ModRecord]</c>), as its types write it.</summary>
    private static string RecordName(INamedTypeSymbol record) => Pascal((string)Mark(record, RecordAttribute)!.ConstructorArguments[0].Value!);

    /// <summary>The name of what reads and writes a record (<c>ModRecords.To…</c>, <c>From…</c>): its full name without dots.</summary>
    private static string RecordMethod(INamedTypeSymbol record) => record.ToDisplayString().Replace(".", "").Replace("?", "");

    /// <summary>What a list's values are, for a list, an array or a read-only list of them; null for anything else.</summary>
    private static ITypeSymbol? ItemsOf(ITypeSymbol type)
    {
        if (type is IArrayTypeSymbol array)
            return array.ElementType;
        if (type is INamedTypeSymbol { IsGenericType: true } named && named.TypeArguments.Length == 1
            && named.OriginalDefinition.ToDisplayString() is "System.Collections.Generic.IReadOnlyList<T>" or "System.Collections.Generic.List<T>")
            return named.TypeArguments[0];
        return null;
    }

    /// <summary>What a table keyed by text holds, for a dictionary or a read-only one keyed by text; null for anything else.</summary>
    private static ITypeSymbol? TextKeyedOf(ITypeSymbol type) =>
        type is INamedTypeSymbol { IsGenericType: true } named && named.TypeArguments.Length == 2 && named.TypeArguments[0].SpecialType == SpecialType.System_String
        && named.OriginalDefinition.ToDisplayString() is "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>" or "System.Collections.Generic.Dictionary<TKey, TValue>"
            ? named.TypeArguments[1] : null;

    /// <summary>A record's fields: each public property of it that crosses as one value, in the order it declares them.</summary>
    private static IEnumerable<(IPropertySymbol Property, Crossing Cross)> Fields(INamedTypeSymbol record, List<Kind> kinds) =>
        record.GetMembers().OfType<IPropertySymbol>()
            .Where(property => property.DeclaredAccessibility == Accessibility.Public && !property.IsStatic && !property.IsIndexer && property.Name != "EqualityContract")
            .Select(property => (property, Cross(property.Type, kinds)))
            .Where(field => field.Item2 is { Parts.Count: 1, To: not null, From: not null })
            .Select(field => (field.property, field.Item2!));

    /// <summary>
    /// What reads and writes every record (<c>[ModRecord]</c>): each to a table of its fields, and from one, by its
    /// constructor where it has one that takes every field, and otherwise by setting each.
    /// </summary>
    private static string Records(List<INamedTypeSymbol> records, List<Kind> kinds, List<Diagnostic> diagnostics)
    {
        var code = new StringBuilder();
        code.AppendLine("// <auto-generated/> by Rebirth.Mods.Generator from what the game's classes mark for mods.");
        code.AppendLine("#nullable enable");
        code.AppendLine("namespace Engine.Mods;");
        code.AppendLine();
        code.AppendLine("/// <summary>Every record that crosses to mods' code as a table, to one and from one, field by field (#5242).</summary>");
        code.AppendLine("internal static class ModRecords");
        code.AppendLine("{");
        foreach (INamedTypeSymbol record in records)
        {
            string method = RecordMethod(record), type = Name(record), name = RecordName(record);
            List<(IPropertySymbol Property, Crossing Cross)> fields = [.. Fields(record, kinds)];
            foreach (IPropertySymbol refused in record.GetMembers().OfType<IPropertySymbol>().Where(property => property.DeclaredAccessibility == Accessibility.Public && !property.IsStatic
                && property.Name != "EqualityContract" && !fields.Any(field => SymbolEqualityComparer.Default.Equals(field.Property, property))))
                diagnostics.Add(Refused(refused, refused.Type));
            code.AppendLine($"    public static global::Rebirth.Scripting.ModValue To{method}({type} value)");
            code.AppendLine("    {");
            code.AppendLine("        var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::Rebirth.Scripting.ModValue, global::Rebirth.Scripting.ModValue>>();");
            foreach ((IPropertySymbol property, Crossing cross) in fields)
            {
                string add = $"fields.Add(new(global::Rebirth.Scripting.ModValue.Of(\"{Snake(property.Name)}\"), {cross.To!($"value.{property.Name}")[0]}));";
                code.AppendLine(cross.Nullable ? $"        if (value.{property.Name} is not null) {add}" : $"        {add}");
            }

            code.AppendLine("        return global::Rebirth.Scripting.ModValue.Of(fields);");
            code.AppendLine("    }");
            code.AppendLine();
            code.AppendLine($"    public static {type} From{method}(global::Rebirth.Scripting.ModValue table)");
            code.AppendLine("    {");
            code.AppendLine($"        var fields = global::Engine.Mods.ModValues.FieldsOf(table, \"{name}\");");
            string Read((IPropertySymbol Property, Crossing Cross) field)
            {
                string snake = Snake(field.Property.Name);
                string read = field.Cross.From!([$"global::Engine.Mods.ModValues.Field(fields, \"{snake}\", \"{name}\")"]);
                return field.Cross.Nullable ? $"global::Engine.Mods.ModValues.Lacks(fields, \"{snake}\") ? null : {read}" : read;
            }

            IMethodSymbol? whole = record.InstanceConstructors.FirstOrDefault(made => made.Parameters.Length == fields.Count && made.Parameters.All(parameter =>
                fields.Any(field => string.Equals(field.Property.Name, parameter.Name, StringComparison.OrdinalIgnoreCase))));
            if (whole is not null)
            {
                IEnumerable<string> given = whole.Parameters.Select(parameter => Read(fields.First(field => string.Equals(field.Property.Name, parameter.Name, StringComparison.OrdinalIgnoreCase))));
                code.AppendLine($"        return new {type}({string.Join(", ", given)});");
            }
            else
            {
                code.AppendLine($"        return new {type}");
                code.AppendLine("        {");
                foreach ((IPropertySymbol Property, Crossing Cross) field in fields)
                    code.AppendLine($"            {field.Property.Name} = {Read(field)},");
                code.AppendLine("        };");
            }

            code.AppendLine("    }");
            code.AppendLine();
        }

        code.AppendLine("}");
        return code.ToString();
    }

    /// <summary>The beginning of another part of <paramref name="type"/>, down to its opening brace.</summary>
    private static StringBuilder Begin(INamedTypeSymbol type)
    {
        var code = new StringBuilder();
        code.AppendLine("// <auto-generated/> by Rebirth.Mods.Generator from what the class and its bases mark for mods.");
        code.AppendLine("#nullable enable");
        code.AppendLine("using System.Linq;");
        code.AppendLine();
        code.AppendLine($"namespace {type.ContainingNamespace.ToDisplayString()};");
        code.AppendLine();
        code.AppendLine($"partial class {type.Name}");
        code.AppendLine("{");
        return code;
    }

    /// <summary>A name in lower-case words joined by underscores.</summary>
    internal static string Snake(string name)
    {
        var snake = new StringBuilder();
        for (int at = 0; at < name.Length; at++)
        {
            char letter = name[at];
            if (char.IsUpper(letter) && at > 0 && (!char.IsUpper(name[at - 1]) || (at + 1 < name.Length && char.IsLower(name[at + 1]))))
                snake.Append('_');
            snake.Append(char.ToLowerInvariant(letter));
        }

        return snake.ToString();
    }
}
