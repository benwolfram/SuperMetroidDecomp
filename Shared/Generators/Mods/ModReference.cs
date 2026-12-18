using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Rebirth.Mods.Generator;

/// <summary>
/// The reference of the data a mod gives (#5074): every data file by its path, every kind of thing a room places, everything
/// made from a definition, and every list of names, each with the comment it has in the source. It is found by following what
/// the game itself goes by, so nothing a mod reaches can be left out: the paths' forms (<c>DataForm.Of</c>), the kinds
/// (<c>PlacedKind.Of</c>), the classes made from definitions (<c>IReadsDefinition</c>) and their settings
/// (<c>[Export]</c>), and the lists marked <c>[ModNames]</c>. What has no comment, and a data class nothing leads to that
/// does not say why, is an error.
/// </summary>
internal sealed class ModReference
{
    private const string Serializable = "Rebirth.Json.JsonSerializableAttribute", Converter = "Rebirth.Json.JsonConverterAttribute",
        Ignored = "Rebirth.Json.JsonIgnoreAttribute", JsonName = "Rebirth.Json.JsonNameAttribute", Naming = "Rebirth.Json.JsonNamingAttribute",
        NotForMods = "Rebirth.Shared.NotForModsAttribute", Names = "Engine.Mods.ModNamesAttribute", File = "Engine.Mods.ModFileAttribute",
        Export = "Godot.ExportAttribute", Definition = "Engine.Content.IReadsDefinition", Form = "Engine.Content.DataForm", Placed = "Engine.World.PlacedKind";

    public static readonly DiagnosticDescriptor Uncommented = new(
        "RM0005", "Something mods reach has no comment", "{0} is reached by mods and has no summary, which is what their makers read",
        "Mods", DiagnosticSeverity.Error, true);

    public static readonly DiagnosticDescriptor Unnamed = new(
        "RM0006", "A data file's form does not say where it lies", "The form of a data file written as {0} is given no constant path, so it cannot be told of",
        "Mods", DiagnosticSeverity.Error, true);

    public static readonly DiagnosticDescriptor Unreached = new(
        "RM0007", "A data class is neither told of nor said to be none of a mod's", "{0} is written to files and nothing a mod gives leads to it: give its file a DataForm, or mark it [NotForMods] with the reason",
        "Mods", DiagnosticSeverity.Error, true);

    public static readonly DiagnosticDescriptor Unlisted = new(
        "RM0008", "A list of names is neither told of nor said to be none of a mod's", "{0} holds names and is marked neither [ModNames] nor [NotForMods]",
        "Mods", DiagnosticSeverity.Error, true);

    public static readonly DiagnosticDescriptor NoComments = new(
        "RM0009", "The comments of the shared core are not given to the generator", "No documentation file holds the comments of {0}: the project gives it as an additional file",
        "Mods", DiagnosticSeverity.Error, true);

    private readonly Compilation _compilation;
    private readonly List<Diagnostic> _diagnostics;
    private readonly Dictionary<string, XElement> _comments = [];
    private readonly Dictionary<string, List<string>> _scenes = [];

    /// <summary>
    /// The folders res:// names in the Godot project the code is compiled for, each with the res:// path it is: its parts
    /// parted by "/", ending in one. A resource folder of the project's is before the project's own.
    /// </summary>
    private readonly IReadOnlyList<(string Resource, string Folder)> _roots;
    private readonly string _game = "";
    private readonly HashSet<string> _uncommented = [], _unfound = [];

    /// <summary>The page each type is told of on, and the pages that lead to it.</summary>
    private readonly Dictionary<INamedTypeSymbol, HashSet<string>> _pages = new(SymbolEqualityComparer.Default);

    /// <summary>The classes whose settings are told of, in order.</summary>
    private readonly List<INamedTypeSymbol> _settled = [];

    public ModReference(Compilation compilation, IEnumerable<(string Path, string Text)> files, IReadOnlyList<(string Resource, string Folder)> roots, List<Diagnostic> diagnostics)
    {
        _roots = [.. roots.Select(root => (root.Resource, root.Folder.Replace('\\', '/').TrimEnd('/') + "/"))];
        (_compilation, _diagnostics) = (compilation, diagnostics);
        foreach ((string path, string text) in files)
        {
            if (path.EndsWith(".xml", StringComparison.Ordinal))
            {
                foreach (XElement member in XDocument.Parse(text, LoadOptions.PreserveWhitespace).Descendants("member"))
                    _comments[member.Attribute("name")!.Value] = member;
            }
            else if (path.EndsWith("game_definition.tres", StringComparison.Ordinal))
            {
                _game = text;
            }
            else if (path.EndsWith(".tscn", StringComparison.Ordinal) && RootScript(text) is { } script)
            {
                if (!_scenes.TryGetValue(script, out List<string>? scenes))
                    _scenes[script] = scenes = [];
                scenes.Add(Resource(path));
            }
        }
    }

    /// <summary>The path of the script the root of the scene <paramref name="text"/> has; null for none.</summary>
    private static string? RootScript(string text)
    {
        Match root = Regex.Match(text, "^\\[node [^\\]]*\\]\\r?\\n(?:(?!\\[).*\\r?\\n)*?script = ExtResource\\(\"([^\"]+)\"\\)", RegexOptions.Multiline);
        if (!root.Success || root.Value.Contains(" parent="))
            return null;
        Match script = Regex.Match(text, $"^\\[ext_resource type=\"Script\"[^\\]]* path=\"([^\"]+)\" id=\"{Regex.Escape(root.Groups[1].Value)}\"", RegexOptions.Multiline);
        return script.Success ? script.Groups[1].Value : null;
    }

    /// <summary>The files at some paths: where they lie, what is said of them, the class they are written as and the page that tells of it.</summary>
    private sealed class Told(string where, string says, INamedTypeSymbol? written, string page)
    {
        public string Where { get; } = where;
        public string Says { get; } = says;
        public INamedTypeSymbol? Written { get; } = written;
        public string Page { get; } = page;
    }

    /// <summary>The pages, each by its file's name.</summary>
    public List<(string File, string Text)> Write()
    {
        // In the order of the files they are in, by res:// path, and of their place in each: never the order the compiler
        // was given the files in.
        List<INamedTypeSymbol> own = [.. Types(_compilation.Assembly.GlobalNamespace).Where(IsPlayed)
            .OrderBy(type => type.DeclaringSyntaxReferences.Select(reference => Resource(reference.SyntaxTree.FilePath)).OrderBy(path => path, StringComparer.Ordinal).First(), StringComparer.Ordinal)
            .ThenBy(type => type.DeclaringSyntaxReferences.Min(reference => reference.Span.Start))];
        List<Told> files = [.. Fixed(own), .. Forms()];
        List<INamedTypeSymbol> kinds = Kinds();
        List<INamedTypeSymbol> made = [.. own.Where(type => !type.IsAbstract && type.AllInterfaces.Any(each => each.ToDisplayString() == Definition))
            .OrderBy(type => type.Name, StringComparer.Ordinal)];
        foreach (Told file in files)
        {
            if (file.Written is not { } written || SymbolEqualityComparer.Default.Equals(written.ContainingAssembly, _compilation.Assembly))
                continue;
            // One that reads its file in a way of its own is told of by its comment alone.
            if (Mark(written, Serializable) is null)
                _pages[written] = [file.Page];
            Reach(written, file.Page);
        }

        foreach (INamedTypeSymbol type in made)
            Reach(ValuesOf(type), PageOf(type));
        INamedTypeSymbol room = _compilation.GetTypeByMetadataName("Engine.World.Room")!;
        foreach (INamedTypeSymbol type in kinds.Concat(made).Prepend(room))
            Settle(type);
        Unreachable(own);

        var pages = new List<(string, string)> { ("data.md", Data(files, made)), ("rooms.md", Rooms(room, kinds, made)), ("names.md", Lists(own)) };
        foreach (string page in _pages.Values.Select(Only).Distinct().OrderBy(page => page, StringComparer.Ordinal))
            pages.Add(($"{page}.md", Values(page)));
        pages.Insert(0, ("README.md", Index(pages.Select(page => page.Item1))));
        return pages;
    }

    private static IEnumerable<INamedTypeSymbol> Types(INamespaceOrTypeSymbol within) => within.GetMembers().SelectMany(member => member switch
    {
        INamespaceSymbol space => Types(space),
        INamedTypeSymbol type => Types(type).Prepend(type),
        _ => [],
    });

    /// <summary>Whether a type is the game's, and none of the editor's.</summary>
    private bool IsPlayed(INamedTypeSymbol type) => type.DeclaringSyntaxReferences.All(reference => IsPlayed(reference.SyntaxTree));

    private bool IsPlayed(SyntaxTree tree) => !Resource(tree.FilePath).StartsWith("res://engine/editor/", StringComparison.Ordinal);

    private static AttributeData? Mark(ISymbol symbol, string attribute) => ModApiGenerator.Mark(symbol, attribute);

    // What the files are written as.

    /// <summary>The files the game's definition names outright.</summary>
    private IEnumerable<Told> Fixed(List<INamedTypeSymbol> own)
    {
        foreach (ISymbol property in own.SelectMany(type => type.GetMembers()))
        {
            if (Mark(property, File) is not { } mark)
                continue;
            if (property is IFieldSymbol { ConstantValue: string constant })
            {
                yield return new Told(constant, Says(property), mark.ConstructorArguments[0].Value as INamedTypeSymbol, "world");
                continue;
            }

            Match named = Regex.Match(_game, $"^{property.Name} = \"([^\"]+)\"", RegexOptions.Multiline);
            string path = named.Success ? named.Groups[1].Value
                : (property.DeclaringSyntaxReferences[0].GetSyntax() as PropertyDeclarationSyntax)?.Initializer?.Value.ToString().Trim('"') ?? "";
            yield return new Told(path + (mark.ConstructorArguments[1].Value as string ?? ""), Says(property), mark.ConstructorArguments[0].Value as INamedTypeSymbol, "world");
        }
    }

    /// <summary>The files a form takes, and those known by what they hold.</summary>
    private IEnumerable<Told> Forms()
    {
        foreach ((InvocationExpressionSyntax call, IMethodSymbol method) in Calls("DataForm"))
        {
            if ((method.ReturnType.ToDisplayString() != Form && method.ContainingType.ToDisplayString() != Form) || method.TypeArguments.Length != 1 || method.TypeArguments[0] is not INamedTypeSymbol written)
                continue;
            if (_compilation.GetSemanticModel(call.SyntaxTree).GetConstantValue(call.ArgumentList.Arguments[0].Expression).Value is not string path)
            {
                _diagnostics.Add(Diagnostic.Create(Unnamed, call.GetLocation(), written.Name));
                continue;
            }

            yield return method.Name == "Holding" ? new Told($"anywhere, holding `{path}`", Says(written), written, "shared") : new Told(path, Says(written), written, PageOf(path));
        }
    }

    /// <summary>The calls with one type of methods of a class whose name is in the source where they stand.</summary>
    private IEnumerable<(InvocationExpressionSyntax, IMethodSymbol)> Calls(string about)
    {
        foreach (SyntaxTree tree in _compilation.SyntaxTrees.Where(IsPlayed).OrderBy(tree => Resource(tree.FilePath), StringComparer.Ordinal))
        {
            if (!tree.GetText().ToString().Contains(about))
                continue;
            SemanticModel model = _compilation.GetSemanticModel(tree);
            foreach (InvocationExpressionSyntax call in tree.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                // One within a helper that takes the type itself says nothing of which.
                if (model.GetSymbolInfo(call).Symbol is IMethodSymbol { IsGenericMethod: true } method && method.TypeArguments.All(type => type is INamedTypeSymbol))
                    yield return (call, method);
            }
        }
    }

    private static string PageOf(string path) => path.Split('/')[0] switch
    {
        "enemies" => "enemies",
        "bosses" => "bosses",
        "objects" => "objects",
        "samus" => "samus",
        "menus" or "pause" or "hud" or "cinematics" or "text" or "messages" or "modes" or "pages" => "screens",
        "controls" => "controls",
        "audio" => "sounds",
        "randomizer" => "randomizer",
        _ => "world",
    };

    private string PageOf(INamedTypeSymbol made)
    {
        string path = ScriptOf(made);
        return path.Contains("/bosses/") ? "bosses" : path.Contains("/enemies/") ? "enemies" : path.Contains("/objects/") ? "objects" : "shared";
    }

    private string ScriptOf(INamedTypeSymbol type)
    {
        // The part of a class that Godot knows it by is the file of its name.
        string path = type.DeclaringSyntaxReferences.Select(reference => reference.SyntaxTree.FilePath)
            .FirstOrDefault(each => each.Replace('\\', '/').EndsWith($"/{type.Name}.cs", StringComparison.Ordinal)) ?? "";
        return Resource(path);
    }

    /// <summary>
    /// A file of the project as res:// names it, by its path within the folder res:// names it in; one outside them all as
    /// it is. A file the project compiles from outside its own folder is given as from it (Game\..\Engine\...), and is
    /// named by where it is.
    /// </summary>
    private string Resource(string path)
    {
        string full = Path.GetFullPath(path).Replace('\\', '/');
        foreach ((string resource, string folder) in _roots)
        {
            if (full.StartsWith(folder, StringComparison.OrdinalIgnoreCase))
                return resource + full.Substring(folder.Length);
        }

        return full;
    }

    private static INamedTypeSymbol ValuesOf(INamedTypeSymbol made)
    {
        for (INamedTypeSymbol? type = made; type is not null; type = type.BaseType)
        {
            if (type.GetMembers("Values").OfType<IPropertySymbol>().FirstOrDefault()?.Type is INamedTypeSymbol values)
                return values;
        }

        throw new InvalidOperationException($"{made.Name} is made from a definition and has no Values.");
    }

    /// <summary>Notes that <paramref name="page"/> leads to a type, and to what it holds.</summary>
    private void Reach(ITypeSymbol reached, string page)
    {
        switch (reached)
        {
            case IArrayTypeSymbol array:
                Reach(array.ElementType, page);
                return;
            case not INamedTypeSymbol:
                return;
        }

        var type = (INamedTypeSymbol)reached;
        foreach (ITypeSymbol held in type.TypeArguments)
            Reach(held, page);
        if (type.IsGenericType || (Mark(type, Serializable) is null && Mark(type, Converter) is null && !IsChoice(type)))
            return;
        type = type.OriginalDefinition;
        if (!_pages.TryGetValue(type, out HashSet<string>? pages))
            _pages[type] = pages = [];
        if (!pages.Add(page) || Mark(type, Serializable) is null)
            return;
        foreach (IPropertySymbol property in ValuesIn(type))
            Reach(property.Type, page);
        if (type.BaseType is { } from && Mark(from, Serializable) is not null)
            Reach(from, page);
    }

    private static bool IsChoice(ITypeSymbol type) => type.TypeKind == TypeKind.Enum && type.ContainingNamespace.ToDisplayString().StartsWith("Rebirth", StringComparison.Ordinal);

    private static string Only(HashSet<string> pages) => pages.Count == 1 ? pages.First() : "shared";

    private static IEnumerable<IPropertySymbol> ValuesIn(INamedTypeSymbol type) => type.GetMembers().OfType<IPropertySymbol>()
        .Where(property => !property.IsStatic && !property.IsIndexer && property.GetMethod is not null && property.SetMethod is not null && Mark(property, Ignored) is null);

    /// <summary>Tells of every data class nothing led to that does not say why, and of every list of names that says nothing of itself.</summary>
    private void Unreachable(List<INamedTypeSymbol> own)
    {
        IEnumerable<INamedTypeSymbol> core = _compilation.SourceModule.ReferencedAssemblySymbols.Where(assembly => assembly.Name.StartsWith("Rebirth.", StringComparison.Ordinal))
            .SelectMany(assembly => Types(assembly.GlobalNamespace));
        foreach (INamedTypeSymbol type in core.Concat(own).Where(type => Mark(type, Serializable) is not null && !_pages.ContainsKey(type) && Mark(type, NotForMods) is null))
            _diagnostics.Add(Diagnostic.Create(Unreached, type.Locations.FirstOrDefault(at => at.IsInSource) ?? Location.None, type.Name));
        foreach (INamedTypeSymbol type in own.Where(type => Mark(type, Names) is null && Mark(type, NotForMods) is null && HoldsNames(type)))
            _diagnostics.Add(Diagnostic.Create(Unlisted, type.Locations[0], type.Name));
    }

    /// <summary>Whether a class is a list of what data calls things by: the game's own lists, and wherever a decision, an action or a kind of hit is named.</summary>
    private static bool HoldsNames(INamedTypeSymbol type) =>
        type.GetMembers().Any(member => member is IPropertySymbol { IsStatic: true, DeclaredAccessibility: Accessibility.Public, Type.Name: "Decision" or "GameAction" or "HitKind" } && NameIn(member) is not null)
        || (type.IsStatic && type.ContainingNamespace.ToDisplayString() == "Game.Data" && type.GetMembers().OfType<IFieldSymbol>().Any(field => field is { IsConst: true, ConstantValue: string, DeclaredAccessibility: Accessibility.Public }));

    // What a room places.

    private List<INamedTypeSymbol> Kinds() =>
        [.. Calls("PlacedKind").Where(call => call.Item2.ContainingType.ToDisplayString() == Placed && call.Item2.Name == "Of").Select(call => (INamedTypeSymbol)call.Item2.TypeArguments[0])];

    private static IEnumerable<IPropertySymbol> SettingsIn(INamedTypeSymbol type) => type.GetMembers().OfType<IPropertySymbol>().Where(property => Mark(property, Export) is not null);

    /// <summary>Notes that a class's settings, its bases' and those of the things its settings hold are told of.</summary>
    private void Settle(INamedTypeSymbol type)
    {
        for (INamedTypeSymbol? each = type; each is not null && SymbolEqualityComparer.Default.Equals(each.ContainingAssembly, _compilation.Assembly); each = each.BaseType)
        {
            if (_settled.Contains(each, SymbolEqualityComparer.Default))
                return;
            _settled.Add(each);
            foreach (IPropertySymbol setting in SettingsIn(each))
            {
                if (HeldIn(setting.Type) is { } held)
                    Settle(held);
            }
        }
    }

    /// <summary>The class of the things a setting holds, where a room's file writes them as objects of their own; none for a condition, which is written as its question.</summary>
    private INamedTypeSymbol? HeldIn(ITypeSymbol type) => type switch
    {
        IArrayTypeSymbol array => HeldIn(array.ElementType),
        INamedTypeSymbol { IsGenericType: true } generic => HeldIn(generic.TypeArguments.Last()),
        INamedTypeSymbol { TypeKind: TypeKind.Class, Name: not "Condition" } named when SymbolEqualityComparer.Default.Equals(named.ContainingAssembly, _compilation.Assembly) => named,
        _ => null,
    };

    // What is said.

    /// <summary>The comment of something mods reach, on one line; an error where there is none.</summary>
    private string Says(ISymbol symbol)
    {
        (string summary, string remarks) = CommentOf(symbol);
        if (summary.Length > 0)
            return remarks.Length > 0 ? $"{summary} {remarks}" : summary;
        if (symbol.Locations.All(at => !at.IsInSource) && !_comments.Keys.Any(id => id.Contains(symbol.ContainingNamespace.ToDisplayString())))
        {
            if (_unfound.Add(symbol.ContainingAssembly.Name))
                _diagnostics.Add(Diagnostic.Create(NoComments, Location.None, symbol.ContainingAssembly.Name));
        }
        else if (_uncommented.Add(symbol.ToDisplayString()))
        {
            _diagnostics.Add(Diagnostic.Create(Uncommented, symbol.Locations.FirstOrDefault(at => at.IsInSource) ?? Location.None, symbol.ToDisplayString()));
        }

        return "";
    }

    private (string Summary, string Remarks) CommentOf(ISymbol symbol)
    {
        for (ISymbol? each = symbol; each is not null; each = Inherited(each))
        {
            XElement? comment = each.DeclaringSyntaxReferences.Length > 0 ? ModApiGenerator.SourceOf(each)
                : each.GetDocumentationCommentId() is { } id && _comments.TryGetValue(id, out XElement? held) ? held : null;
            string summary = ModApiGenerator.Plain(comment?.Element("summary"));
            if (summary.Length > 0)
                return (summary, Mark(each, Converter) is null ? "" : ModApiGenerator.Plain(comment!.Element("remarks")));
        }

        return ("", "");
    }

    /// <summary>What the comment of a property that inherits it is: the one it names, the one it overrides, or the interface's; null for one with none to inherit.</summary>
    private ISymbol? Inherited(ISymbol symbol)
    {
        if (symbol is not IPropertySymbol property)
            return null;
        if (property.GetDocumentationCommentId() is { } id && _comments.TryGetValue(id, out XElement? held) && held.Element("inheritdoc")?.Attribute("cref")?.Value is { } named)
            return DocumentationCommentId.GetFirstSymbolForDeclarationId(named, _compilation);
        return property.OverriddenProperty ?? property.ContainingType.AllInterfaces.SelectMany(each => each.GetMembers(property.Name))
            .FirstOrDefault(member => SymbolEqualityComparer.Default.Equals(property.ContainingType.FindImplementationForInterfaceMember(member), property));
    }

    private static string Cell(string text) => text.Replace("|", "\\|");

    private static string Anchor(string heading) => heading.ToLowerInvariant().Replace(' ', '-');

    private static string Begun(string title, string says) =>
        $"# {title}\n\nWritten by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand.\n[All of the reference](README.md) · [How mods are made](../making-mods.md)\n\n{says}\n";

    private string Link(INamedTypeSymbol type, string from) =>
        Only(_pages[type.OriginalDefinition]) is var page && page == from ? $"[{type.Name}](#{Anchor(type.Name)})" : $"[{type.Name}]({page}.md#{Anchor(type.Name)})";

    /// <summary>What a value of a data file is written as.</summary>
    private string Written(ITypeSymbol type, string from)
    {
        switch (type)
        {
            case IArrayTypeSymbol array:
                return $"a list, each {Written(array.ElementType, from)}";
            case INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable:
                return Written(nullable.TypeArguments[0], from);
            case INamedTypeSymbol { IsGenericType: true, TypeArguments.Length: 2 } named:
                return $"an object, each name {(IsChoice(named.TypeArguments[0]) ? Written(named.TypeArguments[0], from) + ", with " : "with ")}{Written(named.TypeArguments[1], from)}";
            case INamedTypeSymbol { IsGenericType: true } list:
                return $"a list, each {Written(list.TypeArguments[0], from)}";
            case INamedTypeSymbol held when _pages.ContainsKey(held):
                return IsChoice(held) ? $"one of {Link(held, from)}" : $"a {Link(held, from)}";
        }

        return type.SpecialType switch
        {
            SpecialType.System_Boolean => "true or false",
            SpecialType.System_String => "text",
            SpecialType.System_Double or SpecialType.System_Single or SpecialType.System_Decimal => "a number",
            _ => "a whole number",
        };
    }

    private static bool MayBeLeftOut(ITypeSymbol type) =>
        type.NullableAnnotation == NullableAnnotation.Annotated || type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T;

    private static string NameOf(IPropertySymbol property) =>
        Mark(property, JsonName)?.ConstructorArguments[0].Value as string
        ?? (Mark(property.ContainingType, Naming)?.ConstructorArguments[0].Value is 1 ? property.Name : ModApiGenerator.Snake(property.Name));

    /// <summary>A page of what data files are written as.</summary>
    private string Values(string page)
    {
        var text = new StringBuilder(Begun($"Data: {page}", "Each section is something a data file is written as, named as the game's source names it, with every value it has. A value that may be left out says so; a mod that changes a file gives only what it changes."));
        foreach (INamedTypeSymbol type in _pages.Where(each => Only(each.Value) == page).Select(each => each.Key).OrderBy(type => type.Name, StringComparer.Ordinal))
        {
            text.Append($"\n## {type.Name}\n\n{Says(type)}\n");
            if (IsChoice(type))
            {
                text.Append("\n| Word | What it is |\n| --- | --- |\n");
                foreach (IFieldSymbol choice in type.GetMembers().OfType<IFieldSymbol>().Where(field => field.IsConst))
                    text.Append($"| `{ModApiGenerator.Snake(choice.Name)}` | {Cell(Says(choice))} |\n");
                continue;
            }

            if (Mark(type, Serializable) is null)
                continue;
            if (type.BaseType is { } from && _pages.ContainsKey(from))
                text.Append($"\nIt has all a {Link(from, page)} has{(ValuesIn(type).Any() ? ", and:" : ".")}\n");
            if (!ValuesIn(type).Any())
                continue;
            text.Append("\n| Value | Written as | What it is |\n| --- | --- | --- |\n");
            foreach (IPropertySymbol property in ValuesIn(type))
                text.Append($"| `{NameOf(property)}` | {Cell(Written(property.Type, page))}{(MayBeLeftOut(property.Type) ? "; may be left out" : "")} | {Cell(Says(property))} |\n");
        }

        return text.ToString();
    }

    private string Data(List<Told> files, List<INamedTypeSymbol> made)
    {
        var text = new StringBuilder(Begun("The data files", "Every data file the game reads, by its path, a `*` standing for any part of one, and what it is written as. A mod gives a file at its path to change the game's, or a new one of its own. Any of them may be `made_from` another, by its path: it then has all the other has, with its own values over them, and a value given as `null` taken away."));
        text.Append("\n| Files | Written as | What they are |\n| --- | --- | --- |\n");
        foreach (Told file in files)
        {
            string where = file.Where.StartsWith("anywhere", StringComparison.Ordinal) ? file.Where : $"`{file.Where}`";
            string written = file.Written is null ? "" : _pages.ContainsKey(file.Written) ? Link(file.Written, "data")
                : Mark(file.Written, Names) is { } list ? $"[{list.ConstructorArguments[0].Value}](names.md#{Anchor((string)list.ConstructorArguments[0].Value!)})" : $"[{file.Written.Name}](rooms.md#{Anchor(file.Written.Name)})";
            text.Append($"| {Cell(where)} | {written} | {Cell(file.Says)} |\n");
        }

        text.Append("\n## Definitions\n\nA definition is a data file that says what a thing is. It names the `scene` of the kind it is made from, and gives that kind's values. A room places it by its path, with the settings of its kind.\n\n| Scene | Values | Settings in a room | What it is |\n| --- | --- | --- | --- |\n");
        foreach (INamedTypeSymbol type in made)
        {
            string scenes = _scenes.TryGetValue(ScriptOf(type), out List<string>? at) ? string.Join("<br>", at.OrderBy(each => each, StringComparer.Ordinal).Select(each => $"`{each}`")) : "made by another";
            text.Append($"| {scenes} | {Link(ValuesOf(type), "data")} | [{type.Name}](rooms.md#{Anchor(type.Name)}) | {Cell(Says(type))} |\n");
        }

        return text.ToString();
    }

    private string Rooms(INamedTypeSymbol room, List<INamedTypeSymbol> kinds, List<INamedTypeSymbol> made)
    {
        var text = new StringBuilder(Begun("Rooms", "A room is the file `rooms/<area>/<room>.room`: its own settings, and `things`, everything that stands in it, each by a name of its own."));
        text.Append("\nBeside the settings of its kind, every thing may give `at`, its place in pixels from the room's top left corner, `[across, down]`; `parts`, the things that stand on it, written as `things` is; and `visible`, whether it is shown.\n");
        text.Append("\n## Kinds\n\nWhat a room itself is made of, each named by `kind`. A thing of the kind `group` is nothing of itself, and holds `parts`.\n\n| Kind | Settings | What it is |\n| --- | --- | --- |\n");
        foreach (INamedTypeSymbol kind in kinds.OrderBy(kind => kind.Name, StringComparer.Ordinal))
            text.Append($"| `{ModApiGenerator.Snake(kind.Name)}` | [{kind.Name}](#{Anchor(kind.Name)}) | {Cell(Says(kind))} |\n");
        text.Append("\nWhatever else stands in a room names its `definition`: [the kinds made from one](data.md#definitions).\n");
        foreach (INamedTypeSymbol type in _settled.OrderBy(type => SymbolEqualityComparer.Default.Equals(type, room) ? "" : type.Name, StringComparer.Ordinal))
        {
            text.Append($"\n## {type.Name}\n\n{Says(type)}\n");
            List<IPropertySymbol> settings = [.. SettingsIn(type)];
            if (type.BaseType is { } from && _settled.Contains(from, SymbolEqualityComparer.Default))
                text.Append($"\nIt has all a [{from.Name}](#{Anchor(from.Name)}) has{(settings.Count > 0 ? ", and:" : ".")}\n");
            if (settings.Count == 0)
                continue;
            text.Append("\n| Setting | Written as | What it is |\n| --- | --- | --- |\n");
            foreach (IPropertySymbol setting in settings)
                text.Append($"| `{ModApiGenerator.Snake(setting.Name)}` | {Cell(Given(setting.Type))} | {Cell(Says(setting))} |\n");
        }

        return text.ToString();
    }

    /// <summary>What a setting is written as in a room's file.</summary>
    private string Given(ITypeSymbol type)
    {
        switch (type)
        {
            case IArrayTypeSymbol array:
                return $"a list, each {Given(array.ElementType)}";
            case INamedTypeSymbol { IsGenericType: true, TypeArguments.Length: 2 } named:
                return $"an object, each name with {Given(named.TypeArguments[1])}";
            case INamedTypeSymbol { IsGenericType: true } list:
                return list.TypeArguments[0].Name is "RoomVersion" or "MomentRule" ? $"an object, each name with {Given(list.TypeArguments[0])}" : $"a list, each {Given(list.TypeArguments[0])}";
            case { TypeKind: TypeKind.Enum }:
                return Mark(type, Names) is { } told ? $"one of [{told.ConstructorArguments[0].Value}](names.md#{Anchor((string)told.ConstructorArguments[0].Value!)})"
                    : string.Join("; ", type.GetMembers().OfType<IFieldSymbol>().Where(field => field.IsConst).Select(field => $"`{ModApiGenerator.Snake(field.Name)}`: {Says(field)}"));
        }

        return type.Name switch
        {
            "Boolean" => "true or false",
            "Int32" or "Int64" => "a whole number",
            "Single" or "Double" => "a number",
            "String" or "StringName" => "text",
            "NodePath" => "the name of a thing in the room",
            "Vector2" or "Vector2I" => "`[across, down]`",
            "Rect2I" => "`[left, top, width, height]`",
            "Color" or "Vector3I" => "by Godot's editor alone: a room's file cannot hold it",
            "Condition" => "a [condition](names.md#conditions)",
            _ => $"a [{type.Name}](#{Anchor(type.Name)})",
        };
    }

    /// <summary>The name a member of a list gives; null where it gives none.</summary>
    private static string? NameIn(ISymbol member) => member switch
    {
        IFieldSymbol { IsConst: true, DeclaredAccessibility: Accessibility.Public, ConstantValue: string name } => name,
        IPropertySymbol { IsStatic: true, DeclaredAccessibility: Accessibility.Public } property when property.DeclaringSyntaxReferences[0].GetSyntax() is PropertyDeclarationSyntax
        {
            Initializer.Value: ImplicitObjectCreationExpressionSyntax made
        } && made.ArgumentList.Arguments.FirstOrDefault()?.Expression is LiteralExpressionSyntax literal => literal.Token.ValueText,
        _ => null,
    };

    private string Lists(List<INamedTypeSymbol> own)
    {
        var text = new StringBuilder(Begun("The names", "What data and code call things by."));
        foreach (IGrouping<string, INamedTypeSymbol> list in own.Where(type => Mark(type, Names) is not null).GroupBy(type => (string)Mark(type, Names)!.ConstructorArguments[0].Value!).OrderBy(list => list.Key, StringComparer.Ordinal))
        {
            text.Append($"\n## {list.Key}\n");
            foreach (INamedTypeSymbol type in list)
                text.Append($"\n{Says(type)}\n");
            text.Append("\n| Name | What it is |\n| --- | --- |\n");
            foreach (INamedTypeSymbol type in list)
            {
                foreach (ISymbol member in type.GetMembers())
                {
                    if ((type.TypeKind == TypeKind.Enum && member is IFieldSymbol { IsConst: true } ? ModApiGenerator.Snake(member.Name) : NameIn(member)) is { } name)
                        text.Append($"| `{name}` | {Cell(Says(member))} |\n");
                }
            }
        }

        return text.ToString();
    }

    private static string Index(IEnumerable<string> pages)
    {
        var text = new StringBuilder("# The reference of what mods reach\n\nWritten by the build from the game's own classes and their comments (`Shared/Generators/Mods`); not to be changed by hand. The build fails where\nanything a mod reaches has no comment, so what is not here is not there. [How mods are made](../making-mods.md) says where to begin.\n\n| Page | What it holds |\n| --- | --- |\n");
        text.Append("| [The code](reference.md) | Every function the game offers a mod's Luau, and every one it asks for |\n");
        foreach (string page in pages)
        {
            text.Append(page switch
            {
                "data.md" => "| [The data files](data.md) | Every data file by its path, and every kind of thing a definition makes |\n",
                "rooms.md" => "| [Rooms](rooms.md) | Everything a room places, with every setting |\n",
                "names.md" => "| [The names](names.md) | Abilities, decisions, moments, conditions and the rest |\n",
                _ => $"| [Data: {page.Substring(0, page.Length - 3)}]({page}) | What those files are written as, value by value |\n",
            });
        }

        return text.Append("\nFor programs: [the types](rebirth.d.luau) for Luau's own checker and editors, and [the code's functions](api.json) as JSON.\n").ToString();
    }
}
